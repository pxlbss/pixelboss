#!/usr/bin/env python3
"""The shaders made for TWO spheres: Flip Strobe, Swap, Shadow, Tug, Arc, Yarn; and Beam Hit.

Generates shaders/<slug>/isf/Droid_<Name>_<Mapping>.fs from the Lighthouse shader's frame (audio, Duo, geometry tables,
mapping and matrix code stay the same; only the effect is new). Change these shaders here, not in the .fs files.
Run from the repository root:  python3 tools/make_pair.py && python3 tools/build.py

In Duo Mode Shared Space (the default) the two spheres play with each other. In every other Duo Mode each sphere shows
what a single sphere shows, and the mode decides what the other one does (mirrored, later, the same, taking turns ...).
All of them count on two clocks: the running beat, and a clock that ticks on every kick (tools/duo.py). Without a host
(MadMapper) both run on TIME, 120 BPM.
"""
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import duo             # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
HEADER_RE = re.compile(r'/\*(\{[\s\S]*?\})\*/')
KEEP_GROUPS = ('Audio', 'Beat', 'Duo', 'Mapping', 'Matrix')
DROP = ('mat_kick_beam', 'mat_bass_trail', 'mat_kick_flash')        # Lighthouse's own audio controls
MAP = {'Equirect': 'equirect mapping, north pole = hanging point', 'Atlas': 'LED atlas mapping, 255 fixtures',
       'Matrix': 'LED matrix atlas, 30 droidmatrix fixtures'}
TAIL = {'Equirect': '', 'Atlas': ' Use "Show Panels" to check the tiles: white = hanging point.',
        'Matrix': ' Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.'}


def f(name, label, mn, mx, d):
    return {'LABEL': label, 'NAME': name, 'TYPE': 'float', 'MIN': mn, 'MAX': mx, 'DEFAULT': d}


def b(name, label, d):
    return {'LABEL': label, 'NAME': name, 'TYPE': 'bool', 'DEFAULT': d}


def l(name, label, labels, d=0):
    return {'LABEL': label, 'NAME': name, 'TYPE': 'long', 'VALUES': list(range(len(labels))), 'LABELS': labels, 'DEFAULT': d}


def c(name, label, *rgb):
    return {'LABEL': label, 'NAME': name, 'TYPE': 'color', 'DEFAULT': [*rgb, 1.0]}


END = [f('mat_background', 'Color Background', 0.0, 0.3, 0.0), f('mat_bright', 'Master Brightness', 0.0, 2.0, 1.0)]

COMMON = r'''// ---------- shared by the shaders for two spheres (tools/make_pair.py) ----------
const float GRID = 8.0;           // LEDs along the edge of a panel
const float PANELS = 30.0;        // panels of the body
float gBass, gHigh, gKick;
void listen() {                                                        // gBass, gHigh = levels, gKick = 1 on a kick, then down
    gBass = (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0;
    gHigh = (fftAt(0.60) + fftAt(0.70) + fftAt(0.80)) / 3.0;
    gKick = smoothstep(mat_thresh, mat_thresh + 0.35, gBass);
    if (hostBeat()) gKick = mat_onset;                                 // Pixelboss: the detected kick
}
float beatClock() { return mat_duo_host_beat >= 0.0 ? mat_duo_host_beat : TIME * 2.0; }
float kickClock() { return mat_duo_host_kick >= 0.0 ? mat_duo_host_kick : TIME * 2.0; }   // whole part = kicks so far, rest = beats since the last one
float duoLate() { return (mat_duo_role >= 2 && mat_duo_mode == 2) ? mat_duo_echo * (mat_duo_role == 3 ? 0.5 : 1.0) : 0.0; }   // echo, in beats

// the panel under a direction: its number, its normal and the place on it (0..1 along both edges)
int gPanel;
vec3 gN;
vec2 gUV;
void findPanel(vec3 dir) {
    float best = -2.0;
    gPanel = 0;
    gN = vec3(0.0, 0.0, 1.0);
    for (int i = 0; i < 30; i++) { vec3 ni = faceN(i); float d = dot(dir, ni); if (d > best) { best = d; gPanel = i; gN = ni; } }
    mat3 P = panelM(gPanel);
    vec3 d = dir * dot(P[0], gN) / best - P[0];
    float a11 = dot(P[1], P[1]), a22 = dot(P[2], P[2]), a12 = dot(P[1], P[2]);
    float det = a11 * a22 - a12 * a12;
    gUV = clamp(vec2(dot(d, P[1]) * a22 - dot(d, P[2]) * a12, dot(d, P[2]) * a11 - dot(d, P[1]) * a12) / det, 0.0, 0.9999);
}
// rhombic rings on the panel: near 0 = its middle, near 1 = its border
float ringOf(vec2 uv) { vec2 q = abs(uv - 0.5) * 2.0; return max(q.x, q.y); }
// every panel gets its own place in a queue, 0..1, no two the same
float shuffled(int i, float seed) {
    float m = mod(seed, 4.0), k = m < 0.5 ? 7.0 : (m < 1.5 ? 11.0 : (m < 2.5 ? 13.0 : 17.0));
    return (mod(float(i) * k + floor(hash1(seed) * PANELS), PANELS) + 0.5) / PANELS;
}
vec3 mirrored(vec3 dir) {
    if (mat_duo_role == 2 && mat_duo_mode == 1) { vec3 a = duoAxis(); return dir - 2.0 * dot(dir, a) * a; }
    return dir;
}
'''

# ------------------------------------------------------------------------------------------------ Flip Strobe
FLIP = {
    'slug': 'flip-strobe', 'name': 'Flip Strobe', 'order': 50, 'func': 'flipShade',
    'summary': 'Made for two spheres: they strobe in turn, and every flash fills more of the ball: growing rhombi, stars, cubes, belts … '
               'the full ball hits on the beat, then the other one answers · ping-pong, hourglass, speed-up · hard strobe light',
    'desc': 'A strobe that is thrown back and forth between two spheres ({map}). While one strobes, every flash fills more of its geometry: '
            'rhombi that grow in every panel, frames, stars on the pointed corners, cubes, rows, belts, or panel by panel from the side that '
            'faces the other sphere. The last flash is the whole ball and lands on the beat; then the other sphere answers. Turns, Ping-Pong '
            '(flash by flash), Hourglass (one fills with what the other loses) and Speed Up (shorter and shorter turns, then both together). '
            'Contains hard strobe light.',
    'inputs': [
        l('mat_play', 'Strobe Play', ['Turns', 'Ping-Pong', 'Hourglass', 'Speed Up', 'Auto'], 0),
        l('mat_turn', 'Strobe Turn', ['1/2 Beat', '1 Beat', '2 Beats', '4 Beats'], 1),
        f('mat_flashes', 'Strobe Flashes per Turn', 1.0, 8.0, 4.0),
        f('mat_len', 'Strobe Flash Length', 0.1, 1.0, 0.45),
        f('mat_tail', 'Strobe Afterglow', 0.0, 1.0, 0.25),
        b('mat_on_kick', 'Strobe Turn on Kicks', False),
        f('mat_auto_beats', 'Strobe Auto Beats', 8.0, 64.0, 16.0),
        l('mat_figure', 'Fill Figure', ['Rhombi', 'Frames', 'Stars', 'Cubes', 'Rows', 'Belt', 'From the Other Sphere', 'Shuffle', 'Change'], 8),
        b('mat_shrink', 'Fill Shrink', False),
        f('mat_old', 'Fill Level', 0.0, 1.0, 0.3),
    ],
    'audio': [f('mat_punch', 'Audio Kick Punch', 0.0, 1.0, 0.5), f('mat_follow', 'Audio Follow', 0.0, 1.0, 0.3)],
    'colors': [c('mat_color', 'Color Sphere A', 1.0, 1.0, 1.0), c('mat_color2', 'Color Sphere B', 1.0, 1.0, 1.0)],
    'help': '''play: Turns = one sphere strobes, then the other. Ping-Pong = flash by flash. Hourglass = one fills with what the other loses. Speed Up = shorter and shorter turns, then both together. Auto = all four.
turn: How long one sphere strobes before the other one answers. > Play = Turns, Ping-Pong or Hourglass
flashes: Flashes in one turn. The last one fills the whole ball and lands on the beat.
len: How long each flash stays on. Left = short and hard.
tail: How long the full ball glows out after its last flash.
on_kick: The spheres swap on the detected kicks instead of the running beat. > Play = Turns, Ping-Pong or Hourglass
auto_beats: Beats until the next way of playing. > Play = Auto
figure: The shape in which the light fills the ball. Change = another one every time both had their turn.
shrink: The other way round: the full ball first, then less and less.
old: Brightness of what was already filled. The newest part is always at full.
punch: The full flash stands out more: the flashes before it are darker.
follow: The strobe gets darker when the bass is quiet.
color: Colour of sphere A.
color2: Colour of sphere B.''',
    'glsl': r'''
// ---------- Droid Flip Strobe ----------
// how early this LED comes on while the ball fills: near 0 = with the first flash, near 1 = with the last one
float fillAt(int fig, vec3 dir, float seed, vec3 to) {
    float ring = ringOf(gUV);
    vec2 u = gUV, v = 1.0 - gUV;
    if (fig == 0) return ring;                                         // Rhombi: grow from the middle of every panel
    if (fig == 1) return 1.0 - ring;                                   // Frames: from the edges of the body inwards
    if (fig == 2) return min(max(v.x, u.y), max(u.x, v.y));            // Stars: from the pointed corners
    if (fig == 3) return min(max(u.x, u.y), max(v.x, v.y));            // Cubes: from the corners where three panels meet
    if (fig == 4) return (floor((1.0 - gN.z) * 2.0 + 0.5) + ring) / 5.0;   // Rows: from the hanging point down
    if (fig == 5) {                                                    // Belt: a belt of panels round the ball, then both caps
        float h = abs(dot(gN, zoneAxis(int(hash1(seed) * 5.99))));
        return ((h < 0.3 ? 0.0 : (h < 0.7 ? 1.0 : 2.0)) + ring) / 3.0;
    }
    if (fig == 6) return clamp(0.48 - 0.42 * dot(gN, to) + 0.1 * ring, 0.02, 0.98);     // the light comes over from the other sphere
    return shuffled(gPanel, seed);                                     // Shuffle: panel by panel
}
// one flash: x = beats since it started, gap = beats to the next one
float flash(float x, float gap) { return x >= 0.0 && x < max(gap * mat_len, 0.06) ? 1.0 : 0.0; }   // never shorter than one frame
// the ball after flash number k of n: the newest part at full, what was there before darker
float stack(float f, float k, float n) {
    if (mat_shrink) k = n - 1.0 - k;
    float hi = (k + 1.0) / n + 0.01, lo = k / n + 0.01;                // a hair more, so a ring of LEDs never sits exactly on the limit
    if (f > hi) return 0.0;
    float full = k > n - 1.5 ? 1.0 : 0.0;
    return mix(f > lo ? 1.0 : mat_old, 1.0, full) * mix(1.0 - 0.6 * mat_punch, 1.0, full);
}

vec4 flipShade(vec3 dir0) {
    listen();
    bool pair = duoShared();                                           // two spheres that play with each other
    vec3 dir = mirrored(dir0);
    findPanel(dir);
    float s = (mat_on_kick ? kickClock() : beatClock()) - duoLate();
    int play = mat_play;
    float round_ = max(floor(mat_auto_beats / 8.0 + 0.5), 1.0) * 8.0;
    if (mat_play == 4) play = int(mod(floor(s / round_), 4.0));
    if (play == 3) s = beatClock() - duoLate() - 0.25;                   // so the full balls land on the beat
    float me = mat_duo_role == 2 && pair ? 1.0 : 0.0;                  // 0 = sphere A, 1 = sphere B
    bool centre = mat_duo_role == 3 && pair;
    vec3 to = duoAxis() * (me > 0.5 ? -1.0 : 1.0);                     // towards the other sphere
    float n = max(floor(mat_flashes + 0.5), 1.0);
    float T = mat_turn == 0 ? 0.5 : (mat_turn == 1 ? 1.0 : (mat_turn == 2 ? 2.0 : 4.0));
    if (mat_on_kick && play != 3) T = max(T, 1.0);

    float turn, ph, len = T;                                           // number of the turn, how far in it (0..1), its length in beats
    float both = -1.0;                                                 // Speed Up: beats since both fire together
    if (play == 3) {                                                   // 8 beats: 2 2 1 1 1/2 1/2 1/4 1/4, then both
        float p = mod(s, 8.0), at = 0.0, d = 2.0;
        turn = floor(s / 8.0) * 8.0; ph = 0.0;
        for (int i = 0; i < 4; i++) {
            if (p >= at) { float w = min(floor((p - at) / d), 1.0); turn = floor(s / 8.0) * 8.0 + float(i) * 2.0 + w; ph = (p - at) / d - w; len = d; }
            at += 2.0 * d;
            d *= 0.5;
        }
        n = max(len * 4.0, 1.0);
        if (p >= 7.5) both = p - 7.5;
    } else {
        if (play == 1) { len = 2.0 * T; n *= 2.0; }                    // Ping-Pong: both share one long turn
        float x = s / len - (mat_shrink ? 0.0 : 1.0 / n);              // the last flash, the full ball, lands on the beat
        turn = floor(x);
        ph = x - turn;
    }
    float k = min(floor(ph * n), n - 1.0), gap = len / n, q = ph * len - k * gap;
    float set = play == 1 ? turn : floor(turn * 0.5);                  // both spheres show the same figure, then it changes
    int fig = mat_figure < 8 ? mat_figure : int(mod(set * 3.0, 8.0));
    float at = fillAt(fig, dir, set, to), who = mod(turn, 2.0), v = 0.0;
    float glow = mat_tail * mat_tail * 2.5;                            // beats

    if (both >= 0.0) {
        float g = 0.125, j = floor(both / g);
        v = flash(both - j * g, g) * (centre || !pair || j < 3.5 ? 1.0 : 0.0);
    } else if (play == 1) {                                            // Ping-Pong
        float w = mod(k + turn, 2.0), half_ = n * 0.5, kk = floor(k * 0.5);
        if (centre) v = flash(q, gap) * (at < 0.3 || kk > half_ - 1.5 ? 0.7 : 0.0);
        else if (!pair || abs(w - me) < 0.5) v = stack(at, kk, half_) * flash(q, gap);
        if (kk > half_ - 1.5 && pair && !centre && abs(w - me) > 0.5 && k > n - 1.5) v = max(v, exp(-(q + gap) / max(glow, 0.01)) * 0.7 * step(0.01, glow));
        who = w;
    } else {
        bool mine = !pair || abs(who - me) < 0.5;
        float lit = flash(q, gap);
        if (centre) v = lit * (k > n - 1.5 ? 1.0 : (at < 0.3 ? 0.5 : 0.0));
        else if (mine) v = stack(at, k, n) * lit;
        else if (play == 2) {                                          // Hourglass: what the other one gained is missing here, lit between its flashes
            float gone = (mat_shrink ? n - 1.0 - k : k) / n;
            v = (at > gone + 0.01 ? mix(1.0 - 0.6 * mat_punch, 1.0, k < 0.5 ? 1.0 : 0.0) : 0.0) * flash(q - gap * 0.5, gap);
        }
        // the full ball glows out while the other one starts
        bool was = pair ? !mine : k < n - 1.5;
        if (was && play == 0 && !centre && glow > 0.01) v = max(v, 0.7 * exp(-(ph * len + (mat_shrink ? 0.0 : gap)) / glow));
    }
    float g = mix(1.0, 0.25 + 0.75 * smoothstep(0.05, 0.6, gBass), mat_follow * music());
    vec3 ink = pair && !centre ? (me > 0.5 ? mat_color2.rgb : mat_color.rgb) : (who > 0.5 ? mat_color2.rgb : mat_color.rgb);
    return vec4(max(ink * v * g, vec3(mat_background)) * mat_bright, 1.0);
}
''',
}

# ------------------------------------------------------------------------------------------------ Swap
SWAP = {
    'slug': 'swap', 'name': 'Swap', 'order': 51, 'func': 'swapShade',
    'summary': 'Made for two spheres: there is only light for one ball, and both share it · on every beat glowing panels close on one sphere and '
               'pop open at the same place on the other · panel by panel, halves, rows, stars, scattered',
    'desc': 'Two spheres share the light of one ({map}). Every panel glows on one of them only and is missing at the same place on the other. '
            'On the beat or on every kick panels jump: a panel closes to its middle on one sphere and pops open on the other with a white flash. '
            'One by One moves the whole ball over panel by panel and back again; Halves, Rows, Belt, Scattered and Stripes trade the whole '
            'picture at once.',
    'inputs': [
        l('mat_pattern', 'Swap Pattern', ['One by One', 'Halves', 'Rows', 'Belt', 'Scattered', 'Stripes', 'Auto'], 6),
        l('mat_order', 'Swap Order', ['Near Side First', 'Top Down', 'Shuffle'], 0),
        f('mat_pass', 'Swap Steps', 2.0, 32.0, 8.0),
        l('mat_every', 'Swap Every', ['1/2 Beat', '1 Beat', '2 Beats', '4 Beats'], 1),
        b('mat_on_kick', 'Swap on Kicks', False),
        f('mat_fly', 'Swap Jump Time', 0.1, 1.0, 0.45),
        f('mat_size', 'Panel Size', 0.25, 1.0, 1.0),
        f('mat_hollow', 'Panel Hollow', 0.0, 1.0, 0.0),
        f('mat_ghost', 'Panel Ghost', 0.0, 0.5, 0.0),
    ],
    'audio': [f('mat_flash', 'Audio Jump Flash', 0.0, 1.0, 0.8), f('mat_pump', 'Audio Pump', 0.0, 1.0, 0.5)],
    'colors': [c('mat_color', 'Color Sphere A', 1.0, 0.36, 0.03), c('mat_color2', 'Color Sphere B', 0.04, 0.42, 1.0)],
    'help': '''pattern: Which panels change over. One by One = the whole ball moves over panel by panel and back. The others trade the whole picture on every step. Auto = one after the other.
order: Which panels go first. > Pattern = One by One or Auto
pass: Steps until the whole ball has moved over. In the other patterns: steps until the picture changes.
every: How often panels jump. > Swap on Kicks = off
on_kick: Panels jump on every detected kick instead of the running beat.
fly: How long a jump takes, in beats: closing here, opening there.
size: Size of a glowing panel. Smaller = dark gaps between the panels.
hollow: Only the outline of the panels glows.
ghost: Faint outline where a panel is missing.
flash: White flash of a panel that lands.
pump: The glowing panels dip between the kicks.
color: Colour of the light on sphere A. It changes when a panel jumps.
color2: Colour of the light on sphere B.''',
    'glsl': r'''
// ---------- Droid Swap ----------
// who has this panel after step e: 0 = sphere A, 1 = sphere B
float owner(float e) {
    float P = max(floor(mat_pass + 0.5), 2.0), pass_ = floor(e / P), i = mod(e, P);
    int pat = mat_pattern;
    if (pat == 6) {                                                    // Auto: a whole move there and back, then two other pictures
        float a = floor(e / (2.0 * P)), m = mod(a, 6.0);
        pat = m < 0.5 ? 0 : (m < 1.5 ? 1 : (m < 2.5 ? 4 : (m < 3.5 ? 2 : (m < 4.5 ? 5 : 3))));
    }
    float r = hash1(pass_ * 3.7 + 1.0), x;
    if (pat == 0) {
        float rank = mat_order == 0 ? 0.5 - 0.5 * dot(gN, duoAxis() * (mod(pass_, 2.0) < 0.5 ? 1.0 : -1.0))      // leaves on the side that faces the other sphere
                   : (mat_order == 1 ? 0.5 - 0.5 * gN.z : shuffled(gPanel, pass_));
        rank = 0.02 + 0.93 * rank + 0.03 * shuffled(gPanel, 2.0);      // no two panels exactly together
        float moved = rank < (i + 1.0) / P ? 1.0 : 0.0;
        return mod(pass_, 2.0) < 0.5 ? moved : 1.0 - moved;
    }
    if (pat == 1) { float a = r * TAU; x = step(0.0, dot(gN, normalize(vec3(cos(a), sin(a), 0.6 * (hash1(pass_ + 9.0) - 0.5)))) + 0.001); }
    else if (pat == 2) x = mod(floor((1.0 - gN.z) * 2.0 + 0.5), 2.0);
    else if (pat == 3) x = step(0.3, abs(dot(gN, zoneAxis(int(r * 5.99)))));
    else if (pat == 4) x = step(0.5, shuffled(gPanel, pass_));
    else x = mod(floor(atan(gN.y, gN.x) / TAU * 10.0 + 20.25), 2.0);
    return mod(x + e, 2.0);
}

vec4 swapShade(vec3 dir0) {
    listen();
    bool pair = duoShared();
    findPanel(mirrored(dir0));
    float T = mat_every == 0 ? 0.5 : (mat_every == 1 ? 1.0 : (mat_every == 2 ? 2.0 : 4.0));
    if (mat_on_kick) T = 1.0;
    float s = (mat_on_kick ? kickClock() : beatClock()) - duoLate();
    float e = floor(s / T + 0.0005), age = max(s - e * T, 0.0);        // step, beats since then
    float me = pair && mat_duo_role == 2 ? 1.0 : 0.0;
    float now = owner(e), old = owner(e - 1.0);
    bool have = abs(now - me) < 0.5, had = abs(old - me) < 0.5;
    float fly = min(mat_fly, T * 0.9), ring = ringOf(gUV), e1 = 1.0 / GRID;

    // a panel closes to its middle in the first part of the jump, and opens on the other sphere in the second
    float open = have ? 1.0 : 0.0, white = 0.0;
    if (had && !have) { open = 1.0 - age / (fly * 0.45); white = 0.5 * step(0.0, open) * smoothstep(0.0, 1.0, 1.0 - open); }
    if (have && !had) {
        float t = (age - fly * 0.4) / (fly * 0.6);
        open = t <= 0.0 ? 0.0 : min(0.3 + t * 1.2, 1.0);
        white = exp(-max(age - fly * 0.4, 0.0) * 3.5) * step(0.0, t);
    }
    if (pair && mat_duo_role == 3) {                                   // a body in the middle: panels light up only while they fly through
        float t = age / fly;
        open = abs(now - old) > 0.5 ? sin(clamp(t, 0.0, 1.0) * PI) : 0.0;
        white = 0.6;
    }
    float w = open * mat_size + 0.02;
    float v = open > 0.0 ? 1.0 - smoothstep(w, w + 0.03, ring) : 0.0;
    float inner = 1.0 - smoothstep(w - 2.0 * e1 - 0.02, w - 2.0 * e1 + 0.01, ring);
    v *= 1.0 - mat_hollow * inner;
    v *= mix(1.0, 0.8, smoothstep(0.4, 1.0, 1.0 - ring) * (1.0 - mat_hollow));     // a little deeper in the middle
    float beat = hostBeat() ? exp(-mat_onset_age * 5.0) : gKick;
    float level = mix(1.0, 0.35 + 0.65 * beat, mat_pump * music());
    vec3 ink = me > 0.5 ? mat_color2.rgb : mat_color.rgb;
    if (pair && mat_duo_role == 3) ink = now > 0.5 ? mat_color2.rgb : mat_color.rgb;
    vec3 col = mix(ink * level, vec3(1.0), white * mat_flash) * v;
    float rim = step(1.0 - 2.0 * e1, ring);
    col += ink * mat_ghost * rim * (1.0 - v);
    return vec4(max(col, vec3(mat_background)) * mat_bright, 1.0);
}
''',
}

# ------------------------------------------------------------------------------------------------ Shadow
SHADOW = {
    'slug': 'shadow', 'name': 'Shadow', 'order': 52, 'func': 'shadowShade',
    'summary': 'Made for two spheres: invisible lamps fly round both, light them like solid bodies, and each sphere throws its real shadow on the other · '
               'a second lamp colours the shadows · kick lamps, a lamp that passes between them, or one ball lights the other',
    'desc': 'Two solid bodies in one room ({map}). An invisible lamp flies round both spheres; every panel is as bright as its angle to the '
            'lamp says, and when one sphere stands in the light its round shadow crosses the other one. A second lamp in another colour comes from '
            'the opposite side and fills the shadows. Orbit, Figure Eight (the lamp passes between the spheres), Kick Lamps (every kick is a flash '
            'from somewhere else) and Lamp and Mirror (one sphere glows and lights the other, in turn).',
    'inputs': [
        l('mat_lamp', 'Lamp Path', ['Orbit', 'Figure Eight', 'Kick Lamps', 'Each Other', 'Auto'], 0),
        f('mat_beats', 'Lamp Turn Beats', 2.0, 64.0, 8.0),
        f('mat_tilt', 'Lamp Tilt', 0.0, 1.0, 0.25),
        f('mat_near', 'Lamp Distance', 0.2, 4.0, 1.2),
        f('mat_second', 'Lamp Second Lamp', 0.0, 1.0, 0.6),
        f('mat_auto_beats', 'Lamp Auto Beats', 8.0, 128.0, 32.0),
        f('mat_facets', 'Body Facets', 0.0, 1.0, 0.6),
        f('mat_hard', 'Body Contrast', 0.0, 1.0, 0.15),
        f('mat_soft', 'Body Shadow Softness', 0.0, 1.0, 0.05),
        f('mat_shadow', 'Body Shadow Depth', 0.0, 1.0, 1.0),
    ],
    'audio': [f('mat_kick_flash', 'Audio Kick Flash', 0.0, 2.5, 0.5), f('mat_bass_near', 'Audio Bass Lamp', 0.0, 1.0, 0.4)],
    'colors': [c('mat_color', 'Color Lamp', 1.0, 0.72, 0.38), c('mat_color2', 'Color Second Lamp', 0.02, 0.16, 1.0)],
    'help': '''lamp: Orbit = round both spheres. Figure Eight = round one, between them, round the other. Kick Lamps = every kick flashes from another place. Each Other = one sphere glows and lights the other, in turn. Auto = one after the other.
beats: Beats for one round of the lamp. Small = fast. > Path = Orbit or Figure Eight
tilt: How far the lamp climbs and dives on its way.
near: How far away from the spheres the lamp flies. Near = small bright spot.
second: Brightness of the second lamp on the other side. It colours the shadows.
auto_beats: Beats until the next path. > Path = Auto
facets: Right = every panel is one flat face, left = smooth like a ball.
hard: How fast the light falls off towards the side.
soft: Edge of the shadow that one sphere throws on the other.
shadow: How dark that shadow is.
bass_near: The bass makes the lamps brighter.
color: Colour of the lamp.
color2: Colour of the second lamp. The shadows of the first lamp take this colour. > Second Lamp above 0''',
    'glsl': r'''
// ---------- Droid Shadow ----------
// how much light of a lamp at L reaches the place p on a body around c; the body around o stands in the way
float lampOn(vec3 p, vec3 n, vec3 c, vec3 o, vec3 L, float reach) {
    vec3 d = L - p;
    float r = length(d);
    d /= r;
    float lam = max(dot(n, d), 0.0);
    lam = pow(lam, 0.6 + 2.4 * mat_hard);
    float t = dot(o - p, d);                                           // closest the ray gets to the other body's middle
    float miss = length(o - p - d * clamp(t, 0.0, r));
    float sf = 0.02 + 0.7 * mat_soft;
    float sh = 1.0 - mat_shadow * (1.0 - smoothstep(1.0 - sf * 0.5, 1.0 + sf, miss)) * step(0.0, t);
    return lam * sh * reach * reach / (reach * reach * 0.35 + r * r * 0.65);
}
// the lamp on its way, a = 0..1 = one round
vec3 lampPath(int kind, float a, float h) {
    vec3 ax = duoAxis(), sd = vec3(-ax.y, ax.x, 0.0);
    float z = mat_tilt * 2.2;
    if (kind == 0) {
        float w = a * TAU;
        return ax * cos(w) * (h + 1.0 + mat_near) + sd * sin(w) * (1.0 + mat_near + h * 0.35) + vec3(0.0, 0.0, z * sin(w * 1.0 + 0.9));
    }
    float w = fract(a * 2.0) * TAU, sg = fract(a) < 0.5 ? 1.0 : -1.0;  // Figure Eight: round B, through the middle, round A
    float r = max(h, 1.15);
    return ax * sg * (h - cos(w) * r) + sd * sin(w) * (1.0 + max(mat_near, 0.3)) + vec3(0.0, 0.0, z * 0.6 * sin(w));
}

vec4 shadowShade(vec3 dir0) {
    listen();
    bool pair = duoShared();
    vec3 dir = mirrored(dir0);
    findPanel(dir);
    float s = beatClock() - duoLate(), h = mat_duo_dist * 0.5;
    int kind = mat_lamp;
    if (kind == 4) kind = int(mod(floor(s / max(floor(mat_auto_beats + 0.5), 1.0)), 4.0));
    int role = pair ? mat_duo_role : 1;                                // a sphere alone has an invisible partner, so the shadow still comes by
    vec3 ax = duoAxis(), c = role == 3 ? vec3(0.0) : ax * h * (role == 2 ? 1.0 : -1.0);
    vec3 o = role == 3 ? ax * h : -c;
    vec3 p = c + dir, n = normalize(mix(dir, gN, mat_facets));
    float kick = hostBeat() ? exp(-mat_onset_age * 5.0) : gKick, on = music();
    float level = mix(1.0, 0.7 + 0.8 * smoothstep(0.05, 0.7, gBass), mat_bass_near * on);
    float hit = 1.0 + mat_kick_flash * kick * on;
    float reach = 1.4 + mat_near;
    vec3 col = vec3(0.0);
    if (kind < 2) {
        float a = s / max(mat_beats, 1.0);
        vec3 L = lampPath(kind, a, h), M = lampPath(kind, a + (kind == 0 ? 0.44 : 0.5), h);
        if (kind == 1) { vec3 sd = vec3(-ax.y, ax.x, 0.0); M -= 2.0 * dot(M, sd) * sd; }     // one lamp in front of its sphere, the other one behind the other sphere
        float la = lampOn(p, n, c, o, L, reach), lb = lampOn(p, n, c, o, M, reach);
        if (role == 3) { la = min(la, lampOn(p, n, c, -o, L, reach)); lb = min(lb, lampOn(p, n, c, -o, M, reach)); }
        col = mat_color.rgb * la * 1.2 * hit + mat_color2.rgb * lb * 1.5 * mat_second * level;
        col *= level;
    } else if (kind == 2) {                                            // Kick Lamps: the newest one bright, the one before it glows out in the second colour
        float kc = kickClock() - duoLate(), e = floor(kc), u = kc - e;
        for (int j = 0; j < 2; j++) {
            float q = e - float(j), w = mod(q * 0.382 + 0.13 * hash1(q), 1.0);     // from another side every time, all sides equally often
            vec3 L = lampPath(0, w, h);
            float l = lampOn(p, n, c, o, L, reach);
            if (j == 0) col += mat_color.rgb * l * (0.25 + 2.2 * exp(-u * 3.0)) * (1.0 + 0.4 * mat_kick_flash);
            else col += mat_color2.rgb * l * mat_second * 1.6 * (1.0 - 0.8 * u);
        }
    } else {                                                           // Each Other: one is the lamp, the other one stands in its light
        float kc = kickClock() - duoLate(), e = floor(kc), u = kc - e;
        float lamp = mod(e, 2.0) < 0.5 ? 1.0 : 2.0, f = 0.12 + 0.88 * exp(-u * 2.2);
        vec3 ink = lamp < 1.5 ? mat_color.rgb : mix(mat_color.rgb, mat_color2.rgb, step(0.01, mat_second));
        if (role == 3) {
            col = ink * pow(max(dot(n, ax * (lamp < 1.5 ? -1.0 : 1.0)), 0.0), 0.7 + 1.8 * mat_hard) * f * 1.4;
        } else if (abs(float(role) - lamp) < 0.5) {
            float rim = 0.75 + 0.25 * dot(gN, normalize(o - c));       // the lamp itself: a little hotter towards the other one
            col = mix(ink, vec3(1.0), 0.6 * exp(-u * 6.0)) * f * rim;
        } else {
            vec3 d = normalize(o - p);
            float lam = pow(max(dot(n, d), 0.0), 0.7 + 1.8 * mat_hard);
            col = ink * lam * f * 1.3;
        }
        col *= mix(1.0, hit, 0.5);
    }
    return vec4(max(col, vec3(mat_background)) * mat_bright, 1.0);
}
''',
}

# ------------------------------------------------------------------------------------------------ Tug
TUG = {
    'slug': 'tug', 'name': 'Tug', 'order': 53, 'func': 'tugShade',
    'summary': 'Made for two spheres: two colours fight over both balls, one from each end · every kick shoves the front across, panels flip over one '
               'by one, a white-hot line burns where they meet · every 16 kicks one colour wins both spheres',
    'desc': 'Tug of war over two spheres ({map}). One colour holds sphere A, the other one sphere B, and there is only one front between them. '
            'Every kick shoves it, now one way, now the other, further each time, until one colour takes both spheres; then the next round starts. '
            'Panels flip over from their middle as the front passes, or the front runs over the ball like a liquid. The bass pushes for A, the '
            'hi-hats push for B.',
    'inputs': [
        l('mat_style', 'Fight Front', ['Panels', 'Liquid'], 0),
        f('mat_round', 'Fight Kicks per Round', 4.0, 64.0, 16.0),
        f('mat_force', 'Fight Force', 0.0, 1.0, 0.7),
        f('mat_bounce', 'Fight Bounce', 0.0, 1.0, 0.5),
        b('mat_on_beat', 'Fight on the Beat', False),
        f('mat_width', 'Front Width', 0.0, 1.0, 0.35),
        f('mat_line', 'Front Hot Line', 0.0, 1.0, 0.8),
        f('mat_depth', 'Front Glow', 0.0, 1.0, 0.6),
    ],
    'audio': [f('mat_music', 'Audio Bass against Hats', 0.0, 1.0, 0.4), f('mat_kick_flash', 'Audio Kick Flash', 0.0, 2.5, 0.6)],
    'colors': [c('mat_color', 'Color Team A', 1.0, 0.07, 0.01), c('mat_color2', 'Color Team B', 0.0, 0.3, 1.0)],
    'help': '''style: Panels = every panel flips over from its middle. Liquid = the front runs over the ball in waves.
round: Kicks until one colour wins both spheres.
force: How far a kick shoves the front.
bounce: The front swings back after every shove.
on_beat: Shoves on the running beat instead of the detected kicks.
width: How many panels are changing over at the same time.
line: The white-hot line where the two colours meet.
depth: Each colour is bright near the front and darker far away from it.
music: The bass pushes for team A, the hi-hats push for team B.
color: Team A, starts on sphere A.
color2: Team B, starts on sphere B.''',
    'glsl': r'''
// ---------- Droid Tug ----------
// where the front stands after shove e: -1 = B has everything, 0 = between the spheres, 1 = A has everything
float frontAt(float e) {
    float R = max(floor(mat_round + 0.5), 4.0), r = floor(e / R), i = mod(e, R);
    float win = mod(r, 2.0) < 0.5 ? 1.0 : -1.0;
    if (i > R - 1.5) return win * 1.3;                                 // the last shove wins both spheres
    float sg = mod(i, 2.0) < 0.5 ? -win : win;
    float far = (0.25 + 0.6 * hash1(e * 1.7 + 3.0)) * mix(0.55, 1.0, i / R) * (0.2 + 1.15 * mat_force);
    return sg * min(far, 0.92);
}

vec4 tugShade(vec3 dir0) {
    listen();
    bool pair = duoShared();
    vec3 dir = mirrored(dir0), ax = duoAxis();
    findPanel(dir);
    float half_ = pair ? mat_duo_dist * 0.5 + 1.0 : 1.0;               // half the length of the battlefield
    float c = pair ? (mat_duo_role == 1 ? 1.0 - half_ : (mat_duo_role == 2 ? half_ - 1.0 : 0.0)) : 0.0;
    float s = (mat_on_beat ? beatClock() : kickClock()) - duoLate(), e = floor(s + 0.0005), u = max(s - e, 0.0);
    float a = frontAt(e - 1.0), z = frontAt(e), on = music();
    float k = 1.0 - exp(-7.0 * u) * mix(1.0, cos(9.0 * u) + 0.5 * sin(9.0 * u), mat_bounce);     // shoved, swings, stands
    float push = mat_music * on * 0.35 * (smoothstep(0.1, 0.9, gBass) - smoothstep(0.05, 0.6, gHigh));
    float R = max(floor(mat_round + 0.5), 4.0), won = mod(e, R) > R - 1.5 ? 1.0 : 0.0;
    float front = (mix(a, z, k) + push * (1.0 - won)) * half_;

    float x, share, w = 0.12 + 0.9 * mat_width;                        // share = how much of this place belongs to A
    float line = 0.0;
    if (mat_style == 0) {
        x = c + dot(gN, ax);
        float cov = clamp((front - x) / w + 0.5, 0.0, 1.0), ring = ringOf(gUV), e1 = 1.0 / GRID;
        bool grows = z >= a;                                           // the colour that pushes grows from the middle of the panel
        float r = (grows ? cov : 1.0 - cov) * 1.02;
        bool in_ = ring < r;
        share = in_ == grows ? 1.0 : 0.0;
        if (cov > 0.001 && cov < 0.999) line = 1.0 - smoothstep(0.0, 1.3 * e1, abs(ring - r + e1));
    } else {
        x = c + dot(dir, ax);
        vec3 q = dir * 2.3 + vec3(c * 1.7, 0.0, 0.0);
        float wob = (vnoise(q + vec3(0.0, 0.0, TIME * 0.7)) + 0.5 * vnoise(q * 2.3 - vec3(0.0, TIME * 1.1, 0.0)) - 0.75) * w * 1.6;
        float d = front - x + wob;
        share = smoothstep(-0.03, 0.03, d);
        line = exp(-pow(d / 0.085, 2.0));
    }
    float far = abs(front - x);
    float deep = mix(0.8, 0.12 + 0.95 * exp(-far * 1.1), mat_depth);
    float shove = exp(-u * 4.0);
    bool mine = (share > 0.5) == (z >= a);                             // belongs to the colour that has just pushed
    vec3 col = mix(mat_color2.rgb, mat_color.rgb, share) * deep * (1.0 + (mine ? 1.0 : 0.0) * mat_kick_flash * shove);
    col = mix(col, vec3(1.0), line * mat_line * (0.45 + 0.55 * shove));
    vec3 champ = z > 0.0 ? mat_color.rgb : mat_color2.rgb;             // won: both spheres flare up in one colour
    float flare = won * step(0.12, u);
    col = mix(col, mix(champ, vec3(1.0), exp(-max(u - 0.12, 0.0) * 5.0)), flare * share01(share, z));
    return vec4(max(col, vec3(mat_background)) * mat_bright, 1.0);
}
''',
}
TUG['glsl'] = TUG['glsl'].replace('vec4 tugShade', '''float share01(float share, float z) { return z > 0.0 ? share : 1.0 - share; }     // 1 = this place belongs to the winner

vec4 tugShade''', 1)

# ------------------------------------------------------------------------------------------------ Arc
ARC = {
    'slug': 'arc', 'name': 'Arc', 'order': 54, 'created': '2026-12-25', 'func': 'arcShade',
    'summary': 'Made for two spheres: high voltage between them · one charges up on the side that faces the other, and on the kick the lightning '
               'runs over the ball, jumps across and bursts over the other one · next kick back · as bolts or along the edges of the panels',
    'desc': 'High voltage between two spheres ({map}). One sphere charges up on the side that faces the other one. On the kick lightning runs over it '
            'to that point, jumps the gap and branches out over the other sphere; the next kick sends it back. Thin plasma threads crackle between the '
            'strikes. Bolts run freely over the ball or along the edges of the panels. Contains flashing light.',
    'inputs': [
        l('mat_play', 'Arc Play', ['There and Back', 'Both at Once', 'Storm'], 0),
        l('mat_style', 'Arc Style', ['Bolts', 'Panel Edges'], 0),
        f('mat_count', 'Arc Bolts', 1.0, 6.0, 3.0),
        f('mat_fork', 'Arc Forks', 0.0, 1.0, 0.6),
        f('mat_jag', 'Arc Jagged', 0.0, 1.0, 0.5),
        f('mat_width', 'Arc Width', 0.0, 1.0, 0.65),
        f('mat_time', 'Arc Travel Time', 0.05, 1.0, 0.3),
        f('mat_tail', 'Arc Afterglow', 0.05, 1.0, 0.6),
        b('mat_on_beat', 'Arc on the Beat', False),
        f('mat_plasma', 'Charge Plasma', 0.0, 1.0, 0.45),
        f('mat_charge', 'Charge Glow', 0.0, 1.0, 0.6),
    ],
    'audio': [f('mat_kick_flash', 'Audio Strike Flash', 0.0, 1.0, 0.45), f('mat_hats', 'Audio Hat Sparks', 0.0, 1.0, 0.6)],
    'colors': [c('mat_color', 'Color Lightning', 0.2, 0.42, 1.0), c('mat_color2', 'Color Core', 1.0, 1.0, 1.0)],
    'help': '''play: There and Back = one kick from A to B, the next from B to A. Both at Once = both spheres are struck on every kick. Storm = strikes in between as well.
style: Bolts = free lightning. Panel Edges = the lightning follows the edges of the panels.
count: Number of bolts.
fork: How much the bolts branch out on the sphere that is struck.
jag: Left = soft curves, right = sharp zigzag.
width: Thickness of the bolts.
time: How long a strike takes from the far side of one sphere to the far side of the other, in beats.
tail: How long the lightning flickers on after the strike.
on_beat: Strikes on the running beat instead of the detected kicks.
plasma: Thin threads that crackle around the facing sides all the time. The bass makes them longer.
charge: Glow on the facing side of the sphere that fires next.
kick_flash: The whole struck sphere lights up for a moment.
hats: The hi-hats make short sparks on the facing sides.
color: Colour of the lightning.
color2: Colour of the hot core of the bolts.''',
    'glsl': r'''
// ---------- Droid Arc ----------
float zig(float x, float seed) {                                       // -1..1: straight pieces with corners, or soft
    float i = floor(x), t = x - i;
    t = mix(t * t * (3.0 - 2.0 * t), t, mat_jag);
    return mix(hash1(i + seed), hash1(i + 1.0 + seed), t) * 2.0 - 1.0;
}
float gEdge;                                                           // 1 on the edge of a panel
// one bolt from the facing point over the ball. al = angle from that point, az = angle round it, seed = its shape; x = distance to it
float boltAt(float al, float az, float at, float seed) {
    float p = at + zig(al * 3.0, seed) * (0.45 + 0.3 * mat_jag) + zig(al * 8.0, seed + 71.0) * 0.28 * mat_jag;
    float d = abs(mod(az - p + PI, TAU) - PI);
    return min(d, 1.6) * max(sin(al), 0.06);
}
vec2 inkOf(float d, float w) {                                         // x = halo, y = core
    if (mat_style == 1) return vec2(0.9 * exp(-pow(d / (0.22 + w), 2.0)), smoothstep(0.24 + w, 0.08, d)) * gEdge;
    return vec2(exp(-d / (w * 1.5 + 0.02)), smoothstep(w + 0.035, w * 0.4, d));
}
// all the bolts of one strike. grow = branches open away from the facing point
vec2 bolts(float al, float az, float seed, float n, float forks, float w) {
    vec2 s = vec2(0.0);
    for (int j = 0; j < 6; j++) {
        float fj = float(j);
        if (fj > n - 0.5) break;
        float sj = seed + fj * 17.0, at = (fj + 0.7 * hash1(sj)) / n * TAU + hash1(seed) * TAU;
        s = max(s, inkOf(boltAt(al, az, at, sj), w));
        float from = 0.5 + 1.1 * hash1(sj + 5.0);                      // a branch leaves the bolt here
        if (forks > 0.01 && al > from) {
            float side = hash1(sj + 9.0) < 0.5 ? -1.0 : 1.0;
            float turn = side * min((al - from) * 1.3, 1.2);
            s = max(s, inkOf(boltAt(al, az, at + turn, sj), w * 0.6) * forks);
        }
    }
    return s;
}

vec4 arcShade(vec3 dir0) {
    listen();
    bool pair = duoShared(), centre = pair && mat_duo_role == 3;
    vec3 dir = mirrored(dir0);
    findPanel(dir);
    gEdge = step(1.0 - 1.6 / GRID, ringOf(gUV));
    float me = pair && mat_duo_role == 2 ? 1.0 : 0.0;
    vec3 to = duoAxis() * (me > 0.5 ? -1.0 : 1.0), side = vec3(-to.y, to.x, 0.0);
    float al = acos(clamp(dot(dir, to), -1.0, 1.0)), az = atan(dir.z, dot(dir, side));
    float s = (mat_on_beat ? beatClock() : kickClock()) - duoLate(), e = floor(s + 0.0005), u = max(s - e, 0.0);
    if (mat_play == 2) {                                               // Storm: a second strike somewhere before the next kick
        float x = 0.35 + 0.35 * hash1(e + 40.0);
        if (u > x && hash1(e + 3.0) < 0.75) { e += 0.5; u -= x; }
    }
    float w = 0.015 + 0.13 * mat_width * mat_width + 0.02 * mat_width, n = max(floor(mat_count + 0.5), 1.0), on = music();
    float from = mod(floor(e * 2.0 + 0.5) * (mat_play == 2 ? 1.0 : 0.5), 2.0) < 0.75 ? 0.0 : 1.0;      // who fires
    if (mat_play == 0) from = mod(e, 2.0);
    bool fires = abs(from - me) < 0.5;
    if (!pair) fires = false;                                          // a sphere alone is struck every time
    if (mat_play == 1) fires = false;

    // the strike runs over one ball to the facing point, over the gap, then over the other ball
    float half_ = mat_time * 0.5, run, age;
    if (fires) { run = PI * (1.0 - u / half_); age = u - half_ * (1.0 - al / PI); }                      // comes from the far side
    else { float t0 = pair && mat_play != 1 ? half_ : 0.0; run = PI * (u - t0) / half_; age = u - t0 - half_ * al / PI; }
    float tail = 0.04 + 0.5 * mat_tail * mat_tail;
    float flick = floor(u * 9.0);                                      // the bolts jump to a new shape a few times
    float life = age < 0.0 ? 0.0 : exp(-age / tail) * (0.7 + 0.3 * step(0.3, hash1(flick + e * 7.0)));
    float seed = e * 31.0 + min(flick, 3.0) * 5.0 + (fires ? 0.0 : 400.0);
    vec2 st = bolts(al, az, seed, n, fires ? mat_fork * 0.4 : mat_fork, w) * life;
    float head = age >= 0.0 ? exp(-pow((al - run) / 0.22, 2.0)) : 0.0;                                   // hot tip
    st += vec2(0.4, 1.0) * head * st;

    // plasma: thin threads around the facing point, all the time
    float reach = 0.55 + 1.1 * smoothstep(0.05, 0.7, gBass) * on + 0.25 * sin(TIME * 1.3 + me * 2.0);
    float beatT = floor(TIME * 7.0);
    vec2 pl = bolts(al, az + TIME * (me > 0.5 ? 0.35 : -0.35), 900.0 + mod(floor(beatT * 0.5), 300.0) * 3.0 + me * 77.0, 4.0, 0.0, w * 0.45);
    pl *= mat_plasma * smoothstep(reach, reach * 0.5, al) * (0.5 + 0.4 * hash1(beatT));
    // hats: short sparks
    vec2 sp = bolts(al, az, 2000.0 + mod(floor(TIME * 18.0), 500.0) * 7.0 + me * 33.0, 5.0, 0.0, w * 0.5);
    sp *= mat_hats * on * smoothstep(0.12, 0.5, gHigh) * smoothstep(0.95, 0.5, al);

    // the one that fires next charges up
    float next = pair && mat_play == 0 ? abs(1.0 - from - me) < 0.5 ? 1.0 : 0.0 : 0.6;
    float load_ = next * mat_charge * smoothstep(0.3, 1.0, u), size = 0.25 + 0.5 * smoothstep(0.3, 1.0, u);
    float glow = load_ * exp(-pow(al / size, 2.0)) * (0.75 + 0.25 * hash1(floor(TIME * 22.0)));
    float hitAge = fires ? u : u - (pair && mat_play != 1 ? half_ : 0.0);
    float flash = hitAge < 0.0 ? 0.0 : mat_kick_flash * (fires ? 0.35 : 1.0) * exp(-hitAge * 9.0) * (0.45 + 0.55 * max(dot(gN, to), 0.0));
    if (centre) {                                                      // a body in the gap: the strike goes straight through it
        float a = u - half_ * 0.8;
        float l2 = a < 0.0 ? 0.0 : exp(-a / tail);
        st = bolts(al, az, seed, n, 0.0, w) * l2;
        pl *= 0.6; glow = 0.0; flash = a < 0.0 ? 0.0 : mat_kick_flash * exp(-a * 9.0);
    }
    vec2 ink = max(st, max(pl, sp));
    ink.x = max(ink.x, ink.y);
    vec3 col = mat_color.rgb * (ink.x * 1.9 + flash + glow * 1.2);     // hot = white, then it glows out in its colour
    col = mix(col, mat_color2.rgb, clamp(pow(ink.y, 1.5) * 1.1 + 0.6 * glow * glow, 0.0, 1.0));
    return vec4(max(col, vec3(mat_background)) * mat_bright, 1.0);
}
''',
}

# ------------------------------------------------------------------------------------------------ Yarn
YARN = {
    'slug': 'yarn', 'name': 'Yarn', 'order': 55, 'created': '2026-12-25', 'func': 'yarnShade',
    'summary': 'Made for two spheres: one glowing thread, wound round a ball · it unwinds from one sphere and winds up on the other, a pull on '
               'every beat, the bright end races round both · then back, wound another way',
    'desc': 'One thread of light for two spheres ({map}). It is wound round one of them; on every beat it is pulled a little further, comes off that '
            'sphere turn by turn and winds up on the other one. The bright ends race round both balls. When the thread has moved over completely, '
            'both flash and it goes back, wound round another axis.',
    'inputs': [
        f('mat_pass', 'Yarn Beats', 2.0, 64.0, 16.0),
        f('mat_turns', 'Yarn Turns', 2.0, 9.0, 6.0),
        f('mat_width', 'Yarn Thickness', 0.0, 1.0, 0.5),
        l('mat_wind', 'Yarn Winding', ['Change', 'Round the Ball', 'Crosswise'], 0),
        f('mat_pull', 'Yarn Pull', 0.0, 1.0, 0.8),
        b('mat_on_kick', 'Yarn Pull on Kicks', False),
        f('mat_end', 'Yarn Bright End', 0.0, 1.0, 0.8),
        f('mat_run', 'Yarn Running Light', 0.0, 1.0, 0.5),
        f('mat_spin', 'Yarn Spin', 0.0, 1.0, 0.3),
    ],
    'audio': [f('mat_bass_width', 'Audio Bass Thickness', 0.0, 1.0, 0.4), f('mat_hats', 'Audio Hat Glints', 0.0, 1.0, 0.5),
              f('mat_kick_flash', 'Audio Kick Flash', 0.0, 2.5, 0.6)],
    'colors': [c('mat_color', 'Color Thread', 1.0, 0.16, 0.05), c('mat_color2', 'Color End', 1.0, 0.85, 0.6)],
    'help': '''pass: Beats until the whole thread has moved from one sphere to the other.
turns: How often the thread goes round the ball. Many turns look best with a thin thread.
width: Thickness of the thread.
wind: Round the Ball = turns lie level. Crosswise = turns stand upright. Change = another way each time.
pull: Right = a hard pull on every beat, left = the thread runs evenly.
on_kick: The thread is pulled by the detected kicks instead of the running beat.
end: The bright end that races round the ball.
run: Light that runs along the thread.
spin: The balls turn while the thread comes off.
bass_width: The bass makes the thread thicker.
hats: The hi-hats make glints on the thread.
color: Colour of the thread.
color2: Colour of the bright end and the glints.''',
    'glsl': r'''
// ---------- Droid Yarn ----------
vec4 yarnShade(vec3 dir0) {
    listen();
    bool pair = duoShared(), centre = pair && mat_duo_role == 3;
    vec3 dir = mirrored(dir0);
    float me = pair && mat_duo_role == 2 ? 1.0 : 0.0;
    float s = (mat_on_kick ? kickClock() : beatClock()) - duoLate(), b_ = floor(s + 0.0005), u = clamp(s - b_, 0.0, 1.0);
    float P = max(floor(mat_pass + 0.5), 2.0), N = max(floor(mat_turns + 0.5), 1.0);
    float pass_ = floor(b_ / P), i = mod(b_, P);
    float ease = 1.0 - pow(1.0 - u, 4.0);                              // a pull, then it hangs still
    float go = (i + mix(u, ease, mat_pull)) / P;                       // 0..1 of the thread has moved over
    float giver = mod(pass_, 2.0);                                     // this sphere loses the thread now
    float have = abs(giver - me) < 0.5 ? 1.0 - go : go;                // how much of it is here

    // the axis it is wound round. The giver still has the winding of the pass before
    float w0 = abs(giver - me) < 0.5 ? pass_ - 1.0 : pass_;
    vec3 ax = duoAxis(), sd = vec3(-ax.y, ax.x, 0.0), wa = vec3(0.0, 0.0, 1.0);
    float kind = mat_wind == 1 ? 0.0 : (mat_wind == 2 ? 1.0 : mod(w0, 3.0));
    if (kind > 0.5 && kind < 1.5) wa = ax;                             // crosswise: starts on the side that faces the other sphere
    else if (kind > 1.5) wa = normalize(ax * 0.8 + vec3(0.0, 0.0, 1.0));
    if (me > 0.5) wa = wa - 2.0 * dot(wa, ax) * ax;
    vec3 e1 = normalize(sd - wa * dot(sd, wa)), e2 = cross(wa, e1);
    float turn = mat_spin * s * 0.06 * (me > 0.5 ? -1.0 : 1.0);
    float az = fract(atan(dot(dir, e2), dot(dir, e1)) / TAU + turn);   // 0..1 round the axis
    float hi = acos(clamp(dot(dir, wa), -1.0, 1.0)) / PI * N;          // which turn, from pole to pole
    float k = floor(hi - az + 0.5), off = abs(hi - az - k) / N * PI;   // the nearest turn, distance to its middle (radians)
    float at = k + az;                                                 // the place along the thread, in turns
    float len = have * (N + 0.6) - 0.3;                                // the thread ends here
    float fine = 0.055 + 0.13 * mat_width + 0.09 * mat_bass_width * music() * smoothstep(0.1, 0.8, gBass);
    fine = min(fine, PI / N * 0.40);                                   // the turns never melt together
    float body = 1.0 - smoothstep(fine - 0.03, fine + 0.03, off);
    float there = smoothstep(0.02, -0.02, at - len);
    float back = len - at;                                             // turns behind the end
    float kick = hostBeat() ? exp(-mat_onset_age * 5.0) : gKick;

    float run = 0.5 + 0.5 * cos(TAU * (at * 1.5 - s * 0.5 * (giver > 0.5 ? -1.0 : 1.0)));
    float v = mix(0.75, 0.2 + 0.8 * run * run, mat_run) * (1.0 + mat_kick_flash * 0.6 * kick * music());
    v *= 0.75 + 0.25 * (1.0 - off / fine);                             // round, not flat
    vec3 col = mat_color.rgb * v;
    float tip = mat_end * exp(-max(back, 0.0) * mix(5.0, 2.2, exp(-u * 3.0))) * step(0.004, have) * step(have, 0.996);
    col = mix(col, mat_color2.rgb * 1.2, clamp(tip, 0.0, 1.0));
    float bead = step(0.86, hash1(floor(at * 14.0) + floor(TIME * 12.0) * 3.0));
    col = mix(col, mat_color2.rgb, bead * mat_hats * music() * smoothstep(0.12, 0.5, gHigh));
    col *= body * there;
    // the whole thread has arrived: both flash, the full ball brighter
    float done = i < 0.5 ? exp(-u * 5.0) : 0.0;
    if (s < P) done = 0.0;
    float full = abs(giver - me) < 0.5 ? 1.0 : 0.0;                    // it starts to give now, so it has just got everything
    col += mat_color2.rgb * done * (body * there * 0.8 + full * 0.25 * mat_end);
    if (centre) {                                                      // a body in the middle: the thread runs over it, straight from one to the other
        float d = abs(dir.z - 0.25 * sin(dot(dir, ax) * 5.0 - s * 3.0) * (0.4 + 0.6 * (1.0 - ease)));
        float x = dot(dir, ax) * (giver > 0.5 ? -1.0 : 1.0);
        float pulse = exp(-pow((x - mix(-1.4, 1.4, ease)) / 0.35, 2.0));
        col = (mat_color.rgb * 0.6 + mat_color2.rgb * pulse) * (1.0 - smoothstep(fine - 0.03, fine + 0.03, d));
    }
    return vec4(max(col, vec3(mat_background)) * mat_bright, 1.0);
}
''',
}

# ------------------------------------------------------------------------------------------------ Beam Hit
BEAM = {
    'slug': 'beam-hit', 'name': 'Beam Hit', 'order': 57, 'created': '2026-12-25', 'func': 'beamShade',
    'summary': 'What happens when a real beam hits the ball? · shockwaves that meet again on the far side, the ball burns, shatters, splits the '
               'light like a prism, is shot through, or soaks the beam up and explodes · on the kick, or in sync with the real beams from the desk',
    'desc': 'The answer of the ball to a beam of light that hits it ({map}). Six reactions: Shockwave (rings run round the ball and meet on the '
            'far side), Burn (the spot melts, glows and cools down), Shatter (the panels break into splinters and come back), Prism (the white beam '
            'leaves the far side as a spectrum), Shot Through (a hole in front, a burst behind) and Overload (the ball soaks the light up and explodes '
            'when the beam goes off). Fires on kicks, on the beat, or together with the real beams: learn the dimmer channel of the moving head on '
            'Beam Dimmer A / B. Contains flashing light.',
    'inputs': [
        l('mat_react', 'Hit Reaction', ['Shockwave', 'Burn', 'Shatter', 'Prism', 'Shot Through', 'Overload', 'Change'], 6),
        f('mat_time', 'Hit Reaction Time', 0.5, 6.0, 2.0),
        f('mat_size', 'Hit Force', 0.0, 1.0, 0.6),
        f('mat_edges', 'Hit Panel Edges', 0.0, 1.0, 0.6),
        f('mat_contact', 'Hit Hot Spot', 0.0, 1.0, 0.8),
        l('mat_trigger', 'Beam Trigger', ['Kicks', 'Beat', 'Desk or Pad'], 0),
        l('mat_every', 'Beam Every', ['1', '2', '4', '8', '16'], 2),
        f('mat_hold', 'Beam Length', 0.1, 8.0, 1.0),
        f('mat_in_a', 'Beam Dimmer A', 0.0, 1.0, 0.0),
        f('mat_in_b', 'Beam Dimmer B', 0.0, 1.0, 0.0),
        l('mat_play', 'Beam Two Spheres', ['Both', 'In Turn', 'Ricochet'], 2),
        l('mat_aim', 'Beam From', ['Set by Hand', 'Somewhere Else Each Time'], 1),
        f('mat_angle_a', 'Beam Angle A', 0.0, 360.0, 270.0),
        f('mat_height_a', 'Beam Height A', -90.0, 90.0, 20.0),
        f('mat_angle_b', 'Beam Angle B', 0.0, 360.0, 270.0),
        f('mat_height_b', 'Beam Height B', -90.0, 90.0, 20.0),
    ],
    'host': [f(f'mat_duo_host_{n}_{s}', f'Duo Beam {t} {s.upper()} (player)', -1.0, 1000000.0, -1.0)
             for s in 'ab' for n, t in (('hit', 'On'), ('off', 'Off'), ('num', 'Number'))],
    'audio': [f('mat_kick_flash', 'Audio Kick Flash', 0.0, 2.5, 0.6), f('mat_hats', 'Audio Hat Sparks', 0.0, 1.0, 0.5)],
    'colors': [c('mat_color', 'Color Beam', 1.0, 0.72, 0.36), c('mat_color2', 'Color Glow', 1.0, 0.07, 0.005)],
    'help': '''react: What the ball does when it is hit. Change = another one with every hit.
time: How long the reaction takes, in beats.
size: How hard the beam hits: small and tight, or over the whole ball.
edges: How much the edges of the panels light up with it.
contact: The hot spot where the beam touches the ball, as long as it is on. 0 = leave that place to the real beam.
trigger: Kicks or Beat = hits by itself. Desk or Pad = only when Beam Dimmer A / B goes up, in sync with the real beams.
every: Kicks or beats from one hit to the next. > Trigger = Kicks or Beat
hold: How long the beam stays on, in beats. > Trigger = Kicks or Beat
in_a: The beam on sphere A. Press Learn and move the dimmer channel of the moving head on the desk. Up = hit, down = beam off. > Trigger = Desk or Pad
in_b: The same for the beam on sphere B. > Trigger = Desk or Pad
play: Both = both are hit at once. In Turn = A, then B. Ricochet = the beam bounces off one sphere and hits the other one. > two spheres, Duo Mode = Shared Space
aim: Set by Hand = the hit sits where the real beam comes from.
angle_a: Direction the beam comes from, round sphere A. > From = Set by Hand
height_a: From above (right) or from below (left). > From = Set by Hand
angle_b: Direction the beam comes from, round sphere B. > From = Set by Hand
height_b: From above (right) or from below (left). > From = Set by Hand
kick_flash: While the beam is on, every kick makes the ball flare up.
hats: The hi-hats throw sparks off the ball while it reacts.
color: Colour of the hottest light. Set it to the colour of the real beam.
color2: Colour in which it glows out.''',
    'glsl': r'''
// ---------- Droid Beam Hit ----------
float gU, gV, gNr, gHold, gLevel;                                      // beats since the hit, beats since the beam went off (< 0 = still on), number of the hit, its length, dimmer
vec3 gH;                                                               // the place that is hit
vec3 aimed(float angle, float height) { float a = radians(angle), e = radians(height); return vec3(cos(a) * cos(e), sin(a) * cos(e), sin(e)); }

void whichHit() {
    bool pair = duoShared(), isB = mat_duo_role == 2, second = false;
    float me = isB ? 1.0 : 0.0, late = duoLate(), lag = 0.5;           // lag = flight of the ricochet, in beats
    float N = mat_every == 0 ? 1.0 : (mat_every == 1 ? 2.0 : (mat_every == 2 ? 4.0 : (mat_every == 3 ? 8.0 : 16.0)));
    float s = (mat_trigger == 0 ? kickClock() : beatClock()) - late + 0.0005;
    gHold = min(mat_hold, N * 0.8);
    gLevel = 1.0;
    if (mat_trigger == 2) {
        second = pair && isB && mat_play == 2;                         // the real beam hits A, B gets what bounces off
        bool useB = isB && !second;
        gLevel = useB ? mat_in_b : mat_in_a;
        gU = useB ? mat_duo_host_hit_b : mat_duo_host_hit_a;
        gV = useB ? mat_duo_host_off_b : mat_duo_host_off_a;
        gNr = useB ? mat_duo_host_num_b : mat_duo_host_num_a;
        if (gU < 0.0) {                                                // no host: hits on the beat while the dimmer is up
            s = beatClock() - late;
            gNr = floor(s / N);
            gU = gLevel > 0.1 ? s - gNr * N : 1000.0;
            gV = gU - gHold;
        } else {
            gHold = gV < 0.0 ? gU : gU - gV;
            float d = late + (second ? lag : 0.0);
            gU -= d;
            gV = gV < 0.0 ? -1.0 : gV - d;
            if (gU < 0.0) { gU = 1000.0; gV = 1000.0; }
        }
        gLevel = gV < 0.0 ? 0.45 + 0.55 * gLevel : 1.0;
    } else {
        if (pair && mat_play == 1) { s -= me * N; N *= 2.0; }
        gNr = floor(s / N);
        gU = s - gNr * N;
        if (pair && mat_play == 2 && mat_duo_role != 3) {              // A is hit first, next time B
            second = abs(mod(gNr, 2.0) - me) > 0.5;
            if (second) gU -= lag;
            if (gU < 0.0) { gNr -= 1.0; gU += N + lag; second = false; }     // still the hit before
        }
        gV = gU - gHold;
    }
    if (mat_aim == 0) gH = isB ? aimed(mat_angle_b, mat_height_b) : aimed(mat_angle_a, mat_height_a);
    else gH = aimed(270.0 + 137.5 * gNr + 60.0 * me, 32.0 * sin(gNr * 1.7 + me));
    if (second) gH = normalize(duoAxis() * (isB ? -1.0 : 1.0) + vec3(0.0, 0.0, 0.15));
}
// heat to light: dark, glow, beam colour, white
vec3 heat(float t) {
    t = max(t, 0.0);
    vec3 col = mat_color2.rgb * min(t * t * 2.6 + t * 0.12, 1.0);
    col = mix(col, mat_color.rgb, smoothstep(0.5, 1.05, t));
    return mix(col, vec3(1.0), smoothstep(1.0, 1.6, t));
}
float bump(float x, float w) { return exp(-x * x / (w * w)); }
float since(float x) { return x < 0.0 ? 0.0 : 1.0; }
// a wave front: d = how far it has already passed (radians)
float front(float d) { return d < 0.0 ? bump(d, 0.09) : exp(-d * 2.6) * (0.6 + 0.4 * cos(d * 13.0)); }

float shockwave(float al, float edge, float T) {
    float t = 0.0, far = PI - al, thin = 1.0 / sqrt(max(sin(al), 0.16)) * 0.62;      // a ring gets stronger where it gets smaller
    for (int i = 0; i < 4; i++) {                                      // another ring on every beat while the beam is on
        float fi = float(i), u = gU - fi;
        if (u < 0.0 || (i > 0 && fi > gHold)) break;
        float a = (i == 0 ? 1.0 : 0.7) * (0.75 + 0.9 * mat_size), x = u / T;
        t += a * thin * front(PI * x - al) * exp(-x * 0.55) * 1.5;
        t += a * thin * front(PI * x - TAU + al) * exp(-x * 0.9) * 1.6;               // it ran through the far point and comes back
        t += a * bump(far, 0.3 + 0.55 * clamp(x - 1.0, 0.0, 1.0)) * since(x - 0.94) * exp(-max(x - 0.94, 0.0) * T * 2.2) * 1.9;
        t += a * edge * mat_edges * since(PI * x - al) * exp(-max(PI * x - al, 0.0) * 0.8) * 0.75;
    }
    return t + bump(al, 0.35 + 0.5 * mat_size + 0.5 * gU) * exp(-gU * 4.0) * 2.0;
}
float burn(vec3 dir, float al, float edge, float T) {
    float on = min(gU, gHold), v = max(gV, 0.0);
    float R = (0.6 + 2.6 * mat_size) * (1.0 - exp(-1.9 * on / T)) + 0.15;
    vec3 q = dir * 3.1 + vec3(gNr * 3.7, 0.0, -TIME * 0.35);
    float n = vnoise(q) * 0.65 + vnoise(q * 2.3 + vec3(0.0, 0.0, -TIME * 0.6)) * 0.35;
    float t = clamp((R - al) * 1.5, -1.0, 1.05) + (n - 0.5) * 1.3;
    t += 0.35 * bump(al, 0.6) * (gV < 0.0 ? 1.0 : exp(-v * 3.0));
    t -= v / T * (0.75 + 0.7 * n);                                     // cools down, embers last
    float crack = edge * mat_edges * smoothstep(R + 0.9, R - 0.1, al) * (0.95 - 0.42 * v / T);     // the seams glow ahead of the fire, and longer
    return max(max(t, crack), bump(al, 0.7) * exp(-gU * 5.0) * 2.0);
}
float shatter(float edge, float T) {
    float at = acos(clamp(dot(gN, gH), -1.0, 1.0)) / PI, lot = hash1(float(gPanel) * 7.3 + gNr);
    float w = gU - T * (0.42 * at * (1.4 - 0.8 * mat_size) + 0.1 * lot);            // beats since this panel broke
    float gone = smoothstep(T * 2.0 + 2.5, T * 2.0 + 1.0, gU);
    float whole = 0.36 - 0.1 * ringOf(gUV), blow = bump(acos(clamp(dot(gN, gH), -1.0, 1.0)), 0.9) * exp(-gU * 6.0) * 1.8;
    if (w < 0.0) return max(whole * min(gU * 8.0, 1.0), blow);
    float back = gU - T * (1.05 + 0.5 * (1.0 - at) + 0.1 * lot);       // it comes together again, from the far side
    if (back > 0.0) return (max(whole, step(1.0 - back * 4.0 / T, ringOf(gUV)) * exp(-back * 5.0) * 1.1) * smoothstep(0.0, 0.12, back)) * gone;
    vec2 k = floor(gUV * 2.0), p = abs(fract(gUV * 2.0) - 0.5) * 2.0;  // four splinters a panel, each tumbles away on its own
    float id = hash1(float(gPanel) * 4.0 + k.x * 2.0 + k.y + gNr * 31.0), x = w / T * (1.05 + 1.35 * id);
    float turn = abs(cos(w * (4.0 + 7.0 * id) + id * 6.0)), size = (1.05 - x);
    float shard = step(max(p.x / max(turn, 0.25), p.y), size) * (0.35 + 0.95 * turn) * exp(-x * 0.7);
    float flash = exp(-w * 9.0) * 1.7, crack = edge * mat_edges * exp(-w / T * 2.2) * 0.9;
    return max(max(flash, crack), max(shard, blow));
}
vec3 prism(vec3 dir, float al, float T) {
    vec3 d = normalize(mix(dir, gN, 0.45));                            // every panel is a mirror of its own
    float roll = gNr * 1.1 + gU * 0.12;
    vec3 a = normalize(cross(abs(gH.z) > 0.9 ? vec3(1.0, 0.0, 0.0) : vec3(0.0, 0.0, 1.0), gH)), b_ = cross(gH, a);
    vec3 e1 = a * cos(roll) + b_ * sin(roll), e2 = cross(gH, e1);
    float open = 1.0 - exp(-max(gU - 0.12, 0.0) * 5.0), v = max(gV, 0.0), out_ = exp(-v / T * 2.4);
    float wide = (0.5 + 1.1 * mat_size) * open * (1.0 + 0.6 * v / T);
    float x = atan(dot(d, e1), -dot(d, gH)), y = dot(d, e2);
    float q = x / max(wide, 0.02) * 0.5 + 0.5;
    float fan = smoothstep(-0.03, 0.03, q) * smoothstep(1.03, 0.97, q);
    float tall = 0.35 + 0.65 * mat_size;
    fan *= smoothstep(tall + 0.12, tall - 0.12, abs(y)) * out_;
    vec3 col = hsv(clamp(q, 0.0, 1.0) * 0.78, 1.0, 1.0) * fan * (1.0 + 0.4 * exp(-gU * 3.0));
    float run = smoothstep(0.0, 0.25, gU + 0.05 - al * 0.06);          // the white beam runs round to the fan
    float white = bump(dot(dir, e2), 0.13) * (1.0 - fan) * smoothstep(wide * 0.9, wide + 0.25, abs(x)) * run * exp(-v * 5.0);
    return col + vec3(white) + vec3(1.0) * bump(al, 0.6) * exp(-gU * 5.0) * 1.5;
}
float shotThrough(vec3 dir, float al, float edge, float T) {
    vec3 a = normalize(cross(abs(gH.z) > 0.9 ? vec3(1.0, 0.0, 0.0) : vec3(0.0, 0.0, 1.0), gH));
    float az = atan(dot(dir, cross(gH, a)), dot(dir, a)), far = PI - al, u = gU - 0.12, v = max(gV, 0.0);
    float r = 0.3 + 0.35 * mat_size * (1.0 - exp(-gU * 2.0));          // the hole and its glowing rim
    float t = bump(al - r, 0.17) * 1.5 * exp(-v / T * 2.0) + bump(al, 0.8) * exp(-gU * 6.0) * 1.8;
    if (al < r - 0.12) t = gV < 0.0 ? 0.0 : t * 0.3;
    if (u > 0.0) {                                                     // the far side bursts
        float n = 16.0, id = floor((az / TAU + 0.5) * n), lot = hash1(id + gNr * 19.0), side = abs(fract((az / TAU + 0.5) * n) - 0.5) * 2.0;
        float reach = (0.7 + 2.0 * mat_size) * (0.45 + 0.75 * lot) * (1.0 - exp(-u * 2.6 / T * (0.8 + lot))), d = reach - far;
        float jet = d > 0.0 ? exp(-d * 1.1) : bump(d, 0.07);
        t = max(t, jet * smoothstep(1.05, 0.55, side + 0.25 * far) * 1.5 * exp(-v / T * (1.4 + lot)));
        t = max(t, bump(far, 0.42 + 0.2 * mat_size) * 1.9 * exp(-v / T * 2.6));
        t = max(t, exp(-u * 7.0) * 1.1);                               // the whole ball for a blink
    }
    return max(t, edge * mat_edges * 0.75 * exp(-gU / T * 1.3));
}
float overload(float al, float edge, float T) {
    float lot = hash1(float(gPanel) * 3.1 + gNr * 5.0);
    if (gV < 0.0) {                                                    // soaks the light up, starting where it is hit
        float full = 1.0 - exp(-gU / T * 2.4), d = PI * 1.15 * full - al;
        float shake = 0.75 + 0.5 * full * (hash1(lot * 90.0 + floor(TIME * 24.0)) - 0.5);
        float t = smoothstep(-0.15, 0.15, d) * (0.3 + 0.62 * full * full) * shake + bump(d, 0.16) * 0.8;
        return max(t, edge * mat_edges * smoothstep(-0.7, 0.0, d) * (0.55 + 0.5 * full));
    }
    float full = 1.0 - exp(-gHold / T * 2.4), v = gV;                  // the beam is off: everything comes out at once
    float t = exp(-v * 3.6) * 2.1 * (0.4 + 0.6 * full);
    float on = step(hash1(lot * 77.0 + floor(v * 8.0) * 3.0), exp(-v / T * 1.5) * 0.9);     // panels blow like fuses
    t = max(t, on * exp(-v / T * 1.4) * 1.15 * full);
    t += front(PI * v / T * 1.6 - al) * exp(-v / T) * full * (0.5 + 0.7 * mat_size);
    return max(t, edge * mat_edges * 0.9 * exp(-v / T * 1.6) * full);
}

vec4 beamShade(vec3 dir0) {
    listen();
    vec3 dir = mirrored(dir0);
    findPanel(dir);
    whichHit();
    int kind = mat_react;
    if (kind == 6) { float m = mod(gNr, 6.0); kind = m < 0.5 ? 0 : (m < 1.5 ? 4 : (m < 2.5 ? 2 : (m < 3.5 ? 1 : (m < 4.5 ? 3 : 5)))); }
    if (kind == 5 && mat_trigger != 2) {                               // Overload needs time to fill up; it blows on a beat
        float n = mat_every == 0 ? 0.5 : (mat_every == 1 ? 1.0 : 2.0);
        gHold = max(gHold, n);
        gV = gU - gHold;
    }
    float T = max(mat_time, 0.25), al = acos(clamp(dot(dir, gH), -1.0, 1.0));
    float edge = smoothstep(1.0 - 2.0 / GRID, 1.0 - 1.0 / GRID, ringOf(gUV));
    vec3 col = vec3(0.0);
    if (gU < 900.0) {
        float t = 0.0;
        if (kind == 0) t = shockwave(al, edge, T);
        else if (kind == 1) t = burn(dir, al, edge, T);
        else if (kind == 2) t = shatter(edge, T);
        else if (kind == 4) t = shotThrough(dir, al, edge, T);
        else if (kind == 5) t = overload(al, edge, T);
        float kick = hostBeat() ? exp(-mat_onset_age * 5.0) : gKick, on = music();
        float lift = 1.0 + (gV < 0.0 ? 0.5 : 0.2) * mat_kick_flash * kick * on * smoothstep(0.4, 1.2, gU);
        col = kind == 3 ? prism(dir, al, T) * lift : heat(t * lift);
        // sparks: single LEDs, thrown off by the hi-hats while the ball reacts
        vec2 cell = floor(gUV * GRID);
        float lot = hash1(cell.x * 13.0 + cell.y * 101.0 + float(gPanel) * 7.0 + mod(floor(TIME * 20.0), 97.0) * 31.0);
        float spark = step(0.94, lot) * mat_hats * on * smoothstep(0.1, 0.45, gHigh) * exp(-max(gV, 0.0) / T * 2.0);
        spark *= smoothstep(0.03, 0.25, max(col.r, max(col.g, col.b)));                 // only where something glows
        col = max(col, mix(mat_color.rgb, vec3(1.0), 0.5) * spark);
    }
    // the hot spot, as long as the beam is on
    float level = mat_trigger == 2 ? (mat_duo_role == 2 && !(duoShared() && mat_play == 2) ? mat_in_b : mat_in_a) : (gV < 0.0 ? 1.0 : 0.0);
    float hot = mat_contact * level * bump(al, 0.2 + 0.22 * mat_size) * (1.7 + 0.15 * sin(TIME * 41.0));
    if (kind != 4) col = max(col, kind == 3 ? vec3(min(hot, 1.0)) : heat(hot));
    return vec4(max(col * gLevel, vec3(mat_background)) * mat_bright, 1.0);
}
''',
}

ALL = (FLIP, SWAP, SHADOW, TUG, ARC, YARN, BEAM)


def make(sh, mapping):
    src = duo.strip(open(os.path.join(ROOT, f'shaders/lighthouse/isf/Droid_Lighthouse_{mapping}.fs'), encoding='utf-8').read())
    m = HEADER_RE.search(src)
    head, body = json.loads(m.group(1)), src[m.end():]
    head['DESCRIPTION'] = sh['desc'].format(map=MAP[mapping]) + TAIL[mapping]
    keep = [i for i in head['INPUTS'] if i['LABEL'].split(' ')[0] in KEEP_GROUPS and i['NAME'] not in DROP]
    group = lambda *g: [i for i in keep if i['LABEL'].split(' ')[0] in g]
    head['INPUTS'] = sh['inputs'] + group('Duo') + sh.get('host', []) + group('Audio', 'Beat') + sh['audio'] + sh['colors'] + END + group('Mapping', 'Matrix')
    a = body.index('// ---------- Droid Lighthouse ----------')
    e = body.index('\n}\n', body.index('vec4 lighthouseShade(vec3 dir) {')) + 3
    body = body[:a] + COMMON + sh['glsl'] + body[e:]
    body = body.replace('return lighthouseShade(dir);', f"return {sh['func']}(dir);")
    if 'lighthouse' in body.lower():
        raise SystemExit(f"{sh['slug']}: Lighthouse left over")
    d = os.path.join(ROOT, 'shaders', sh['slug'], 'isf')
    os.makedirs(d, exist_ok=True)
    open(os.path.join(d, f"Droid_{sh['name'].replace(' ', '')}_{mapping}.fs"), 'w', encoding='utf-8').write(
        '/*' + json.dumps(head, indent=4, ensure_ascii=False) + '*/' + body)


def write_help():
    """The sentences for the controls: replaces the sections of these shaders in shaders/help.txt."""
    p = os.path.join(ROOT, 'shaders', 'help.txt')
    parts = re.split(r'(?m)^(?=## )', open(p, encoding='utf-8').read())
    names = {sh['name'] for sh in ALL}
    intro, secs = parts[:2], [s for s in parts[2:] if s.split('\n', 1)[0][3:].strip() not in names]     # intro = the notes and "## *"
    secs += [f"## {sh['name']}\n{sh['help']}\n\n" for sh in ALL]
    secs = [s.rstrip('\n') + '\n\n' for s in secs]
    secs.sort(key=lambda s: s.split('\n', 1)[0].lower())
    open(p, 'w', encoding='utf-8').write(''.join(intro) + ''.join(secs).rstrip('\n') + '\n')


if __name__ == '__main__':
    for sh in ALL:
        for mp in MAP:
            make(sh, mp)
        json.dump({'name': sh['name'], 'summary': sh['summary'], 'created': sh.get('created', '2026-12-24'), 'order': sh['order']},
                  open(os.path.join(ROOT, 'shaders', sh['slug'], 'shader.json'), 'w', encoding='utf-8'), indent=2, ensure_ascii=False)
        open(os.path.join(ROOT, 'shaders', sh['slug'], 'shader.json'), 'a').write('\n')
        print('made', sh['slug'])
    write_help()
