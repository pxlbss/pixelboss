"""Snake on the sphere: 2 players, steered from their phones.

The 1920 LEDs form one closed quad grid without walls: inside a panel every LED has
its 4 grid neighbours, at a panel edge the neighbour is the LED across the edge on
the next panel. "Straight on" is purely topological (the neighbour opposite to the
one you came from), so a snake runs naturally over edges and around the corners
where 3 or 5 panels meet. Left / right are relative to the snake's own heading.
"""
import copy
import json
import os
import random
import time

import numpy as np

from .geometry import NP, NK, GRID, frames, cell as grid_cell

DEFAULT_SETTINGS = {
    'div': 2,              # steps per beat: 1 = 1/4, 2 = 1/8, 4 = 1/16
    'rounds': 3,           # rounds to win a match
    'food': 6,             # pieces of food on the sphere at once
    'start_len': 5,
    'grow': 2,             # cells gained per food
    'colors': ['#00e5ff', '#ff2bd6'],
}
FOOD_COLOR = np.array([1.0, 0.72, 0.18])
SEEN_TIMEOUT = 8.0         # a phone that stopped polling this long frees its slot (lobby only)


def _hex(h):
    h = h.lstrip('#')
    return np.array([int(h[i:i + 2], 16) / 255.0 for i in (0, 2, 4)])


def build_graph(pos):
    """(number of LEDs, 4) neighbour table. Column pairs (0,1) and (2,3) are opposite directions."""
    P = frames()
    cell = {}
    for k in range(NK):                       # serpentine wiring -> grid position (iu, iv)
        cell[k] = grid_cell(k)
    inv = {v: k for k, v in cell.items()}
    flat = np.zeros((NP * NK, 3))
    for i in range(NP):
        for k in range(NK):
            iu, iv = cell[k]
            flat[i * NK + k] = P[i][0] + P[i][1] * (iu + .5) / GRID + P[i][2] * (iv + .5) / GRID
    nb = np.full((NP * NK, 4), -1, np.int32)
    for i in range(NP):
        for k in range(NK):
            iu, iv = cell[k]
            for d, (du, dv) in enumerate([(1, 0), (-1, 0), (0, 1), (0, -1)]):
                ju, jv = iu + du, iv + dv
                if 0 <= ju < GRID and 0 <= jv < GRID:
                    nb[i * NK + k, d] = i * NK + inv[(ju, jv)]
                else:                          # across the edge: nearest LED on another panel
                    vp = P[i][0] + P[i][1] * (ju + .5) / GRID + P[i][2] * (jv + .5) / GRID
                    dd = np.linalg.norm(flat - vp, axis=1)
                    dd[i * NK:(i + 1) * NK] = 1e9
                    nb[i * NK + k, d] = int(dd.argmin())
    bad = sum(1 for a in range(len(nb)) for b in nb[a] if a not in nb[b])
    if bad:
        print('snake: neighbour graph has %d one-way links' % bad, flush=True)
    return nb


class Snake:
    def __init__(self, pos, settings=None):
        self.pos = pos.reshape(-1, 3).astype(np.float64)
        self.N = len(self.pos)
        self.nb = build_graph(pos)
        self.spacing = float(np.median(np.linalg.norm(self.pos[self.nb[:, 0]] - self.pos, axis=1)))
        self.settings = copy.deepcopy(DEFAULT_SETTINGS)
        if settings:
            self.settings.update(settings)
        self.players = [self._empty_player() for _ in range(2)]
        self.phase = 'lobby'          # lobby, countdown, play, round_over, match_over
        self.phase_t = 0.0            # seconds in this phase
        self.acc = 0.0                # step accumulator
        self.beat = 0.0
        self.food = []
        self.winner = None            # player index, 'draw' or None
        self.round_no = 0
        self.lock = None              # the engine's lock guards us

    # ---------- players ----------
    def _empty_player(self):
        return {'token': None, 'seen': 0.0, 'score': 0, 'body': [], 'alive': False,
                'grow': 0, 'turns': [], 'eaten': 0, 'deaths': 0, 'best': 0}

    def joined(self):
        return [i for i, p in enumerate(self.players) if p['token']]

    def join(self, slot, token, force=False):
        p = self.players[slot]
        now = time.perf_counter()
        if p['token'] and p['token'] != token and now - p['seen'] < SEEN_TIMEOUT and not force:
            return False
        if p['token'] != token:
            self.players[slot] = self._empty_player()
            p = self.players[slot]
            p['token'] = token
            if self.phase in ('play', 'countdown'):        # joining mid-round: in from the next round
                p['alive'] = False
        for j, q in enumerate(self.players):            # one phone, one snake
            if j != slot and q['token'] == token:
                self.players[j] = self._empty_player()
        p['seen'] = now
        return True

    def leave(self, token):
        for i, p in enumerate(self.players):
            if p['token'] == token:
                self.players[i] = self._empty_player()
        if not self.joined() and self.phase != 'lobby':
            self.stop()

    def seen(self, slot, token):
        p = self.players[slot]
        if p['token'] == token:
            p['seen'] = time.perf_counter()
            return True
        return False

    def slot_of(self, token):
        for i, p in enumerate(self.players):
            if token and p['token'] == token:
                return i
        return None

    def turn(self, slot, token, d):
        p = self.players[slot]
        if p['token'] != token or d not in ('L', 'R'):
            return
        p['seen'] = time.perf_counter()
        if len(p['turns']) < 3:                          # quick double tap = U-turn over 2 steps
            p['turns'].append(d)

    # ---------- match flow ----------
    def start(self):
        if not self.joined():
            return False
        if self.phase in ('lobby', 'match_over'):
            for p in self.players:
                p['score'] = 0
            self.round_no = 0
        self._new_round()
        return True

    def stop(self):
        self.phase, self.phase_t, self.winner = 'lobby', 0.0, None
        for p in self.players:
            p['body'], p['alive'], p['turns'] = [], False, []
        self.food = []

    def _set_phase(self, ph):
        self.phase, self.phase_t = ph, 0.0

    def _straight(self, a, b):
        """Coming from a into b: the cell straight on."""
        row = self.nb[b]
        i = int(np.where(row == a)[0][0])
        return int(row[i ^ 1])

    def _turned(self, a, b, d):
        row = self.nb[b]
        i = int(np.where(row == a)[0][0])
        side = [int(row[j]) for j in range(4) if j // 2 != i // 2]
        n = self.pos[b]
        f = self.pos[int(row[i ^ 1])] - self.pos[a]
        left = np.cross(n, f)
        s = [float(np.dot(self.pos[c] - self.pos[b], left)) for c in side]
        lft, rgt = (side[0], side[1]) if s[0] > s[1] else (side[1], side[0])
        return lft if d == 'L' else rgt

    def _spawn_body(self, head, length, avoid):
        for d in random.sample(range(4), 4):
            body = [head, int(self.nb[head][d])]
            ok = True
            while len(body) < length:
                body.append(self._straight(body[-2], body[-1]))
            if len(set(body)) < length or any(c in avoid for c in body):
                ok = False
            if ok:
                return body                  # body[0] = head; heading = body[1] -> body[0]
        return None

    def _new_round(self):
        self.round_no += 1
        self.winner = None
        self.food = []
        L = int(self.settings['start_len'])
        z = self.pos[:, 2]
        active = self.joined()
        taken = set()
        heads = []
        for attempt in range(200):
            taken, heads = set(), []
            cand = np.where(np.abs(z) < 0.35)[0]
            h0 = int(random.choice(cand))
            ok = True
            for k, slot in enumerate(active):
                if k == 0:
                    h = h0
                else:                                       # the other player: opposite side of the sphere
                    h = int(np.argmin(np.linalg.norm(self.pos + self.pos[h0], axis=1)))
                b = self._spawn_body(h, L, taken)
                if b is None:
                    ok = False
                    break
                taken.update(b)
                heads.append((slot, b))
            if ok:
                break
        for p in self.players:
            p['body'], p['alive'], p['turns'], p['grow'] = [], False, [], 0
        for slot, b in heads:
            p = self.players[slot]
            p['body'], p['alive'], p['eaten'] = b, True, 0
        for _ in range(int(self.settings['food'])):
            self._spawn_food()
        self.acc = 0.0
        self._set_phase('countdown')

    def _occupied(self):
        occ = set()
        for p in self.players:
            occ.update(p['body'])
        return occ

    def _spawn_food(self):
        occ = self._occupied()
        heads = [self.pos[p['body'][0]] for p in self.players if p['alive'] and p['body']]
        others = [self.pos[f] for f in self.food]
        for tries in range(300):
            c = random.randrange(self.N)
            if c in occ or c in self.food:
                continue
            q = self.pos[c]
            near = 5.0 if tries < 150 else 2.0
            if any(np.linalg.norm(q - h) < near * self.spacing for h in heads):
                continue
            if any(np.linalg.norm(q - o) < 4.0 * self.spacing for o in others) and tries < 200:
                continue
            self.food.append(c)
            return

    def _step(self):
        alive = [i for i, p in enumerate(self.players) if p['alive']]
        new = {}
        for i in alive:
            p = self.players[i]
            a, b = p['body'][1], p['body'][0]
            d = p['turns'].pop(0) if p['turns'] else None
            new[i] = self._turned(a, b, d) if d else self._straight(a, b)
        # cells that are still occupied after this step (tails that move away are free)
        occ = set()
        for i, p in enumerate(self.players):
            body = p['body']
            if not body:
                continue
            moving = p['alive'] and p['grow'] == 0
            occ.update(body[:-1] if moving else body)
        dead = set()
        for i in alive:
            if new[i] in occ:
                dead.add(i)
        hs = [new[i] for i in alive]
        for i in alive:
            if hs.count(new[i]) > 1:
                dead.add(i)
        for i in alive:
            p = self.players[i]
            if i in dead:
                p['alive'] = False
                p['deaths'] += 1
                continue
            p['body'].insert(0, new[i])
            if p['grow'] > 0:
                p['grow'] -= 1
            else:
                p['body'].pop()
            if new[i] in self.food:
                self.food.remove(new[i])
                p['grow'] += int(self.settings['grow'])
                p['eaten'] += 1
                self._spawn_food()
            p['best'] = max(p['best'], len(p['body']))
        if dead:
            self._end_round(alive, dead)

    def _end_round(self, alive, dead):
        still = [i for i in alive if i not in dead]
        if len(self.joined()) <= 1:                         # solo: the round ends when you crash
            self.winner = None
        elif not still:
            self.winner = 'draw'
        elif len(still) == 1:
            self.winner = still[0]
            self.players[still[0]]['score'] += 1
        else:
            return
        if isinstance(self.winner, int) and self.players[self.winner]['score'] >= int(self.settings['rounds']):
            self._set_phase('match_over')
        else:
            self._set_phase('round_over')

    # ---------- per frame ----------
    def update(self, dt, bpm):
        self.phase_t += dt
        self.beat += dt * bpm / 60.0
        now = time.perf_counter()
        if self.phase == 'lobby':                           # free slots of phones that went away
            for i, p in enumerate(self.players):
                if p['token'] and not p['token'].startswith('local-') and now - p['seen'] > SEEN_TIMEOUT:
                    self.players[i] = self._empty_player()
        elif self.phase == 'countdown':
            if self.phase_t >= 3.0:
                self._set_phase('play')
                self.acc = 0.0
                for p in self.players:
                    p['turns'] = []
        elif self.phase == 'play':
            self.acc += dt * bpm / 60.0 * float(self.settings['div'])
            n = 0
            while self.acc >= 1.0 and self.phase == 'play' and n < 4:
                self.acc -= 1.0
                n += 1
                self._step()
        elif self.phase == 'round_over':
            if self.phase_t >= 3.5:
                if self.joined():
                    self._new_round()
                else:
                    self.stop()

    def render(self):
        rgb = np.zeros((self.N, 3), np.float32)
        t = self.phase_t
        bp = self.beat % 1.0
        pulse = 0.55 + 0.45 * np.cos(bp * 2 * np.pi)
        cols = [_hex(c) for c in self.settings['colors']]

        if self.phase == 'lobby':
            # attract: every joined player breathes on their half of the sphere, the rest glitters
            x = self.pos[:, 0]
            br = 0.10 + 0.08 * np.sin(t * 2.0)
            for i in self.joined():
                side = (x >= 0) if i == 0 else (x < 0)
                rgb[side] += cols[i] * br
            rnd = np.random.random(self.N) < 0.004
            rgb[rnd] += FOOD_COLOR * 0.6
            return rgb.reshape(NP, NK, 3)

        for f in self.food:                                  # food: blinking on the beat, small halo
            rgb[f] = np.maximum(rgb[f], FOOD_COLOR * (0.45 + 0.55 * pulse))
            for c in self.nb[f]:
                rgb[c] = np.maximum(rgb[c], FOOD_COLOR * 0.10 * pulse)

        for i, p in enumerate(self.players):
            body = p['body']
            if not body:
                continue
            col = cols[i]
            L = len(body)
            dim = 1.0
            if not p['alive'] and self.phase in ('round_over', 'match_over'):
                dim = (0.6 if int(t * 8) % 2 else 0.15) if t < 1.2 else max(0.0, 0.3 - (t - 1.2) * 0.2)
            for j, c in enumerate(body[1:], 1):              # tail fades out
                rgb[c] = col * (1.0 - 0.8 * j / max(L, 2)) * dim
            head = body[0]
            hc = col * 0.6 + 0.4
            if self.phase == 'countdown':                    # blink the heads so you find yours
                hc = hc * (1.0 if int(t * 4) % 2 == 0 else 0.25)
            rgb[head] = hc * dim
            if p['alive']:
                for c in self.nb[head]:                      # halo: easier to spot from a distance
                    rgb[c] = np.maximum(rgb[c], col * 0.30)

        if self.phase == 'countdown':                        # three white flashes: 3, 2, 1
            fl = max(0.0, 1.0 - (t % 1.0) * 4.0) * 0.12
            rgb += fl
        elif self.phase in ('round_over', 'match_over'):
            if isinstance(self.winner, int):
                wc = cols[self.winner]
                if self.phase == 'match_over':               # waves in the winner's colour
                    w = 0.5 + 0.5 * np.sin(self.pos[:, 2] * 9.0 - t * 5.0)
                    rgb = np.maximum(rgb, (wc[None, :] * (0.15 + 0.6 * w[:, None] ** 3)).astype(np.float32))
                elif t > 0.8:
                    k = 0.30 * (0.5 + 0.5 * np.cos((t - 0.8) * 2 * np.pi * 1.5))
                    rgb = np.maximum(rgb, (wc * k).astype(np.float32))
            elif self.winner == 'draw' and t > 0.8:
                k = 0.18 * (0.5 + 0.5 * np.cos((t - 0.8) * 2 * np.pi * 1.5))
                rgb = rgb + k
        return np.clip(rgb, 0, 1).reshape(NP, NK, 3)

    # ---------- for the web pages ----------
    def status(self, token=None):
        out = {
            'phase': self.phase, 'phase_t': round(self.phase_t, 2), 'round': self.round_no,
            'countdown': max(0, 3 - int(self.phase_t)) if self.phase == 'countdown' else None,
            'winner': self.winner, 'settings': self.settings, 'you': self.slot_of(token),
            'players': [{'joined': bool(p['token']), 'score': p['score'], 'length': len(p['body']),
                         'alive': p['alive'], 'eaten': p['eaten'], 'deaths': p['deaths'], 'best': p['best'],
                         'local': bool(p['token']) and p['token'].startswith('local-'),
                         'online': bool(p['token']) and (p['token'].startswith('local-')
                                                         or time.perf_counter() - p['seen'] < SEEN_TIMEOUT)}
                        for p in self.players],
        }
        return out

    def set(self, k, v):
        s = self.settings
        if k == 'div':
            s['div'] = int(v) if int(v) in (1, 2, 3, 4) else 2
        elif k == 'rounds':
            s['rounds'] = max(1, min(9, int(v)))
        elif k == 'food':
            s['food'] = max(1, min(30, int(v)))
            while len(self.food) > s['food']:
                self.food.pop()
            if self.phase in ('play', 'countdown'):
                while len(self.food) < s['food']:
                    n = len(self.food)
                    self._spawn_food()
                    if len(self.food) == n:
                        break
        elif k == 'start_len':
            s['start_len'] = max(2, min(20, int(v)))
        elif k == 'grow':
            s['grow'] = max(1, min(8, int(v)))
        elif k == 'color':
            i = int(v[0])
            c = str(v[1])
            if len(c) == 7 and c[0] == '#':
                s['colors'][i] = c
