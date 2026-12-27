#!/usr/bin/env python3
"""Pictures of the shaders for Pixelboss (Shaders > Pictures): player/web/thumbs-<body>.jpg + thumbs.json.

Runs every shader for a few seconds with its default values and the simulated beat, and keeps the frame that shows
the most. Run it after adding a shader or changing its look (needs numpy, moderngl, Pillow and OpenGL):

    python3 tools/thumbs.py

A shader without a picture shows its name only.
"""
import json
import os
import subprocess
import sys
import tempfile

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
WEB = os.path.join(ROOT, 'player', 'web')
SIZE, COLS, SS = 168, 8, 3           # pixels per picture, pictures per row, supersampling
FPS, SECONDS = 44, 9


def one_body(body):
    os.environ['DROID_BODY'] = body
    sys.path.insert(0, os.path.join(ROOT, 'player'))
    import numpy as np
    from PIL import Image, ImageDraw
    from droid import engine, geometry, render
    tmp = tempfile.mkdtemp()
    json.dump({'spheres': []}, open(os.path.join(tmp, 'c.json'), 'w'))
    e = engine.Engine(os.path.join(ROOT, 'player'), os.path.join(tmp, 'c.json'), os.path.join(tmp, 's.json'))
    e.spheres, e.senders = [], []
    e.renderer = render.Renderer()
    e.audio.set_source('sim', None)
    e._reload_shaders()
    e.warm = []
    e.state['fade'] = 0

    # the body seen from the front, a little from above
    leds, corners = geometry.flat_view()
    az, el = np.radians(20), np.radians(14)
    right = np.array([np.cos(az), np.sin(az), 0])
    look = np.array([np.sin(az) * np.cos(el), -np.cos(az) * np.cos(el), np.sin(el)])
    up = np.cross(look, right)
    mid = corners.mean(1)
    front = np.where((mid / np.linalg.norm(mid, axis=1, keepdims=True)) @ look > 0.05)[0]
    px = SIZE * SS
    k = px * 0.47 / np.linalg.norm(corners, axis=2).max()
    to = lambda p: (px / 2 + p @ right * k, px / 2 - p @ up * k)
    step = np.linalg.norm(leds[0, 1] - leds[0, 0]) * k
    r = step * 0.47

    def draw(rgb):
        im = Image.new('RGB', (px, px), (0, 0, 0))
        d = ImageDraw.Draw(im)
        for i in front:
            d.polygon([to(c) for c in corners[i]], fill=(9, 11, 9))
        for i in front:
            for p, c in zip(leds[i], rgb[i]):
                x, y = to(p)
                c = np.maximum(255 * (c / 255.0) ** 0.75, 14)          # small pictures: lift the dark parts
                d.ellipse([x - r, y - r, x + r, y + r], fill=tuple(int(v) for v in c))
        return im.resize((SIZE, SIZE), Image.LANCZOS)

    names = sorted(e.materials)
    sheet = Image.new('RGB', (SIZE * COLS, SIZE * -(-len(names) // COLS)))
    for n, name in enumerate(names):
        e.command({'cmd': 'shader', 'name': name})
        best, pick = -1.0, None
        for f in range(FPS * SECONDS):
            e._tick(1.0 / FPS)
            if f < FPS * 2:
                continue
            a = e.last_rgb[0][front].astype('f4') / 255
            v = a.max(-1)
            score = float(v.std() + 0.35 * v.mean() + 0.3 * a.std(-1).mean())
            if score > best:
                best, pick = score, e.last_rgb[0].copy()
        sheet.paste(draw(pick), (n % COLS * SIZE, n // COLS * SIZE))
        print(body, name, round(best, 2), flush=True)
    sheet.save(os.path.join(WEB, 'thumbs-%s.jpg' % body), quality=84)
    path = os.path.join(WEB, 'thumbs.json')
    idx = json.load(open(path)) if os.path.exists(path) else {}
    idx[body] = {'cols': COLS, 'names': names}
    json.dump(idx, open(path, 'w'), indent=1)


if __name__ == '__main__':
    if len(sys.argv) > 1:
        one_body(sys.argv[1])
    else:
        for b in ('droid', 'rd12'):
            subprocess.run([sys.executable, __file__, b], check=True)
