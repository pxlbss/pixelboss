"""The player: shader state, clock, crossfades, auto-cycle, output loop."""
import copy
import hashlib
import json
import os
import random
import threading
import sys
import time

import numpy as np

from . import configs, dmxin, duo, geometry, isf, library, libstore, midi as midimod, output, react, song as songmod, tests, twocolor
from .snake import Snake, DEFAULT_SETTINGS as SNAKE_DEFAULTS
from .pacman import Pacman, DEFAULT_SETTINGS as PACMAN_DEFAULTS
from .artnet import ArtNetSender, SACNSender
from .audio import Audio, list_devices
from .life import Life

DEFAULT_CONFIG = {
    'web_port': 8080,
    'fps': 44,
    'artnet_sync': False,
    # DMX in from a lighting desk: Art-Net (port 6454, any universe) and / or sACN (port 5568)
    'dmx_in': {'artnet': True, 'sacn': False, 'sacn_universe': 1},
    # two-color mode as a fixed 8-channel fixture on the desk: mix, A rgb, B rgb, balance
    'dmx_color': {'enabled': False, 'universe': 1, 'channel': 1},
    'spheres': [{
        'name': geometry.SPEC['name'],
        'host': geometry.SPEC['host'],
        'patch': 'patch%s.csv' % geometry.SUFFIX,
        'universe_offset': 0,
        'color_order': 'GRB',
        'protocol': 'artnet',                    # sACN from universe 100 (offset 97): see hardware/README.md
        'channels_per_universe': 510,
        'enabled': True,
    }],
}

SECOND_PATCH = 'patch_rd30-2.csv'   # patch of the second sphere (RD30-2), see hardware/README.md

DEFAULT_STATE = {
    'current': 'Sound',
    'values': {},              # shader name -> {input: value}
    'fade': 2.0,               # seconds
    'master': 1.0,
    'blur': 0.0,               # spatial blur radius in LED spacings
    'aa': 1,                   # antialiasing: samples per LED (1 = off, 2, 4, 8)
    'aa_motion': False,        # antialiasing samples spread over the frame time (motion blur)
    'gamma': 1.0,
    'limit': 0.25,             # power limit: Brightness goes up to this at most (Boost may go past it). Pixelbob: never above 0.30 without asking us
    'boost_max': 0.25,         # brightness while Boost is held (Setup). Pixelbob: never above 0.30 without asking us
    'react': 0.0,              # sound boost: 0 = the shaders as they are, 1 = everything follows the music
    'two': copy.deepcopy(twocolor.DEFAULT),   # two-color mode, on top of every shader
    'output': True,
    'bpm': 124.0,
    'sync': True,
    'audio': {'source': 'sim', 'device': None, 'gain': 1.0, 'autobpm': False},
    'presets': {},             # name -> {'shader': ..., 'values': {...}}
    'cycle': {'enabled': False, 'beats': 64, 'items': [], 'shuffle': False},
    # Library tab of droid.polydisco.com: playable form of library.json (presets and sequences)
    'library': {'url': library.LIBRARY_URL, 'synced': None, 'presets': [], 'seqs': []},
    'imported': [],            # playlists / shows imported from exported files
    'seq': {'id': None, 'use_bpm': True},   # the playlist or show that is playing (resumes after a restart)
    'game': copy.deepcopy(SNAKE_DEFAULTS),   # snake settings
    'pacman': copy.deepcopy(PACMAN_DEFAULTS),
    'game_kind': 'snake',      # which game the Games tab plays: snake or pacman
    'pads': [],                # order of the shader buttons and APC mini pads; new shaders go to the end (midi.pad_order)
    'midi': {'maps': []},      # learned MIDI controls: [{'key': 'port|cc|channel|number', 'target': {...}}]
}


def _load_json(path, default):
    try:
        with open(path, encoding='utf-8') as f:
            data = json.load(f)
        out = copy.deepcopy(default)
        out.update(data)
        return out
    except FileNotFoundError:
        return copy.deepcopy(default)


def _save_json(path, data):
    tmp = path + '.tmp'
    with open(tmp, 'w', encoding='utf-8') as f:
        json.dump(data, f, indent=1)
    os.replace(tmp, path)


class Engine:
    def __init__(self, base_dir, config_path=None, state_path=None):
        self.base = base_dir
        # the sphere uses config.json / state.json; every other body has its own pair (config_rd12.json ...)
        self.main_config_path = os.path.join(base_dir, 'config.json')          # holds "body"
        self.config_path = config_path or os.path.join(base_dir, 'config%s.json' % geometry.SUFFIX)
        self.state_path = state_path or os.path.join(base_dir, 'state%s.json' % geometry.SUFFIX)
        self.body_next = geometry.BODY                                          # body after the next restart
        if not os.path.exists(self.config_path):
            _save_json(self.config_path, DEFAULT_CONFIG)
        self.config = _load_json(self.config_path, DEFAULT_CONFIG)
        self.state = _load_json(self.state_path, DEFAULT_STATE)
        for k, v in DEFAULT_STATE.items():
            self.state.setdefault(k, copy.deepcopy(v))
        for k in ('library', 'seq', 'two'):
            for kk, v in DEFAULT_STATE[k].items():
                self.state[k].setdefault(kk, copy.deepcopy(v))

        self.lock = threading.RLock()
        self.names, self.pos, _ = geometry.load()
        self.materials = {}
        self.load_errors = []
        self.renderer = None
        self.audio = Audio()
        self.audio.gain = float(self.state['audio'].get('gain', 1.0))
        self.spheres, self.senders = [], []
        self.messages = []
        self.test = 'off'
        self.solo = None             # panel index that alone gets output (not saved)
        self.boost_until = 0.0       # Boost held on a control page: it repeats while held, so a lost page lets go
        self.boost_hw = False        # Boost held on a MIDI pad / DMX channel
        self.warm = []               # shaders not drawn yet since loading (see _reload_shaders)
        self.test_caption = ''
        self.test_t0 = time.perf_counter()

        self.t = 0.0                 # shader TIME (scaled by BPM when synced)
        self.beats = 0.0             # running beat counter for auto-cycle
        self.prev = None             # (name, values, t_offset) while fading
        self.fade_t0 = 0.0
        self.fade_len = 0.0
        self.split = twocolor.Splitter()        # two-color mode: who gets A, who gets B (this shader / the one fading out)
        self.split_prev = twocolor.Splitter()
        self.reactor = react.Reactor()
        self.duo = duo.DuoClock()    # Duo Modes in which the two spheres hear different things
        self.beam = duo.BeamIn()     # Beam Hit: the real beams from the desk
        self.probe = react.Probe()
        self.peek = None             # small pictures for the card of a control, see peek_bytes
        self.page_t = -99.0                     # when a control page last asked for the status
        self.two_dmx = {}                       # fixed colour patch: (protocol, universe) -> the 8 channels last seen
        self.cycle_next = None
        self.cycle_pos = -1
        self.seq_pos = -1            # playlist / show: index of the entry that is on
        self.seq_next = None         # beat at which the next entry starts
        self.lib_busy = False
        self.lib_error = ''
        self.taps = []
        self.life = None             # Game of Life, while a Life shader is on
        self.onsets_seen = 0         # audio onsets already used to pull the beat phase
        self.frame = 0
        self.fps = 0.0
        self.render_ms = 0.0
        self.drive = 0.0
        self.last_rgb = [np.zeros((geometry.NP, geometry.NK, 3), np.uint8)]
        self.dirty = False
        self.last_save = time.perf_counter()
        self.pending_reload = True
        self.pending_output = True
        self.running = False
        self.games = {'snake': Snake(self.pos, self.state.get('game')),
                      'pacman': Pacman(self.pos, self.state.get('pacman'))}
        self.state['game'] = self.games['snake'].settings      # same dicts: changes are saved with the state
        self.state['pacman'] = self.games['pacman'].settings
        if self.state.get('game_kind') not in self.games:
            self.state['game_kind'] = 'snake'
        self.game = self.games[self.state['game_kind']]
        self.game_on = False         # snake mode (not saved: a restart always comes back to the shaders)
        self.game_mix = 0.0          # 0 = shader, 1 = game (crossfades in between)
        self.urls = []               # addresses of the control page, filled in by DroidPlayer.py
        self.state['midi']['maps'] = midimod.clean_maps(self.state['midi'].get('maps', []))
        self.midi = midimod.MidiIn(self._midi_in)
        self.midi_learn = None       # target waiting for the next fader or pad
        self.midi_last = ''          # last message, for the control page
        self.midi_prev = {}          # key -> last value, to find the press of a button that sends CC
        self.config.setdefault('dmx_in', copy.deepcopy(DEFAULT_CONFIG['dmx_in']))
        self.config.setdefault('dmx_color', copy.deepcopy(DEFAULT_CONFIG['dmx_color']))
        self.dmx = dmxin.DmxIn(self._dmx_in, self._own_ports)
        self.dmx_base = {}           # while learning: (protocol, universe) -> frame when learning started
        # library: presets, playlists and shows, editable here and shared with droid.polydisco.com
        self.lib = libstore.LibStore(os.path.join(base_dir, 'library.json'),
                                     self.state['library'].get('url') or libstore.LIBRARY_URL)
        self.lib.data.setdefault('auth', {'key': '', 'name': ''})
        self.lib_write = None        # the website accepts the password (None: not checked yet)
        self.lib_push_at = None      # upload changes at this time (a moment after the last edit)
        self.lib_try_t = 0.0         # last time the player tried to reach the website
        self.lib_live = None         # playlist from the editor, playing without being saved
        if self.lib.loaded:
            self._lib_rebuild()
        if self.state['seq'].get('id') == 'live-pl':           # an unsaved playlist does not survive a restart
            self.state['seq']['id'] = None
        # timeline (show): blocks along a song that the player plays itself
        self.songs = songmod.Songs(os.path.join(base_dir, 'songs'))
        self.song = songmod.Player()
        self.audio.song = self.song
        self.show = None             # the open timeline (website format)
        self.show_on = False         # playing without a song: runs on its own clock
        self.show_clock = 0.0
        self.show_idx = -2           # block that is on
        self.show_force = False      # apply the block under the playhead now (after a seek or an edit)
        self.song_fail = None        # song that could not be played (no sound card): not loaded again and again
        self.configs = configs.Configs(self, os.path.join(base_dir, 'configs'))   # saved setups and automatic backups

    def apply_config(self, d):
        """Switch to a saved setup (configs.py has checked it and written its patch files)."""
        with self.lock:
            keep = {k: self.config[k] for k in configs.KEEP_LOCAL if k in self.config}
            self.config = dict(self.config, **dict(copy.deepcopy(d['config']), **keep))
            _save_json(self.config_path, self.config)
            self.state['midi']['maps'] = copy.deepcopy(d['midi'])
            self.state.update(d['rig'])
            self.midi_learn = None
            self.two_dmx = {}
            self.dmx.configure(self.config['dmx_in'])
            self.pending_output = True
            self.dirty = True

    # ---------- setup (render thread) ----------
    def _reload_shaders(self):
        mats, errs = isf.load_folder(os.path.join(self.base, 'shaders' + geometry.SUFFIX))
        self.load_errors = errs
        self.materials = {}
        self.renderer.programs.clear()
        for m in mats:
            self.renderer.compile(m)
            self.materials[m.name] = m
        for name, err in self.renderer.compile_errors.items():
            self.load_errors.append('%s: %s' % (name, err.strip().splitlines()[0] if err.strip() else err))
        if self.materials:
            pads = midimod.pad_order(self.state.get('pads'), self.materials)
            if pads != self.state.get('pads'):
                self.state['pads'] = pads
                self.dirty = True
        if self.state['current'] not in self.materials and self.materials:
            self.state['current'] = sorted(self.materials)[0]
        # the graphics driver only really compiles a shader when it is first drawn (a stall of up to a
        # second): draw every shader once, one per frame, so later switches are instant
        self.warm = [n for n in sorted(self.materials) if n != self.state['current']]

    def _open_outputs(self):
        for s in self.senders:
            s.close()
        self.spheres, self.senders = [], []
        for cfg in self.config['spheres']:
            if not cfg.get('enabled', True):
                continue
            try:
                so = output.SphereOutput(cfg, self.names, self.base)
            except Exception as e:
                self.note('Patch for %s failed: %s' % (cfg.get('name'), e))
                continue
            for w in so.warnings:
                self.note('%s: %s' % (so.name, w))
            self.spheres.append(so)
            if cfg.get('protocol', 'artnet') == 'sacn':
                self.senders.append(SACNSender(cfg.get('host', ''), name='Pixelboss ' + so.name))
            else:
                self.senders.append(ArtNetSender(cfg.get('host', '255.255.255.255'), sync=self.config.get('artnet_sync', False)))
        self.last_rgb = [np.zeros((geometry.NP, geometry.NK, 3), np.uint8) for _ in range(max(1, len(self.spheres)))]

    def note(self, msg):
        self.messages = (self.messages + [time.strftime('%H:%M:%S ') + msg])[-30:]
        print(msg, flush=True)

    # ---------- values ----------
    def values_for(self, name):
        m = self.materials.get(name)
        if m is None:
            return {}
        v = m.defaults()
        saved = self.state['values'].get(name, {})
        for k, x in saved.items():
            if k in m.by_name:
                try:
                    v[k] = m.clean(k, x)
                except Exception:
                    pass
        return v

    def _switch(self, name, values=None, fade=None):
        if name not in self.materials:
            raise KeyError('unknown shader %s' % name)
        cur = self.state['current']
        fade = self.state['fade'] if fade is None else fade
        if fade > 0 and cur in self.materials and cur != name or (fade > 0 and values is not None):
            self.prev = (cur, self.values_for(cur))
            self.fade_t0 = time.perf_counter()
            self.fade_len = fade
            self.split_prev = self.split
        if name != cur or values is not None:
            self.split = twocolor.Splitter()
        if values is not None:
            m = self.materials[name]
            self.state['values'][name] = {k: m.clean(k, x) for k, x in values.items() if k in m.by_name}
        self.state['current'] = name
        self.dirty = True

    # ---------- commands from the web UI ----------
    def command(self, c):
        with self.lock:
            cmd = c.get('cmd')
            st = self.state
            if cmd == 'shader':
                self._switch(c['name'], fade=c.get('fade'))
            elif cmd == 'set':
                name = c.get('shader', st['current'])
                m = self.materials[name]
                new = c['values'] if 'values' in c else {c['name']: c['value']}      # values: several at once (the text of the Ticker)
                st['values'].setdefault(name, {}).update({k: m.clean(k, v) for k, v in new.items()})
            elif cmd == 'reset':
                st['values'].pop(st['current'], None)
            elif cmd == 'tap':
                self._tap()
            elif cmd == 'bpm':
                st['bpm'] = max(40.0, min(240.0, float(c['value'])))
            elif cmd == 'nudge':
                self.t += float(c.get('beats', 0.25)) * 0.5
            elif cmd == 'resync':
                self.t = round(self.t * 2.0) / 2.0
            elif cmd == 'sync':
                st['sync'] = bool(c['value'])
            elif cmd == 'fade':
                st['fade'] = max(0.0, min(20.0, float(c['value'])))
            elif cmd in ('master', 'gamma', 'limit', 'blur', 'boost_max'):
                lo, hi = {'master': (0, 1), 'gamma': (1, 3), 'limit': (0.05, 1), 'blur': (0, 8), 'boost_max': (0, 1)}[cmd]
                st[cmd] = max(lo, min(hi, float(c['value'])))
                if cmd in ('master', 'limit'):
                    st['master'] = self.master()
            elif cmd == 'react':
                st['react'] = max(0.0, min(1.0, float(c['value'])))
            elif cmd in ('two', 'two_mix', 'two_balance', 'two_a_hue', 'two_b_hue'):
                self._two_command(cmd, c)
            elif cmd == 'aa':
                if 'value' in c:
                    st['aa'] = int(c['value']) if int(c['value']) in (1, 2, 4, 8) else 1
                if 'motion' in c:
                    st['aa_motion'] = bool(c['motion'])
            elif cmd == 'output':
                st['output'] = bool(c['value'])
            elif cmd == 'blackout':
                st['output'] = False
            elif cmd == 'boost':
                self.boost_until = time.perf_counter() + 1.0 if c.get('value', True) else 0.0
                return                                 # nothing to save
            elif cmd == 'solo':
                v = c.get('panel')
                self.solo = self.names.index(v) if v in self.names else None
            elif cmd == 'test':
                self.test = c['mode']
                self.test_t0 = time.perf_counter()
            elif cmd == 'audio':
                a = st['audio']
                if 'gain' in c:
                    a['gain'] = max(0.1, min(20.0, float(c['gain'])))
                    self.audio.gain = a['gain']
                if 'autobpm' in c:
                    a['autobpm'] = bool(c['autobpm'])
                if 'listen' in c:                                  # not saved: a restart starts silent
                    self.audio.set_listen(c['listen'])
                    if self.audio.error:
                        self.note(self.audio.error)
                if 'source' in c:
                    a['source'] = c['source']
                    a['device'] = c.get('device')
                    self.audio.set_source(a['source'], a['device'])
                    if self.audio.error:
                        self.note(self.audio.error)
            elif cmd == 'preset_save':
                nm = str(c['name']).strip()[:40] or 'Preset'
                st['presets'][nm] = {'shader': st['current'], 'values': self.values_for(st['current'])}
            elif cmd == 'preset_load':
                p = st['presets'][c['name']]
                self._switch(p['shader'], values=p['values'], fade=c.get('fade'))
            elif cmd == 'preset_delete':
                st['presets'].pop(c['name'], None)
                st['cycle']['items'] = [x for x in st['cycle']['items'] if x != c['name']]
            elif cmd == 'cycle':
                cy = st['cycle']
                for k in ('enabled', 'beats', 'items', 'shuffle'):
                    if k in c:
                        cy[k] = c[k]
                cy['beats'] = max(1, min(1024, int(cy['beats'])))
                self.cycle_next = None
                if cy['enabled']:
                    self._seq_stop()
                    self._show_pause()
            elif cmd == 'next':
                self._cycle_step()
            # ----- library: website presets, playlists and shows -----
            elif cmd == 'library_sync':
                self.sync_library()
            elif cmd == 'lib_preset_load':
                p = self._lib_preset(c['id'])
                self._switch(p['shader'], values=p['values'], fade=c.get('fade'))
            elif cmd == 'lib_preset_keep':                     # copy into the player's own presets
                p = self._lib_preset(c['id'])
                nm = (p['name'] or p['shader'])[:40]
                st['presets'][nm] = {'shader': p['shader'], 'values': dict(p['values'])}
                self.note('Preset "%s" copied from the library.' % nm)
            elif cmd == 'lib_unlock':
                pw = str(c.get('password') or '')
                if not pw:
                    raise ValueError('enter the password')
                self.lib.data['auth']['key'] = hashlib.sha256(pw.encode()).hexdigest()
                self.lib.save()
                self.lib_write = None
                self.sync_library()
            elif cmd == 'lib_lock':
                self.lib.data['auth']['key'] = ''
                self.lib.save()
                self.lib_write = None
            elif cmd == 'lib_name':
                self.lib.data['auth']['name'] = str(c.get('name') or '').replace('<', '').replace('>', '').strip()[:20]
                self.lib.save()
            elif cmd == 'lib_put':
                item = dict(c['item'])
                if c.get('look'):                                 # the look that is on now
                    if st['current'] not in self.materials:
                        raise ValueError('no shader is on')
                    item.update(fam=st['current'], map='matrix', vals=self._look_vals())
                item = self.lib.put(c['kind'], item, by=self.lib.data['auth'].get('name', ''))
                self._lib_changed()
                self.dirty = True
                return {'item': item}
            elif cmd == 'lib_delete':
                self.lib.delete(c['kind'], c['id'])
                self._lib_changed()
            elif cmd == 'seq_play_live':                          # a playlist from the editor, saved or not
                lib = self.lib.snapshot()
                by_id = {p['id']: p for p in lib['presets']}
                self.lib_live = library._playlist(c['playlist'], by_id.get, 'live', 'live-pl')
                if not self.lib_live['items']:
                    raise ValueError('the playlist has no entries the player can use')
                self._show_pause()
                st['seq']['id'] = 'live-pl'
                st['cycle']['enabled'] = False
                if st['seq'].get('use_bpm', True):
                    st['bpm'] = self.lib_live['bpm']
                self.seq_pos = int(c.get('at', 0)) - 1
                self._seq_step()
            elif cmd == 'show_open':
                self._show_open(c['show'], keep=bool(c.get('keep')))
            elif cmd == 'show_set':
                if self.show is not None:
                    self._show_open(c['show'], keep=True)
            elif cmd == 'show_play':
                if c.get('show') is not None:
                    self._show_open(c['show'], keep=True)
                self._show_play()
            elif cmd == 'show_pause':
                self._show_pause()
            elif cmd == 'show_seek':
                t = max(0.0, min(self._show_dur(), float(c['t'])))
                self.show_clock = t
                if self._show_song():
                    self.song.seek(t)
                self.show_force = True
            elif cmd == 'show_close':
                self._show_pause()
                self.show = None
            elif cmd == 'song_volume':
                self.song.volume = max(0.0, min(1.0, float(c['value'])))
                st['audio']['song_volume'] = self.song.volume
            elif cmd == 'seq_import':
                seq = library.from_file(c['data'])
                st['imported'] = [x for x in st['imported'] if x['id'] != seq['id']] + [seq]
                self.note('Imported %s "%s" (%d entries).' % (seq['kind'], seq['name'], len(seq['items'])))
            elif cmd == 'seq_delete':
                if st['seq']['id'] == c['id']:
                    self._seq_stop()
                st['imported'] = [x for x in st['imported'] if x['id'] != c['id']]
            elif cmd == 'seq_play':
                if c['id'].startswith('lib-sh-'):                 # a saved timeline: with its song, if it is here
                    raw = self.lib.find('shows', c['id'][7:])
                    if raw is not None:
                        self._seq_stop()
                        self._show_open(copy.deepcopy(raw))
                        self._show_play()
                        self.dirty = True
                        return None
                seq = self._seq(c['id'])
                if seq is None:
                    raise KeyError('unknown playlist')
                self._show_pause()
                st['seq']['id'] = seq['id']
                st['cycle']['enabled'] = False                 # one or the other
                if st['seq'].get('use_bpm', True):
                    st['bpm'] = seq['bpm']
                self.seq_pos = int(c.get('at', 0)) - 1
                self._seq_step()
            elif cmd == 'seq_stop':
                self._seq_stop()
            elif cmd == 'seq_next':
                self._seq_step()
            elif cmd == 'seq_use_bpm':
                st['seq']['use_bpm'] = bool(c['value'])
            elif cmd == 'net':
                i = int(c.get('sphere', 0))
                sp = self.config['spheres'][i]
                for k in ('host', 'universe_offset', 'color_order', 'enabled', 'name', 'protocol'):
                    if k in c:
                        sp[k] = c[k]
                if 'artnet_sync' in c:
                    self.config['artnet_sync'] = bool(c['artnet_sync'])
                _save_json(self.config_path, self.config)
                self.pending_output = True
            elif cmd == 'body':                        # which body this player drives; takes effect at the next start
                b = c.get('body')
                if b in geometry.BODIES:
                    main = _load_json(self.main_config_path, {})
                    main['body'] = b
                    _save_json(self.main_config_path, main)
                    if geometry.SUFFIX == '':
                        self.config['body'] = b
                    self.body_next = b
                    self.note('Body set to %s. Restart the player to switch.' % geometry.BODIES[b]['label']
                              if b != geometry.BODY else 'Body stays %s.' % geometry.SPEC['label'])
            elif cmd == 'add_sphere':
                if len(self.config['spheres']) < 2:
                    s2 = copy.deepcopy(self.config['spheres'][0])
                    s2.update(name=geometry.SPEC['name'] + ' B', host='192.168.0.51')
                    if geometry.SUFFIX == '' and os.path.exists(os.path.join(self.base, SECOND_PATCH)):
                        # the congress setup: second sphere RD30-2 on the same controller, outputs 5-8, 20 universes after the first
                        s2.update(host=self.config['spheres'][0].get('host', '192.168.0.50'),
                                  patch=SECOND_PATCH, universe_offset=int(self.config['spheres'][0].get('universe_offset', 0)) + 20)
                    self.config['spheres'].append(s2)
                    _save_json(self.config_path, self.config)
                    self.pending_output = True
            elif cmd == 'remove_sphere':
                if len(self.config['spheres']) > 1:
                    self.config['spheres'].pop()
                    _save_json(self.config_path, self.config)
                    self.pending_output = True
            elif cmd == 'reload':
                self.pending_reload = True
            elif cmd == 'game':
                self._game_command(c)
            elif cmd == 'midi_learn':                  # the next fader, pad or DMX channel that moves gets this target
                self.midi_learn = self._midi_target(c.get('target'))
                self.dmx_base = {k: f.copy() for k, f in self.dmx.frames.items()}
            elif cmd == 'midi_learn_cancel':
                self.midi_learn = None
            elif cmd == 'dmx_in':                      # switch the DMX listeners on / off, sACN multicast universe
                d = self.config['dmx_in']
                for k in ('artnet', 'sacn'):
                    if k in c:
                        d[k] = bool(c[k])
                if 'sacn_universe' in c:
                    d['sacn_universe'] = max(1, min(63999, int(c['sacn_universe'])))
                _save_json(self.config_path, self.config)
                self.dmx.configure(d)
            elif cmd == 'dmx_color':                   # where the desk has the two-color fixture
                d = self.config['dmx_color']
                if 'enabled' in c:
                    d['enabled'] = bool(c['enabled'])
                if 'universe' in c:
                    d['universe'] = max(0, min(63999, int(c['universe'])))
                if 'channel' in c:
                    d['channel'] = max(1, min(513 - twocolor.CHANNELS, int(c['channel'])))
                self.two_dmx = {}
                _save_json(self.config_path, self.config)
            elif cmd == 'midi_unmap':
                st['midi']['maps'] = [m for m in st['midi']['maps'] if m['key'] != c.get('key')]
            elif cmd == 'midi_clear':
                st['midi']['maps'] = []
            elif cmd == 'midi_scope':                  # a control mapping: every shader that has it, or one shader only
                for m in st['midi']['maps']:
                    if m['key'] == c.get('key') and m['target'].get('kind') == 'input':
                        m['target']['shader'] = c.get('shader') if c.get('shader') in self.materials else None
            else:
                raise ValueError('unknown command %s' % cmd)
            self.dirty = True

    # ---------- two-color mode ----------
    def _two_command(self, cmd, c):
        two = self.state['two']
        unit = lambda x: max(0.0, min(1.0, float(x)))
        if cmd == 'two_mix':
            two['mix'] = unit(c['value'])
        elif cmd == 'two_balance':
            two['balance'] = unit(c['value'])
        elif cmd in ('two_a_hue', 'two_b_hue'):
            k = cmd[4]
            two[k] = twocolor.with_hue(two[k], c['value'])
        else:
            if 'on' in c:
                two['mix'] = 1.0 if c['on'] else 0.0
            for k in ('a', 'b'):
                if k in c:
                    two[k] = [unit(x) for x in list(c[k])[:3]]
            if c.get('split') in twocolor.SPLITS:
                two['split'] = c['split']

    def _two_from_dmx(self):
        """The fixed colour patch. The desk's values count from the first packet on; after that the last change
        wins, so the page can still be used while the desk holds still."""
        d = self.config['dmx_color']
        if not d['enabled']:
            return
        i = int(d['channel']) - 1
        for proto in ('artnet', 'sacn'):
            f = self.dmx.frames.get((proto, int(d['universe'])))
            if f is None:
                self.two_dmx.pop(proto, None)
                continue
            ch = bytes(f[i:i + twocolor.CHANNELS])
            if self.two_dmx.get(proto) != ch:
                self.two_dmx[proto] = ch
                self.state['two'].update(twocolor.from_dmx(ch))
                self.dirty = True

    # ---------- MIDI ----------
    def _midi_target(self, t):
        """Checks a learn target coming from the control page."""
        t = dict(t or {})
        k = t.get('kind')
        if k == 'input':
            m = self.materials.get(self.state['current'])
            d = m.by_name.get(t.get('name')) if m else None
            if d is None or d['type'] not in ('float', 'bool', 'long', 'int'):
                raise ValueError('this control cannot be driven by MIDI')
            return {'kind': 'input', 'name': d['name'], 'label': d.get('label', d['name']), 'shader': None}
        if k == 'global' and t.get('name') in midimod.GLOBALS:
            return {'kind': 'global', 'name': t['name']}
        if k == 'shader' and t.get('name') in self.materials:
            return {'kind': 'shader', 'name': t['name']}
        if k == 'preset' and t.get('name') in self.state['presets']:
            return {'kind': 'preset', 'name': t['name']}
        if k == 'action' and t.get('name') in midimod.ACTIONS:
            return {'kind': 'action', 'name': t['name']}
        raise ValueError('unknown MIDI target')

    def _midi_in(self, port, kind, ch, num, val):
        """Called from the MIDI thread for every control change and note."""
        key = midimod.key_of(port, kind, ch, num)
        with self.lock:
            self.midi_last = '%s = %d' % (midimod.describe(key), val)
            prev = self.midi_prev.get(key, 0)
            self.midi_prev[key] = val
            maps = self.state['midi']['maps']
            if self.midi_learn is not None:
                if kind == 'note' and val == 0:
                    return                             # the release of a pad
                t, self.midi_learn = self.midi_learn, None
                # one control per fader or pad, and one fader or pad per control
                maps[:] = [m for m in maps if m['key'] != key and m['target'] != t]
                maps.append({'key': key, 'target': t})
                self.dirty = True
                self.note('MIDI: %s → %s' % (midimod.describe(key), self._midi_label(t)))
                return
            learned = False
            for m in maps:
                if m['key'] == key:
                    t = m['target']
                    if t['kind'] == 'shader' and t['name'] not in self.materials:
                        continue                       # learned for a shader that is gone
                    learned = True
                    try:
                        self._midi_apply(t, kind, val, prev)
                    except Exception as e:
                        self.note('MIDI: %s' % e)
            if not learned and val > 0:                # APC mini: the shader grid, unless the pad was learned for something else
                i = midimod.apc_shader_index(port, kind, ch, num)
                names = self.state['pads']             # the order of the shader buttons
                if i is not None and i < len(names) and names[i] in self.materials:
                    self.command({'cmd': 'shader', 'name': names[i]})

    def _own_ports(self):
        """UDP ports the output sends from, so the player does not take its own LED data as DMX in."""
        out = set()
        for s in self.senders:
            try:
                out.add(s.sock.getsockname()[1])
            except Exception:
                pass
        return out

    def _dmx_in(self, proto, uni, old, new):
        """Called from a DMX thread when channels of a universe changed."""
        port = 'Art-Net' if proto == 'artnet' else 'sACN'
        with self.lock:
            maps = self.state['midi']['maps']
            if self.midi_learn is not None:
                base = self.dmx_base.setdefault((proto, uni), old)
                diff = np.abs(new.astype(np.int16) - base.astype(np.int16))
                c = int(diff.argmax())
                if diff[c] < 16:                       # a clear move, not a flickering channel
                    return
                key = midimod.key_of(port, 'dmx', uni, c + 1)
                t, self.midi_learn = self.midi_learn, None
                maps[:] = [m for m in maps if m['key'] != key and m['target'] != t]
                maps.append({'key': key, 'target': t})
                self.midi_last = '%s = %d' % (midimod.describe(key), int(new[c]))
                self.dirty = True
                self.note('DMX: %s → %s' % (midimod.describe(key), self._midi_label(t)))
                return
            pre = '%s|dmx|%d|' % (port, uni)
            for m in maps:
                if m['key'].startswith(pre):
                    c = int(m['key'][len(pre):]) - 1
                    if 0 <= c < 512 and new[c] != old[c]:
                        self.midi_last = '%s = %d' % (midimod.describe(m['key']), int(new[c]))
                        try:
                            self._midi_apply(m['target'], 'dmx', int(new[c]), int(old[c]))
                        except Exception as e:
                            self.note('DMX: %s' % e)

    def _midi_label(self, t):
        k = t['kind']
        if k == 'input':
            return t.get('label', t['name']) + (' (%s)' % t['shader'] if t.get('shader') else '')
        if k == 'global':
            return midimod.GLOBAL_LABELS[t['name']]
        if k == 'action':
            return midimod.ACTIONS[t['name']]
        return ('Shader ' if k == 'shader' else 'Preset ') + t['name']

    def _midi_apply(self, t, kind, val, prev):
        st, k = self.state, t['kind']
        half = 128 if kind == 'dmx' else 64
        press = val > 0 if kind == 'note' else (val >= half > prev)      # pad down, or a button / channel going up
        if k == 'input':
            cur = st['current']
            m = self.materials.get(cur)
            if m is None or (t.get('shader') and t['shader'] != cur):
                return
            d = m.by_name.get(t['name'])
            if d is None:
                return                                 # this shader has no such control
            now = st['values'].get(cur, {}).get(t['name'], d['default'])
            v = midimod.input_value(d, kind, val, now)
            if v is not None:
                self.command({'cmd': 'set', 'shader': cur, 'name': t['name'], 'value': v})
        elif k == 'global' and t['name'] == 'cycle_beats':  # fixed steps; a pad goes to the next one
            now = st['cycle']['beats']
            v = midimod.input_value({'type': 'int', 'values': midimod.CYCLE_BEATS}, kind, val, now)
            if v is not None and v != now:                  # every change restarts the count, so only real ones
                self.command({'cmd': 'cycle', 'beats': v})
        elif k == 'global':
            if kind == 'note':
                return
            lo, hi = midimod.GLOBALS[t['name']]
            if t['name'] == 'master':
                hi = float(st['limit'])                # the whole fader runs from 0 to the power limit
            self.command({'cmd': t['name'], 'value': lo + (hi - lo) * val / (255.0 if kind == 'dmx' else 127.0)})
        elif k == 'action' and t['name'] == 'boost':        # held: on while the pad / button / channel is up
            self.boost_hw = val > 0 if kind == 'note' else val >= half
        elif not press:
            return
        elif k == 'shader':
            if t['name'] in self.materials:
                self.command({'cmd': 'shader', 'name': t['name']})
        elif k == 'preset':
            if t['name'] in st['presets']:
                self.command({'cmd': 'preset_load', 'name': t['name']})
        elif k == 'action':
            a = t['name']
            if a == 'blackout':
                self.command({'cmd': 'output', 'value': not st['output']})
            elif a == 'sync':
                self.command({'cmd': 'sync', 'value': not st['sync']})
            elif a == 'cycle':
                self.command({'cmd': 'cycle', 'enabled': not st['cycle']['enabled']})
            elif a == 'shuffle':
                self.command({'cmd': 'cycle', 'shuffle': not st['cycle']['shuffle']})
            elif a == 'two':
                self.command({'cmd': 'two', 'on': st['two']['mix'] < 0.5})
            else:
                self.command({'cmd': a})

    # ---------- games (snake, pac-man) ----------
    def _switch_game(self, kind):
        if kind not in self.games or self.games[kind] is self.game:
            return
        old, new = self.game, self.games[kind]
        old.stop()
        new.stop()
        for i in range(2):                    # the phones stay joined, now in the other game
            new.players[i] = new._empty_player()
            new.players[i]['token'] = old.players[i]['token']
            new.players[i]['seen'] = old.players[i]['seen']
        self.game = new
        self.state['game_kind'] = kind

    def _game_command(self, c):
        a = c.get('action')
        g = self.game
        if a == 'kind':
            self._switch_game(c.get('value'))
        elif a == 'on':
            self.game_on = bool(c.get('value', True))
            if not self.game_on:
                g.stop()
        elif a == 'start':
            self.game_on = True
            g.start()
        elif a == 'stop':
            g.stop()
        elif a == 'kick':
            i = int(c['slot'])
            g.players[i] = g._empty_player()
        elif a == 'set':
            g.set(c['name'], c['value'])
        elif a == 'turn':                     # keyboard play on the control page (no token needed)
            i = int(c['slot'])
            if not g.players[i]['token']:
                g.join(i, 'local-%d' % i)
            g.turn(i, g.players[i]['token'], c['dir'])
        elif a == 'join_local':
            g.join(int(c['slot']), 'local-%d' % int(c['slot']), force=True)
        else:
            raise ValueError('unknown game action %s' % a)

    def snake_command(self, c):
        """From a phone (snake.html)."""
        with self.lock:
            g = self.game
            a = c.get('action')
            tok = str(c.get('token', ''))[:64]
            if not tok:
                raise ValueError('no token')
            if a == 'join':
                ok = g.join(int(c['slot']), tok, force=bool(c.get('force')))
                return {'ok': ok, 'taken': not ok}
            if a == 'leave':
                g.leave(tok)
            elif a == 'turn':
                i = g.slot_of(tok)
                if i is not None:
                    g.turn(i, tok, c.get('dir'))
            elif a == 'start':
                if g.slot_of(tok) is None:
                    return {'ok': False, 'error': 'join first'}
                self.game_on = True
                g.start()
            else:
                raise ValueError('unknown action %s' % a)
            return {'ok': True}

    def snake_status(self, token=None):
        with self.lock:
            i = self.game.slot_of(token)
            if i is not None:
                self.game.seen(i, token)
            out = self.game.status(token)
            out['kind'] = self.state['game_kind']
            out['on'] = self.game_on
            out['bpm'] = self.state['bpm']
            return out

    def _tap(self):
        now = time.perf_counter()
        self.taps = [x for x in self.taps if now - x < 2.5] + [now]
        if len(self.taps) >= 3:
            iv = np.diff(self.taps)
            self.state['bpm'] = round(float(60.0 / np.median(iv)), 1)
        self.t = round(self.t * 2.0) / 2.0          # line the beat up with the tap

    def _cycle_items(self):
        cy = self.state['cycle']
        items = [x for x in cy['items'] if x in self.state['presets'] or x in self.materials]
        return items

    def _cycle_step(self):
        items = self._cycle_items()
        if not items:
            return
        if self.state['cycle'].get('shuffle') and len(items) > 1:
            choices = [i for i in range(len(items)) if i != self.cycle_pos]
            self.cycle_pos = int(np.random.choice(choices))
        else:
            self.cycle_pos = (self.cycle_pos + 1) % len(items)
        it = items[self.cycle_pos]
        if it in self.state['presets']:
            p = self.state['presets'][it]
            self._switch(p['shader'], values=p['values'])
        else:
            self._switch(it)
        self.cycle_next = self.beats + self.state['cycle']['beats']

    # ---------- library: presets, playlists and shows, shared with the website ----------
    def _lib_rebuild(self):
        """library.json -> the playable form (presets with shader + values, playlists and shows as sequences)."""
        presets, seqs = library.from_library(self.lib.snapshot())
        self.state['library'].update(presets=presets, seqs=seqs)
        self.dirty = True

    def _lib_changed(self):
        self._lib_rebuild()
        if self.lib.data['auth'].get('key'):
            self.lib_push_at = time.perf_counter() + 1.5      # upload a moment after the last edit

    def _look_vals(self):
        """The values of the shader that is on, without what belongs to the setup (Duo role, matrix wiring)."""
        return {k: v for k, v in self.values_for(self.state['current']).items()
                if k != 'mat_duo_role' and not k.startswith(('mat_mx_', 'mat_duo_host_'))}

    def sync_library(self):
        """In the background: upload the changes made here (with the password), then download the library."""
        if self.lib_busy:
            return
        self.lib_busy = True
        self.lib_try_t = time.perf_counter()
        key = self.lib.data['auth'].get('key') or ''

        def work():
            sent, msg = 0, ''
            try:
                try:
                    sent = self.lib.push(key)
                except libstore.Locked:
                    self.lib_write = False
                    msg = 'The library password is not right (any more): unlock again. Changes stay here until then.'
                write = self.lib.pull(key)
                if key and not msg:
                    self.lib_write = write
                    if not write:
                        msg = 'The library password is not right (any more): unlock again. Changes stay here until then.'
                if key and self.lib_write:
                    try:
                        self.lib.fetch_tracks(key)
                    except Exception:
                        pass
                with self.lock:
                    self._lib_rebuild()
                    self.lib_error = msg
                lib = self.lib.data
                self.note('Library: %d presets, %d playlists, %d timelines%s.' % (
                    len(lib['presets']), len(lib['playlists']), len(lib['shows']),
                    ', %d changes uploaded' % sent if sent else ''))
            except Exception as e:
                n = self.lib.pending()
                self.lib_error = 'Library not reachable: %s%s' % (
                    getattr(e, 'reason', None) or e,
                    ' · %d change%s wait%s for upload' % (n, '' if n == 1 else 's', 's' if n == 1 else '') if n else '')
                self.note(self.lib_error)
            finally:
                self.lib_busy = False
        threading.Thread(target=work, daemon=True).start()

    def library_info(self):
        """Everything the Library tab shows, in the website's format."""
        with self.lib.lock:
            d = self.lib.data
            return {'presets': d['presets'], 'playlists': d['playlists'], 'shows': d['shows'],
                    'rev': self.lib.rev, 'pending': len(d['queue']), 'synced': d.get('synced'),
                    'busy': self.lib_busy, 'error': self.lib_error, 'write': self.lib_write,
                    'key': bool(d['auth'].get('key')), 'name': d['auth'].get('name', ''),
                    'tracks': d.get('tracks') or [], 'songs': self.songs.list()}

    def track_bytes(self, file):
        """A private track from the website, for the control page to decode (it then uploads it as WAV)."""
        key = self.lib.data['auth'].get('key')
        if not key:
            raise ValueError('unlock the library first')
        return self.lib.download_track(key, file)

    def song_uploaded(self, key):
        """A new song arrived: if the open timeline uses it, load it."""
        with self.lock:
            if self.show is not None and songmod.key_of(self.show.get('track')) == key:
                self._show_open(self.show, keep=True, reload_song=True)

    # ---------- timeline (show) ----------
    def _show_key(self):
        return songmod.key_of(self.show.get('track')) if self.show is not None else None

    def _show_song(self):
        """The show's song is loaded and drives the clock."""
        k = self._show_key()
        return bool(k) and self.song.key == k and self.song.pcm is not None

    def _show_dur(self):
        if self.show is None:
            return 0.0
        if self._show_song():
            return self.song.seconds
        k = self._show_key()
        secs = next((x['seconds'] for x in self.songs.list() if x['key'] == k), 0) if k else 0
        return float(secs or self.show.get('dur') or 240)

    def _show_t(self):
        return self.song.position() if self._show_song() else self.show_clock

    def _show_playing(self):
        if self.show is None:
            return False
        return self.song.playing if self._show_song() else self.show_on

    def _show_open(self, data, keep=False, reload_song=False):
        """Open a timeline. keep: the same timeline, edited (the clock goes on)."""
        if not isinstance(data, dict):
            raise ValueError('bad timeline')
        sh = copy.deepcopy(data)
        sh['bpm'] = library._num(sh.get('bpm'), 40, 240, 124)
        sh['offset'] = library._num(sh.get('offset'), -10, 600, 0)
        sh['fade'] = library._num(sh.get('fade'), 0, 10, 1)
        sh['dur'] = library._num(sh.get('dur'), 5, 7200, 240)
        sh['blocks'] = sorted(({'preset': b['preset'], 'start': float(b['start'])} for b in sh.get('blocks') or []
                               if isinstance(b, dict) and isinstance(b.get('preset'), str)
                               and isinstance(b.get('start'), (int, float))), key=lambda b: b['start'])
        same = keep and self.show is not None and (self.show.get('id') == sh.get('id') or not self.show.get('id'))
        old_key = self._show_key()
        if not same:
            self._show_pause()
            self.show_clock = 0.0
            self.show_idx = -2
        self.show = sh
        self.show_force = True
        key = self._show_key()
        if reload_song:
            self.song_fail = None
        if key and self.songs.has(key) and (reload_song or self.song.key != key) and self.song.loading != key \
                and self.song_fail != key:
            was = self.song.playing and same and old_key == key
            at = self._show_t() if same else 0.0
            self.song.pause()

            def load():
                if self.song.load(key, self.songs.path(key)):
                    self.song.volume = float(self.state['audio'].get('song_volume', 1.0))
                    self.song.seek(at)
                    if was:
                        self.song.play()
            threading.Thread(target=load, daemon=True).start()
        elif not key and self.song.key:
            self.song.pause()

    def _show_play(self):
        if self.show is None:
            return
        self.state['cycle']['enabled'] = False
        if self.state['seq']['id']:
            self._seq_stop()
        if self.state['seq'].get('use_bpm', True):
            self.state['bpm'] = self.show['bpm']
        if self.show_clock >= self._show_dur() - 0.05:
            self.show_clock = 0.0
        if self._show_song():
            if self.song.position() >= self.song.seconds - 0.05:
                self.song.seek(0)
            if not self.song.play():                 # no sound card: the timeline runs on its own clock
                self.note(self.song.error)
                self.show_clock = self.song.position()
                self.song_fail = self.song.key
                self.song.unload()
                self.show_on = True
        else:
            self.show_on = True
        self.show_force = True

    def _show_pause(self):
        self.show_on = False
        if self.song.playing:
            self.song.pause()

    def _show_tick(self, dt):
        sh = self.show
        if sh is None:
            return
        song = self._show_song()
        if not song and self.show_on:
            self.show_clock += dt
            if self.show_clock >= self._show_dur():
                self.show_clock, self.show_on = self._show_dur(), False
        t, playing = self._show_t(), self._show_playing()
        if song:
            self.show_clock = t
        beat = (t - sh['offset']) * sh['bpm'] / 60.0
        if playing:                                   # the beat follows the song
            if self.state['seq'].get('use_bpm', True):
                self.state['bpm'] = sh['bpm']
            if self.state['sync'] and abs(self.state['bpm'] - sh['bpm']) < 1e-6:
                self.t = beat / 2.0
        idx = -1
        for i, b in enumerate(sh['blocks']):
            if b['start'] <= beat + 1e-6:
                idx = i
        if (playing and idx != self.show_idx) or self.show_force:
            if idx >= 0:
                p = self.lib.find('presets', sh['blocks'][idx]['preset'])
                look = library._look(p) if p else None
                if look and look[0] in self.materials:
                    self._switch(look[0], values=look[1], fade=0.3 if self.show_force else sh['fade'])
            self.show_idx, self.show_force = idx, False

    def _lib_preset(self, pid):
        for p in self.state['library']['presets']:
            if p['id'] == pid:
                return p
        raise KeyError('preset not in the library (sync again?)')

    def _seq(self, sid):
        if sid == 'live-pl' and self.lib_live is not None:
            return self.lib_live
        for x in self.state['library']['seqs'] + self.state['imported']:
            if x['id'] == sid:
                return x
        return None

    def _seq_stop(self):
        self.state['seq']['id'] = None
        self.seq_pos, self.seq_next = -1, None

    def _seq_step(self):
        seq = self._seq(self.state['seq']['id'])
        if seq is None:
            self.seq_next = None
            return
        items = seq['items']
        for _ in range(len(items)):                    # skip entries whose shader the player doesn't have
            self.seq_pos = (self.seq_pos + 1) % len(items)
            it = items[self.seq_pos]
            if it['shader'] in self.materials:
                if 'fade_s' in seq:
                    fade = seq['fade_s']
                else:
                    fade = seq.get('fade_beats', 2) * 60.0 / max(40.0, self.state['bpm'])
                self._switch(it['shader'], values=it['values'], fade=fade)
                self.seq_next = self.beats + it['beats']
                return
        self.seq_next = None

    # ---------- snapshot for the web UI ----------
    def info(self):
        with self.lock:
            flat, pan = geometry.flat_view()
            return {
                'panels': self.names,
                'pos': np.round(self.pos, 4).reshape(-1).tolist(),
                'flat': np.round(flat, 4).reshape(-1).tolist(),
                'pan': np.round(pan, 4).reshape(-1).tolist(),
                'body': {'id': geometry.BODY, 'label': geometry.SPEC['label'], 'noun': geometry.SPEC['noun'], 'np': geometry.NP,
                         'nk': geometry.NK, 'grid': geometry.GRID, 'top': round(float(np.abs(pan[..., 2]).max()), 4),
                         'bodies': [{'id': k, 'label': v['label']} for k, v in geometry.BODIES.items()]},
                'shaders': [{'name': m.name, 'description': m.description, 'inputs': m.inputs}
                            for m in (self.materials[n] for n in self.state['pads'] if n in self.materials)],
                'pads': [n if n in self.materials else None for n in self.state['pads']],      # None = the shader is gone, its place stays
                'apc_grid': midimod.apc_grid(self.state['pads'], self.materials),
                'tests': tests.TESTS,
                'gpu': self.renderer.gpu if self.renderer else '',
            }

    def master(self):
        """Brightness: never above the power limit."""
        return min(float(self.state['master']), float(self.state['limit']))

    def boosting(self):
        return self.boost_hw or time.perf_counter() < self.boost_until

    def status(self):
        now = time.perf_counter()
        self.page_t = now
        if now - getattr(self, '_dev_t', -99) > 10.0:          # slow on some systems: outside the lock
            self._dev_t, self._devs = now, list_devices()
        devs, derr = self._devs
        with self.lock:
            st = self.state
            return {
                'current': st['current'],
                'values': self.values_for(st['current']),
                'fading': self.prev is not None,
                'fade': st['fade'], 'master': self.master(), 'blur': st.get('blur', 0.0), 'aa': st.get('aa', 1), 'aa_motion': st.get('aa_motion', False), 'gamma': st['gamma'], 'limit': st['limit'],
                'boost_max': st.get('boost_max', 0.25), 'boost': self.boosting(),
                'react': st['react'], 'idle': self.probe.idle(st['current']),
                'two': dict(st['two'], a_hue=round(twocolor.hue_of(st['two']['a']), 3), b_hue=round(twocolor.hue_of(st['two']['b']), 3),
                            dmx=bool(self.config['dmx_color']['enabled'] and self.two_dmx)),
                'output': st['output'], 'bpm': round(st['bpm'], 1), 'sync': st['sync'],
                'beat': (self.t * 2.0) % 4.0 if st['sync'] else (self.beats % 4.0),
                'audio': dict(st['audio'], listen=self.audio.listen, error=self.audio.error,
                              status=('Song of the timeline (what the shaders hear now)' if self.song.playing else self.audio.status),
                              onset=round(self.audio.onset, 2), bpm_est=self.audio.bpm_est,
                              bpm_conf=round(self.audio.bpm_conf, 2),
                              bands=self.audio.bands(), fft=[round(float(x), 3) for x in self.audio.sm],
                              devices=devs, device_error=derr),
                'presets': st['presets'], 'cycle': st['cycle'],
                'library': {'synced': self.lib.data.get('synced'), 'busy': self.lib_busy, 'error': self.lib_error,
                            'url': st['library']['url'], 'rev': self.lib.rev, 'pending': self.lib.pending(),
                            'write': self.lib_write, 'key': bool(self.lib.data['auth'].get('key')),
                            'presets': [{k: p[k] for k in ('id', 'name', 'by', 'shader')} for p in st['library']['presets']]},
                'seqs': [{'id': x['id'], 'name': x['name'], 'kind': x['kind'], 'source': x['source'], 'by': x.get('by', ''),
                          'bpm': x['bpm'], 'items': [{k: i[k] for k in ('name', 'shader', 'beats')} for i in x['items']]}
                         for x in st['library']['seqs'] + st['imported']],
                'seq_live': ({'id': 'live-pl', 'name': self.lib_live['name'], 'bpm': self.lib_live['bpm'],
                              'items': [{k: i[k] for k in ('name', 'shader', 'beats')} for i in self.lib_live['items']]}
                             if self.lib_live is not None else None),
                'show': ({'id': self.show.get('id'), 'name': self.show.get('name', ''), 'playing': self._show_playing(),
                          't': round(self._show_t(), 3), 'dur': round(self._show_dur(), 2), 'idx': self.show_idx,
                          'bpm': self.show['bpm'], 'song': self._show_key(), 'song_ready': self._show_song(),
                          'song_here': bool(self._show_key()) and self.songs.has(self._show_key()),
                          'song_loading': bool(self.song.loading), 'song_error': self.song.error,
                          'volume': self.song.volume}
                         if self.show is not None else None),
                'seq': dict(st['seq'], pos=self.seq_pos,
                            left=(self.seq_next - self.beats) if (st['seq']['id'] and self.seq_next is not None) else None),
                'cycle_left': (self.cycle_next - self.beats) if (st['cycle']['enabled'] and self.cycle_next) else None,
                'test': self.test, 'test_caption': self.test_caption,
                'solo': self.names[self.solo] if self.solo is not None else None,
                'fps': round(self.fps, 1), 'render_ms': round(self.render_ms, 2), 'drive': round(self.drive, 3),
                'config': self.config, 'configs_rev': self.configs.rev,
                'body': geometry.BODY, 'body_next': self.body_next,
                'dmx': {'config': self.config.get('dmx_in', {}), 'status': dict(self.dmx.status), 'universes': self.dmx.universes()},
                'midi': {'available': self.midi.available, 'error': self.midi.error, 'ports': self.midi.names(),
                         'apc': any(midimod.is_apc(n) for n in self.midi.names()),
                         'learn': self.midi_learn, 'last': self.midi_last,
                         'maps': [{'key': m['key'], 'source': midimod.describe(m['key']), 'label': self._midi_label(m['target']),
                                   'target': m['target']} for m in st['midi'].get('maps', [])]},
                'spheres': [{'name': s.name, 'universes': s.universes, 'packets': self.senders[i].packets,
                             'errors': self.senders[i].errors, 'last_error': self.senders[i].last_error}
                            for i, s in enumerate(self.spheres)],
                'messages': self.messages[-8:],
                'game': dict(self.game.status(), kind=self.state['game_kind'], on=self.game_on, mix=round(self.game_mix, 2), urls=self.urls),
                'errors': self.load_errors,
            }

    def frame_bytes(self):
        with self.lock:
            return b''.join(x.tobytes() for x in self.last_rgb)

    # ---------- the card of a control: what its lowest and highest value (or every option) look like ----------
    PEEK_MAX = 12

    def peek_bytes(self, name):
        """LED colours of the running shader with this control at each of its values, one picture after another.
        The page asks for them as long as the card is open; the render loop draws one per frame. b'' = not ready yet."""
        with self.lock:
            m = self.materials.get(self.state['current'])
            d = m.by_name.get(name) if m else None
            if d is None or d['hidden']:
                return b''
            pk = self.peek
            if pk is None or pk['key'] != (m.name, name):
                t = d['type']
                vs = [d['min'], d['max']] if t == 'float' else [False, True] if t == 'bool' else list(d['values']) if t in ('long', 'int') else []
                if not vs or len(vs) > self.PEEK_MAX:
                    return b''
                pk = self.peek = {'key': (m.name, name), 'vals': vs, 'pics': [None] * len(vs), 'i': 0}
            pk['t'] = time.perf_counter()
            return b'' if any(p is None for p in pk['pics']) else b''.join(pk['pics'])

    def _peek_step(self, cur, vals, t, dt, role):
        pk = self.peek
        if pk is None:
            return False
        if time.perf_counter() - pk['t'] > 1.0 or pk['key'][0] != cur.name:
            self.peek = None
            return False
        i = pk['i'] % len(pk['vals'])
        pk['i'] += 1
        rgb = self.renderer._render1(cur, dict(vals, **{pk['key'][1]: pk['vals'][i]}), t, dt, self.frame, role, slot=3)
        pk['pics'][i] = output.finish(rgb, 1.0, self.state['gamma'])[0].tobytes()
        return True

    # ---------- blur ----------
    def _blur(self, rgb, amount):
        """Gaussian blur over the sphere surface. amount = sigma in LED spacings."""
        key = round(amount * 10) / 10
        if key <= 0:                     # rounds to no blur (a zero sigma would divide by zero)
            return rgb
        cache = self.__dict__.setdefault('_blur_cache', {})
        if key in cache:
            self._blur_w, self._blur_key = cache[key], key
        if getattr(self, '_blur_key', None) != key:
            if not hasattr(self, '_dist2'):
                p = self.pos.reshape(-1, 3).astype(np.float32)
                d2 = np.maximum(0, (p * p).sum(1)[:, None] + (p * p).sum(1)[None, :] - 2 * p @ p.T)
                nn = np.sqrt(np.sort(d2, axis=1)[:, 1])
                self._spacing = float(np.median(nn))
                self._dist2 = d2
            sig = key * self._spacing
            w = np.exp(-self._dist2 / (2 * sig * sig)).astype(np.float32)
            w[w < 1e-3] = 0
            w /= w.sum(1, keepdims=True)
            self._blur_w, self._blur_key = w, key
            if len(cache) >= 6:
                cache.pop(next(iter(cache)))
            cache[key] = w
        flat = rgb.reshape(-1, 3).astype(np.float32)
        return (self._blur_w @ flat).reshape(rgb.shape)

    # ---------- render loop ----------
    def run(self, stop_event):
        from .render import Renderer
        try:
            self.renderer = Renderer()
        except Exception as e:
            print('OpenGL could not start: %s' % e, flush=True)
            return
        self.note('GPU: ' + self.renderer.gpu)
        a = self.state['audio']
        self.audio.set_source(a.get('source', 'sim'), a.get('device'))
        if self.audio.error:
            self.note(self.audio.error)
        self.sync_library()                            # fresh copy of the website's library, if online
        self.midi.start()
        if self.midi.error:
            self.note(self.midi.error)
        self.dmx.configure(self.config['dmx_in'])
        threading.Thread(target=self.configs.watch, args=(stop_event,), daemon=True, name='configs').start()
        if sys.platform == 'win32':
            # Windows sleeps in 15.6 ms steps unless asked for 1 ms (Python < 3.11 does not ask),
            # which caps the frame rate well below the setting: request 1 ms timer resolution.
            try:
                import ctypes
                ctypes.windll.winmm.timeBeginPeriod(1)
            except Exception:
                pass
        last = time.perf_counter()
        fps_acc, fps_n = 0.0, 0
        self.running = True
        while not stop_event.is_set():
            period = 1.0 / max(10, min(120, float(self.config.get('fps', 44))))
            now = time.perf_counter()
            dt = min(0.1, now - last)
            last = now
            with self.lock:
                if self.pending_reload:
                    self.pending_reload = False
                    self._reload_shaders()
                    self.note('Loaded %d shaders' % len(self.materials))
                if self.pending_output:
                    self.pending_output = False
                    self._open_outputs()
                self._tick(dt)
            if self.dirty and now - self.last_save > 2.0:
                self.save()
            if self.lib.data['auth'].get('key') and not self.lib_busy and (
                    (self.lib_push_at and now >= self.lib_push_at)
                    or (self.lib.pending() and now - self.lib_try_t > 60.0)):   # offline: try again every minute
                self.lib_push_at = None
                self.sync_library()
            fps_acc += dt
            fps_n += 1
            if fps_acc > 1.0:
                self.fps = fps_n / fps_acc
                fps_acc, fps_n = 0.0, 0
            rest = period - (time.perf_counter() - now)
            if rest > 0:
                time.sleep(rest)
        self.save()
        for s in self.senders:
            s.close()
        self.audio.stop()
        self.midi.stop()
        self.dmx.stop()

    def _follow_audio_beat(self, dt):
        """Auto BPM: glide the tempo to the detected one and pull the beat phase towards onsets."""
        st, au = self.state, self.audio
        if au.bpm_est and au.bpm_conf > 0.3:
            st['bpm'] += (au.bpm_est - st['bpm']) * min(1.0, dt * 0.5)
        if au.onset_count != self.onsets_seen:
            self.onsets_seen = au.onset_count
            if st['sync']:
                ph = self.t * 2.0                                  # beats, as shown by the beat dots
                err = round(ph) - ph
                if abs(err) < 0.2:                                 # only onsets close to a beat (not off-beat hats)
                    self.t += err * 0.3 / 2.0

    def _tick(self, dt):
        st = self.state
        self._two_from_dmx()
        rate = st['bpm'] / 120.0 if st['sync'] else 1.0
        self.t += dt * rate
        self.beats += dt * st['bpm'] / 60.0
        self.frame += 1
        fftv = self.audio.update(dt)
        boost = float(st['react'])
        fftv = self.reactor.update(fftv, self.audio, dt, rate, boost)
        self.renderer.set_fft(fftv)
        self.renderer.push_history(fftv, dt)
        self.renderer.set_beat(self.audio.onset, self.audio.ages, self.audio.onset_count,
                               (self.t * 2.0) % 4.0 if st['sync'] else self.beats % 4.0, self.audio.level, self.audio.water, self.audio.spin)
        self.renderer.set_instruments(self.audio.inst)
        self.renderer.set_notes(self.audio.notes.tex())
        self.renderer.beat['mat_bpm'] = float(st['bpm'])
        self.duo.update(dt, self.t * 2.0 if st['sync'] else self.beats, self.audio)
        self.renderer.beat.update(self.duo.uniforms())
        self.renderer.beat.update(self.beam.update(dt * st['bpm'] / 60.0, st['current'], self.values_for(st['current'])))
        self.renderer.ear = self.duo.ear
        # Game of Life: only runs while a shader that shows it is on (and starts fresh each time)
        names = [st['current']] + ([self.prev[0]] if self.prev is not None else [])
        life_on = next((nm for nm in names if nm in self.materials and 'mat_life' in self.materials[nm].by_name), None)
        if life_on:
            if self.life is None:
                self.life = Life(self.pos)
            beats = self.t * 2.0 if st['sync'] else self.beats
            self.renderer.set_life(self.life.update(dt, beats, self.audio.inst, self.audio.level, self.values_for(life_on)))
        else:
            self.life = None
        if st['audio'].get('autobpm', False):
            self._follow_audio_beat(dt)

        cy = st['cycle']
        if cy['enabled'] and self._cycle_items():
            if self.cycle_next is None:
                self.cycle_next = self.beats + cy['beats']
            elif self.beats >= self.cycle_next:
                self._cycle_step()
        if st['seq']['id'] and not cy['enabled']:
            if self.seq_next is None:
                self.seq_pos = -1
                self._seq_step()
                if self.seq_next is None:              # nothing playable (yet): try again in 4 beats
                    self.seq_next = self.beats + 4
            elif self.beats >= self.seq_next:
                self._seq_step()
        self._show_tick(dt)

        n = max(1, len(self.spheres))
        roles = [0] if n == 1 else [1, 2]
        t0 = time.perf_counter()
        frames = []
        gstep = dt / max(0.3, min(3.0, st['fade'] or 0.3))  # game fades in / out like a shader change
        self.game_mix = min(1.0, self.game_mix + gstep) if self.game_on else max(0.0, self.game_mix - gstep)
        game_rgb = None
        if self.game_on or self.game_mix > 0:
            self.game.update(dt, st['bpm'])
            game_rgb = self.game.render()
        if self.test != 'off':
            uni = None
            if self.spheres:                             # the universes as they are sent, offset included
                uni = self.spheres[0].uni
                uni = np.where(uni >= 0, uni + int(self.spheres[0].cfg.get('universe_offset', 0)), -1)
            rgb, self.test_caption = tests.pattern(self.test, time.perf_counter() - self.test_t0, self.pos, self.names, uni)
            frames = [rgb] * n
        elif self.game_mix >= 1.0:                       # game only: no need to render the shader
            self.test_caption = ''
            frames = [game_rgb] * n
        else:
            self.test_caption = ''
            cur = self.materials.get(st['current'])
            vals = self.values_for(st['current'])
            own, ts = vals, self.t + self.reactor.push       # sound boost: kicks push the motion ahead
            if cur:
                vals = self.reactor.values(cur, vals, boost)
            mix = 1.0
            if self.prev is not None:
                mix = (time.perf_counter() - self.fade_t0) / max(self.fade_len, 1e-3)
                if mix >= 1.0 or self.prev[0] not in self.materials:
                    self.prev, mix = None, 1.0
            self.renderer.aa = int(st.get('aa', 1))
            self.renderer.aa_motion = bool(st.get('aa_motion', False))
            for si in range(n):
                frames.append(self.renderer.render(cur, vals, ts, dt, self.frame, roles[si], slot=0) if cur else np.zeros((geometry.NP, geometry.NK, 3), 'f4'))
            frames = twocolor.apply(frames, self.split, st['two'], dt, self.pos[..., 2])
            if self.prev is not None:
                pm = self.materials[self.prev[0]]
                old = [self.renderer.render(pm, self.reactor.values(pm, self.prev[1], boost), ts, dt, self.frame, roles[si], slot=1) for si in range(n)]
                old = twocolor.apply(old, self.split_prev, st['two'], dt, self.pos[..., 2])
                k = mix * mix * (3 - 2 * mix)
                frames = [o * (1 - k) + f * k for o, f in zip(old, frames)]
            if boost > 0:
                g = self.reactor.light(boost)
                frames = [f * g for f in frames]
            self.render_ms = (time.perf_counter() - t0) * 1000
            # which controls do nothing right now? only while a page is open and the GPU has time to spare
            if cur and self.prev is None and time.perf_counter() - self.page_t < 3.0 and self.render_ms < 8.0:
                try:
                    if not self._peek_step(cur, vals, ts, dt, roles[0]):
                        self.probe.step(self.renderer, cur, own, self.t, dt, self.frame, roles[self.frame // 40 % len(roles)])
                except Exception:
                    pass

        blur = float(st.get('blur', 0.0))
        if blur >= 0.05 and self.test == 'off' and self.game_mix < 1.0:
            frames = [self._blur(f, blur) for f in frames]
        if game_rgb is not None and self.test == 'off' and 0.0 < self.game_mix < 1.0:
            k = self.game_mix * self.game_mix * (3 - 2 * self.game_mix)
            frames = [f * (1 - k) + game_rgb * k for f in frames]

        if self.solo is not None:                         # only the chosen panel lights up
            keep = np.zeros((geometry.NP, 1, 1), np.float32)
            keep[self.solo] = 1.0
            frames = [f * keep for f in frames]

        outs, shown = [], []
        master = max(self.master(), float(st.get('boost_max', 0.25))) if self.boosting() else self.master()   # Boost may go past the power limit
        for si, rgb in enumerate(frames):
            rgb8, drive = output.finish(rgb, master, st['gamma'])
            if si == 0:
                self.drive = drive
            if not st['output'] and self.test == 'off':
                rgb8 = np.zeros_like(rgb8)
                shown.append(rgb8)
            elif 0.0 < master < 1.0:
                # the preview keeps full brightness, so a dimmed sphere stays readable on screen; Brightness 0 and Blackout show black
                shown.append(output.finish(rgb, 1.0, st['gamma'])[0])
            else:
                shown.append(rgb8)
            outs.append(rgb8)
            if si < len(self.spheres):
                self.senders[si].send_frame(self.spheres[si].pack(rgb8))
        self.last_rgb = shown                             # what the preview and the viewer window draw
        if self.warm:
            name = self.warm.pop(0)
            m = self.materials.get(name)
            if m is not None:
                try:
                    self.renderer.render(m, self.values_for(name), self.t, dt, self.frame, 0, slot=2)
                except Exception:
                    pass

    def save(self):
        with self.lock:
            try:
                _save_json(self.state_path, self.state)
                self.dirty = False
                self.last_save = time.perf_counter()
            except OSError as e:
                self.note('Could not save state: %s' % e)
