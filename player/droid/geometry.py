"""Body geometry: rhombic panels of N x N LEDs.

Two bodies are known:
  droid   the sphere, rhombic triacontahedron, 30 panels x 8 x 8   (data/geometry.json)
  rd12    the dodecahedron, rhombic dodecahedron, 12 panels x 10 x 10 (data/geometry_rd12.json)
Which one this player drives is the "body" entry of config.json (or the environment variable
DROID_BODY, set by DroidPlayer.py --body). It is read once at start: switching needs a restart.
Every body except the sphere keeps its own settings, state, patch and shaders
(config_<body>.json, state_<body>.json, patch_<body>.csv, shaders_<body>/).

LED index everywhere in the app is (panel, k):
  panel = atlas order (sphere: A1..A8, B1..B8, C1..C7, D1..D7; dodecahedron: A1 B1 C1 D1, A2 .., A3 ..)
  k     = LED number in the panel's data order (0..N*N-1)
Panels are wired column by column in a serpentine (same model the
MadMapper materials and the preview use).
"""
import json
import os
import numpy as np

HERE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
BODIES = {
    'droid': {'label': 'Sphere (30 panels, 8 x 8)', 'noun': 'sphere', 'file': 'geometry.json', 'suffix': '',
              'name': 'Pixelbob', 'host': '192.168.0.50', 'color_order': 'GRB'},
    'rd12': {'label': 'Dodecahedron (12 panels, 10 x 10)', 'noun': 'dodecahedron', 'file': 'geometry_rd12.json', 'suffix': '_rd12',
             'name': 'Pixelbob 12', 'host': '192.168.0.50', 'color_order': 'GRB'},
}


def _body():
    b = os.environ.get('DROID_BODY')
    if not b:
        try:
            with open(os.path.join(HERE, 'config.json'), encoding='utf-8') as f:
                b = json.load(f).get('body')
        except Exception:
            b = None
    return b if b in BODIES else 'droid'


BODY = _body()
SPEC = BODIES[BODY]
SUFFIX = SPEC['suffix']                       # '' or '_rd12': config, state, patch and shader folder of this body
FRAMES_PATH = os.path.join(HERE, 'data', SPEC['file'])
_G = json.load(open(FRAMES_PATH))
GRID = int(_G.get('grid', 8))                 # LEDs per panel edge
TILES = tuple(_G.get('tiles', (6, 5)))        # matrix atlas the shaders expect: tiles across, down
NP, NK = len(_G['frames']), GRID * GRID
CHAINS = [c[0] for c in _G.get('chains', [])] or ['B', 'C', 'A', 'D']   # data order of the chains


def frames():
    return np.array(_G['frames'], dtype=np.float64)          # (NP, 3, 3): start corner, e1, e2


def cell(k):
    """LED number in the panel -> grid position (iu, iv): serpentine, column by column."""
    r, c = divmod(k, GRID)
    return (GRID - 1 - c if r % 2 else c, r)


def load():
    names = _G['panels']
    P = frames()
    pos = np.zeros((NP, NK, 3))
    uv = np.zeros((NP, NK, 2))
    for i in range(NP):
        for k in range(NK):
            cc, r = cell(k)
            u, v = (cc + 0.5) / GRID, (r + 0.5) / GRID
            uv[i, k] = (u, v)
            p = P[i][0] + P[i][1] * u + P[i][2] * v
            pos[i, k] = p / np.linalg.norm(p)
    return names, pos, uv


def tile_coords():
    """isf_FragNormCoord for every LED, so the Matrix materials run unmodified.

    The Matrix shader reads a grid of tiles (tile = panel index, pixel order row by row
    = LED k). We feed it the centre of exactly that pixel, with all its Flip / Transpose /
    Snake switches left off.
    """
    tx, ty = TILES
    tc = np.zeros((NP, NK, 2), dtype=np.float32)
    for i in range(NP):
        cx, cy = i % tx, i // tx
        for k in range(NK):
            mr, mc = divmod(k, GRID)
            x = (cx + (mc + 0.5) / GRID) / tx
            y = (cy + (mr + 0.5) / GRID) / ty
            tc[i, k] = (x, 1.0 - y)          # shader flips y (mat_flipy off)
    return tc


def flat_view():
    """LED positions on the flat rhombic panels and the panel corners, scaled like the
    shader preview (outermost LED at radius 1). For drawing the body, not for shading."""
    P = frames()
    _, _, uv = load()
    leds = P[:, None, 0] + P[:, None, 1] * uv[..., :1] + P[:, None, 2] * uv[..., 1:]
    sc = float(np.linalg.norm(leds, axis=2).max())
    corners = np.stack([P[:, 0], P[:, 0] + P[:, 1], P[:, 0] + P[:, 1] + P[:, 2], P[:, 0] + P[:, 2]], 1)
    return leds / sc, corners / sc
