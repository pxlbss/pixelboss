"""Reads the universe patch (patch.csv, same format as the
"Droid 30 Adressierung" sheet) and builds the DMX address of every LED.

Accepted address formats per panel:
    10|1-192            universe 10, channels 1..192
    10-385 to 11-66     starts in universe 10 at channel 385, runs on into 11
Panel names like A_1, A1, "D 1" are all accepted.
"""
import csv
import re
import numpy as np

from .geometry import NP, NK, GRID, cell


def turn(k, t):
    """LED k of the content -> LED of the physical panel, for orientation t:
    0-3 = turned by t x 90 degrees, 4-7 = mirrored, then turned;
    8-15 = the same for a panel whose rows all run the same way (not zigzag)."""
    c, r = cell(k)
    zig = t < 8
    t %= 8
    if t >= 4:
        c = GRID - 1 - c
    for _ in range(t % 4):
        c, r = GRID - 1 - r, c
    return r * GRID + (c if (r % 2 == 0 or not zig) else GRID - 1 - c)


def panel_index(name, names):
    m = re.match(r'\s*([A-Da-d])\s*[_ \-]?\s*(\d+)\s*$', name or '')
    if not m:
        return None
    key = m.group(1).upper() + str(int(m.group(2)))
    return names.index(key) if key in names else None


def parse_start(addr):
    addr = addr.strip()
    m = re.match(r'(\d+)\s*\|\s*(\d+)\s*-\s*(\d+)$', addr)
    if m:
        return int(m.group(1)), int(m.group(2))
    m = re.match(r'(\d+)\s*-\s*(\d+)\s*to\s*(\d+)\s*-\s*(\d+)$', addr, re.I)
    if m:
        return int(m.group(1)), int(m.group(2))
    raise ValueError('cannot read address "%s"' % addr)


def load(path, names, channels_per_universe=510):
    """Returns (universe, offset) arrays of shape (30, 64): offset is the
    0-based channel of the LED's first colour byte inside the universe."""
    uni = np.full((NP, NK), -1, dtype=np.int32)
    off = np.full((NP, NK), -1, dtype=np.int32)
    seen = []
    with open(path, newline='', encoding='utf-8-sig') as f:
        for row in csv.reader(f):
            if len(row) < 2 or not row[0].strip() or not row[1].strip():
                continue
            pi = panel_index(row[0], names)
            if pi is None:
                continue                     # header or unknown row
            u0, ch0 = parse_start(row[1])
            t = int(row[2]) % 16 if len(row) > 2 and row[2].strip().isdigit() else 0   # optional: orientation
            for k in range(NK):
                lin = (ch0 - 1) + 3 * turn(k, t)   # pixels never straddle a universe (510 = 170 x 3)
                uni[pi, k] = u0 + lin // channels_per_universe
                off[pi, k] = lin % channels_per_universe
            seen.append(names[pi])
    missing = [n for i, n in enumerate(names) if uni[i, 0] < 0]
    return uni, off, missing


def check(uni, off, names):
    """Overlaps between panels; returns list of warning strings."""
    warn, used = [], {}
    for i in range(NP):
        for k in range(NK):
            if uni[i, k] < 0:
                continue
            key = (int(uni[i, k]), int(off[i, k]))
            if key in used:
                warn.append('%s LED %d overlaps %s' % (names[i], k + 1, used[key]))
            used[key] = '%s LED %d' % (names[i], k + 1)
    return warn
