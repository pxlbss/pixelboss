"""Set how each panel of sphere B is turned, and save it in its patch (patch_rd30-2.csv).

Stop Pixelboss first, then run from the player folder:
    .venv/bin/python -m droid.orient_b

One panel at a time: sphere A shows that panel's number bright (all other panels dim),
sphere B shows the same number on the panel at the same spot.
  Enter = try the next way round (8 in all)
  j     = B now looks exactly like A -> save, next panel
  z     = back to the previous panel
Every answer is saved at once, so you can stop and start again at any time.
"""
import csv
import json
import os
import sys
import threading
import time

import numpy as np

from . import geometry
from . import patch as patchmod
from . import tests
from .artnet import ArtNetSender

HERE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ORDERS = {'RGB': (0, 1, 2), 'GRB': (1, 0, 2), 'BRG': (2, 0, 1), 'RBG': (0, 2, 1), 'GBR': (1, 2, 0), 'BGR': (2, 1, 0)}


def read_patch(path, names):
    rows = {}
    with open(path, newline='', encoding='utf-8-sig') as f:
        for row in csv.reader(f):
            if len(row) >= 2 and row[1].strip():
                i = patchmod.panel_index(row[0], names)
                if i is not None:
                    t = int(row[2]) % 16 if len(row) > 2 and row[2].strip().isdigit() else 0
                    rows[names[i]] = [row[1].strip(), t]
    return rows


def write_patch(path, rows, done):
    with open(path, 'w', newline='', encoding='utf-8') as f:
        w = csv.writer(f)
        w.writerow(['Panel', 'Adresse', 'Drehung'])
        for n in sorted(rows, key=lambda n: (n[0], int(n[1:]))):
            w.writerow([n[0] + '_' + n[1:], rows[n][0], rows[n][1]])
    with open(path + '.done', 'w') as f:
        f.write(' '.join(sorted(done)))


def main():
    with open(os.path.join(HERE, 'config.json'), encoding='utf-8') as f:
        cfg = json.load(f)
    a, b = cfg['spheres'][0], cfg['spheres'][1]
    host_a, host_b = a.get('host', '192.168.0.50'), b.get('host', '192.168.0.50')
    off_a, off_b = int(a.get('universe_offset', 0)), int(b.get('universe_offset', 20))
    order = ORDERS.get(a.get('color_order', 'GRB'), (1, 0, 2))
    names, pos, _ = geometry.load()
    names = list(names)
    pa = os.path.join(HERE, a.get('patch', 'patch.csv'))
    pb = os.path.join(HERE, b.get('patch', 'patch_rd30-2.csv'))
    uni_a, off_a_led, _ = patchmod.load(pa, names)
    rows = read_patch(pb, names)
    done = set()
    if os.path.exists(pb + '.done'):
        done = set(open(pb + '.done').read().split())
    digits = tests.name_mask()
    universes = sorted(set(int(u) for u in uni_a[uni_a >= 0]))
    sender_a = ArtNetSender(host_a)
    sender_b = ArtNetSender(host_b) if host_b != host_a else None
    state = {'i': 0, 't': 0, 'run': True}

    def colour(i, level):
        return np.array(tests.CHAIN_COLOURS.get(names[i][0], (1, 1, 1))) * level

    def put(bufs, u, o, rgb):
        v = np.clip(rgb * 0.35 * 255, 0, 255).astype(np.uint8)
        bufs[u][o:o + 3] = bytes(int(v[order[c]]) for c in range(3))

    def frames():
        i, t = state['i'], state['t']
        fa = {u + off_a: bytearray(510) for u in universes}
        fb = {u + off_b: bytearray(510) for u in universes}
        for j in range(len(names)):                      # sphere A: all names dim, this one bright
            for k in range(digits.shape[1]):
                u = int(uni_a[j, k])
                if u < 0:
                    continue
                rgb = (np.ones(3) if digits[j, k] else colour(j, 0.25)) * (1.0 if j == i else 0.15)
                put(fa, u + off_a, int(off_a_led[j, k]), rgb)
        addr, _ = rows[names[i]]                         # sphere B: only this panel, turned by t
        u0, ch0 = patchmod.parse_start(addr)
        for k in range(digits.shape[1]):
            lin = (ch0 - 1) + 3 * patchmod.turn(k, t)
            u, o = u0 + lin // 510, lin % 510
            rgb = np.ones(3) if digits[i, k] else colour(i, 0.25)
            if k == 0:
                rgb = np.array([1.0, 0, 0])
            put(fb, u + off_b, o, rgb)
        return ({u: bytes(x) for u, x in fa.items()}, {u: bytes(x) for u, x in fb.items()})

    def loop():
        while state['run']:
            fa, fb = frames()
            if sender_b:
                sender_a.send_frame(fa)
                sender_b.send_frame(fb)
            else:
                fa = dict(fa)
                fa.update(fb)
                sender_a.send_frame(fa)
            time.sleep(0.05)

    todo = [n for n in sorted(names, key=lambda n: (n[0], int(n[1:])))]
    only = [a.upper().replace('_', '') for a in sys.argv[1:]]
    nvar = 16 if only else 8
    if only:
        todo = [n for n in todo if n in only]
        done -= set(todo)
    th = threading.Thread(target=loop, daemon=True)
    print(__doc__.split('\n\n', 1)[1])
    step = next((s for s, n in enumerate(todo) if n not in done), len(todo))
    state['i'] = names.index(todo[min(step, len(todo) - 1)])
    state['t'] = rows[todo[min(step, len(todo) - 1)]][1]
    th.start()
    time.sleep(1.5)
    print('Gesendet: %d Pakete, %d Fehler %s\n' % (sender_a.packets, sender_a.errors, sender_a.last_error))
    try:
        while step < len(todo):
            n = todo[step]
            state['i'], state['t'] = names.index(n), rows[n][1]
            while True:
                ans = input('[%2d/%d] Panel %s, Variante %d/%d - passt? [Enter=naechste, j=ja, z=zurueck] '
                            % (step + 1, len(todo), n, state['t'] + 1, nvar)).strip().lower()
                if ans.startswith('j'):
                    rows[n][1] = state['t']
                    done.add(n)
                    write_patch(pb, rows, done)
                    step += 1
                    break
                if ans.startswith('z'):
                    step = max(0, step - 1)
                    done.discard(todo[step])
                    break
                state['t'] = (state['t'] + 1) % nvar
    finally:
        state['run'] = False
        th.join(timeout=1)
        sender_a.send_frame({u + off_a: bytes(510) for u in universes})
        (sender_b or sender_a).send_frame({u + off_b: bytes(510) for u in universes})
    print('\nFertig. Drehungen in %s gespeichert. Player neu starten.' % os.path.basename(pb))


if __name__ == '__main__':
    main()
