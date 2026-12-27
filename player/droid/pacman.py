"""Pac-Man on the sphere: 1 or 2 players, steered from their phones, 4 ghosts.

The maze follows the panels: on every panel a ring of corridor runs one LED inside
the border, around a dark 4 x 4 centre. Gates in the middle of the panel edges
connect the rings of neighbouring panels. Every level opens a different random set
of gates (always all connected), so the maze changes from level to level. A ring
has no dead ends, so neither has the maze.

Controls are relative, like Snake: LEFT / RIGHT turn at the next junction where
that is possible (the wish is kept for a few steps), BACK turns around at once.
Corners where only one way continues are taken automatically.
"""
import copy
import random
import time

import numpy as np

from .geometry import NP, NK, GRID, cell as cell_uv

G1, G6, G7 = 1, GRID - 2, GRID - 1          # ring just inside the border; last cell
MID = (GRID // 2 - 1, GRID // 2)            # the two middle LEDs of an edge: the gate
from .snake import Snake, SEEN_TIMEOUT, _hex

DEFAULT_SETTINGS = {
    'div': 2,              # Pac-Man steps per beat: 1 = 1/4, 2 = 1/8, 4 = 1/16
    'lives': 3,
    'ghosts': 4,           # 1 .. 4
    'colors': ['#ffd400', '#3dff7a'],
}
GHOST_COLORS = [np.array(c) for c in ([1.0, 0.05, 0.05], [1.0, 0.45, 0.85], [0.0, 0.9, 1.0], [1.0, 0.55, 0.0])]
FRIGHT_COLOR = np.array([0.1, 0.2, 1.0])
WALL_COLOR = np.array([0.08, 0.16, 0.85])
DOT_COLOR = np.array([1.0, 0.78, 0.6])
WANT_STEPS = 8             # a LEFT / RIGHT wish waits this many steps for a junction


class Pacman(Snake):
    def __init__(self, pos, settings=None):
        super().__init__(pos)
        self.settings = copy.deepcopy(DEFAULT_SETTINGS)
        if settings:
            self.settings.update(settings)
        uv = np.array([cell_uv(i % NK) for i in range(self.N)])
        self.iu, self.iv = uv[:, 0], uv[:, 1]
        self.panel = np.arange(self.N) // NK
        iu, iv = self.iu, self.iv
        inner = (iu >= G1) & (iu <= G6) & (iv >= G1) & (iv <= G6)
        self.ring = inner & ((iu == G1) | (iu == G6) | (iv == G1) | (iv == G6))
        # gate cells: edge 0 = (iu 0), 1 = (iu 7), 2 = (iv 0), 3 = (iv 7); middle two LEDs of each edge
        self.gate_edge = np.full(self.N, -1)
        mid_v, mid_u = np.isin(iv, MID), np.isin(iu, MID)
        self.gate_edge[(iu == 0) & mid_v] = 0
        self.gate_edge[(iu == G7) & mid_v] = 1
        self.gate_edge[(iv == 0) & mid_u] = 2
        self.gate_edge[(iv == G7) & mid_u] = 3
        out_dir = {0: 1, 1: 0, 2: 3, 3: 2}             # neighbour column that leaves the panel
        links = {}
        for c in np.where(self.gate_edge >= 0)[0]:
            p, e = int(self.panel[c]), int(self.gate_edge[c])
            q = int(self.nb[c][out_dir[e]])
            pq, eq = int(self.panel[q]), int(self.gate_edge[q])
            if eq < 0:
                print('pacman: gate of panel %d edge %d does not meet a gate' % (p, e), flush=True)
                continue
            links[(min((p, e), (pq, eq)), max((p, e), (pq, eq)))] = True
        self.edges = sorted(links)                      # ((panel, edge), (panel, edge)), 60 of them
        self.open = np.zeros(self.N, bool)
        self.dots, self.power = set(), set()
        self.ghosts = []
        self.level = 0
        self.fright_t = 0.0
        self.fright_chain = 0
        self.mode_t = 0.0                              # scatter / chase clock
        centres = np.array([self.pos[self.panel == p].mean(0) for p in range(NP)])
        self.centres = centres / np.linalg.norm(centres, axis=1, keepdims=True)
        # scatter corners: 4 directions spread like a tetrahedron
        self.corners = np.array([[1, 1, 1], [1, -1, -1], [-1, 1, -1], [-1, -1, 1]], float) / np.sqrt(3)

    # ---------- players ----------
    def _empty_player(self):
        return {'token': None, 'seen': 0.0, 'score': 0, 'body': [], 'alive': False, 'lives': 0,
                'cell': -1, 'prev': -1, 'want': None, 'want_n': 0, 'respawn': 0.0, 'safe': 0.0,
                'spawn': (-1, -1), 'eaten': 0, 'deaths': 0, 'best': 0, 'turns': [], 'grow': 0}

    def turn(self, slot, token, d):
        p = self.players[slot]
        if p['token'] != token or d not in ('L', 'R', 'B'):
            return
        p['seen'] = time.perf_counter()
        if d == 'B':
            if p['alive'] and p['cell'] >= 0:
                p['prev'] = self._straight(p['prev'], p['cell'])     # facing the other way
                p['want'] = None
        else:
            p['want'], p['want_n'] = d, WANT_STEPS

    # ---------- maze ----------
    def _build_maze(self):
        """Random gates: a spanning tree over the panels (all connected) plus about half the rest."""
        edges = list(self.edges)
        random.shuffle(edges)
        parent = list(range(NP))

        def find(x):
            while parent[x] != x:
                parent[x] = parent[parent[x]]
                x = parent[x]
            return x
        chosen = []
        for a, b in edges:
            ra, rb = find(a[0]), find(b[0])
            if ra != rb:
                parent[ra] = rb
                chosen.append((a, b))
            elif random.random() < 0.45:
                chosen.append((a, b))
        self.open = self.ring.copy()
        for a, b in chosen:
            for p, e in (a, b):
                self.open |= (self.panel == p) & (self.gate_edge == e)
        # wall cells that touch a corridor get the blue outline
        nb_open = self.open[self.nb].any(1)
        self.wall_edge = ~self.open & nb_open

    def _free_dirs(self, a, b):
        return [int(c) for c in self.nb[b] if self.open[c] and c != a]

    # ---------- match flow ----------
    def start(self):
        if not self.joined():
            return False
        if self.phase in ('lobby', 'match_over'):
            self.level = 0
            for p in self.players:
                p['score'], p['eaten'], p['deaths'] = 0, 0, 0
                p['lives'] = int(self.settings['lives']) if p['token'] else 0
        self._new_level()
        return True

    def stop(self):
        super().stop()
        self.ghosts, self.dots, self.power = [], set(), set()
        for p in self.players:
            p['cell'], p['alive'] = -1, False

    def _new_round(self):                     # Snake's flow calls this; for Pac-Man a round is a level
        self._new_level()

    def _spawn_cells(self, panel):
        """A ring cell of the panel (middle of one side) and the cell behind it (sets the heading)."""
        cells = np.where((self.panel == panel) & self.ring & (self.iu == 1) & (self.iv == MID[0]))[0]
        c = int(cells[0])
        prev = int(np.where((self.panel == panel) & (self.iu == 1) & (self.iv == MID[0] - 1))[0][0])
        return c, prev

    def _new_level(self):
        self.level += 1
        self.round_no = self.level
        self.winner = None
        self._build_maze()
        active = [i for i in self.joined() if self.players[i]['lives'] > 0] or self.joined()
        # player panels on opposite sides near the equator; ghosts start between them
        eq = [p for p in range(NP) if abs(self.centres[p][2]) < 0.45]
        p0 = random.choice(eq)
        p1 = int(np.argmin(self.centres @ self.centres[p0]))
        spawn_panels = [p0, p1]
        for k, i in enumerate(active):
            pl = self.players[i]
            pl['spawn'] = self._spawn_cells(spawn_panels[k % 2])
            self._place(pl)
            if pl['lives'] <= 0:
                pl['lives'] = int(self.settings['lives'])
        used = [self.centres[spawn_panels[k % 2]] for k in range(len(active))]
        far = np.min(np.stack([1 - self.centres @ u for u in used]), axis=0)
        gp = int(np.argmax(far))
        self.ghost_panel = gp
        gcells = [int(c) for c in np.where((self.panel == gp) & self.ring)[0]]
        random.shuffle(gcells)
        self.ghosts = []
        for g in range(int(self.settings['ghosts'])):
            c = gcells[g * 3 % len(gcells)]
            nbr = [int(x) for x in self.nb[c] if self.open[x]]
            self.ghosts.append({'id': g, 'cell': c, 'prev': nbr[0], 'home': c, 'acc': 0.0, 'fright': False,
                                'eaten': False, 'back': 0.0, 'release': 1.0 + 2.5 * g})
        # dots on every corridor cell except where players start; 6 power pellets on spread-out panels
        start_cells = {self.players[i]['cell'] for i in active}
        self.dots = set(int(c) for c in np.where(self.open)[0]) - start_cells
        panels = [p0]
        while len(panels) < min(6, NP):
            d = np.min(np.stack([1 - self.centres @ self.centres[q] for q in panels]), axis=0)
            panels.append(int(np.argmax(d)))
        self.power = set()
        for p in panels:
            corner = np.where((self.panel == p) & self.ring & np.isin(self.iu, (G1, G6)) & np.isin(self.iv, (G1, G6)))[0]
            c = int(random.choice(list(corner)))
            self.power.add(c)
            self.dots.discard(c)
        self.fright_t, self.mode_t = 0.0, 0.0
        self.acc = 0.0
        self._set_phase('countdown')

    def _place(self, pl):
        pl['cell'], pl['prev'] = pl['spawn']
        pl['alive'], pl['want'], pl['respawn'], pl['safe'] = True, None, 0.0, 0.0

    # ---------- one step ----------
    def _move_player(self, pl):
        a, b = pl['prev'], pl['cell']
        nxt = None
        if pl['want'] is not None:
            c = self._turned(a, b, pl['want'])
            if self.open[c]:
                nxt, pl['want'] = c, None
            else:
                pl['want_n'] -= 1
                if pl['want_n'] <= 0:
                    pl['want'] = None
        if nxt is None:
            s = self._straight(a, b)
            if self.open[s]:
                nxt = s
            else:
                free = self._free_dirs(a, b)
                if len(free) == 1:                       # a corner: follow it
                    nxt = free[0]
        if nxt is None:
            return False                                 # facing a wall at a T: wait for LEFT / RIGHT
        pl['prev'], pl['cell'] = b, nxt
        return True

    def _ghost_target(self, g, pacs):
        if not pacs:
            return self.corners[g['id'] % 4]
        if self.mode_t % 27.0 < 7.0:                     # scatter for 7 s, chase for 20 s
            return self.corners[g['id'] % 4]
        cell = self.pos[g['cell']]
        near = min(pacs, key=lambda q: np.linalg.norm(self.pos[q['cell']] - cell))
        if g['id'] == 0:                                 # red: straight at you
            return self.pos[near['cell']]
        if g['id'] == 1:                                 # pink: 4 cells ahead of you
            a, b = near['prev'], near['cell']
            for _ in range(4):
                a, b = b, self._straight(a, b)
            return self.pos[b]
        if g['id'] == 2:                                 # cyan: the player further away
            far = max(pacs, key=lambda q: np.linalg.norm(self.pos[q['cell']] - cell))
            return self.pos[far['cell']]
        # orange: chases when far, wanders off when close
        if np.linalg.norm(self.pos[near['cell']] - cell) > 8 * self.spacing:
            return self.pos[near['cell']]
        return self.corners[3]

    def _move_ghost(self, g, pacs):
        a, b = g['prev'], g['cell']
        opts = self._free_dirs(a, b) or [a]
        if g['fright']:
            nxt = random.choice(opts)
        else:
            t = self._ghost_target(g, pacs)
            d = [np.linalg.norm(self.pos[c] - t) + random.random() * 1e-3 for c in opts]
            nxt = opts[int(np.argmin(d))]
        g['prev'], g['cell'] = b, nxt

    def _ghost_speed(self, g):
        if g['fright']:
            return 0.5
        return min(0.95, 0.78 + 0.04 * (self.level - 1))

    def _step(self):
        pacs = [p for p in self.players if p['token'] and p['alive']]
        before = {id(p): p['cell'] for p in pacs}
        for p in pacs:
            self._move_player(p)
            c = p['cell']
            if c in self.dots:
                self.dots.discard(c)
                p['score'] += 10
                p['eaten'] += 1
            elif c in self.power:
                self.power.discard(c)
                p['score'] += 50
                p['eaten'] += 1
                self._frighten()
        gbefore = {}
        for g in self.ghosts:
            gbefore[g['id']] = g['cell']
            if g['release'] > 0 or g['eaten']:
                continue
            g['acc'] += self._ghost_speed(g)
            while g['acc'] >= 1.0:
                g['acc'] -= 1.0
                self._move_ghost(g, pacs)
        self._collide(pacs, before, gbefore)
        for p in self.players:
            p['best'] = max(p['best'], p['score'])
        if not self.dots and not self.power and self.phase == 'play':
            self._set_phase('round_over')                 # level cleared

    def _frighten(self):
        self.fright_t = max(2.0, 7.0 - 0.5 * (self.level - 1))
        self.fright_chain = 0
        for g in self.ghosts:
            if not g['eaten'] and g['release'] <= 0:
                g['fright'] = True
                g['prev'] = self._straight(g['prev'], g['cell'])    # turn around

    def _collide(self, pacs, before, gbefore):
        for p in pacs:
            for g in self.ghosts:
                if g['eaten'] or g['release'] > 0:
                    continue
                hit = g['cell'] == p['cell'] or (g['cell'] == before[id(p)] and gbefore[g['id']] == p['cell'])
                if not hit or not p['alive']:
                    continue
                if g['fright']:
                    self.fright_chain += 1
                    p['score'] += 200 * 2 ** (self.fright_chain - 1)
                    g['eaten'], g['fright'], g['back'] = True, False, 3.0
                elif p['safe'] <= 0:
                    p['alive'] = False
                    p['lives'] -= 1
                    p['deaths'] += 1
                    p['respawn'] = 2.0
        if all(self.players[i]['lives'] <= 0 for i in self.joined()):
            scores = [(self.players[i]['score'], i) for i in self.joined()]
            if len(scores) > 1:
                scores.sort(reverse=True)
                self.winner = 'draw' if scores[0][0] == scores[1][0] else scores[0][1]
            else:
                self.winner = None
            self._set_phase('match_over')

    # ---------- per frame ----------
    def update(self, dt, bpm):
        self.phase_t += dt
        self.beat += dt * bpm / 60.0
        now = time.perf_counter()
        if self.phase == 'lobby':
            for i, p in enumerate(self.players):
                if p['token'] and not p['token'].startswith('local-') and now - p['seen'] > SEEN_TIMEOUT:
                    self.players[i] = self._empty_player()
        elif self.phase == 'countdown':
            if self.phase_t >= 3.0:
                self._set_phase('play')
                self.acc = 0.0
        elif self.phase == 'play':
            self.mode_t += dt
            if self.fright_t > 0:
                self.fright_t -= dt
                if self.fright_t <= 0:
                    for g in self.ghosts:
                        g['fright'] = False
            for g in self.ghosts:
                if g['release'] > 0:
                    g['release'] -= dt
                if g['eaten']:
                    g['back'] -= dt
                    if g['back'] <= 0:                    # back home, ready to hunt again
                        g['eaten'], g['cell'], g['acc'] = False, g['home'], 0.0
                        g['prev'] = [int(x) for x in self.nb[g['home']] if self.open[x]][0]
                        g['release'] = 1.0
            for p in self.players:
                if not p['token']:
                    continue
                if p['safe'] > 0:
                    p['safe'] -= dt
                if not p['alive'] and p['lives'] > 0:
                    p['respawn'] -= dt
                    if p['respawn'] <= 0:
                        self._place(p)
                        p['safe'] = 2.5
            self.acc += dt * bpm / 60.0 * float(self.settings['div'])
            n = 0
            while self.acc >= 1.0 and self.phase == 'play' and n < 4:
                self.acc -= 1.0
                n += 1
                self._step()
        elif self.phase == 'round_over':                  # level cleared: next maze
            if self.phase_t >= 3.0:
                if self.joined():
                    self._new_level()
                else:
                    self.stop()

    def render(self):
        rgb = np.zeros((self.N, 3), np.float32)
        t = self.phase_t
        pulse = 0.5 + 0.5 * np.cos((self.beat % 1.0) * 2 * np.pi)
        cols = [_hex(c) for c in self.settings['colors']]
        if self.phase == 'lobby' or not self.open.any():
            if not self.open.any():
                self._build_maze()
            br = 0.25 + 0.15 * np.sin(t * 1.5)
            rgb[self.wall_edge] = WALL_COLOR * br
            rgb[self.open] = DOT_COLOR * 0.10
            for i in self.joined():                       # joined players blink somewhere on the maze
                c = int(np.where(self.open)[0][(i * 517 + int(t * 3)) % int(self.open.sum())])
                rgb[c] = cols[i]
            return rgb.reshape(NP, NK, 3)

        wall = WALL_COLOR * 0.32
        if self.phase == 'round_over':                    # level cleared: the maze flashes
            wall = (np.ones(3) * 0.5) if int(t * 5) % 2 else WALL_COLOR * 0.6
        rgb[self.wall_edge] = wall
        if self.dots:
            rgb[list(self.dots)] = DOT_COLOR * 0.16
        for c in self.power:
            rgb[c] = np.ones(3) * (0.35 + 0.65 * pulse)

        for g in self.ghosts:
            if g['eaten']:
                continue
            if g['fright']:
                col = FRIGHT_COLOR
                if self.fright_t < 2.0 and int(t * 6) % 2:
                    col = np.ones(3) * 0.8
            else:
                col = GHOST_COLORS[g['id'] % 4]
            if g['release'] > 0:
                col = col * (0.35 if int(t * 3) % 2 else 0.15)
            rgb[g['cell']] = col
            for c in self.nb[g['cell']]:
                if self.open[c]:
                    rgb[c] = np.maximum(rgb[c], col * 0.12)

        for i, p in enumerate(self.players):
            if not p['token'] or p['cell'] < 0:
                continue
            col = cols[i]
            if not p['alive']:
                if p['lives'] > 0 or t < 2.0:             # just caught: a fading pop
                    k = max(0.0, p['respawn'] / 2.0) if p['lives'] > 0 else 0.3
                    rgb[p['cell']] = col * k
                continue
            on = 1.0
            if self.phase == 'countdown' or p['safe'] > 0:
                on = 1.0 if int(t * 6) % 2 == 0 else 0.25
            rgb[p['cell']] = (col * 0.7 + 0.3) * on
            chomp = 0.35 if int(self.beat * 2 * float(self.settings['div'])) % 2 else 0.12
            for c in self.nb[p['cell']]:                  # halo that "chomps" with the steps
                if self.open[c]:
                    rgb[c] = np.maximum(rgb[c], col * chomp * on)

        if self.phase == 'countdown':
            rgb += max(0.0, 1.0 - (t % 1.0) * 4.0) * 0.10
        elif self.phase == 'match_over':
            w = 0.5 + 0.5 * np.sin(self.pos[:, 2] * 9.0 - t * 5.0)
            col = cols[self.winner] if isinstance(self.winner, int) else (cols[self.joined()[0]] if self.joined() else WALL_COLOR)
            rgb = np.maximum(rgb, (col[None, :] * (0.1 + 0.5 * w[:, None] ** 3)).astype(np.float32))
        return np.clip(rgb, 0, 1).reshape(NP, NK, 3)

    # ---------- for the web pages ----------
    def status(self, token=None):
        out = super().status(token)
        out['level'] = self.level
        out['dots_left'] = len(self.dots) + len(self.power)
        out['fright'] = round(max(0.0, self.fright_t), 1)
        for p, q in zip(out['players'], self.players):
            p['lives'] = q['lives']
            p['length'] = q['score']
            p['score'] = q['score']
        return out

    def set(self, k, v):
        s = self.settings
        if k == 'div':
            s['div'] = int(v) if int(v) in (1, 2, 3, 4) else 2
        elif k == 'lives':
            s['lives'] = max(1, min(9, int(v)))
        elif k == 'ghosts':
            s['ghosts'] = max(1, min(4, int(v)))
        elif k == 'color':
            i, c = int(v[0]), str(v[1])
            if len(c) == 7 and c[0] == '#':
                s['colors'][i] = c
