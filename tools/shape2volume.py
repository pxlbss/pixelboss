#!/usr/bin/env python3
"""Turn a 3D model (STL or OBJ) into a volume image for the Figure shader.

The model is centred, scaled to fit inside the ball and voxelised into a 64 x 64 x 64 grid
(inside = white). The grid is softened a little and saved as one 512 x 512 greyscale PNG:
64 slices of 64 x 64, tiled 8 x 8, slice 0 (the bottom) at the top left. The shader marches
rays from every LED towards the centre through this volume.

  python3 tools/shape2volume.py MODEL.stl shaders/figure/isf/figure_shape.png [--up y] [--size 0.85]

--up      the model's up axis (x, y or z; default z): it becomes the hanging point
--forward the axis the model faces (default x)
--size    radius of the model inside the ball (default 0.85; the ball is 1)
Only numpy is needed.
"""
import argparse
import struct
import zlib

import numpy as np

N = 64          # voxels per axis
TILES = 8       # 8 x 8 slices in the image


def load_stl(path):
    data = open(path, 'rb').read()
    if len(data) >= 84:
        n = struct.unpack('<I', data[80:84])[0]
        if len(data) == 84 + 50 * n:                             # binary
            rec = np.frombuffer(data[84:], dtype=np.dtype([('n', '<f4', 3), ('v', '<f4', (3, 3)), ('a', '<u2')]), count=n)
            return rec['v'].astype('f8')
    vs = [float(x) for line in data.decode('latin-1').splitlines() if line.strip().startswith('vertex')
          for x in line.split()[1:4]]
    return np.array(vs, 'f8').reshape(-1, 3, 3)


def load_obj(path):
    verts, tris = [], []
    for line in open(path, encoding='latin-1'):
        p = line.split()
        if not p:
            continue
        if p[0] == 'v':
            verts.append([float(x) for x in p[1:4]])
        elif p[0] == 'f':
            idx = [int(x.split('/')[0]) for x in p[1:]]
            idx = [i - 1 if i > 0 else len(verts) + i for i in idx]
            for k in range(1, len(idx) - 1):                     # fan-triangulate polygons
                tris.append([idx[0], idx[k], idx[k + 1]])
    v = np.array(verts, 'f8')
    return v[np.array(tris)]


def orient(tris, up, forward):
    """Rotate so that `up` becomes +z and `forward` becomes +x."""
    axes = {'x': 0, 'y': 1, 'z': 2}
    u, f = axes[up.lstrip('-')], axes[forward.lstrip('-')]
    if u == f:
        raise SystemExit('--up and --forward must differ')
    side = 3 - u - f
    out = np.stack([tris[..., f], tris[..., side], tris[..., u]], axis=-1)
    if up.startswith('-'):
        out[..., 2] *= -1
    if forward.startswith('-'):
        out[..., 0] *= -1
    if np.linalg.det(np.eye(3)[[f, side, u]]) < 0:               # keep it right-handed (not mirrored)
        out[..., 1] *= -1
    return out


def voxelise(tris, size):
    """Inside/outside per voxel by counting crossings of a ray along +z through each column."""
    lo, hi = tris.reshape(-1, 3).min(0), tris.reshape(-1, 3).max(0)
    c = (lo + hi) / 2
    tris = tris - c
    r = np.linalg.norm(tris.reshape(-1, 3), axis=1).max()        # fits inside the ball whatever the rotation
    tris = tris * (size / r)
    g = (np.arange(N) + 0.5) / N * 2 - 1                         # voxel centres, -1 .. 1
    X, Y = np.meshgrid(g, g, indexing='ij')
    px, py = X.ravel(), Y.ravel()
    count = np.zeros((len(px), N), 'i2')
    a, b, cc = tris[:, 0], tris[:, 1], tris[:, 2]
    for k in range(0, len(tris), 2000):                          # in chunks, to bound memory
        A, B, C = a[k:k + 2000], b[k:k + 2000], cc[k:k + 2000]
        d = (B[:, 1] - C[:, 1]) * (A[:, 0] - C[:, 0]) + (C[:, 0] - B[:, 0]) * (A[:, 1] - C[:, 1])
        ok = np.abs(d) > 1e-12
        A, B, C, d = A[ok], B[ok], C[ok], d[ok]
        # barycentric coordinates of every column (rows) in every triangle (columns)
        l1 = ((B[:, 1] - C[:, 1])[None] * (px[:, None] - C[:, 0][None]) + (C[:, 0] - B[:, 0])[None] * (py[:, None] - C[:, 1][None])) / d[None]
        l2 = ((C[:, 1] - A[:, 1])[None] * (px[:, None] - C[:, 0][None]) + (A[:, 0] - C[:, 0])[None] * (py[:, None] - C[:, 1][None])) / d[None]
        l3 = 1 - l1 - l2
        hit = (l1 >= 0) & (l2 >= 0) & (l3 >= 0)
        zi = l1 * A[:, 2][None] + l2 * B[:, 2][None] + l3 * C[:, 2][None]
        rows, cols = np.nonzero(hit)
        zc = zi[rows, cols]
        # every voxel above a crossing gets +1; inside = odd count
        start = np.clip(np.ceil((zc + 1) / 2 * N - 0.5).astype(int), 0, N)
        np.add.at(count, (rows[start < N], start[start < N]), 1)
    inside = (np.cumsum(count, axis=1) % 2).reshape(N, N, N).astype('f4')   # [x, y, z]
    return inside


def soften(v):
    for _ in range(2):                                           # 3 x 3 x 3 box blur, twice
        for ax in range(3):
            v = (np.roll(v, 1, ax) + v + np.roll(v, -1, ax)) / 3
    return v


def write_png(path, img):
    h, w = img.shape
    raw = b''.join(b'\x00' + img[y].tobytes() for y in range(h))
    def chunk(t, d):
        return struct.pack('>I', len(d)) + t + d + struct.pack('>I', zlib.crc32(t + d) & 0xffffffff)
    png = b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', struct.pack('>IIBBBBB', w, h, 8, 0, 0, 0, 0)) \
        + chunk(b'IDAT', zlib.compress(raw, 9)) + chunk(b'IEND', b'')
    open(path, 'wb').write(png)


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument('model')
    ap.add_argument('out')
    ap.add_argument('--up', default='z')
    ap.add_argument('--forward', default='x')
    ap.add_argument('--size', type=float, default=0.85)
    a = ap.parse_args()
    tris = load_stl(a.model) if a.model.lower().endswith('.stl') else load_obj(a.model)
    tris = orient(tris, a.up, a.forward)
    vol = soften(voxelise(tris, a.size))
    img = np.zeros((N * TILES, N * TILES), 'u1')
    for z in range(N):
        ty, tx = divmod(z, TILES)
        img[ty * N:(ty + 1) * N, tx * N:(tx + 1) * N] = np.clip(vol[:, :, z].T * 255 + 0.5, 0, 255).astype('u1')   # rows = y
    write_png(a.out, img)
    print('%s: %d triangles -> %s (%.0f%% of the volume inside)' % (a.model, len(tris), a.out, 100 * (vol > 0.5).mean()))


if __name__ == '__main__':
    main()
