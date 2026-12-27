"""Conway's Game of Life on the LEDs of the ball, driven by the music.

Every LED is a cell; its neighbours are the 8 nearest LEDs on the ball, so the grid runs on
across the panel seams (at seams and corners a few cells end up with slightly odd
neighbourhoods, which the patterns don't mind). One generation per beat (or 8th / 16th),
kicks seed blobs of life, hats sprinkle single cells, snares can wipe out a patch, and a
colony that dies out or freezes is reseeded on the next downbeat.

The shader "Life" reads the result as a 64 x 30 texture: per LED alive, age, fading trail
and a birth flash.
"""
import numpy as np

from .geometry import NP, NK


class Life:
    def __init__(self, pos, seed=None):
        p = pos.reshape(-1, 3)
        p = p / np.linalg.norm(p, axis=1, keepdims=True)
        sim = p @ p.T
        np.fill_diagonal(sim, -2.0)
        self.nb = np.argsort(-sim, axis=1)[:, :8]                 # the 8 nearest LEDs
        self.near = np.argsort(-sim, axis=1)[:, :24]              # a wider patch, for seeding / plague
        self.n = len(p)
        self.rng = np.random.default_rng(seed)
        self.alive = np.zeros(self.n, bool)
        self.age = np.zeros(self.n, 'f4')                         # generations alive
        self.trail = np.zeros(self.n, 'f4')                       # 1 when a cell dies, then fades
        self.flash = np.zeros(self.n, 'f4')                       # 1 when a cell is born, then fades
        self.gen = None
        self.history = []                                         # recent states, to notice a frozen colony
        self.reseed_due = True
        self.counts = None                                        # last seen kick / snare / hat hit counts
        self.tex = np.zeros((NP, NK, 4), 'f4')

    def seed(self, fill=0.3):
        self.alive = self.rng.random(self.n) < fill
        self.age[:] = 0
        self.flash[self.alive] = 1.0
        self.history.clear()

    def blob(self, centre=None, p=0.55):
        c = self.rng.integers(self.n) if centre is None else centre
        cells = self.near[c][self.rng.random(24) < p]
        born = cells[~self.alive[cells]]
        self.alive[born] = True
        self.age[born] = 0
        self.flash[born] = 1.0

    def step(self):
        n = self.alive[self.nb].sum(axis=1)
        new = (~self.alive & (n == 3)) | (self.alive & ((n == 2) | (n == 3)))
        died = self.alive & ~new
        born = new & ~self.alive
        self.trail[died] = 1.0
        self.flash[born] = 1.0
        self.age = np.where(new, np.where(born, 0.0, self.age + 1.0), 0.0).astype('f4')
        self.alive = new
        key = self.alive.tobytes()
        frozen = key in self.history                              # still life or a short cycle
        self.history = (self.history + [key])[-6:]
        if self.alive.sum() < 12 or frozen:
            self.reseed_due = True

    def update(self, dt, beats, inst, level, params):
        """beats: the engine's running beat count; inst: kick / snare / hat detectors."""
        rate = params.get('mat_rate', 1)                           # 0: per beat, 1: per 8th, 2: per 16th
        g = int(np.floor(beats * (1, 2, 4)[int(rate)]))
        bar = int(np.floor(beats / 4.0))
        if self.gen is None:
            self.gen, self.bar = g, bar
            self.seed(params.get('mat_density', 0.3))
            self.reseed_due = False
        if g != self.gen:
            self.gen = g
            self.step()
        if bar != self.bar:                                        # downbeat: reseed a dead or frozen colony
            self.bar = bar
            if self.reseed_due:
                self.seed(params.get('mat_density', 0.3))
                self.reseed_due = False
        counts = [i.count for i in inst]
        if self.counts is not None:
            if counts[0] != self.counts[0]:                        # kick: a blob of life somewhere
                for _ in range(int(round(params.get('mat_seed', 1.0) * (1 + 2 * level)))):
                    self.blob()
            if counts[2] != self.counts[2]:                        # hat: a few single births
                k = int(round(params.get('mat_sprinkle', 0.5) * (2 + 10 * level)))
                cells = self.rng.integers(self.n, size=k)
                fresh = cells[~self.alive[cells]]
                self.alive[fresh] = True
                self.age[fresh] = 0
                self.flash[fresh] = 1.0
            if counts[1] != self.counts[1] and self.rng.random() < params.get('mat_plague', 0.0):
                c = self.rng.integers(self.n)                      # snare: a plague wipes out a patch
                dead = self.near[c][self.alive[self.near[c]]]
                self.alive[dead] = False
                self.trail[dead] = 1.0
        self.counts = counts
        self.trail *= np.exp(-dt / max(params.get('mat_trail', 0.6), 0.05))
        self.flash *= np.exp(-dt / 0.15)
        t = self.tex.reshape(-1, 4)
        t[:, 0] = self.alive
        t[:, 1] = np.minimum(self.age / 32.0, 1.0)
        t[:, 2] = self.trail
        t[:, 3] = self.flash
        return self.tex
