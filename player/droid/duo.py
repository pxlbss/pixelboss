"""What the two spheres hear in the Duo Modes Call & Response, Split Frequencies and Handover.

The shaders work the modes out themselves (tools/duo.py). Two things they cannot know come from here:
  clocks   the running beat, and a clock that ticks on every kick, so the spheres swap on the real kicks
  ears     the detected hits (mat_onset, mat_kick ...) of each sphere: only its own ones, in time since its own last one
"""
import math
from collections import deque

CALL, SPLIT, HANDOVER = 4, 5, 6
WAIT = 2.4                            # beats without a kick, then the kick clock goes on with the beat


class DuoClock:
    def __init__(self):
        self.now = 0.0
        self.beat = self.last_beat = 0.0
        self.turns, self.tick, self.quiet = 0, 0.0, 0.0     # kick clock: ticks, beats since the last tick, beats since the last real kick
        self.seen = None                                     # hit counts of the audio side: onset, kick, hat
        self.hits = {k: deque(maxlen=64) for k in ('onset', 'kick', 'hat')}      # [time, kick clock, beat, running number]
        self.inst = (0.0, 0.0)                               # how much kick and hat are playing

    def update(self, dt, beat, audio):
        self.now += dt
        step = beat - self.last_beat
        self.last_beat = self.beat = beat
        if not 0.0 <= step < 4.0:                            # tapped Beat 1, or a song jumped
            step = 0.0
        self.tick += step
        self.quiet += step
        kick, hat = audio.inst[0], audio.inst[2]
        counts = (audio.onset_count, kick.count, hat.count)
        if self.seen is None:
            self.seen = counts
        new = [c != s for c, s in zip(counts, self.seen)]
        self.seen = counts
        if new[1]:
            self.turns, self.tick, self.quiet = self.turns + 1, 0.0, 0.0
            for h in list(self.hits['onset'])[-1:]:          # the same hit, noticed a moment earlier as an onset
                if self.now - h[0] < 0.05:
                    h[1] = float(self.turns)
        elif self.quiet > WAIT and self.tick >= 1.0:         # a break without kicks: they go on swapping on the beat
            self.turns, self.tick = self.turns + 1, self.tick - 1.0
        for name, n, c in zip(('onset', 'kick', 'hat'), new, counts):
            if n:
                self.hits[name].append([self.now, float(self.turns), beat, c])
        self.inst = (float(kick.act), float(hat.act))

    def uniforms(self):
        return {'mat_duo_host_beat': max(self.beat, 0.0), 'mat_duo_host_kick': self.turns + min(self.tick, 0.999)}

    @staticmethod
    def _who(c, n):
        """1 = A, 2 = B; the same sum as duoWho() in the shaders."""
        return 1 + int(math.floor((c + 0.001) / n)) % 2

    def _own(self, name, keep=lambda h: True):
        """Seconds since the last four hits, and the number of the last one."""
        out = [h for h in self.hits[name] if keep(h)][-4:][::-1]
        ages = [min(self.now - h[0], 10.0) for h in out]
        return ages + [10.0] * (4 - len(ages)), (out[0][3] if out else 0)

    def ear(self, role, vals):
        """Beat values of one sphere, to lay over the common ones. {} = it hears everything."""
        mode = vals.get('mat_duo_mode', 0)
        if role not in (1, 2) or mode not in (CALL, SPLIT, HANDOVER):
            return {}
        if mode == SPLIT:                                    # A: the kick is all there is. B: the hi-hat takes the kick's place
            ages, num = self._own('kick' if role == 1 else 'hat')
            act = self.inst[role - 1]
            out = {'mat_kick': math.exp(-ages[0] / 0.15), 'mat_kick_age': ages[0], 'mat_kick_act': act}
            if role == 1:
                out.update({f'mat_{i}{s}': v for i in ('snare', 'hat') for s, v in (('', 0.0), ('_age', 10.0), ('_act', 0.0))})
        else:
            if mode == CALL:
                n, col = max(math.floor(vals.get('mat_duo_turn', 1.0) + 0.5), 1), 1
                now = self.turns
            else:
                n, col = max(math.floor(vals.get('mat_duo_pass', 8.0) + 0.5), 2), 2
                now = self.beat
            keep = lambda h: self._who(h[col], n) == role
            ages, num = self._own('onset', keep)
            kages, _ = self._own('kick', keep)
            hages, _ = self._own('hat', keep)
            out = {'mat_kick': math.exp(-kages[0] / 0.15), 'mat_kick_age': kages[0],
                   'mat_hat': math.exp(-hages[0] / 0.15), 'mat_hat_age': hages[0]}
            if self._who(now, n) != role:
                out['mat_snare'] = 0.0
        out.update({'mat_onset': math.exp(-ages[0] / 0.2), 'mat_onset_count': float(num % 1000)})
        out.update({'mat_onset_age' + s: a for s, a in zip(('', '2', '3', '4'), ages)})
        return out


class BeamIn:
    """The real beams from the lighting desk (Beam Hit): when did the dimmer of the moving head go up, when down?
    The controls Beam Dimmer A / B (learned on a DMX channel or a pad) are only levels; the shader needs the time since then."""
    UP, DOWN = 0.10, 0.05                                # on above, off below: a flickering channel does not hit twice
    LONG = 1000.0                                        # beats; "never"

    def __init__(self):
        self.name = None
        self.reset()

    def reset(self):
        self.on = [False, False]
        self.hit = [self.LONG, self.LONG]
        self.off = [self.LONG, self.LONG]
        self.num = [0, 0]

    def update(self, dt_beats, name, vals):
        """vals: the values of the shader that is on; {} of uniforms when it has no beam dimmers."""
        if 'mat_in_a' not in vals or 'mat_duo_host_hit_a' not in vals:
            self.name = None
            return {}
        first = name != self.name                        # just switched on: a beam that is already up is no hit
        if first:
            self.name = name
            self.reset()
        out = {}
        for i, s in enumerate('ab'):
            v = float(vals.get('mat_in_' + s, 0.0))
            self.hit[i] = min(self.hit[i] + dt_beats, self.LONG)
            self.off[i] = min(self.off[i] + dt_beats, self.LONG)
            if not self.on[i] and v > self.UP:
                self.on[i] = True
                if not first:
                    self.hit[i], self.num[i] = 0.0, (self.num[i] + 1) % 1000
            elif self.on[i] and v < self.DOWN:
                self.on[i] = False
                self.off[i] = 0.0
            out['mat_duo_host_hit_' + s] = self.hit[i]
            out['mat_duo_host_off_' + s] = -1.0 if self.on[i] else self.off[i]
            out['mat_duo_host_num_' + s] = float(self.num[i])
        return out
