#!/usr/bin/env python3
"""The LED bodies and how the shaders are ported from the sphere to another body.

The shaders in shaders/<name>/isf/ are written for the sphere (rhombic triacontahedron,
30 panels of 8 x 8). Every other body gets its shaders generated from those sources:
the geometry tables are swapped, the matrix grid is resized and a short list of
per-shader fixes takes care of code that counts panels, corners or LEDs.

Bodies:
  droid   rhombic triacontahedron, 30 panels x 8 x 8   (the sources, nothing generated)
  rd12    rhombic dodecahedron,    12 panels x 10 x 10 (generated into bodies/rd12/)

Things that are still open for rd12 and are set in RD12 below: which corner it hangs
from, the turn around the vertical axis, the order of the panels and how each one is
mounted. Change them there and run tools/build.py again.
"""
import json
import math
import re

import numpy as np

# ---------------------------------------------------------------- rhombic dodecahedron

RD12 = {
    'id': 'rd12',
    'name': 'Dodecahedron',            # shown in the preview
    'prefix': 'Droid12',               # file and material names: Droid12_<Name>_<Mapping>.fs
    'title': 'Droid 12',               # material title: "Droid 12 <Name> <Mapping>"
    'grid': 10,                        # LEDs per panel edge
    'tiles': (4, 3),                   # matrix atlas: 4 x 3 tiles of 10 x 10
    'hang': 'four',                    # hanging corner: 'four' (4 panels meet, pointed) or 'three' (3 panels meet)
    'yaw': 0.0,                        # turn around the vertical axis, degrees
    # Panels: 4 chains (A-D) of 3 panels, top (1), middle (2), bottom (3), from the MadMapper project "BiesenDroid".
    # Seen from outside the chains follow each other to the right as D, C, B, A; the middle panel of a chain sits
    # to the lower left of its top panel. Panel index = tile index in the matrix atlas: one row per level, one column per chain.
    'names': ['A1', 'B1', 'C1', 'D1', 'A2', 'B2', 'C2', 'D2', 'A3', 'B3', 'C3', 'D3'],
    'order': [3, 2, 1, 0, 6, 5, 4, 7, 11, 10, 9, 8],   # indices into the default order (top to bottom, each level once around)
    'orient': None,                    # per panel 0-7 like panelOrient (turned / mirrored), None = all 0. Not checked on the object yet
    # data order: chain -> first Art-Net universe (0-based, as in MadMapper); 3 panels of 100 LEDs follow each other,
    # 170 LEDs (510 channels) per universe: panel 1 at channel 1, panel 2 at 301, panel 3 at channel 91 of the next universe
    'chains': [('D', 0), ('B', 2), ('C', 4), ('A', 6)],
    # MadMapper materials: Matrix switches for the 10 x 10 fixture of that project (pixel 1 top right, columns in a serpentine)
    'madmapper': {'mat_mx_flipx': True, 'mat_mx_transpose': True, 'mat_mx_snake': True, 'mat_mx_swap': False},
    'ledu': {'0.08': '0.11', '0.09': '0.12'},   # LED pitch constants of the sphere -> this body
}


def _rot_to_z(v):
    """Rotation matrix that turns unit vector v onto +z."""
    v = np.array(v, float) / np.linalg.norm(v)
    z = np.array([0.0, 0.0, 1.0])
    ax = np.cross(v, z)
    s, c = np.linalg.norm(ax), float(np.dot(v, z))
    if s < 1e-9:
        return np.eye(3)
    ax /= s
    K = np.array([[0, -ax[2], ax[1]], [ax[2], 0, -ax[0]], [-ax[1], ax[0], 0]])
    return np.eye(3) + s * K + (1 - c) * K @ K


def _azimuth(p):
    """Longitude like the equirect mapping: 0 at -y, growing towards +x. 0..2 pi."""
    return math.atan2(p[0], -p[1]) % (2 * math.pi)


def _sorted_dirs(vs):
    """Top to bottom, each height once around; the lowest one moves to index 1 (top, bottom, rest), like the sphere's spikes."""
    vs = sorted(vs, key=lambda p: (-round(p[2], 4), round(_azimuth(p), 4)))
    if len(vs) > 2 and vs[0][2] > vs[1][2] + 1e-6 and vs[-1][2] < vs[-2][2] - 1e-6:
        vs = [vs[0], vs[-1]] + vs[1:-1]
    return vs


def rd12_geometry(cfg=RD12):
    s = 1 / math.sqrt(2)                                   # inradius = 1, like the sphere's tables
    R = np.eye(3)
    if cfg['hang'] == 'three':
        R = _rot_to_z([1, 1, 1])
    a = math.radians(cfg.get('yaw', 0.0))
    R = np.array([[math.cos(a), -math.sin(a), 0], [math.sin(a), math.cos(a), 0], [0, 0, 1]]) @ R
    tf = lambda v: R @ (np.array(v, float) * s)
    faces = []
    for i in range(3):
        for j in range(i + 1, 3):
            k = 3 - i - j
            for sa in (1, -1):
                for sb in (1, -1):
                    n = np.zeros(3); n[i] = sa; n[j] = sb
                    a1 = np.zeros(3); a1[i] = 2 * sa
                    a2 = np.zeros(3); a2[j] = 2 * sb
                    o1 = n.copy(); o1[k] = 1
                    o2 = n.copy(); o2[k] = -1
                    faces.append((tf(n), tf(a1), tf(a2), tf(o1), tf(o2)))
    frames, normals = [], []
    for n, a1, a2, o1, o2 in faces:
        n = n / np.linalg.norm(n)
        # start corner: the upper obtuse corner (3 panels meet); if both are level, the first one clockwise seen from outside
        if abs(o1[2] - o2[2]) > 1e-6:
            o = o1 if o1[2] > o2[2] else o2
        else:
            o = o1 if np.dot(np.cross(n, o1 - o2), [0, 0, 1]) > 0 else o2
        e1, e2 = a1 - o, a2 - o
        if np.dot(np.cross(e1, e2), n) < 0:
            e1, e2 = e2, e1
        frames.append([o, e1, e2]); normals.append(n)
    idx = sorted(range(12), key=lambda i: (-round(normals[i][2], 4), round(_azimuth(normals[i]), 4)))
    if cfg.get('order'):
        idx = [idx[i] for i in cfg['order']]
    frames = [frames[i] for i in idx]; normals = [normals[i] for i in idx]
    four = _sorted_dirs([tf(v) / np.linalg.norm(tf(v)) for v in
                         [(2, 0, 0), (-2, 0, 0), (0, 2, 0), (0, -2, 0), (0, 0, 2), (0, 0, -2)]])
    three = _sorted_dirs([tf(v) / np.linalg.norm(tf(v)) for v in
                          [(x, y, z) for x in (1, -1) for y in (1, -1) for z in (1, -1)]])
    zones = []
    for v in three:                                        # the 4 belts of 6 panels run around the three-fold axes
        if not any(abs(abs(np.dot(v, z)) - 1) < 1e-6 for z in zones):
            zones.append(v if v[2] > 1e-6 or (abs(v[2]) < 1e-6 and v[0] > 0) else -v)
    return {
        'id': cfg['id'], 'grid': cfg['grid'], 'tiles': list(cfg['tiles']),
        'panels': cfg.get('names') or [str(i + 1) for i in range(12)],
        'chains': [list(c) for c in cfg.get('chains', [])],
        'frames': np.round(np.array(frames), 4).tolist(),
        'normals': np.round(np.array(normals), 4).tolist(),
        'spikes': np.round(np.array(four), 4).tolist(),      # 6 corners where 4 panels meet (acute, pointed)
        'tri': np.round(np.array(three), 4).tolist(),        # 8 corners where 3 panels meet (obtuse)
        'zones': np.round(np.array(zones), 4).tolist(),      # 4 zone axes
        'orient': cfg.get('orient') or [0] * 12,
    }


def led_data(geo):
    """LED positions and sample coordinates for the preview page (same layout as DATA in web/index.html)."""
    N = geo['grid']; tx, ty = geo['tiles']
    P = np.array(geo['frames'])
    pos, mtx = [], []
    for i in range(len(P)):
        cx, cy = i % tx, i // tx
        for k in range(N * N):
            r, c = divmod(k, N)
            cc = N - 1 - c if r % 2 else c                   # panels are wired column by column in a serpentine
            u, v = (cc + 0.5) / N, (r + 0.5) / N
            pos.append(P[i][0] + P[i][1] * u + P[i][2] * v)
            mtx.append(((cx + (c + 0.5) / N) / tx, (cy + (r + 0.5) / N) / ty))
    pos = np.array(pos)
    sc = float(np.linalg.norm(pos, axis=1).max())            # outermost LED at radius 1
    d = pos / np.linalg.norm(pos, axis=1)[:, None]
    lon = np.arctan2(d[:, 0], -d[:, 1]); lat = np.arcsin(d[:, 2])
    led = np.concatenate([pos / sc, (lon / (2 * math.pi) + 0.5)[:, None], (0.5 - lat / math.pi)[:, None]], 1)
    cor = np.stack([P[:, 0], P[:, 0] + P[:, 1], P[:, 0] + P[:, 1] + P[:, 2], P[:, 0] + P[:, 2]], 1) / sc
    r4 = lambda a: [round(float(x), 4) for x in np.asarray(a).ravel()]
    return {'led': r4(led), 'pan': r4(cor), 'matrix': r4(mtx), 'n': len(P), 'grid': N, 'tiles': [tx, ty],
            'top': round(float(np.abs(cor[..., 2]).max()), 4)}


# ---------------------------------------------------------------- GLSL tables

def _f(x):
    x = float(x)
    return '%.4f' % (0.0 if abs(x) < 5e-5 else x)


def _table(ret, name, arg, rows, comment=''):
    out = [f'{ret} {name}(int {arg}) {{' + (f'   // {comment}' if comment else '')]
    for i, r in enumerate(rows):
        val = f"{ret}({', '.join(_f(x) for x in r)})"
        out.append(f'    return {val};' if i == len(rows) - 1 else f'    if ({arg} == {i}) return {val};')
    out.append('}')
    return '\n'.join(out)


def _corner_ids(geo):
    """Global numbers of the body's corners and, per panel, the numbers at uv (0,0) (1,0) (0,1) (1,1)."""
    P = np.array(geo['frames']); pts, per = [], []
    for o, e1, e2 in P:
        ids = []
        for c in (o, o + e1, o + e2, o + e1 + e2):
            k = next((i for i, q in enumerate(pts) if np.linalg.norm(q - c) < 1e-3), None)
            if k is None:
                pts.append(c); k = len(pts) - 1
            ids.append(k)
        per.append(ids)
    return pts, per


def _tri_ids(geo):
    """Per panel the index (in geo['tri']) of the 3-panel corner at uv (0,0) and at uv (1,1)."""
    P = np.array(geo['frames']); T = np.array(geo['tri']); out = []
    for o, e1, e2 in P:
        out.append([int(np.argmax(T @ (c / np.linalg.norm(c)))) for c in (o, o + e1 + e2)])
    return out


def _cube_sets(geo):
    """Ways to put whole cubes (3 panels round a 3-panel corner) on the body without two sharing a panel."""
    pairs = _tri_ids(geo); n = len(geo['tri']); col = {0: 0}
    while len(col) < n:
        for a, b in pairs:
            if a in col and b not in col: col[b] = 1 - col[a]
            if b in col and a not in col: col[a] = 1 - col[b]
    return [[v for v in range(n) if col[v] == k] for k in (0, 1)]


def _note_faces(geo):
    """The panel of each of the 12 notes (Note Wheel): round the circle of fifths from the top down, a tritone on opposite panels."""
    N = np.array(geo['normals'])
    if len(N) != 12:
        return [i % len(N) for i in range(12)]
    out, order = [0] * 12, sorted(range(12), key=lambda i: (-round(N[i][2], 3), round(_azimuth(N[i]), 3)))
    half = []
    for i in order:                                        # one of every opposite pair, the upper one
        if int(np.argmin(N @ N[i])) not in half:
            half.append(i)
    for k, i in enumerate(half[:6]):
        out[k * 7 % 12] = i
        out[(k * 7 + 6) % 12] = int(np.argmin(N @ N[i]))
    return out


def glsl_tables(geo):
    fr = [[x for col in f for x in col] for f in geo['frames']]
    N = np.array(geo['normals'])
    rank = np.argsort(np.argsort([round(float(z), 3) * 1000 + i * 1e-3 for i, z in enumerate(N[:, 2])]))
    sets = _cube_sets(geo)
    member = ['// %d ways to put %d whole cubes on the body without two cubes sharing a panel.' % (len(sets), len(sets[0])),
              '// returns the place of corner v in set k, or -1 if v is not in the set', 'float setMember(int k, int v) {']
    for k, vs in enumerate(sets):
        member.append(f'    if (k == {k}) {{')
        member += [f'        if (v == {v}) return {float(i):.1f};' for i, v in enumerate(vs)]
        member += ['        return -1.0;', '    }']
    member += ['    return -1.0;', '}']
    return {
        'panelM': _table('mat3', 'panelM', 'i', fr, 'columns: start corner S, run direction e1, next column e2 (inradius = 1)'),
        'eqPanel': _table('mat3', 'eqPanel', 'i', fr, 'columns: start corner, run direction, next column (inradius 1)'),
        'faceN': _table('vec3', 'faceN', 'i', geo['normals']),
        'spike': _table('vec3', 'spike', 'i', geo['spikes'], 'the 6 corners where 4 panels meet'),
        'triAxis': _table('vec3', 'triAxis', 'i', geo['tri'], 'the 8 corners where 3 panels meet'),
        'zoneAxis': _table('vec3', 'zoneAxis', 'j', geo['zones'], 'the 4 zone axes'),
        'bandRank': _table('float', 'bandRank', 'i', [[float(r)] for r in rank], f'0 = lowest panel (bass) .. {len(fr) - 1} = top (treble)').replace('float(', '(').replace('return (', 'return ').replace(');', ';'),
        'panelCorners': _table('vec4', 'panelCorners', 'i', _corner_ids(geo)[1], 'global corner numbers of panel i: (0,0) (1,0) (0,1) (1,1)'),
        'panelTris': _table('vec2', 'panelTris', 'i', _tri_ids(geo), 'the two 3-panel corners of panel i: at uv (0,0) and at uv (1,1)'),
        'noteDir': _table('vec3', 'noteDir', 'i', [geo['normals'][k] for k in _note_faces(geo)], 'where note i (C, C#, D ..) lives: the 12 panels'),
        'setMember': '\n'.join(member),
    }


def _orient_fn(geo):
    rows = [f'    if (i == {i}) return {float(o):.1f};' for i, o in enumerate(geo['orient']) if o]
    return 'float panelOrient(int i) {\n' + ''.join(r + '\n' for r in rows) + '    return 0.0;\n}'


FN_RE = lambda name: re.compile(r'(?:^|(?<=\n))(?:mat3|vec2|vec3|vec4|float) ' + name + r'\(int [a-z]+\) \{[^\n]*\n(?:    [^\n]*\n)*?\}', re.S)


class PortError(Exception):
    pass


def port(src, slug, mapping, geo, cfg=RD12, fixes=None):
    """Sphere ISF source -> source for the body described by geo. Raises PortError if a fix no longer applies."""
    N = geo['grid']; tx, ty = geo['tiles']; NP = len(geo['frames'])
    k = src.index('}*/') + 3
    head, body = src[:k], src[k:]
    tabs = glsl_tables(geo)
    for name, code in tabs.items():
        if name == 'setMember':
            body = re.sub(r'(?://[^\n]*\n){0,2}float setMember\(int k, int v\) \{\n(?:    [^\n]*\n)*?\}', lambda m: code, body)
        else:
            body = FN_RE(name).sub(lambda m: code, body)
    body = FN_RE('panelOrient').sub(lambda m: _orient_fn(geo), body)

    # ---- the per-shader fixes run first, on the sphere's wording, so they keep matching the sources
    for old, new in (fixes or []):
        if old not in body and old not in head:
            raise PortError(f'{slug} {mapping}: fix no longer applies: {old[:70]!r}')
        body = body.replace(old, new); head = head.replace(old, new)

    # ---- generic rules
    def sub(pat, rep, text, flags=0):
        return re.sub(pat, rep, text, flags=flags)
    body = sub(r'(< )30(; [a-z]\+\+\) \{ float [a-z] = dot\([a-z]+, faceN\()', rf'\g<1>{NP}\2', body)
    body = sub(r'(for \(int ([a-z]) = 0; \2 < )30(; \2\+\+\)[^\n]*faceN\()', rf'\g<1>{NP}\3', body)
    body = sub(r'(for \(int ([a-z]) = 0; \2 < )12(; \2\+\+\)[^\n]*spike\()', r'\g<1>6\3', body)
    body = sub(r'(for \(int ([a-z]) = 0; \2 < )12(; \2\+\+\) \{\n[^\n]*spike\()', r'\g<1>6\3', body)
    body = sub(r'(for \(int ([a-z]) = 0; \2 < )20(; \2\+\+\)[^\n]*triAxis\()', r'\g<1>8\3', body)
    body = sub(r'(for \(int ([a-z]) = 0; \2 < )30(; \2\+\+\) \{\n[^\n]*faceN\()', rf'\g<1>{NP}\3', body)
    body = sub(r'(for \(int ([a-z]) = 0; \2 < )6(; \2\+\+\) \{\n(?:[^\n]*\n)?[^\n]*zoneAxis\(\2\))', rf"\g<1>{len(geo['zones'])}\3", body)
    body = sub(r'(for \(int ([a-z]) = 0; \2 < )30(; \2\+\+\) \{\n[^\n]*eqPanel\()', rf'\g<1>{NP}\3', body)
    body = sub(r'(spike\(int\(hash1\([^()]*\) \* )11\.99\)', r'\g<1>5.99)', body)
    body = body.replace('float(pi) / 30.0', f'float(pi) / {NP}.0')
    body = body.replace('mat_duo_role == 2 ? 144.0', 'mat_duo_role == 2 ? 180.0').replace('144 degrees: B', '180 degrees: B')   # Duo: the turn that puts the panels of this body onto each other
    for a, b in cfg['ledu'].items():
        body = body.replace(f'const float LEDU = {a};', f'const float LEDU = {b};')
    body = body.replace('const float GRID = 8.0; ', f'const float GRID = {N}.0;').replace('const float PANELS = 30.0;', f'const float PANELS = {NP}.0;')

    if mapping == 'Matrix':
        m = re.search(r'vec2 matrixToUV\(vec2 local, out float k\) \{.*?\n\}', body, re.S)
        f = m.group(0).replace('8.0', f'{N}.0').replace('7.0', f'{N - 1}.0')
        body = body[:m.start()] + f + body[m.end():]
        m = re.search(r'vec4 matrixTest\(float k\) \{.*?\n\}', body, re.S)
        f = (m.group(0).replace('k < 7.5', f'k < {N - 1}.5').replace('k > 62.5', f'k > {N * N - 2}.5')
             .replace('LED 2-8', f'LED 2-{N}').replace('LED 64', f'LED {N * N}'))
        body = body[:m.start()] + f + body[m.end():]
        body = body.replace('vec2(6.0, 5.0)', f'vec2({tx}.0, {ty}.0)').replace('vec2(5.0, 4.0)', f'vec2({tx - 1}.0, {ty - 1}.0)')
        body = re.sub(r'\) \* 6 \+ int\(', f') * {tx} + int(', body)
        if re.search(r'\* 6 \+ int\(|vec2\(6\.0, 5\.0\)', body):
            raise PortError(f'{slug}: matrix front end not fully converted')

    # ---- header texts
    hd = head
    for a, b in [
        ('rhombic triacontahedron sphere', f'rhombic dodecahedron ({NP} panels of {N} × {N})'),
        ('rhombic triacontahedron', 'rhombic dodecahedron'),
        ('30 droidmatrix fixtures', f'{NP} matrix fixtures of {N} × {N}'),
        ('Test LED 1-8-64', f'Test LED 1-{N}-{N * N}'),
        ('LED 2-8 grey', f'LED 2-{N} grey'), ('LED 64 red', f'LED {N * N} red'),
        ("the body's 12 spikes", "the body's 6 pointed corners"),
        ("The 12 spikes sit exactly on the body's five-fold corners", 'The 6 spikes sit exactly on the corners where 4 panels meet'),
        ('12 five-fold corners', '6 four-fold corners'), ('five-fold corners', 'four-fold corners'),
        ('30 panels', f'{NP} panels'), ('30 rhombi', f'{NP} rhombi'), ('8 x 8', f'{N} x {N}'), ('8 × 8', f'{N} × {N}'),
    ]:
        hd = hd.replace(a, b)
    H = json.loads(hd[2:-2])
    for i in H['INPUTS']:                                   # menus that list the sphere's 6 zones: this body has 4
        if i.get('TYPE') == 'long' and 'LABELS' in i:
            keep = [(v, l) for v, l in zip(i['VALUES'], i['LABELS']) if not re.fullmatch(r'Zone (\d+)', l) or int(l[5:]) <= len(geo['zones'])]
            if len(keep) != len(i['VALUES']):
                i['VALUES'] = [v for v, _ in keep]; i['LABELS'] = [l for _, l in keep]
                if i.get('DEFAULT') not in i['VALUES']:
                    i['DEFAULT'] = i['VALUES'][0]
    head = '/*' + json.dumps(H, indent=4, ensure_ascii=False) + '*/'
    return head + body


def leftovers(src):
    """Lines of a ported shader that still look like they count the sphere's panels, corners or LEDs. For review."""
    body = src[src.index('}*/') + 3:]
    for name in ['panelM', 'faceN', 'spike', 'zoneAxis', 'triAxis', 'panelOrient']:
        body = FN_RE(name).sub('', body)
    pat = re.compile(r'< ?(30|20)\b|spike\([^)]*12\.0|< 12;|1920|\buv(\.[xy])? \* 8\.0|/ 30\.0|\* 30\.0|zoneAxis\([^)]*6\.0|j < 6; j\+\+\)[^\n]*zoneAxis|five|triacont')
    return [l.strip() for l in body.split('\n') if pat.search(l)]


if __name__ == '__main__':
    g = rd12_geometry()
    print(json.dumps({k: g[k] for k in ['spikes', 'tri', 'zones', 'normals']}, indent=1))
    print(glsl_tables(g)['panelM'])
