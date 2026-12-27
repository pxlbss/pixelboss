"""MIDI in: faders, knobs and pads of any controller drive the player.

Every MIDI input port is opened (and re-scanned every few seconds, so a controller can be
plugged in while the player runs). Control changes and notes are handed to the engine as
(port, kind, channel, number, value) with kind 'cc' or 'note' and value 0..127 (note off = 0).
What they do is learned in the control page (MIDI Learn) and stored in the player's state.

Needs the package rtmidi2 (or python-rtmidi). Without it the player runs as before.
"""
import re
import threading
import time


def clean_port(name):
    """Port name without the numbers the system adds (ALSA client ids, Windows port index),
    so a mapping still fits after replugging or on another computer."""
    name = re.sub(r'\s+\d+:\d+$', '', name)            # Linux: "APC mini mk2 Control 20:0"
    name = re.sub(r'^(.*?):\1', r'\1', name)           # Linux: "APC mini mk2:APC mini mk2 Control"
    name = re.sub(r'\s+\d+$', '', name)                # Windows: "APC mini mk2 1"
    name = re.sub(r'^(apc mini.*?)\s+control$', r'\1', name.strip(), flags=re.I)   # Mac, Linux: "APC mini mk2 Control", Windows: "APC mini mk2"
    return name.strip()


def clean_maps(maps):
    """Saved assignments with today's port names, so what was learned on a Mac works on Windows and the other way round.
    If two end up on the same fader or pad, the one learned last stays."""
    out = {}
    for m in maps:
        port, rest = m['key'].split('|', 1)
        key = clean_port(port) + '|' + rest
        out.pop(key, None)
        out[key] = dict(m, key=key)
    return list(out.values())


class _Backend:
    """rtmidi2 or python-rtmidi, whichever is installed: list the input ports, open one with a callback."""
    def __init__(self):
        self.kind = None
        try:
            import rtmidi2
            self.mod, self.kind = rtmidi2, 'rtmidi2'
        except ImportError:
            import rtmidi                              # python-rtmidi
            self.mod, self.kind = rtmidi, 'rtmidi'
            self._probe = rtmidi.MidiIn()

    def names(self):
        return list(self.mod.get_in_ports()) if self.kind == 'rtmidi2' else list(self._probe.get_ports())

    def open(self, index, cb):
        """cb(bytes of one MIDI message). Returns the open port (keep it, close() it)."""
        m = self.mod.MidiIn()
        m.open_port(index)
        if self.kind == 'rtmidi2':
            m.callback = lambda msg, ts: cb(msg)
        else:
            m.set_callback(lambda ev, data=None: cb(ev[0]))
        return m


class MidiIn:
    def __init__(self, on_message):
        self.on_message = on_message
        self.ports = {}              # system port name -> open port
        self.error = ''
        self.available = False
        self._stop = threading.Event()
        self._thread = None
        self._be = None

    def start(self):
        try:
            self._be = _Backend()
            self.available = True
        except Exception as e:
            self.error = ('MIDI is off: the package rtmidi2 is missing (%s). Start the player with its launcher once '
                          'while online, or run: pip install -r requirements-midi.txt' % type(e).__name__)
            return
        self._thread = threading.Thread(target=self._scan, daemon=True, name='midi')
        self._thread.start()

    def names(self):
        return sorted(set(clean_port(n) for n in self.ports))

    def _callback(self, port):
        cp = clean_port(port)

        def cb(msg):
            try:
                if len(msg) < 3:
                    return
                status, ch = msg[0] & 0xF0, msg[0] & 0x0F
                if status == 0xB0:
                    self.on_message(cp, 'cc', ch, int(msg[1]), int(msg[2]))
                elif status == 0x90:
                    self.on_message(cp, 'note', ch, int(msg[1]), int(msg[2]))    # velocity 0 = released
                elif status == 0x80:
                    self.on_message(cp, 'note', ch, int(msg[1]), 0)
            except Exception as e:                     # never let a callback kill the MIDI thread
                self.error = 'MIDI message failed: %s' % e
        return cb

    def _scan(self):
        while not self._stop.is_set():
            try:
                now = self._be.names()
                for n in list(self.ports):
                    if n not in now:
                        try:
                            self.ports.pop(n).close_port()
                        except Exception:
                            pass
                for i, n in enumerate(now):
                    if n not in self.ports and 'Midi Through' not in n:
                        self.ports[n] = self._be.open(i, self._callback(n))
                if self.error.startswith('MIDI ports'):
                    self.error = ''
            except Exception as e:
                self.error = 'MIDI ports could not be read: %s' % e
            self._stop.wait(3.0)

    def stop(self):
        self._stop.set()
        for p in list(self.ports.values()):
            try:
                p.close_port()
            except Exception:
                pass
        self.ports = {}


# ---------------------------------------------------------------- what a message does

GLOBALS = {'master': (0.0, 1.0), 'fade': (0.0, 10.0), 'blur': (0.0, 8.0), 'bpm': (60.0, 180.0),
           'react': (0.0, 1.0), 'two_mix': (0.0, 1.0), 'two_balance': (0.0, 1.0), 'two_a_hue': (0.0, 1.0), 'two_b_hue': (0.0, 1.0),
           'cycle_beats': (4, 128)}
GLOBAL_LABELS = {'master': 'Brightness', 'fade': 'Crossfade', 'blur': 'Blur', 'bpm': 'BPM', 'react': 'Sound boost', 'two_mix': 'Two-color mix',
                 'two_balance': 'Two-color balance', 'two_a_hue': 'Color A hue', 'two_b_hue': 'Color B hue',
                 'cycle_beats': 'Auto cycle beats'}
CYCLE_BEATS = [4, 8, 16, 32, 64, 128]        # steps of the auto-cycle length on a fader or pad
ACTIONS = {'tap': 'Tap tempo', 'next': 'Next in auto cycle', 'blackout': 'Blackout on / off', 'resync': 'Beat 1',
           'seq_next': 'Next in playlist', 'sync': 'BPM Sync on / off',
           'two': 'Two-color on / off', 'boost': 'Boost (while held)',
           'cycle': 'Auto cycle on / off', 'shuffle': 'Auto cycle shuffle on / off'}


GRID_COLS, GRID_ROWS = 5, 8          # shader buttons per row on the control page = pads per row on the APC mini
ADDED_LATER = ('Eye',)               # came after the pads had their A-Z order: at the end when the order is first made


def pad_order(saved, names):
    """Order of the shader buttons and pads. A shader keeps its place: a new one goes to the end (or into the place of
    one that is gone), so the pads never move under the player's fingers. First time: A to Z."""
    names = set(names)
    out = list(dict.fromkeys(n for n in (saved or []) if isinstance(n, str)))
    if not out:
        out = sorted(names, key=lambda n: (n in ADDED_LATER, n))
    for n in sorted(names - set(out)):
        gap = next((i for i, o in enumerate(out) if o not in names), None)
        if gap is None:
            out.append(n)
        else:
            out[gap] = n
    return out


def is_apc(port):
    """The pad port of an Akai APC mini (mk1 or mk2), not the mk2's second port for Drum / Note mode."""
    p = port.lower()
    return 'apc mini' in p and 'notes' not in p and 'midiin2' not in p


def apc_shader_index(port, kind, ch, num):
    """APC mini: the five left pad columns are the shader buttons in the order of the control page, starting top left.
    From the 41st shader on they go down column 6, then 7 and 8.
    Pads send notes 0..63 on channel 1, counted from the bottom left. None = not one of these pads."""
    if kind != 'note' or ch != 0 or not 0 <= num < 64 or not is_apc(port):
        return None
    row, col = GRID_ROWS - 1 - num // 8, num % 8
    return row * GRID_COLS + col if col < GRID_COLS else GRID_COLS * GRID_ROWS + (col - GRID_COLS) * GRID_ROWS + row


def apc_grid(order, names):
    """Pad note -> shader, for the cheat sheet. The same rule as a pad press."""
    out = {}
    for num in range(64):
        i = apc_shader_index('APC mini', 'note', 0, num)
        if i < len(order) and order[i] in names:
            out[num] = order[i]
    return out


def key_of(port, kind, ch, num):
    return '%s|%s|%d|%d' % (port, kind, ch, num)


def describe(key):
    port, kind, ch, num = key.rsplit('|', 3)
    if kind == 'dmx':                                  # port = Art-Net or sACN, ch = universe, num = channel 1..512
        return '%s · universe %s, channel %s' % (port, ch, num)
    return '%s · %s %s (ch %d)' % (port, 'CC' if kind == 'cc' else 'Note', num, int(ch) + 1)


def input_value(d, kind, val, current):
    """New value of a shader input for a fader (MIDI cc 0..127, DMX channel 0..255) or a pad press (note).
    None = leave it."""
    t = d['type']
    if kind in ('cc', 'dmx'):
        top = 255 if kind == 'dmx' else 127
        if t == 'float':
            return d['min'] + (d['max'] - d['min']) * val / float(top)
        if t == 'bool':
            return val * 2 > top
        if t in ('long', 'int'):
            vs = d['values']
            return vs[min(len(vs) - 1, val * len(vs) // (top + 1))]
        return None
    if val <= 0:                                       # pad released
        return None
    if t == 'bool':
        return not current
    if t in ('long', 'int'):                           # every press: the next entry of the menu
        vs = d['values']
        return vs[(vs.index(current) + 1) % len(vs)] if current in vs else vs[0]
    if t == 'float':                                   # every press: between lowest and highest
        return d['min'] if current > (d['min'] + d['max']) / 2 else d['max']
    return None
