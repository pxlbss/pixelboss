#!/usr/bin/env python3
"""The 3D models of the Figure shader, all in one image: shaders/figure/isf/figure_models.png.
Run from the repository root:  python3 tools/make_figure_models.py     (only numpy is needed)

The models are made of simple bodies (signed distances); the elephant is a volume image from tools/shape2volume.py.
Image: 4 x 2 tiles of 512 x 512, one per model, in the order of MODELS. A tile holds 64 slices of 64 x 64, tiled 8 x 8,
slice 0 (the bottom) at the top left. x = the way the model faces, z = up, everything within a ball of radius 0.9.
A channel is a distance d to a surface, stored as 0.5 - d / (2 * REACH), so more than 0.5 = inside:
  red = the model at rest,  blue = the model on a kick (jaw open, spikes out ..; the shader blends between the two),
  green = the parts that glow (eyes, visor, tips): what lies on the surface inside this body glows
To add your own model: tools/shape2volume.py MODEL.stl tools/models/NAME.png, then a line like the elephant's.
"""
import os
import struct
import sys
import zlib

import numpy as np

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
N, TILES, REACH = 64, 8, 0.5
g = (np.arange(N) + 0.5) / N * 2 - 1
P = np.stack(np.meshgrid(g, g, g, indexing='ij'), -1)           # [x, y, z]
AY = P * [1, 0, 1] + np.abs(P) * [0, 1, 0]                      # left and right are the same


def ln(v):
    return np.sqrt((v * v).sum(-1))


def ell(p, c, r):
    q = p - np.array(c, 'f8')
    r = np.array(r, 'f8')
    k0, k1 = ln(q / r), ln(q / (r * r))
    return np.where(k1 > 1e-6, k0 * (k0 - 1) / np.maximum(k1, 1e-6), -r.min())


def box(p, c, h, r):
    q = np.abs(p - np.array(c, 'f8')) - (np.array(h, 'f8') - r)
    return ln(np.maximum(q, 0)) + np.minimum(q.max(-1), 0) - r


def cap(p, a, b, ra, rb=None):
    a, b = np.array(a, 'f8'), np.array(b, 'f8')
    t = np.clip(((p - a) @ (b - a)) / ((b - a) @ (b - a)), 0, 1)
    return ln(p - a - t[..., None] * (b - a)) - (ra + ((ra if rb is None else rb) - ra) * t)


def add(a, b, k=0.05):                                          # joined smoothly
    h = np.clip(0.5 + 0.5 * (b - a) / k, 0, 1)
    return b + (a - b) * h - k * h * (1 - h)


def cut(a, b, k=0.04):
    return -add(-a, b, k)


def about_y(p, c, deg):                                         # turned round a hinge from left to right
    a, c = np.radians(deg), np.array(c, 'f8')
    q = p - c
    return np.stack([np.cos(a) * q[..., 0] - np.sin(a) * q[..., 2], q[..., 1], np.sin(a) * q[..., 0] + np.cos(a) * q[..., 2]], -1) + c


def about_x(p, c, deg):
    a, c = np.radians(deg), np.array(c, 'f8')
    q = p - c
    return np.stack([q[..., 0], np.cos(a) * q[..., 1] - np.sin(a) * q[..., 2], np.sin(a) * q[..., 1] + np.cos(a) * q[..., 2]], -1) + c


def skull():
    head = ell(P, (-0.10, 0, 0.30), (0.54, 0.48, 0.37))
    head = add(head, box(AY, (0.16, 0, -0.12), (0.32, 0.31, 0.28), 0.12), 0.12)
    head = add(head, ell(AY, (0.26, 0.36, -0.10), (0.20, 0.11, 0.10)), 0.07)            # cheekbones
    head = cut(head, ell(AY, (0.12, 0.56, 0.00), (0.24, 0.13, 0.20)), 0.08)             # temples
    eyes = ell(about_x(AY, (0.42, 0.215, 0.07), -14), (0.42, 0.215, 0.07), (0.34, 0.175, 0.185))
    nose = add(cap(AY, (0.45, 0.05, -0.17), (0.45, 0.0, -0.05), 0.07, 0.035), cap(AY, (0.35, 0.05, -0.17), (0.35, 0, -0.05), 0.07, 0.035), 0.03)
    head = cut(cut(head, eyes), nose, 0.02)

    def jaw(deg):
        q = about_y(AY, (-0.12, 0, -0.18), deg)
        j = box(q, (0.20, 0, -0.56), (0.25, 0.235, 0.115), 0.09)
        return add(j, cap(q, (-0.12, 0.26, -0.18), (0.02, 0.23, -0.52), 0.07), 0.08)
    mouth = box(P, (0.16, 0, -0.44), (0.22, 0.17, 0.14), 0.06)
    glow = np.minimum(ell(AY, (0.08, 0.215, 0.07), (0.12, 0.075, 0.075)), mouth)
    return np.minimum(head, jaw(0)), np.minimum(head, jaw(-27)), glow


def alien():
    def body(k):
        h = add(ell(P, (-0.06, 0, 0.32 + 0.02 * k), (0.52 + 0.05 * k, 0.52 + 0.08 * k, 0.42 + 0.07 * k)), ell(P, (0.16, 0, -0.26), (0.27, 0.20, 0.42)), 0.20)
        h = add(h, cap(P, (-0.08, 0, -0.45), (-0.12, 0, -0.74), 0.08, 0.13), 0.08)
        q = about_x(AY, (0.36, 0.25, 0.10), 38)
        return h, ell(q, (0.32, 0.25, 0.10), (0.27 + 0.03 * k, 0.29 + 0.03 * k, 0.19 + 0.04 * k))
    a, ea = body(0)
    b, eb = body(1)
    mouth = cap(AY, (0.42, 0, -0.42), (0.40, 0.08, -0.42), 0.028)
    return cut(add(a, ea, 0.03), mouth, 0.02), cut(add(b, eb, 0.03), mouth, 0.02), ea - 0.05


def astronaut():
    helmet = ell(P, (0.0, 0, 0.50), (0.31, 0.31, 0.30))
    visor = ell(P, (0.17, 0, 0.50), (0.19, 0.235, 0.185))
    d = add(box(P, (0, 0, 0.0), (0.20, 0.27, 0.28), 0.13), helmet, 0.03)
    d = np.minimum(add(d, visor, 0.02), box(P, (-0.29, 0, 0.08), (0.13, 0.25, 0.30), 0.07))
    lamps = np.minimum(ell(AY, (-0.40, 0.12, -0.18), (0.10, 0.085, 0.085)), box(P, (0.2, 0, 0.03), (0.06, 0.11, 0.06), 0.02))

    def limbs(up):
        arm = add(cap(AY, (0, 0.27, 0.17), (0.02, 0.52, 0.33 if up else 0.0), 0.10), cap(AY, (0.02, 0.52, 0.33 if up else 0.0), (0.10, 0.50 if up else 0.66, 0.66 if up else -0.26), 0.10), 0.04)
        leg = add(cap(AY, (0, 0.15, -0.24), (0.06 if up else 0.0, 0.30 if up else 0.20, -0.50), 0.12), cap(AY, (0.06 if up else 0.0, 0.30 if up else 0.20, -0.50), (0.0, 0.42 if up else 0.24, -0.74), 0.12), 0.04)
        return add(d, np.minimum(arm, leg), 0.04)
    return limbs(False), limbs(True), np.minimum(visor - 0.015, lamps)


def knot():
    u = np.linspace(0, 2 * np.pi, 480, endpoint=False)
    r = 0.47 + 0.22 * np.cos(3 * u)
    c = np.stack([0.24 * np.sin(3 * u), r * np.cos(2 * u), r * np.sin(2 * u)], -1)        # a trefoil that faces the viewer
    d, w = np.full(N ** 3, 9.0), np.zeros(N ** 3)
    q = P.reshape(-1, 3)
    for i in range(0, 480, 40):
        e = np.sqrt(((q[:, None] - c[None, i:i + 40]) ** 2).sum(-1))
        k = e.argmin(1)
        m = e[np.arange(len(q)), k]
        w = np.where(m < d, u[i + k], w)
        d = np.minimum(d, m)
    d, w = d.reshape(N, N, N), w.reshape(N, N, N)
    return d - 0.105, d - 0.17, np.maximum(-np.cos(6 * w) * 0.12 + 0.05, d - 0.3)


def star():
    f = (1 + 5 ** 0.5) / 2
    ax = np.array([(0, a, b * f) for a in (1, -1) for b in (1, -1)] + [(a, b * f, 0) for a in (1, -1) for b in (1, -1)] + [(b * f, 0, a) for a in (1, -1) for b in (1, -1)], 'f8')
    ax /= ln(ax)[:, None]

    def body(L, w):
        d = ln(P) - 0.33
        for a in ax:
            d = add(d, cap(P, a * 0.2, a * L, w, 0.035), 0.05)
        return d
    return body(0.50, 0.16), body(0.86, 0.15), 0.52 - ln(P)


def edt(solid):
    """Distance of every voxel to the nearest one that is set, in voxels."""
    d = np.where(solid, 0.0, 1e6)
    i = np.arange(N)
    sq = (i[:, None] - i[None]) ** 2.0
    for ax in range(3):
        m = np.moveaxis(d, ax, -1)
        d = np.moveaxis((m[..., None, :] + sq).min(-1), -1, ax)
    return np.sqrt(d)


def volume(path):
    """A volume image from tools/shape2volume.py -> distances."""
    sys.path.insert(0, os.path.join(ROOT, 'player'))
    from droid.render import read_png
    img = read_png(path)[..., 0]
    v = np.stack([img[(z // TILES) * N:(z // TILES + 1) * N, (z % TILES) * N:(z % TILES + 1) * N].T for z in range(N)], -1)
    d = (edt(v > 0.5) - edt(v <= 0.5)) * 2 / N
    for ax in range(3):
        d = (np.roll(d, 1, ax) + 2 * d + np.roll(d, -1, ax)) / 4
    return d


def elephant():
    d = volume(os.path.join(ROOT, 'tools/models/elephant.png'))
    i = np.arange(N)
    wide = np.clip(np.round((i - 31.5) / 1.12 + 31.5), 0, 63).astype(int)                 # on a kick it squashes: wide and low
    low = np.clip(np.round((i - 31.5) / 0.82 + 31.5), 0, 63).astype(int)
    return d, d[wide][:, wide][:, :, low], np.full_like(d, 9.0)


MODELS = [skull, alien, astronaut, knot, star, elephant]


def write_png(path, img):
    h, w, _ = img.shape
    rows = img.reshape(h, -1)
    up = np.vstack([rows[:1], (rows[1:].astype('i2') - rows[:-1]).astype('u1')])
    raw = b''.join(b'\x02' + r.tobytes() for r in up)

    def chunk(t, d):
        return struct.pack('>I', len(d)) + t + d + struct.pack('>I', zlib.crc32(t + d) & 0xffffffff)
    with open(path, 'wb') as fh:
        fh.write(b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', struct.pack('>IIBBBBB', w, h, 8, 2, 0, 0, 0)) + chunk(b'IDAT', zlib.compress(raw, 9)) + chunk(b'IEND', b''))


if __name__ == '__main__':
    out = np.zeros((1024, 2048, 3), 'u1')
    for m, fn in enumerate(MODELS):
        rest, kick, glow = fn()
        r = max(ln(P)[rest < 0].max(), ln(P)[kick < 0].max())
        assert r < 0.97, (fn.__name__, r)
        for ch, d in enumerate((rest, glow, kick)):
            v = np.clip((0.5 - d / (2 * REACH)) * 255 + 0.5, 0, 255).astype('u1')
            for z in range(N):
                y, x = (m // 4) * 512 + (z // TILES) * N, (m % 4) * 512 + (z % TILES) * N
                out[y:y + N, x:x + N, ch] = v[:, :, z].T
        print('%-10s radius %.2f' % (fn.__name__, r))
    p = os.path.join(ROOT, 'shaders/figure/isf/figure_models.png')
    write_png(p, out)
    print(os.path.relpath(p, ROOT), os.path.getsize(p) // 1024, 'KB')
