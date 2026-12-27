"""Built-in test patterns. They bypass the shaders and go straight out."""
import colorsys
import numpy as np

from .geometry import NP, NK, GRID, CHAINS
from . import geometry

TESTS = [
    ('off', 'Off (show running)'),
    ('led_1_8_64', 'LED 1-%d-%d (white, grey, red)' % (GRID, NK)),
    ('names', 'Panel names (colour = chain, digit = number)'),
    ('panel_ids', 'Panel colours (one per panel, LED 1 white)'),
    ('walk_panels', 'Walk panels one by one'),
    ('walk_universes', 'Walk universes one by one'),
    ('rgb', 'Red / green / blue cycle'),
    ('top', 'Hanging point (top) white'),
    ('white', 'White 25 %'),
    ('black', 'Blackout'),
]

CHAIN_COLOURS = {'A': (1.0, 0.12, 0.12), 'B': (0.12, 1.0, 0.25), 'C': (0.15, 0.4, 1.0), 'D': (1.0, 0.75, 0.0)}
DIGITS = {   # 5 x 7
    '1': ['00100', '01100', '00100', '00100', '00100', '00100', '01110'],
    '2': ['01110', '10001', '00001', '00010', '00100', '01000', '11111'],
    '3': ['11110', '00001', '00001', '01110', '00001', '00001', '11110'],
    '4': ['00010', '00110', '01010', '10010', '11111', '00010', '00010'],
    '5': ['11111', '10000', '11110', '00001', '00001', '10001', '01110'],
    '6': ['00110', '01000', '10000', '11110', '10001', '10001', '01110'],
    '7': ['11111', '00001', '00010', '00100', '01000', '01000', '01000'],
    '8': ['01110', '10001', '10001', '01110', '10001', '10001', '01110'],
}
_name_mask = None


def name_mask():
    """(30, 64) bool: the panel's number as a 5 x 7 digit, drawn on the LED grid in the
    orientation that reads upright (and not mirrored) when you look at the panel from outside."""
    global _name_mask
    if _name_mask is not None:
        return _name_mask
    names, _, _ = geometry.load()
    _, pan = geometry.flat_view()
    P = geometry.frames()
    out = np.zeros((NP, NK), bool)
    dirs = [(1, 0), (-1, 0), (0, 1), (0, -1)]
    for i, nm in enumerate(names):
        U = P[i][1] / np.linalg.norm(P[i][1])
        V = P[i][2] / np.linalg.norm(P[i][2])
        c = pan[i].mean(0)
        n = c / np.linalg.norm(c)
        ref = np.array([0, 0, 1.0]) - n[2] * n                 # "up" = towards the hanging point
        if np.linalg.norm(ref) < 0.3:                          # panel at a pole: along its long diagonal
            d = pan[i][2] - pan[i][0]
            ref = d - np.dot(d, n) * n
        ref /= np.linalg.norm(ref)
        best = None
        for a in dirs:
            for b in dirs:
                if abs(a[0]) == abs(b[0]):
                    continue
                right, down = a[0] * U + a[1] * V, b[0] * U + b[1] * V
                if np.dot(np.cross(right, -down), n) <= 0:     # would read mirrored
                    continue
                score = np.dot(-down / np.linalg.norm(down), ref)
                if best is None or score > best[0]:
                    best = (score, a, b)
        _, a, b = best
        TW, TH = 5, 7
        cs = [a[0] * x + b[0] * y for x in range(TW) for y in range(TH)]
        rs = [a[1] * x + b[1] * y for x in range(TW) for y in range(TH)]
        oc = -min(cs) + (GRID - (max(cs) - min(cs) + 1)) // 2
        orr = -min(rs) + (GRID - (max(rs) - min(rs) + 1) + 1) // 2
        g = DIGITS.get(nm[1:], DIGITS['8'])
        for x in range(TW):
            for y in range(TH):
                if g[y][x] != '1':
                    continue
                gc, gr = oc + a[0] * x + b[0] * y, orr + a[1] * x + b[1] * y
                out[i, gr * GRID + (gc if gr % 2 == 0 else GRID - 1 - gc)] = True
    _name_mask = out
    return out


# data order of the chains (sphere: B, C, A, D), so the walk follows the cables
_NAMES = geometry.load()[0]
WALK_ORDER = sorted(range(NP), key=lambda i: (CHAINS.index(_NAMES[i][0]) if _NAMES[i][0] in CHAINS else 99, int(_NAMES[i][1:])))


def pattern(mode, t, pos, names, uni=None):
    """Returns (float rgb (30,64,3), caption)."""
    out = np.zeros((NP, NK, 3), 'f4')
    cap = ''
    if mode == 'led_1_8_64':
        out[:, 0] = 1.0
        out[:, 1:GRID] = 0.3
        out[:, NK - 1] = (1, 0, 0)
        cap = 'Every panel: LED 1 white, 2-%d grey, %d red' % (GRID, NK)
    elif mode == 'names':
        m = name_mask()
        for i in range(NP):
            col = np.array(CHAIN_COLOURS.get(names[i][0], (1, 1, 1)))
            out[i] = col * 0.28
            out[i][m[i]] = 1.0
        cap = 'Colour = chain (A red, B green, C blue, D yellow), white digit = panel number'
    elif mode == 'panel_ids':
        for i in range(NP):
            out[i] = colorsys.hsv_to_rgb(i / NP, 0.85, 0.8)
            out[i, 0] = 1.0
        cap = 'One colour per panel, LED 1 white'
    elif mode == 'walk_panels':
        step = int(t / 1.5) % NP
        i = WALK_ORDER[step]
        out[i] = 1.0
        out[i, 0] = (1, 0, 0)
        cap = 'Panel %s (%d/%d), LED 1 red' % (names[i], step + 1, NP)
    elif mode == 'walk_universes' and uni is not None:
        us = sorted(set(int(u) for u in uni[uni >= 0]))
        if us:
            u = us[int(t / 1.5) % len(us)]
            out[uni == u] = (0.2, 1.0, 0.4)
            cap = 'Universe %d' % u
    elif mode == 'rgb':
        c = int(t) % 3
        out[..., c] = 1.0
        cap = ['Red', 'Green', 'Blue'][c]
    elif mode == 'top':
        out[pos[..., 2] > 0.93] = 1.0
        out[pos[..., 2] < -0.93] = (1, 0, 0)
        cap = 'White = hanging point, red = bottom'
    elif mode == 'white':
        out[:] = 0.25
        cap = 'All LEDs 25 %'
    elif mode == 'black':
        cap = 'Blackout'
    return out, cap
