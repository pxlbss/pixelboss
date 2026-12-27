"""Two-color mode: every shader in colour A and colour B, set from the page, MIDI or a lighting desk.

Works on the rendered LED colours, so no shader has to know about it. The brightness of every LED
stays as the shader made it; only its colour is replaced by a mix of A and B. What decides:

  color       the shader's own colours, split in two groups (warmer side = A, cooler side = B)
  brightness  dark = A, bright = B
  position    top of the body = A, bottom = B
  auto        color; brightness if the shader shows one colour only; position if it is also flat
"""
import colorsys

import numpy as np

SPLITS = ('auto', 'color', 'brightness', 'position')
DEFAULT = {'mix': 0.0, 'a': [1.0, 0.0, 0.2], 'b': [0.0, 0.25, 1.0], 'balance': 0.5, 'split': 'auto'}
CHANNELS = 8                 # fixed DMX patch: mix, A red, green, blue, B red, green, blue, balance

LIM = 2.0                    # scores run from -LIM (A) to +LIM (B)
SOFT = 0.6                   # half width of the blend between A and B, in the same unit
TAU = 1.0                    # seconds: how fast the split follows a shader that changes its colours
WARM = np.array([1.0, 0.0])  # direction of red in the chroma plane


def _smooth(x, lo, hi):
    x = np.clip((x - lo) / (hi - lo), 0.0, 1.0)
    return x * x * (3 - 2 * x)


def _chroma(rgb, v):
    """Hue and saturation as a point in a plane (length 1 = pure colour, 0 = white), whatever the brightness."""
    n = rgb / np.maximum(v, 1e-6)[..., None]
    return np.stack([n[..., 0] - 0.5 * (n[..., 1] + n[..., 2]), 0.8660254 * (n[..., 1] - n[..., 2])], -1)


class Splitter:
    """Decides per LED how much of colour B it gets. One per running shader: it keeps the statistics
    of the last second, so A and B do not swap or flicker while the shader moves."""

    def __init__(self):
        self.stats = None        # mean x, y; second moments xx, xy, yy; brightness mean, square; peak
        self.axis = None

    def _measure(self, frames, dt):
        rgb = np.concatenate([f.reshape(-1, 3) for f in frames])
        v = rgb.max(-1)
        w = float(v.sum())
        if w < 1e-3 * len(v):                          # dark: keep what we know
            return
        c = _chroma(rgb, v)
        lit = v > 0.02
        n = max(1, int(lit.sum()))
        peak = float(v.max())
        b = v[lit] / peak
        now = np.array([(v * c[:, 0]).sum() / w, (v * c[:, 1]).sum() / w, (v * c[:, 0] ** 2).sum() / w,
                        (v * c[:, 0] * c[:, 1]).sum() / w, (v * c[:, 1] ** 2).sum() / w,
                        b.sum() / n, (b * b).sum() / n, peak])
        first = self.stats is None
        self.stats = now if first else self.stats + (now - self.stats) * min(1.0, dt / TAU)
        mx, my, xx, xy, yy = self.stats[:5]
        val, vec = np.linalg.eigh([[xx - mx * mx, xy - mx * my], [xy - mx * my, yy - my * my]])
        d = vec[:, 1]
        self.sigma = float(np.sqrt(max(val[1], 0.0)))
        if self.axis is None:
            self.axis = d if d @ WARM <= 0 else -d     # A = the warmer side
        else:
            d = d if d @ self.axis >= 0 else -d
            # a full rainbow has no main direction: keep the old one instead of spinning around
            clear = (val[1] - val[0]) / max(val[1] + val[0], 1e-6)
            a = self.axis + (d - self.axis) * min(1.0, dt / TAU) * float(_smooth(clear, 0.1, 0.5))
            self.axis = a / max(np.linalg.norm(a), 1e-6)

    def weights(self, frames, dt, split, height):
        """frames: list of float RGB arrays of one shader (one per sphere). Returns the B share per LED for each."""
        self._measure(frames, dt)
        if self.stats is None:
            return [np.zeros(f.shape[:-1]) for f in frames]
        mx, my, _, _, _, bm, bb, peak = self.stats
        bs = float(np.sqrt(max(bb - bm * bm, 0.0)))
        k = {'color': 1.0, 'brightness': 0.0, 'position': 0.0}.get(split)
        if k is None:
            k = float(_smooth(self.sigma, 0.06, 0.16))              # is there more than one colour?
        q = {'brightness': 1.0, 'position': 0.0}.get(split)
        if q is None:
            q = float(_smooth(bs, 0.08, 0.18))                      # is there light and shade?
        out = []
        for f in frames:
            v = f.max(-1)
            hue = ((_chroma(f, v) - (mx, my)) @ self.axis) / max(self.sigma, 0.03)
            light = (v / max(peak, 1e-3) - bm) / max(bs, 0.08)
            place = -height * 1.7
            s = k * hue + (1 - k) * (q * light + (1 - q) * place)
            out.append(np.clip(s, -LIM, LIM))
        return out


def share(score, balance):
    """Score -> share of colour B. Balance 0 = everything A, 0.5 = as the shader splits it, 1 = everything B."""
    thr = (0.5 - balance) * 2.0 * (LIM + SOFT)
    return _smooth(score, thr - SOFT, thr + SOFT)


def apply(frames, splitter, cfg, dt, height):
    """Recolours the frames of one shader. cfg = state['two']."""
    mix = float(cfg['mix'])
    if mix <= 0.0:
        return frames
    a, b = np.array(cfg['a'][:3], 'f4'), np.array(cfg['b'][:3], 'f4')
    out = []
    for f, s in zip(frames, splitter.weights(frames, dt, cfg['split'], height)):
        w = share(s, float(cfg['balance']))[..., None].astype('f4')
        two = f.max(-1)[..., None] * (a * (1 - w) + b * w)
        out.append(two if mix >= 1.0 else f * (1 - mix) + two * mix)
    return out


# ---------------------------------------------------------------- setting it

def hue_of(c):
    return colorsys.rgb_to_hsv(*c[:3])[0]


def with_hue(c, h):
    """The colour with another hue; white and black become the full colour, so a hue fader always shows something."""
    _, s, v = colorsys.rgb_to_hsv(*c[:3])
    return list(colorsys.hsv_to_rgb(min(max(float(h), 0.0), 1.0), s if s > 0.05 else 1.0, v if v > 0.05 else 1.0))


def from_dmx(ch):
    """The 8 channels of the fixed patch -> values for state['two']."""
    x = [int(c) / 255.0 for c in ch]
    bal = 0.5 if int(ch[7]) in (127, 128) else x[7]
    return {'mix': x[0], 'a': x[1:4], 'b': x[4:7], 'balance': bal}
