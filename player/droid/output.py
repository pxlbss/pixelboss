"""Turns the rendered LED colours into DMX universes for one sphere."""
import numpy as np

from .geometry import NP, NK
from . import patch as patchmod

ORDERS = {'RGB': (0, 1, 2), 'GRB': (1, 0, 2), 'BRG': (2, 0, 1), 'RBG': (0, 2, 1), 'GBR': (1, 2, 0), 'BGR': (2, 1, 0)}


class SphereOutput:
    def __init__(self, cfg, names, base_dir):
        import os
        self.cfg = cfg
        self.name = cfg.get('name', 'Sphere')
        path = cfg.get('patch', 'patch.csv')
        if not os.path.isabs(path):
            path = os.path.join(base_dir, path)
        self.cpu = int(cfg.get('channels_per_universe', 510))
        uni, off, self.missing = patchmod.load(path, names, self.cpu)
        self.warnings = patchmod.check(uni, off, names)
        if self.missing:
            self.warnings.append('not in patch (stay dark): ' + ', '.join(self.missing))
        self.valid = uni >= 0
        self.universes = sorted(set(int(u) for u in uni[self.valid]))
        self.uidx = {u: j for j, u in enumerate(self.universes)}
        # flat byte index of each LED's first colour byte in a (num_universes, cpu) buffer
        ui = np.vectorize(lambda u: self.uidx.get(int(u), 0))(uni)
        self.base = (ui * self.cpu + np.maximum(off, 0)).astype(np.int64)
        self.buf = np.zeros((max(1, len(self.universes)), self.cpu), np.uint8)
        self.uni = uni
        self.off = off

    def pack(self, rgb8):
        """rgb8: uint8 (30, 64, 3) in R,G,B. Returns {art-net universe: bytes}."""
        order = ORDERS.get(self.cfg.get('color_order', 'GRB'), (1, 0, 2))
        flat = self.buf.reshape(-1)
        flat[:] = 0
        v = self.valid
        for c in range(3):
            flat[self.base[v] + c] = rgb8[..., order[c]][v]
        shift = int(self.cfg.get('universe_offset', 0))
        return {u + shift: self.buf[self.uidx[u]].tobytes() for u in self.universes}


def finish(rgb, master=1.0, gamma=1.0):
    """float RGB (30,64,3) 0..1 -> uint8 with master and gamma, and the average drive across all LED channels."""
    x = np.clip(rgb, 0.0, 1.0) * master
    if gamma != 1.0:
        x = np.power(x, gamma)
    return np.clip(x * 255.0 + 0.5, 0, 255).astype(np.uint8), float(x.mean())
