"""Saved configs: the whole setup of the installation in one file, to go back to when something was overwritten.

A config holds everything that has to fit the hardware and the lighting desk: protocol, controller IPs, universe
offsets, colour order, the patch files themselves, DMX in, the two-color fixture, the learned MIDI / DMX controls,
gamma, power limit and boost. Not in it: shaders, looks, presets, the library and the audio device.

configs/<name>.json          saved under a name on the control page
configs/auto/<date>.json     made by the player itself a few seconds after every change and before a config is loaded

The folder belongs to the installation: it is not in the repository and no update writes to it.
"""
import copy
import hashlib
import json
import os
import re
import tempfile
import threading
import time

from . import geometry, midi as midimod, output, twocolor

KIND = 'pixelboss-config'
KEEP_AUTO = 60                       # automatic backups per body
RIG = ('gamma', 'limit', 'boost_max')
KEEP_LOCAL = ('web_port', 'body')    # belong to the computer, not to the setup: never changed by loading
PATCH_NAME = re.compile(r'[A-Za-z0-9][A-Za-z0-9 ._()-]{0,80}\.csv')


def clean_name(name):
    """A name that is a valid file name on Mac, Windows and in Dropbox."""
    name = re.sub(r'[^\w .()+-]', ' ', str(name or ''))
    name = re.sub(r'\s+', ' ', name).strip(' .')[:60].strip(' .')
    if not name:
        raise ValueError('Please type a name')
    if re.fullmatch(r'(?i)(con|prn|aux|nul|com\d|lpt\d)(\..*)?', name):
        raise ValueError('This name does not work on Windows')
    return name


def fingerprint(d):
    """Same setup, same fingerprint, whatever its name, note and date."""
    x = {'body': d['body'], 'config': {k: v for k, v in d['config'].items() if k not in KEEP_LOCAL},
         'patches': {k: ' '.join(v.split()) for k, v in d['patches'].items()}, 'midi': d['midi'], 'rig': d['rig']}
    return hashlib.sha1(json.dumps(x, sort_keys=True).encode()).hexdigest()


def summary(d):
    """One line for the list: 'Art-Net, universes 3-16 + 23-36, 192.168.0.50'."""
    parts = []
    for s in d['config']['spheres']:
        if not s['enabled']:
            continue
        text = d['patches'][s['patch']]
        nums = [int(n) for n in re.findall(r'(\d+)\s*\|', text)]
        nums += [int(n) for p in re.findall(r'(\d+)\s*-\s*\d+\s*to\s*(\d+)\s*-', text) for n in p]
        uni = '%d–%d' % (min(nums) + s['universe_offset'], max(nums) + s['universe_offset']) if nums else '?'
        parts.append(('sACN' if s['protocol'] == 'sacn' else 'Art-Net', uni, s['host'] or 'multicast'))
    if not parts:
        return 'no output'
    if len({(p[0], p[2]) for p in parts}) == 1:
        return '%s, universes %s, %s' % (parts[0][0], ' + '.join(p[1] for p in parts), parts[0][2])
    return ' · '.join('%s, universes %s, %s' % p for p in parts)


def check(d, names):
    """A clean copy of a config file, or ValueError with a sentence for the page. Nothing is changed before this passes."""
    if not isinstance(d, dict) or d.get('kind') != KIND:
        raise ValueError('This is not a Pixelboss config file')
    if d.get('body') != geometry.BODY:
        raise ValueError('This config is for another body (%s)' % geometry.BODIES.get(d.get('body'), {}).get('label', d.get('body')))
    try:
        cfg, patches = copy.deepcopy(d['config']), {str(k): str(v) for k, v in d['patches'].items()}
        if not 1 <= len(cfg['spheres']) <= 2:
            raise ValueError('it needs one or two spheres')
        for k in patches:
            if not PATCH_NAME.fullmatch(k):
                raise ValueError('patch name "%s"' % k)
        spheres = []
        for s in cfg['spheres']:
            s = {'name': str(s.get('name', 'Sphere'))[:40], 'host': str(s.get('host', '')).strip(), 'patch': str(s['patch']),
                 'universe_offset': int(s.get('universe_offset', 0)), 'color_order': s.get('color_order', 'GRB'),
                 'protocol': s.get('protocol', 'artnet'), 'channels_per_universe': int(s.get('channels_per_universe', 510)),
                 'enabled': bool(s.get('enabled', True))}
            if s['protocol'] not in ('artnet', 'sacn') or s['color_order'] not in output.ORDERS or not 3 <= s['channels_per_universe'] <= 512:
                raise ValueError('sphere "%s"' % s['name'])
            if s['patch'] not in patches:
                raise ValueError('the patch %s is missing' % s['patch'])
            spheres.append(s)
        with tempfile.TemporaryDirectory() as tmp:      # does every patch really work?
            for k, v in patches.items():
                with open(os.path.join(tmp, k), 'w', encoding='utf-8', newline='') as f:
                    f.write(v)
            for s in spheres:
                output.SphereOutput(s, names, tmp)
        di, dc = cfg.get('dmx_in') or {}, cfg.get('dmx_color') or {}
        clean = {'fps': max(10, min(120, float(cfg.get('fps', 44)))), 'artnet_sync': bool(cfg.get('artnet_sync', False)),
                 'dmx_in': {'artnet': bool(di.get('artnet', True)), 'sacn': bool(di.get('sacn', False)),
                            'sacn_universe': max(1, min(63999, int(di.get('sacn_universe', 1))))},
                 'dmx_color': {'enabled': bool(dc.get('enabled', False)), 'universe': max(0, min(63999, int(dc.get('universe', 1)))),
                               'channel': max(1, min(513 - twocolor.CHANNELS, int(dc.get('channel', 1))))},
                 'spheres': spheres}
        if clean['fps'] == int(clean['fps']):
            clean['fps'] = int(clean['fps'])
        maps = midimod.clean_maps([m for m in d.get('midi') or [] if isinstance(m['key'], str) and '|' in m['key'] and isinstance(m['target'], dict)])
        rng = {'gamma': (1, 3), 'limit': (0.05, 1), 'boost_max': (0, 1)}
        rig = {k: max(rng[k][0], min(rng[k][1], float(v))) for k, v in (d.get('rig') or {}).items() if k in rng}
    except ValueError as e:
        raise ValueError('The config file is damaged: %s' % e)
    except (KeyError, TypeError, AttributeError, IndexError) as e:
        raise ValueError('The config file is damaged (%s %s)' % (type(e).__name__, e))
    return {'kind': KIND, 'version': 1, 'name': str(d.get('name', ''))[:60], 'saved': str(d.get('saved', ''))[:19],
            'note': str(d.get('note', ''))[:300], 'body': d['body'], 'config': clean, 'patches': patches, 'midi': maps, 'rig': rig}


class Configs:
    def __init__(self, engine, folder):
        self.eng, self.dir, self.auto = engine, folder, os.path.join(folder, 'auto')
        self.lock = threading.RLock()
        self.rev = 0                 # goes up when the list or the current setup changed: the page asks again
        self.now = self._seen = None # fingerprint of the setup that is running, and at the look before
        self.error = ''
        self.cache = {}              # path -> ((mtime, size), entry): Dropbox may add files while the player runs

    # ---------- files ----------
    def _path(self, ident):
        """'name' or 'auto/name' as sent by the page -> file inside the folder."""
        ident = str(ident or '')
        auto = ident.startswith('auto/')
        base = ident[5:] if auto else ident
        if not base or base != os.path.basename(base) or '\\' in base or base.startswith('.'):
            raise ValueError('unknown config')
        return os.path.join(self.auto if auto else self.dir, base + '.json')

    def read(self, ident):
        try:
            with open(self._path(ident), encoding='utf-8') as f:
                return json.load(f)
        except FileNotFoundError:
            raise ValueError('This config is no longer there')
        except (ValueError, UnicodeDecodeError) as e:
            if isinstance(e, json.JSONDecodeError):
                raise ValueError('This config file cannot be read')
            raise

    def _write(self, path, d):
        os.makedirs(os.path.dirname(path), exist_ok=True)
        tmp = path + '.tmp'
        with open(tmp, 'w', encoding='utf-8') as f:
            json.dump(d, f, indent=1, ensure_ascii=False)
        os.replace(tmp, path)
        self.rev += 1

    def capture(self, name='', note=''):
        """The setup as it is now."""
        with self.eng.lock:
            cfg, st = copy.deepcopy(self.eng.config), self.eng.state
            maps, rig = copy.deepcopy(st['midi'].get('maps', [])), {k: st[k] for k in RIG}
        patches = {}
        for s in cfg['spheres']:
            p = s.get('patch', 'patch.csv')
            with open(p if os.path.isabs(p) else os.path.join(self.eng.base, p), encoding='utf-8-sig', newline='') as f:
                s['patch'] = os.path.basename(p)
                patches[s['patch']] = f.read()
        return check({'kind': KIND, 'name': name, 'note': note, 'saved': time.strftime('%Y-%m-%d %H:%M:%S'), 'body': geometry.BODY,
                      'config': cfg, 'patches': patches, 'midi': maps, 'rig': rig}, self.eng.names)

    # ---------- what the page can do ----------
    def list(self):
        with self.lock:
            out, seen = {'named': [], 'auto': []}, set()
            for kind, folder in (('named', self.dir), ('auto', self.auto)):
                for fn in os.listdir(folder) if os.path.isdir(folder) else []:
                    path = os.path.join(folder, fn)
                    if not fn.endswith('.json') or fn.startswith('.'):
                        continue
                    seen.add(path)
                    try:
                        s = os.stat(path)
                        key = (s.st_mtime_ns, s.st_size)
                        if self.cache.get(path, (None,))[0] != key:
                            with open(path, encoding='utf-8') as f:
                                d = json.load(f)
                            e = {'body': d.get('body'), 'bad': None, 'saved': d.get('saved', ''), 'note': d.get('note', '')}
                            if d.get('body') == geometry.BODY:
                                d = check(d, self.eng.names)
                                e.update(info=summary(d), fp=fingerprint(d))
                            self.cache[path] = (key, e)
                        e = self.cache[path][1]
                    except (OSError, ValueError, AttributeError) as x:
                        e = {'body': geometry.BODY, 'bad': str(x), 'saved': '', 'note': '', 'info': 'cannot be read', 'fp': None}
                    if e['body'] == geometry.BODY:
                        out[kind].append(dict(e, id=('auto/' if kind == 'auto' else '') + fn[:-5], name=fn[:-5]))
            self.cache = {k: v for k, v in self.cache.items() if k in seen}
            out['named'].sort(key=lambda e: e['name'].lower())
            out['auto'].sort(key=lambda e: e['name'], reverse=True)
            now = self.capture()
            fp = fingerprint(now)
            for e in out['named'] + out['auto']:
                e['now'] = e.pop('fp', None) == fp
            return dict(out, rev=self.rev, info=summary(now), error=self.error)

    def save(self, name, note='', overwrite=False):
        with self.lock:
            name = clean_name(name)
            path = self._path(name)
            if os.path.exists(path) and not overwrite:
                return {'exists': True, 'name': name}
            self._write(path, self.capture(name, note))
            self.eng.note('Config saved: %s' % name)
            return {'name': name}

    def add(self, d, name):
        """An imported file. It is only stored; Load switches to it."""
        with self.lock:
            d = check(d, self.eng.names)
            base = name = clean_name(name or d['name'] or 'Imported')
            n = 2
            while os.path.exists(self._path(name)):
                name = '%s (%d)' % (base[:54], n)
                n += 1
            d['name'] = name
            self._write(self._path(name), d)
            return {'name': name}

    def delete(self, ident):
        with self.lock:
            os.remove(self._path(ident))
            self.rev += 1

    def load(self, ident):
        """Switch to a saved config. What is running now is backed up first; if that fails nothing is changed."""
        with self.lock:
            d = check(self.read(ident), self.eng.names)
            self.backup()
            for fn, text in d['patches'].items():
                path = os.path.join(self.eng.base, fn)
                old = None
                if os.path.exists(path):
                    with open(path, encoding='utf-8-sig', newline='') as f:
                        old = f.read()
                if old != text:
                    with open(path + '.tmp', 'w', encoding='utf-8', newline='') as f:
                        f.write(text)
                    os.replace(path + '.tmp', path)
            self.eng.apply_config(d)
            self.eng.note('Config loaded: %s (%s)' % (d['name'] or ident, summary(d)))
            self.rev += 1
            return {'info': summary(d), 'note': d['note']}

    # ---------- automatic backups ----------
    def _autos(self):
        end = geometry.SUFFIX + '.json'
        rx = re.compile(r'\d{4}-\d\d-\d\d \d\d\.\d\d\.\d\d' + re.escape(end))
        return sorted(f for f in (os.listdir(self.auto) if os.path.isdir(self.auto) else []) if rx.fullmatch(f))

    def backup(self, d=None):
        """Keeps the current setup, unless the newest backup already is the same."""
        with self.lock:
            d = d or self.capture()
            fp = fingerprint(d)
            files = self._autos()
            if files:
                try:
                    with open(os.path.join(self.auto, files[-1]), encoding='utf-8') as f:
                        if fingerprint(check(json.load(f), self.eng.names)) == fp:
                            return
                except (OSError, ValueError):
                    pass
            t = time.time()
            while True:                                 # never on top of another backup from the same second
                name = time.strftime('%Y-%m-%d %H.%M.%S', time.localtime(t)) + geometry.SUFFIX
                if not os.path.exists(os.path.join(self.auto, name + '.json')):
                    break
                t += 1
            d['name'] = name
            self._write(os.path.join(self.auto, name + '.json'), d)
            for f in self._autos()[:-KEEP_AUTO]:
                os.remove(os.path.join(self.auto, f))

    def watch(self, stop):
        """Own thread, so a slow disk never holds up the LEDs: a change that has settled gets a backup."""
        last = None
        while True:
            try:
                d = self.capture()
                fp = fingerprint(d)
                if fp != self.now:
                    self.now = fp
                    self.rev += 1
                if fp == last:
                    pass
                elif last is None or fp == self._seen:
                    self.backup(d)
                    last = fp
                self._seen = fp
                self.error = ''
            except Exception as e:
                if str(e) != self.error:
                    self.error = str(e)
                    self.rev += 1
                    self.eng.note('Automatic config backup failed: %s' % e)
            if stop.wait(3.0):
                return
