"""Map sphere B panel by panel and write its patch (default patch_rd30-2.csv).

Stop Pixelboss first, then run from the player folder:
    .venv/bin/python -m droid.map_b

Sphere A shows on every panel its chain LETTER, then its NUMBER (alternating).
Sphere B lights ONE panel white (its LED 1 red). Look at the same spot on
sphere A and type the name you see there, e.g. c3. Then the next B panel.
  -   = nothing lit on B / can't tell (skip)
  z   = go back one step
At the end the script writes the patch of sphere B and points sphere B at it in config.json.
"""
import csv
import json
import os
import re
import threading
import time

import numpy as np

from . import geometry
from . import patch as patchmod
from . import tests
from .artnet import ArtNetSender

HERE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ORDERS = {'RGB': (0, 1, 2), 'GRB': (1, 0, 2), 'BRG': (2, 0, 1), 'RBG': (0, 2, 1), 'GBR': (1, 2, 0), 'BGR': (2, 1, 0)}


def main():
    cfg_path = os.path.join(HERE, 'config.json')
    with open(cfg_path, encoding='utf-8') as f:
        cfg = json.load(f)
    spheres = cfg.get('spheres') or [{}]
    a = spheres[0]
    b = spheres[1] if len(spheres) > 1 else dict(a, universe_offset=20)
    host_a, host_b = a.get('host', '192.168.0.50'), b.get('host', a.get('host', '192.168.0.50'))
    off_a, off_b = int(a.get('universe_offset', 0)), int(b.get('universe_offset', 20))
    order = ORDERS.get(a.get('color_order', 'GRB'), (1, 0, 2))
    names, pos, _ = geometry.load()
    names = list(names)
    patch_path = os.path.join(HERE, a.get('patch', 'patch.csv'))
    uni, off, _ = patchmod.load(patch_path, names)
    addr = {}
    with open(patch_path, newline='', encoding='utf-8-sig') as f:
        for row in csv.reader(f):
            if len(row) >= 2 and row[1].strip():
                i = patchmod.panel_index(row[0], names)
                if i is not None:
                    addr[names[i]] = row[1].strip()
    universes = sorted(set(int(u) for u in uni[uni >= 0]))
    names_rgb, _ = tests.pattern('names', 0.0, pos, names)
    digit_mask = tests.name_mask().copy()
    # same placement, but the chain letter instead of the number
    LETTERS = {'A': ['01110', '10001', '10001', '11111', '10001', '10001', '10001'],
               'B': ['11110', '10001', '10001', '11110', '10001', '10001', '11110'],
               'C': ['01110', '10001', '10000', '10000', '10000', '10001', '01110'],
               'D': ['11100', '10010', '10001', '10001', '10001', '10010', '11100']}
    real_load, real_digits = tests.geometry.load, dict(tests.DIGITS)
    try:
        tests.DIGITS.update(LETTERS)
        tests.geometry.load = lambda: (['X' + n[0] for n in names],) + tuple(real_load()[1:])
        tests._name_mask = None
        letter_mask = tests.name_mask().copy()
    finally:
        tests.geometry.load = real_load
        tests.DIGITS.clear()
        tests.DIGITS.update(real_digits)
        tests._name_mask = None

    def show(mask):
        rgb = np.zeros_like(names_rgb)
        for i, n in enumerate(names):
            rgb[i] = np.array(tests.CHAIN_COLOURS.get(n[0], (1, 1, 1))) * 0.15
            rgb[i][mask[i]] = 1.0
        return rgb

    def pack(rgb, shift):
        bufs = {u + shift: bytearray(510) for u in universes}
        v = np.clip(rgb * 0.35 * 255, 0, 255).astype(np.uint8)
        for i in range(len(names)):
            for k in range(uni.shape[1]):
                u, o = int(uni[i, k]), int(off[i, k])
                if u >= 0:
                    bufs[u + shift][o:o + 3] = bytes(int(v[i, k, order[c]]) for c in range(3))
        return {u: bytes(x) for u, x in bufs.items()}

    frames_a = [pack(show(letter_mask), off_a), pack(show(digit_mask), off_a)]
    state = {'b': None, 'run': True}

    def frame_b():
        rgb = np.zeros_like(names_rgb)
        if state['b'] is not None:
            rgb[state['b']] = 1.0
            rgb[state['b'], 0] = (1, 0, 0)
        return pack(rgb, off_b)

    sa = ArtNetSender(host_a)
    sb = ArtNetSender(host_b) if host_b != host_a else None

    def loop():
        while state['run']:
            frame_a = frames_a[int(time.time() / 1.2) % 2]     # letter, then number
            fb = frame_b()
            if sb:
                sa.send_frame(frame_a)
                sb.send_frame(fb)
            else:
                f = dict(frame_a)
                f.update(fb)
                sa.send_frame(f)
            time.sleep(0.05)

    th = threading.Thread(target=loop, daemon=True)
    th.start()
    print(__doc__.split('\n\n', 1)[1])
    print('Ziel: Ball A %s (+%d), Ball B %s (+%d)' % (host_a, off_a, host_b, off_b))
    time.sleep(2)
    for nm, s in (('A', sa), ('B', sb)):
        if s:
            print('Ball %s: %d Pakete gesendet, %d Fehler %s' % (nm, s.packets, s.errors, s.last_error))
    walk = list(tests.WALK_ORDER)
    found = {}                      # B data panel -> name seen on A at that spot
    step = 0
    try:
        while step < len(walk):
            i = walk[step]
            state['b'] = i
            ans = input('[%2d/%d] Ball B leuchtet weiss. Was steht auf Ball A an derselben Stelle? ' % (step + 1, len(walk))).strip().upper()
            if ans == 'Z':
                step = max(0, step - 1)
                found.pop(names[walk[step]], None)
                continue
            if ans in ('-', ''):
                step += 1
                continue
            m = re.match(r'([A-D])\s*[_ ]?\s*(\d+)$', ans)
            if not m or (m.group(1) + m.group(2)) not in names:
                print('   ? Bitte so eingeben: a1 ... d7  (oder - / z)')
                continue
            seen = m.group(1) + m.group(2)
            dup = [k for k, v in found.items() if v == seen]
            if dup:
                print('   Achtung: %s wurde schon bei Schritt fuer %s angegeben.' % (seen, dup[0]))
            found[names[i]] = seen
            step += 1
    finally:
        state['run'] = False
        th.join(timeout=1)
        blank = {u + off_a: bytes(510) for u in universes}
        sa.send_frame(blank)
        (sb or sa).send_frame({u + off_b: bytes(510) for u in universes})

    # B's physical spot "seen" is driven by data panel "data": send seen's content to data's address
    out_name = b.get('patch') if b.get('patch') not in (None, a.get('patch', 'patch.csv')) else 'patch_rd30-2.csv'
    out_path = os.path.join(HERE, out_name)
    with open(out_path, 'w', newline='', encoding='utf-8') as f:
        w = csv.writer(f)
        w.writerow(['Panel', 'Adresse'])
        for data, seen in sorted(found.items(), key=lambda kv: kv[1]):
            w.writerow([seen[0] + '_' + seen[1:], addr[data]])
    missing = [n for n in names if n not in found.values()]
    print('\n%s geschrieben' % out_name + ' (%d von %d Panels).' % (len(found), len(names)))
    if missing:
        print('Nicht zugeordnet (bleiben auf B dunkel): ' + ', '.join(missing))
    if len(spheres) > 1:
        spheres[1]['patch'] = out_name
        with open(cfg_path, 'w', encoding='utf-8') as f:
            json.dump(cfg, f, indent=2)
        print('Kugel B nutzt jetzt %s. Player neu starten.' % out_name)
    else:
        print('Im Player erst "+ Second sphere" anlegen, dann dieses Skript noch einmal laufen lassen.')
    print('\nZuordnung (Daten-Panel -> Stelle):')
    print(', '.join('%s->%s' % kv for kv in sorted(found.items())))


if __name__ == '__main__':
    main()
