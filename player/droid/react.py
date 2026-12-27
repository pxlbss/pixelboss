"""Sound boost: one fader that makes every shader react more to the music.

0 = the shaders as they are. Going up, four things grow together, so also shaders that hardly
listen to the sound follow it:
  spectrum   what the shaders hear moves more around its average (loud gets louder, quiet quieter)
  controls   the shader's own Audio controls (flash, pump, swell ...) move towards their maximum
  light      between the hits the picture gets darker, so each hit stands out
  motion     every kick pushes the movement ahead; it waits for the beat afterwards and never runs backwards
"""
import math

import numpy as np

SKIP = ('mat_gain', 'mat_thresh')     # no effect sizes
MAX_PUSH = 0.3                        # seconds of shader time


class Reactor:
    def __init__(self):
        self.avg = None               # slow average of the spectrum
        self.lo, self.hi = 0.0, 0.1   # recent range of the loudness
        self.act = 0.0                # is there music at all? (0 .. 1)
        self.env = 0.0                # 1 on a hit, then down
        self.goal = self.push = 0.0
        self.kicks = 0

    def update(self, fft, audio, dt, rate, amount):
        """-> the spectrum for the shaders. Keeps running at 0, so the fader does not start cold."""
        if self.avg is None:
            self.avg = np.array(fft, 'f4')
        self.avg += (fft - self.avg) * min(1.0, dt / 1.2)
        lv = audio.level
        self.lo += (lv - self.lo) * min(1.0, dt / (0.05 if lv < self.lo else 4.0))
        self.hi += (lv - self.hi) * min(1.0, dt / (0.05 if lv > self.hi else 4.0))
        self.act += (min(1.0, self.hi / 0.08) - self.act) * min(1.0, dt / 0.5)
        span = self.hi - self.lo
        swell = max(0.0, min(1.0, (lv - self.lo) / span)) if span > 0.02 else 0.0
        kick = audio.inst[0]
        self.env = max(kick.pulse, 0.7 * audio.onset, 0.6 * swell * swell)
        if kick.count != self.kicks:
            self.kicks = kick.count
            self.goal = min(MAX_PUSH, self.goal + 0.2 * amount)
        self.push += (self.goal - self.push) * min(1.0, dt / 0.03)
        self.goal = max(0.0, self.goal - 0.6 * dt * rate)
        if amount <= 0:
            self.goal = self.push = 0.0
            return fft
        return np.clip(self.avg * (1 - 0.35 * amount) + (fft - self.avg) * (1 + 2.0 * amount), 0.0, 1.0)

    def light(self, amount):
        return 1.0 - 0.7 * amount * self.act * (1.0 - self.env)

    @staticmethod
    def values(mat, vals, amount):
        """The shader's own sound controls, moved towards their maximum."""
        if amount <= 0:
            return vals
        out = dict(vals)
        for d in mat.inputs:
            n = d['name']
            if d['type'] == 'float' and d['group'] == 'Audio' and not d['hidden'] and n not in SKIP and 'hue' not in n and d['min'] >= 0:
                top = min(d['max'], max(1.5, 1.5 * d['default']))       # many ranges go far beyond the useful middle
                out[n] = vals[n] + max(0.0, top - vals[n]) * 0.6 * amount
        return out


class Probe:
    """Finds the controls that change nothing at the moment, so the page can dim them. While a control page is
    open it tries one control per frame at its lowest and highest value, next to the running shader."""
    ROUNDS = 5                        # a control counts as idle after this many tries without a change

    def __init__(self):
        self.name, self.miss, self.i = None, {}, 0

    def step(self, renderer, mat, vals, t, dt, frame, role):
        if mat.name != self.name:
            self.name, self.miss, self.i = mat.name, {}, 0
        # shaders with a memory (Scan) or cells (Life) use controls outside the picture: not testable like this
        if mat.state or 'mat_life' in mat.by_name:
            return
        ctl = [d for d in mat.inputs if not d['hidden'] and d['type'] in ('float', 'bool', 'long', 'int', 'color')]
        if not ctl:
            return
        d = ctl[self.i % len(ctl)]
        self.i += 1
        n, now = d['name'], vals.get(d['name'])
        if d['type'] == 'float':
            tries = [d['min'], d['max'], d['min'] + 0.4 * (d['max'] - d['min'])]    # hues are the same at both ends
        elif d['type'] == 'bool':
            tries = [not now]
        elif d['type'] == 'color':
            tries = [[0, 1, 0, 1], [1, 0, 1, 1]]
        else:
            vs = [v for v in d['values'] if v != now]
            tries = [vs[(self.i // len(ctl)) % len(vs)]] if vs else []
        if not tries:
            return
        base = renderer._render1(mat, vals, t, dt, frame, role, slot=3)
        m = float(base.mean()) + 0.02
        for v in tries:
            if float(np.abs(renderer._render1(mat, dict(vals, **{n: v}), t, dt, frame, role, slot=3) - base).mean()) / m > 0.015:
                self.miss[n] = 0
                return
        self.miss[n] = self.miss.get(n, 0) + 1

    def idle(self, name):
        return [n for n, k in self.miss.items() if k >= self.ROUNDS] if name == self.name else []
