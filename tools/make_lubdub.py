#!/usr/bin/env python3
"""The shaders that came from the lubdub badge: Flow, Ink, Kaleidoscope, Note Wheel, Orrery, Oscillators, Beat Ripples.

They began as the music visualizers of the lubdub badge (3 rings of 10 / 16 / 24 LEDs) and are remade here for the
whole ball and for two balls. Generates shaders/<slug>/isf/*.fs from the Noise shader's frame (audio, Duo, mapping
and matrix code stay the same). Change these shaders here, not in the .fs files.
Run from the repository root:  python3 tools/make_lubdub.py && python3 tools/build.py

All seven are pure shaders. What they must remember (hits, how big the music is, drops, the palette, a few seconds of
spectrum, the fluid, the oscillators) lives in a persistent state pass (ISF PASSES), like in Oil. In hosts without
persistent buffers they run on a steady 120 BPM pattern and the spectrum alone; Ink and Oscillators show a simpler picture.

One memory serves both spheres (the player runs the state pass once per frame), so nothing in the state pass may depend
on mat_duo_role: Ink and Oscillators keep one map of the sphere for A and one for B.
"""
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bodies          # noqa: E402
import duo             # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
HEADER_RE = re.compile(r'/\*(\{[\s\S]*?\})\*/')
KEEP = ('mat_fft', 'mat_gain', 'mat_thresh', 'mat_kicks', 'mat_host_beat', 'mat_bright')
MAP = {'Equirect': 'equirect mapping, north pole = hanging point', 'Atlas': 'LED atlas mapping, 255 fixtures',
       'Matrix': 'LED matrix atlas, 30 droidmatrix fixtures'}
TAIL = {'Equirect': '', 'Atlas': ' Use "Show Panels" to check the tiles: white = hanging point.',
        'Matrix': ' Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.'}


def f(name, label, lo, hi, d):
    return {'NAME': name, 'LABEL': label, 'TYPE': 'float', 'MIN': lo, 'MAX': hi, 'DEFAULT': d}


def b(name, label, d):
    return {'NAME': name, 'LABEL': label, 'TYPE': 'bool', 'DEFAULT': d}


def l(name, label, labels, d=0, values=None):
    return {'NAME': name, 'LABEL': label, 'TYPE': 'long', 'VALUES': values or list(range(len(labels))), 'LABELS': labels, 'DEFAULT': d}


BEAT_IN = [f('mat_kick_age', 'Beat Kick Age', 0.0, 10.0, 10.0), f('mat_snare_age', 'Beat Snare Age', 0.0, 10.0, 10.0),
           f('mat_hat_age', 'Beat Hat Age', 0.0, 10.0, 10.0)]
LOOK_IN = [l('mat_palette', 'Color Palette', ['Journey', 'Spectrum', 'Aurora', 'Ember', 'Deep Sea', 'Neon', 'Opal'], 0),
           f('mat_hue', 'Color Shift', 0.0, 1.0, 0.0),
           f('mat_build', 'Audio Build & Drop', 0.0, 2.0, 1.0),
           f('mat_chunk', 'Badge Chunk', 0.0, 1.0, 0.0), f('mat_dot', 'Badge LED Size', 0.1, 2.0, 0.55)]

COMMON = r'''// ---------- shared by all shaders of tools/make_lubdub.py ----------
// The memory: a persistent target MW x MH; its rows from MY on are kept by memUpdate():
//   row 0, x = 0  ages of the player's kick, snare, hat in the last frame (without a player: slow levels), 1
//          x = 1  seconds since the last kick, kicks so far, seconds since the last snare, snares so far
//          x = 2  seconds since the last hat, hats so far, seconds since the last drop, drops so far
//          x = 3  smoothed bass, mids, treble; 1 = the memory works
//          x = 4  loudness (log): quick, slow, the loudest lately; how big the music is, 0..1
//          x = 5  running phases: all together, bass, mids, treble. They run as fast as the band is loud
//          x = 6  palette before, palette now, seconds since the change; the mood (timbre) 0 dark .. 1 bright
//          x = 7  picture number (steps on drops), seconds since, head of the spectrum history, the kick push
//          x = 8  seconds since the last kick with full bass, the strongest bass lately
//   row 1, x = 0..4 the last kicks, 5..8 the last snares, 9..11 the last hats: age, seed, strength, pitch colour 0..1
//   row 2, 32 bands: quick level, slow average, peak
//   row 3 .. the spectrum history (Kaleidoscope), a ring of HN rows, 32 a second
const float HRATE = 32.0;
vec4 memPx(vec2 p) { return IMG_NORM_PIXEL(lubbuf, (p + 0.5) / vec2(MW, MH)); }
vec4 mem(float x, float row) { return memPx(vec2(x, MY + row)); }
bool hasMem() { return mem(3.0, 0.0).a > 0.5; }

float ang(vec3 a, vec3 c) { return acos(clamp(dot(a, c), -1.0, 1.0)); }
vec3 rotZ(vec3 p, float a) { float c = cos(a), s = sin(a); return vec3(c * p.x - s * p.y, s * p.x + c * p.y, p.z); }
vec3 rotX(vec3 p, float a) { float c = cos(a), s = sin(a); return vec3(p.x, c * p.y - s * p.z, s * p.y + c * p.z); }
vec3 rndDir(float s) {
    float z = h1(s) * 2.0 - 1.0, a = h1(s + 3.7) * TAU;
    return vec3(sqrt(max(1.0 - z * z, 0.0)) * vec2(cos(a), sin(a)), z);
}
void tangents(vec3 n, out vec3 t1, out vec3 t2) {
    t1 = normalize(cross(abs(n.z) < 0.9 ? vec3(0.0, 0.0, 1.0) : vec3(1.0, 0.0, 0.0), n));
    t2 = cross(n, t1);
}
float bell(float x, float w) { return exp(-x * x / (w * w)); }

// ---- keeping the memory (pass 0) ----
float rangeLvl(int k) {                                      // what kick, snare and hat live in
    if (k == 0) return (fftRaw(0.02) + fftRaw(0.05) + fftRaw(0.08)) / 3.0;
    if (k == 1) return (fftRaw(0.29) + fftRaw(0.35) + fftRaw(0.42) + fftRaw(0.48)) / 4.0;
    return (fftRaw(0.76) + fftRaw(0.83) + fftRaw(0.90) + fftRaw(0.96)) / 4.0;
}
bool newHit(int k) {
    vec4 L = mem(0.0, 0.0), K = mem(1.0, 0.0), H = mem(2.0, 0.0);
    if (!hasMem()) return false;
    if (hostBeat()) return k == 0 ? mat_kick_age < L.x - 0.01 : (k == 1 ? mat_snare_age < L.y - 0.01 : mat_hat_age < L.z - 0.01);
    float v = rangeLvl(k);
    if (k == 0) return v - L.x > 0.05 + 0.6 * mat_thresh && K.x > 0.18;
    if (k == 1) return v - L.y > 0.04 + 0.5 * mat_thresh && K.z > 0.18;
    return v - L.z > 0.03 + 0.4 * mat_thresh && H.x > 0.10;
}
// a kick with the full bass under it: the snare rolls and fills of a build-up are not
bool heavyKick() { return newHit(0) && fftRaw(0.016) > 0.72 * max(mem(8.0, 0.0).y, 0.2); }
// a drop: the kick comes back after a breakdown without one, or the music gets much louder at once
bool newDrop() {
    vec4 E = mem(4.0, 0.0);
    if (!hasMem() || mem(2.0, 0.0).z < 8.0) return false;
    return heavyKick() && (mem(8.0, 0.0).x > 3.5 || (E.x - E.y > 1.1 && E.w > 0.45));
}
float loudness() { float s = 0.0; for (int i = 0; i < 16; i++) s += fftRaw((float(i) + 0.5) / 16.0); return s / 16.0; }
float hitColour(int kind) {                                  // where the sound that came with the hit sits, 0 low .. 1 high
    float sw = 0.0, sx = 0.0;
    for (int i = 0; i < 16; i++) {
        float x = (float(i) + 0.5) / 16.0, d = max(fftRaw(x) - mem(floor(x * 32.0), 2.0).y, 0.0);
        sw += d * d; sx += d * d * x;
    }
    float base = kind == 0 ? 0.05 : (kind == 1 ? 0.45 : 0.85);
    return clamp(mix(base, sw > 1e-4 ? sx / sw : base, 0.4), 0.0, 1.0);
}
vec4 memUpdate(float x, float row) {
    float dt = clamp(TIMEDELTA, 0.0, 0.1);
    bool live = hasMem();
    vec4 S = mem(x, row);
    if (row > 2.5) {                                         // the spectrum history: fill the rows the head has passed
        if (x > 31.5) return vec4(0.0);
        float hn = MH - MY - 3.0, h0 = floor(mem(7.0, 0.0).z), h1_ = floor(mem(7.0, 0.0).z + dt * HRATE), back = mod(h1_ - (row - 3.0), hn);
        return back < h1_ - h0 - 0.5 ? vec4(fftRaw((x + 0.5) / 32.0), 0.0, 0.0, 1.0) : S;
    }
    if (row > 1.5) {
        if (x > 31.5) return vec4(0.0);
        float v = fftRaw((x + 0.5) / 32.0);
        return vec4(mix(S.x, v, clamp(dt * (v > S.x ? 40.0 : 9.0), 0.0, 1.0)), mix(S.y, v, clamp(dt / 1.5, 0.0, 1.0)), max(v, S.z * exp(-dt / 12.0)), 1.0);
    }
    if (row > 0.5) {
        if (x > 11.5) return vec4(0.0);
        int k = x < 4.5 ? 0 : (x < 8.5 ? 1 : 2);
        float n0 = k == 0 ? 0.0 : (k == 1 ? 5.0 : 9.0), n = k == 0 ? 5.0 : (k == 1 ? 4.0 : 3.0);
        float c = k == 0 ? mem(1.0, 0.0).y : (k == 1 ? mem(1.0, 0.0).w : mem(2.0, 0.0).y);
        if (newHit(k) && abs(mod(c, n) - (x - n0)) < 0.5)
            return vec4(0.0, mod(c * 7.31 + float(k) * 41.7 + 1.0, 997.0), clamp(0.55 + 0.6 * rangeLvl(k), 0.5, 1.25), hitColour(k));
        return vec4(min(S.x + dt, 60.0), S.yzw);
    }
    vec4 C = mem(1.0, 0.0), D = mem(2.0, 0.0), E = mem(4.0, 0.0);
    if (x < 0.5) {
        if (hostBeat()) return vec4(mat_kick_age, mat_snare_age, mat_hat_age, 1.0);
        vec3 v = vec3(rangeLvl(0), rangeLvl(1), rangeLvl(2));
        vec3 r = vec3(newHit(0) ? 1.0 : 0.0, newHit(1) ? 1.0 : 0.0, newHit(2) ? 1.0 : 0.0);
        vec3 a = vec3(v.x < S.x ? 12.0 : 1.5, v.y < S.y ? 14.0 : 2.0, v.z < S.z ? 20.0 : 3.0);     // floors: fall fast, rise slowly
        return vec4(mix(mix(S.xyz, v, clamp(dt * a, 0.0, 1.0)), v, r), 1.0);
    }
    if (x < 1.5) { bool k = newHit(0), s = newHit(1); return vec4(k ? 0.0 : min(S.x + dt, 60.0), k ? mod(S.y + 1.0, 600.0) : S.y, s ? 0.0 : min(S.z + dt, 60.0), s ? mod(S.w + 1.0, 600.0) : S.w); }
    if (x < 2.5) { bool h = newHit(2), p = newDrop(); return vec4(h ? 0.0 : min(S.x + dt, 60.0), h ? mod(S.y + 1.0, 600.0) : S.y, !live ? 9.0 : (p ? 0.0 : min(S.z + dt, 600.0)), p ? mod(S.w + 1.0, 600.0) : S.w); }
    if (x < 3.5) {
        vec3 v = vec3(rangeLvl(0), rangeLvl(1), rangeLvl(2));
        vec3 a = vec3(v.x > S.x ? 22.0 : 6.0, v.y > S.y ? 22.0 : 6.0, v.z > S.z ? 28.0 : 9.0);
        return vec4(mix(S.xyz, v, clamp(dt * a, 0.0, 1.0)), 1.0);
    }
    if (x < 4.5) {                                           // how big is the music, against the loudest of the last ~1.5 min?
        float l_ = loudness(), lv = 2.0 * log(max(l_, 1e-3));
        if (!live) return vec4(lv, lv, lv + 1.0, 0.3);
        bool on = l_ > 0.03;
        float q = mix(S.x, lv, clamp(dt / 0.4, 0.0, 1.0)), hi = on ? (q > S.z ? q : S.z - (S.z - q) * clamp(dt / 90.0, 0.0, 1.0)) : S.z;
        float t = on ? clamp(1.0 - (hi - q) / 3.0, 0.0, 1.0) : 0.0;
        return vec4(q, newDrop() ? q : mix(S.y, lv, clamp(dt / 6.0, 0.0, 1.0)), hi, mix(S.w, t, clamp(dt / (t > S.w ? 0.3 : 1.5), 0.0, 1.0)));
    }
    if (x < 5.5) {
        vec4 L = mem(3.0, 0.0);
        return mod(S + dt * vec4(0.30 + 1.1 * E.w + 0.5 * L.x + 1.6 * exp(-C.x * 6.0) * step(0.03, L.x), L.xyz), 6283.18531);
    }
    if (x < 6.5) {                                           // the palette moves on with every drop, or on a kick after 40 s
        float sw = 0.0, sx = 0.0;
        for (int i = 0; i < 16; i++) { float q = (float(i) + 0.5) / 16.0, v = fftRaw(q); sw += v; sx += v * q; }
        float m = sw > 0.05 ? clamp((sx / sw - 0.2) / 0.4, 0.0, 1.0) : S.w;
        m = mix(S.w, m, clamp(dt / 3.0, 0.0, 1.0));
        if (!live) return vec4(1.0, 1.0, 60.0, 0.4);
        if (newDrop() || (S.z > 40.0 && newHit(0))) return vec4(S.y, mod(S.y + 1.0, 6.0), 0.0, m);
        return vec4(S.xy, min(S.z + dt, 600.0), m);
    }
    if (x < 7.5) {                                           // the picture number: on drops, or on a kick after 16 s
        bool nx = live && (newDrop() || (S.y > 16.0 && newHit(0)));
        return vec4(nx ? mod(S.x + 1.0, 720.0) : S.x, nx ? 0.0 : min(S.y + dt, 600.0), mod(S.z + dt * HRATE, 32.0 * 3600.0),
                    S.w * exp(-dt / 0.35) + (newHit(0) ? 1.0 : 0.0));
    }
    if (x < 8.5) {
        float v = fftRaw(0.016);                             // the lowest band: only it tells a kick from a snare roll
        return vec4(heavyKick() ? 0.0 : min(S.x + dt, 60.0), max(v, S.y * exp(-dt / 40.0)), 0.0, 1.0);
    }
    return vec4(0.0);
}

// ---- what the picture hears (pass 1) ----
float gBass = 0.0, gMid = 0.0, gTre = 0.0, gE = 0.5, gDrop = 60.0, gKick = 0.0, gMood = 0.4, gPush = 0.0, gLate = 0.0, gMusic = 0.0, gBuild = 0.0;   // gBuild: 0..1 while the kick is away and the music plays on
vec4 gPh = vec4(0.0), gPal = vec4(1.0, 1.0, 60.0, 0.4);
vec2 gPic = vec2(0.0, 60.0);
bool gMem = false;
float beatNow() { return (mat_duo_host_beat >= 0.0 ? mat_duo_host_beat : TIME * 2.0) - duoShift(); }
// hit i of the memory: 0..4 kicks, 5..8 snares, 9..11 hats: age, seed, strength (0 = none), pitch colour
vec4 hit(int i) {
    float x = float(i), m = 1.0;
    if (duoPlay()) {
        if (mat_duo_mode == 5) {                             // Split Frequencies: A gets only the kicks, B the hats, in the kicks' place
            if (mat_duo_role == 1 && x > 4.5) return vec4(0.0);
            if (mat_duo_role == 2) { if (x > 2.5) return vec4(0.0); x += 9.0; }
        } else m = duoHear(mat_duo_role);
    }
    vec4 h;
    if (gMem) h = mem(x, 1.0);
    else {                                                   // no memory: kick on every beat, snare on every second, hats between
        float T = TIME * 2.0, n = floor(T);
        if (x < 4.5) h = vec4((T - n + x) * 0.5, (n - x) * 7.31, 0.9, 0.08);
        else if (x < 8.5) { float s = floor((T - 1.0) / 2.0) - (x - 5.0); h = vec4((T - 1.0 - 2.0 * s) * 0.5, s * 7.31 + 41.7, 0.8, 0.5); }
        else { float s = floor(T - 0.5) - (x - 9.0); h = vec4((T - 0.5 - s) * 0.5, s * 7.31 + 83.4, 0.7, 0.88); }
        h.z *= smoothstep(0.02, 0.2, gBass + gMid + gTre);
    }
    h.x -= gLate;                                            // echo: sphere B gets them later
    if (h.x < 0.0 || h.y <= 0.0) return vec4(0.0);
    h.z *= m;
    return h;
}
void listen() {
    gMem = hasMem();
    gLate = duoShift() * 0.5;
    float hear = 1.0;
    if (gMem) {
        vec4 L = mem(3.0, 0.0), P = mem(7.0, 0.0);
        gBass = L.x; gMid = L.y; gTre = L.z;
        gE = mem(4.0, 0.0).w; gDrop = mem(2.0, 0.0).z; gPh = mem(5.0, 0.0); gPal = mem(6.0, 0.0); gMood = gPal.w;
        gPic = P.xy; gPush = P.w;
    } else {
        gBass = rangeLvl(0); gMid = rangeLvl(1); gTre = rangeLvl(2);
        gPh = vec4(TIME * 0.9, TIME * 0.4, TIME * 0.4, TIME * 0.4);
        float n = floor(TIME / 24.0); gPic = vec2(n, TIME - n * 24.0);
        gPal = vec4(mod(n, 6.0), mod(n + 1.0, 6.0), TIME - n * 24.0, 0.4);
    }
    if (duoPlay()) {
        if (mat_duo_mode == 5) { float q = mat_duo_role == 1 ? gBass : (mat_duo_role == 2 ? gTre : gMid); gBass = q; gMid = q; gTre = q; }
        else { hear = duoHear(mat_duo_role); gBass *= hear; gMid *= hear; gTre *= hear; }
    }
    gKick = 0.0;
    for (int i = 0; i < 5; i++) { vec4 h = hit(i); if (h.z > 0.0) gKick = max(gKick, h.z * exp(-h.x / 0.18)); }
    gMusic = music();
    if (gMem) { float w = mem(8.0, 0.0).x; gBuild = smoothstep(2.0, 14.0, w) * (1.0 - smoothstep(50.0, 59.0, w)) * gMusic; }
}

// ---- colour: rich, loopable palettes. Journey wanders through all of them, one step on every drop ----
vec3 grad4(vec3 a, vec3 b, vec3 c, vec3 d, float t) {
    t = fract(t) * 4.0;
    float k = smoothstep(0.0, 1.0, fract(t));
    return t < 1.0 ? mix(a, b, k) : (t < 2.0 ? mix(b, c, k) : (t < 3.0 ? mix(c, d, k) : mix(d, a, k)));
}
vec3 palN(float n, float t) {
    if (n < 0.5) return hsv(t, 1.0, 1.0);                                                                                                   // Spectrum
    if (n < 1.5) return grad4(vec3(0.0, 1.0, 0.35), vec3(0.0, 0.55, 1.0), vec3(0.55, 0.0, 1.0), vec3(0.0, 0.15, 0.9), t);                   // Aurora
    if (n < 2.5) return grad4(vec3(1.0, 0.03, 0.0), vec3(1.0, 0.42, 0.0), vec3(1.0, 0.0, 0.16), vec3(0.45, 0.0, 0.55), t);                  // Ember
    if (n < 3.5) return grad4(vec3(0.0, 0.08, 1.0), vec3(0.0, 0.75, 0.9), vec3(0.0, 1.0, 0.45), vec3(0.15, 0.0, 0.85), t);                  // Deep Sea
    if (n < 4.5) return grad4(vec3(1.0, 0.0, 0.5), vec3(0.4, 0.0, 1.0), vec3(0.0, 0.8, 1.0), vec3(1.0, 0.3, 0.0), t);                       // Neon
    return grad4(vec3(0.25, 0.75, 1.0), vec3(0.10, 0.15, 1.0), vec3(1.0, 0.35, 0.10), vec3(0.95, 0.10, 0.55), t);                           // Opal
}
vec3 pal(float t) {
    t += mat_hue;
    if (mat_palette > 0) return palN(float(mat_palette) - 1.0, t);
    float k = smoothstep(0.0, 2.5, gPal.z);
    if (k > 0.999) return palN(gPal.y, t);
    vec3 c = mix(palN(gPal.x, t), palN(gPal.y, t), k);       // on the way it stays vivid, not grey
    float hi = max(c.r, max(c.g, c.b)), lo = min(c.r, min(c.g, c.b));
    return (c - 0.8 * lo) * hi / max(hi - 0.8 * lo, 1e-3);
}
'''

LOOK = r'''
// ---------- Chunk: fewer, bigger LEDs behind a diffuser, down to the lubdub badge's 3 rings of 10 / 16 / 24 ----------
vec3 chunkRender(vec3 d) {
    float c = ang(d, vec3(0.0, 0.0, 1.0)) / PI, az = mod(atan(d.y, d.x), TAU);
    float rho = (4.0 * c - 0.5) / 3.0, N = floor(mix(24.0, 3.0, mat_chunk) + 0.5);
    bool badge = N < 3.5;
    float k0 = floor(rho * N), kmin = badge ? 0.0 : floor(-N / 6.0), kmax = badge ? N - 1.0 : N + floor(N / 6.0), sp = PI * 0.75 / N;
    vec3 sum = vec3(0.0);
    for (int dk = -1; dk <= 1; dk++) {
        float k = k0 + float(dk), cc = (3.0 * (k + 0.5) / N + 0.5) / 4.0;
        if (k < kmin || k > kmax || cc < 0.0 || cc > 1.0) continue;
        float circ = TAU * sin(cc * PI), segs = badge ? (k < 0.5 ? 10.0 : (k < 1.5 ? 16.0 : 24.0)) : max(1.0, floor(circ / sp + 0.5));
        float sig = 0.5 * max(mat_dot, 0.05) * min(sp, circ / segs), j0 = floor(az / TAU * segs);
        for (int dj = -1; dj <= 1; dj++) {
            if (segs < 2.5 && dj != 0) continue;
            float a = (j0 + float(dj) + 0.5) * TAU / segs, th = cc * PI;
            vec3 cd = vec3(sin(th) * cos(a), sin(th) * sin(a), cos(th));
            float g = ang(d, cd), w = exp(-g * g / (2.0 * sig * sig));
            if (w > 0.01) sum += w * vis(cd);
        }
    }
    return sum;
}
vec4 lubColor(vec3 dir) {
    listen();
    vec3 d = dir;                                            // Shared Space: the true place; Mirror: B is A's mirror image
    if (mat_duo_mode == 1 && mat_duo_role == 2) { vec3 a = duoAxis(); d = dir - 2.0 * dot(dir, a) * a; }
    vec3 col = max(mat_chunk < 0.02 ? vis(d) : chunkRender(d), 0.0);
    float bt = beatNow(), pulse = exp(-fract(bt * (gBuild > 0.6 ? 2.0 : 1.0)) * 2.5);
    col *= mix(1.0, 0.62 + 0.75 * pulse, clamp(0.8 * gBuild * mat_build, 0.0, 1.0));   // the build-up: the light starts to breathe, then pant
    col *= 1.0 + 1.4 * mat_build * exp(-gDrop * 2.2) * gMusic;                          // the drop
    col *= 1.5 * mat_bright;
    float mx = max(col.r, max(col.g, col.b));                                            // soft limit that keeps the colour: only real white turns white
    return vec4(mix(1.0 - exp(-col), col * (1.0 - exp(-mx)) / max(mx, 1e-4), 0.8), 1.0);
}
'''

# ---- one map of the sphere per ball in the memory (octahedral, no seam, no pole), for Ink and Oscillators; as in make_oil.py ----
FIELD = r'''
// ---- the sphere in the memory: a square octahedral map of ON x ON per ball (tile 0 = A or a single sphere, 1 = B) and layer ----
vec2 octPos(vec3 d) {                                        // direction -> pixel position in the map
    vec2 p = d.xy / (abs(d.x) + abs(d.y) + abs(d.z));
    if (d.z < 0.0) p = (1.0 - abs(p.yx)) * vec2(p.x < 0.0 ? -1.0 : 1.0, p.y < 0.0 ? -1.0 : 1.0);
    return (p * 0.5 + 0.5) * ON - 0.5;
}
vec3 octDir(vec2 px) {
    vec2 p = (px + 0.5) / ON * 2.0 - 1.0;
    float z = 1.0 - abs(p.x) - abs(p.y);
    if (z < 0.0) p = (1.0 - abs(p.yx)) * vec2(p.x < 0.0 ? -1.0 : 1.0, p.y < 0.0 ? -1.0 : 1.0);
    return normalize(vec3(p, z));
}
vec4 cellAt(vec2 i, vec2 tile) {                             // one pixel; over the border the map folds onto itself
    if (i.x < 0.0) i = vec2(-1.0 - i.x, ON - 1.0 - i.y);
    else if (i.x > ON - 1.0) i = vec2(2.0 * ON - 1.0 - i.x, ON - 1.0 - i.y);
    if (i.y < 0.0) i = vec2(ON - 1.0 - i.x, -1.0 - i.y);
    else if (i.y > ON - 1.0) i = vec2(ON - 1.0 - i.x, 2.0 * ON - 1.0 - i.y);
    return memPx(i + tile * ON);
}
vec4 fieldAt(vec3 d, vec2 tile) {                            // bilinear
    vec2 p = octPos(d), i = floor(p + 1e-4), f = clamp(p - i, 0.0, 1.0);
    return mix(mix(cellAt(i, tile), cellAt(i + vec2(1, 0), tile), f.x), mix(cellAt(i + vec2(0, 1), tile), cellAt(i + vec2(1, 1), tile), f.x), f.y);
}
vec4 cubicW(float t) {
    return vec4(((-0.5 * t + 1.0) * t - 0.5) * t, (1.5 * t - 2.5) * t * t + 1.0, ((-1.5 * t + 2.0) * t + 0.5) * t, (0.5 * t - 0.5) * t * t);
}
vec4 cubicRow(vec2 i, vec4 w, vec2 tile) {
    return cellAt(i + vec2(-1, 0), tile) * w.x + cellAt(i, tile) * w.y + cellAt(i + vec2(1, 0), tile) * w.z + cellAt(i + vec2(2, 0), tile) * w.w;
}
vec4 fieldSharp(vec3 d, vec2 tile) {                         // bicubic, limited to its neighbours: carries fine threads without blurring them
    vec2 p = octPos(d), i = floor(p + 1e-4), f = clamp(p - i, 0.0, 1.0);
    vec4 wx = cubicW(f.x), wy = cubicW(f.y);
    vec4 s = cubicRow(i + vec2(0, -1), wx, tile) * wy.x + cubicRow(i, wx, tile) * wy.y + cubicRow(i + vec2(0, 1), wx, tile) * wy.z + cubicRow(i + vec2(0, 2), wx, tile) * wy.w;
    vec4 a = cellAt(i, tile), b = cellAt(i + vec2(1, 0), tile), c = cellAt(i + vec2(0, 1), tile), e = cellAt(i + vec2(1, 1), tile);
    return clamp(s, min(min(a, b), min(c, e)), max(max(a, b), max(c, e)));
}
// is this hit (or, without a delay, this drop) new in this frame? Its age starts at 0 in the memory
bool fresh(float age, float tile, float dt) { return age >= 0.0 && age < (mat_duo_mode == 2 && tile > 0.5 && mat_duo_role > 0 ? dt : 0.001); }
bool twoMaps() { return mat_duo_role > 0 && mat_duo_mode != 1 && mat_duo_mode != 3; }      // B needs its own map only sometimes
float myTile() { return mat_duo_role == 2 && twoMaps() ? 1.0 : 0.0; }
bool twoShared() { return mat_duo_role > 0 && mat_duo_mode == 0; }
// a hit as ball "tile" gets it, in the state pass: age before and after this frame, seed, strength
vec4 hitFor(int i, float tile) {
    vec4 h = mem(float(i), 1.0);
    float late = mat_duo_mode == 2 && tile > 0.5 ? mat_duo_echo * 0.5 : 0.0, m = 1.0;
    if (h.y <= 0.0) return vec4(0.0);
    if (mat_duo_role > 0 && mat_duo_mode > 3) {
        if (mat_duo_mode == 5) m = tile < 0.5 ? (i < 5 ? 1.0 : 0.0) : (i > 8 ? 1.3 : 0.0);
        else m = duoHear(tile < 0.5 ? 1 : 2);
        h.y += tile * 31.7;
    } else if (twoShared()) {                                // shared space: the hits go back and forth between the balls
        bool mine = (mod(floor(h.y / 7.31), 2.0) < 0.5) == (tile < 0.5);
        m = mine ? 1.15 : 0.6;
        h.y += tile * 31.7;
    }
    return vec4(h.x - late, h.y, h.z * m, h.w);
}
'''

# the look of the shaders on this frame that did not come from the badge: no Chunk
PLAIN = re.sub(r"\n// -+ Chunk: [\s\S]*?(?=vec4 lubColor)", '\n', LOOK).replace('mat_chunk < 0.02 ? vis(d) : chunkRender(d)', 'vis(d)')

VIS = {}

# ------------------------------------------------------------------------------------------------ Flow
VIS['flow'] = dict(
    name='Flow', order=43, created='2026-12-15',
    summary='Folding ribbons of liquid light that never repeat: calm music lays them out in broad silk, loud music folds them into knots · kicks send a shockwave through · with two balls one silk runs through both',
    desc='Ribbons of light folded over and over by slow waves (iterated domain warping in 3D), so they stretch, wrap round each other and never '
         'repeat. The music drives the time they run on: louder is faster, and the bigger the music the deeper the folds. Every kick sends a shockwave '
         'round the ball that bends the ribbons and lights them up. In Shared Space both balls cut through one piece of silk, and the shockwaves '
         'jump from ball to ball.',
    inputs=[f('mat_speed', 'Flow Speed', 0.0, 3.0, 1.0), f('mat_scale', 'Flow Scale', 0.4, 2.5, 1.0), f('mat_fold', 'Flow Folds', 0.0, 2.0, 1.0),
            f('mat_ribbons', 'Flow Ribbons', 0.3, 3.0, 1.0), f('mat_silk', 'Flow Contrast', 0.0, 1.0, 0.55), f('mat_sheen', 'Flow Sheen', 0.0, 2.0, 0.8),
            f('mat_shock', 'Audio Kick Shock', 0.0, 2.0, 1.0)],
    help='''speed: How fast the silk folds. The music speeds it up by itself.
scale: Left = a few huge sweeps, right = many small ones.
fold: How deep the ribbons fold into each other. Loud music folds them deeper.
ribbons: How many ribbons lie side by side.
silk: Left = soft clouds of colour, right = thin bright ribbons with black between them.
sheen: White highlight on the crest of the ribbons, brighter with the hi-hats.
shock: How far a kick bends the ribbons as its shockwave runs round the ball.''',
    glsl=r'''
// ---------- Flow ----------
vec3 vis(vec3 d) {
    vec3 p = duoShared() ? d + duoCenter(mat_duo_role) : d;
    float t = gPh.x * 0.55 * mat_speed - 0.3 * duoShift();
    float bend = 0.0, light = 0.0;
    vec3 push = vec3(0.0);
    for (int i = 0; i < 5; i++) {                            // the kicks' shockwaves, each from another place
        vec4 h = hit(i);
        if (h.z <= 0.0 || h.x > 1.8) continue;
        vec3 s = rndDir(h.y);
        float u = ang(d, s) - 3.4 * h.x, a = h.z * exp(-h.x * 1.5);
        if (duoShared() && mat_duo_role < 3) {               // they start on one ball and jump over to the other
            bool mine = (mod(floor(h.y / 7.31), 2.0) < 0.5) == (mat_duo_role == 1);
            vec3 near = duoAxis() * (mat_duo_role == 1 ? 1.0 : -1.0);
            if (!mine) { u = ang(d, near) - 3.4 * max(h.x - 0.35, 0.0); a *= step(0.35, h.x) * 1.2; }
        }
        float e = bell(u, u > 0.0 ? 0.22 : 0.5) * a;
        bend += e; light += e;
        push += s * e;
    }
    vec3 q = rotX(rotZ(p, 0.11 * t), 0.35) * 1.15 * mat_scale + mat_shock * 0.35 * push;
    float w = mat_fold * (0.65 + 0.6 * gE + 0.5 * gBuild) * mix(1.0, 1.5, exp(-gDrop * 0.8)), fr = 1.0;
    vec3 tm = vec3(0.71, -0.53, 0.62) * t;
    for (int i = 0; i < 4; i++) {
        q += w * 0.52 / fr * sin(fr * q.yzx * 1.7 + tm + float(i) * vec3(1.7, 2.9, 0.6));
        q = q.zxy;
        fr *= 1.42;
        tm = -tm.yzx * 1.12;
    }
    float s = q.x + 0.6 * q.y;
    float ph = s * 4.2 * mat_ribbons - 0.9 * t + mat_shock * 1.4 * bend;
    float c = 0.5 + 0.5 * cos(ph), ribbon = pow(c, mix(0.8, 6.0, mat_silk));
    float lit = 0.42 + 0.35 * gE + 0.5 * mix(gBass, gTre, smoothstep(-0.7, 0.7, d.z)) + 0.55 * gKick;
    float hue = 0.13 * s + 0.09 * q.z + 0.02 * t + 0.25 * gMood;
    vec3 col = pal(hue) * ribbon * lit * 1.9;
    float o = pow(1.0 - c, mix(1.5, 6.0, mat_silk));         // the back of the silk shimmers in the opposite colour
    col += pal(hue + 0.45) * o * (0.05 + 0.16 * gMid);
    col += (0.35 * pal(hue) + vec3(0.65)) * pow(c, 36.0) * mat_sheen * (0.12 + 0.9 * gTre + 0.6 * light);
    return col * (1.0 + 1.6 * light) + pal(hue + 0.2) * light * 0.35;
}
''')

# ------------------------------------------------------------------------------------------------ Ripples
VIS['beat-ripples'] = dict(
    name='Beat Ripples', order=41, created='2026-12-15',
    summary='The ball is a planet of water: every hit drops in its colour, the rings race round it, meet again on the far side and flash · they bend the light beneath like a lens · with two balls they cross over from one to the other',
    desc='Every hit falls on the ball like a drop, in the colour of its pitch: kicks big and slow, snares medium, hi-hats small and quick. The rings run '
         'round the ball and, as on a real sphere, all meet again at the opposite point, where they flash and run back. Crossing rings sparkle, and the '
         'water bends the slow glow underneath it like a lens. In silence a soft rain goes on. In Shared Space the drops fall on the two balls in turn, '
         'and the rings cross over through the sides that face each other.',
    inputs=[l('mat_drops', 'Ripples Drops', ['Everywhere', 'Top down (badge)', 'Pointed corners'], 0),
            f('mat_travel', 'Ripples Travel Time', 0.4, 5.0, 1.5), f('mat_ring', 'Ripples Ring Width', 0.4, 2.5, 1.0),
            f('mat_waves', 'Ripples Wavelets', 0.0, 1.0, 0.55), f('mat_life', 'Ripples Life', 0.3, 3.0, 1.2),
            f('mat_lens', 'Ripples Lens', 0.0, 2.0, 1.0), f('mat_glow', 'Ripples Deep Glow', 0.0, 1.0, 0.35), f('mat_rain', 'Ripples Quiet Rain', 0.0, 1.0, 0.6)],
    help='''drops: Where the drops fall. Top down = every ring starts at the hanging point, as on the lubdub badge. Pointed corners = on the 12 corners where five panels meet.
travel: Seconds a ring takes to the opposite side of the ball.
ring: Thickness of the rings.
waves: How many small waves follow behind each ring.
life: How long the rings live. Right = they pass the far side and come back.
lens: How far the waves bend the glow under the water.
glow: Brightness of the slow glow under the water.
rain: Soft drops by themselves when the music is quiet.''',
    tables=['spike'],
    glsl=r'''
// ---------- Ripples ----------
vec3 gBend; float gSum, gSq; vec3 gLight;
// one drop at s, age a (s), strength k, colour c, size w: adds its rings at d
void drop(vec3 d, vec3 s, float a, float k, float c, float w) {
    float x = a * PI / mat_travel, fade = exp(-a / (mat_life * (0.22 + 0.45 * w)));
    if (a < 0.0 || fade * k < 0.02 || x > 2.0 * PI + 0.6) return;
    float th = ang(d, s), wd = 0.20 * w * mat_ring;
    vec3 away = d * cos(th) - s; away /= max(length(away), 1e-3);        // the way the ring runs
    float foc = min(1.0 / sqrt(max(sin(th), 0.12)), 2.2) * 0.75;          // rings are thin when wide and strong where they meet
    for (int j = 0; j < 2; j++) {                                        // on the way out, and back from the far side
        float front = j == 0 ? x : TAU - x, sg = j == 0 ? 1.0 : -1.0;
        if (j == 1 && x < PI - 0.5) break;
        float u = (th - front) * sg / wd;                                // > 0 = water still flat
        float e = u > 0.0 ? exp(-u * u * 2.5) : exp(u * mix(1.6, 0.45, mat_waves));
        float wv = 0.5 + 0.5 * cos(u * 3.3);
        float v = e * mix(1.0, wv * wv, smoothstep(0.0, -0.8, u)) * fade * k * foc;
        gLight += pal(c * 0.8 + 0.05 * u) * v;
        gBend += away * sg * v * sin(u * 3.3 + 0.6) * wd;
        gSum += v; gSq += v * v;
    }
}
vec3 vis(vec3 d) {
    gBend = vec3(0.0); gSum = 0.0; gSq = 0.0; gLight = vec3(0.0);
    bool pair = duoShared() && mat_duo_role < 3;
    vec3 near = duoAxis() * (mat_duo_role == 2 ? -1.0 : 1.0);
    float gap = max(mat_duo_dist - 2.0, 0.0) * 0.35 + 0.15;              // the leap between the balls, as an angle
    for (int i = 0; i < 12; i++) {
        vec4 h = hit(i);
        if (h.z <= 0.0) continue;
        float w = i < 5 ? 1.0 : (i < 9 ? 0.72 : 0.42), k = h.z * (i < 5 ? 1.25 : (i < 9 ? 0.95 : 0.6));
        vec3 s = mat_drops == 1 ? vec3(0.0, 0.0, 1.0) : (mat_drops == 2 ? spike(int(h1(h.y) * 11.99)) : rndDir(h.y));
        if (pair) {
            bool mine = (mod(floor(h.y / 7.31), 2.0) < 0.5) == (mat_duo_role == 1);
            if (mine) drop(d, s, h.x, k, h.w, w);
            else { vec3 s2 = s; drop(d, near, h.x - (ang(s2, -near) + gap) * mat_travel / PI, k * 1.1, h.w, w); }   // it leaves the other ball where they face
        } else drop(d, s, h.x, k, h.w, w);
    }
    float calm = mat_rain * max(1.0 - smoothstep(0.05, 0.55, gE * gMusic), 0.9 * smoothstep(0.0, 0.3, gBuild));
    if (calm > 0.01) for (int i = 0; i < 4; i++) {                       // the quiet rain
        float n = floor(TIME / 1.3) - float(i), a = TIME - n * 1.3;
        drop(d, rndDir(n * 3.3 + 7.0), a, 0.55 * calm, h1(n + 0.5), 0.8);
    }
    // the light under the water, bent by the waves
    vec3 p = (duoShared() ? d + duoCenter(mat_duo_role) : d) + mat_lens * 2.4 * gBend;
    float t = gPh.x * 0.25;
    float n1 = vnoise(p * 1.5 + vec3(0.3, -0.2, 0.25) * t + 3.0), n2 = vnoise(p * 2.6 - vec3(0.2, 0.31, 0.17) * t + 11.0);
    float deep = smoothstep(0.35, 0.85, 0.6 * n1 + 0.4 * n2 + 0.12 * gBass);
    vec3 col = pal(0.55 + 0.35 * gMood + 0.35 * n2) * deep * mat_glow * (0.35 + 0.5 * gE + 0.4 * gBass) * (1.0 + 1.5 * gSum);
    col += gLight * 0.95;
    float cross_ = max(gSum * gSum - gSq, 0.0);                           // where rings cross: sparks
    return col + (vec3(0.55) + 0.45 * gLight) * min(cross_, 1.2) * 0.28 + vec3(1.0) * pow(min(gSum, 1.6), 4.0) * 0.05;
}
''')

# ------------------------------------------------------------------------------------------------ Orrery
VIS['orrery'] = dict(
    name='Orrery', order=42, created='2026-12-15',
    summary='A clockwork of comets: up to 13 rings, neighbours turning against each other, so they line up, twist into helices, braid, scatter and line up again · each ring glows with its band · with two balls they fly figure eights round both',
    desc='Comets orbit the ball on up to 13 rings, the bass at the bottom, the treble at the top. Every ring makes one round more per cycle '
         'than the ring below it, locked to the beat: the comets start in one line, wind up into helices, fall apart into a swarm and all meet again when '
         'the cycle ends. In Braid neighbouring rings turn against each other, so two mirrored helices pass through one another; in Pendulum Wave all turn '
         'the same way. Gears is the old orrery: opposite directions at freer speeds. Each band feeds the light and the '
         'tails of its ring, kicks throw the comets forward, and the stack of rings sways like a spinning top. In Shared Space the comets fly figure '
         'eights: once round A, over to B, once round B the other way.',
    inputs=[l('mat_motion', 'Orrery Motion', ['Braid', 'Pendulum Wave', 'Gears'], 0),
            l('mat_orings', 'Orrery Rings', [str(n) for n in range(3, 14)], 9, list(range(3, 14))),
            l('mat_comets', 'Orrery Comets', ['1', '2', '3', '4', '6'], 2, [1, 2, 3, 4, 6]),
            l('mat_cycle', 'Orrery Cycle', ['16 Beats', '32 Beats', '64 Beats', '128 Beats'], 64, [16, 32, 64, 128]),
            f('mat_speed', 'Orrery Laps', 0.0, 16.0, 6.0), f('mat_tail', 'Orrery Tail', 0.05, 2.0, 0.7), f('mat_head', 'Orrery Comet Size', 0.4, 2.0, 1.0),
            f('mat_sway', 'Orrery Sway', 0.0, 1.0, 0.35), f('mat_track', 'Orrery Tracks', 0.0, 1.0, 0.12), f('mat_push', 'Audio Kick Throw', 0.0, 2.0, 1.0)],
    help='''motion: Braid = neighbouring rings turn against each other, two helices that pass through one another. Pendulum Wave = all turn the same way, each a little faster than the one below. Gears = against each other, without ever lining up in a pattern.
orings: Number of rings. Each one follows its own part of the sound, the bass at the bottom.
comets: Comets on every ring.
cycle: Beats until all comets line up again.
speed: Rounds of the slowest ring in one cycle.
tail: Length of the tails. They grow with the loudness of the ring's band.
head: Size of the comets.
sway: How far the rings tilt and sway like a spinning top. More with loud music.
track: Faint light on the tracks between the comets.
push: How far a kick throws the comets ahead.''',
    glsl=r'''
// ---------- Orrery ----------
float bandLit(float x) {                                     // a part of the spectrum, against how loud it can get
    if (!gMem) return clamp(fftAt(x), 0.0, 1.0);
    vec4 q = mix(mem(floor(clamp(x * 32.0 - 0.5, 0.0, 30.0)), 2.0), mem(floor(clamp(x * 32.0 - 0.5, 0.0, 30.0)) + 1.0, 2.0), fract(clamp(x * 32.0 - 0.5, 0.0, 30.0)));
    float v = clamp(q.x / max(q.z, 0.25), 0.0, 1.0);
    if (duoPlay()) v *= mat_duo_mode == 5 ? (mat_duo_role == 1 ? 1.0 - x : x) * 1.5 : duoHear(mat_duo_role);
    return v;
}
vec3 vis(vec3 d) {
    float N = float(mat_orings), M = float(mat_comets), beat = beatNow(), cyc = float(mat_cycle);
    bool eight = duoShared() && mat_duo_role < 3;
    float sw = mat_sway * (0.25 + 0.35 * gE + 0.5 * gBuild + 0.6 * exp(-gDrop * 0.7));
    vec3 q = rotX(rotZ(d, -beat * TAU / 32.0), sw * 0.9);    // the axis of the whole clockwork goes round
    q = rotZ(q, beat * TAU / 32.0);
    if (eight) q = d;                                        // on the way to the other ball the rings must stay level
    float th = ang(q, vec3(0.0, 0.0, 1.0)), az = atan(q.y, q.x);
    float s;                                                 // where on its track, in rounds
    if (eight) {                                             // 0..1 round A from its near side, 1..2 round B the other way
        float a = radians(mat_duo_angle);
        s = mat_duo_role == 1 ? fract((az - a) / TAU) : 1.0 + fract(-(az - a - PI) / TAU);
    } else s = fract(az / TAU);
    float lapLen = eight ? 2.0 : 1.0, gapS = 1.0 / M;        // comets sit evenly on the whole track
    float sp = (PI - 0.42) / N, ph = beat / cyc;
    float throw_ = 0.0;
    for (int i = 0; i < 5; i++) { vec4 h = hit(i); throw_ += h.z * (1.0 - exp(-h.x * 14.0)) * exp(-h.x * 3.0) * 0.55; }
    float meet = bell(fract(ph * M * lapLen + 0.5) - 0.5, 0.035);                             // all comets in one line
    vec3 col = vec3(0.0);
    for (int i = 0; i < 13; i++) {
        float j = float(i);                                  // 0 = bottom (bass) .. N - 1 = top (treble)
        if (j >= N) break;
        float ct = PI - (0.21 + sp * (j + 0.5)), dv = (th - ct) / sp;
        if (abs(dv) > 1.6) continue;
        float x = (j + 0.5) / N, lv = bandLit(0.02 + 0.9 * x), dirn = 1.0, laps;
        if (mat_motion < 2) laps = floor(mat_speed + 0.5) + j;
        else laps = floor(mat_speed + 0.5) * mix(1.0, 3.0, x);
        if (mat_motion != 1) dirn = mod(j, 2.0) < 0.5 ? 1.0 : -1.0;                      // Braid, Gears: neighbours turn against each other
        float head = laps * ph * lapLen * dirn + mat_push * throw_ * dirn * 0.12 * mix(1.0, 0.6, x);
        float back = mod((head - s) * dirn, gapS), ahead = gapS - back;                       // behind a comet, ahead of the next, in rounds
        float circ = TAU * max(sin(ct), 0.25);                                                  // radians of arc per round
        float hw = 0.115 * mat_head * (1.0 + 0.5 * lv + 0.5 * gKick * (1.0 - x) + 0.6 * meet), near = min(back, ahead) * circ;
        float ln = mat_tail * (0.30 + 0.55 * lv + 0.15 * gE) * 0.9;
        float tail = exp(-back * circ / ln) * smoothstep(-0.02, 0.1, back * circ);
        float hd = bell(near, hw), wide = mix(0.34, 0.5, hd) * (sp > 0.45 ? 0.45 / sp : 1.0);
        float across = bell(dv, wide * (0.75 + 0.25 * tail));
        float hue = 0.62 * x + 0.03 * beat / 8.0 + 0.3 * gMood;
        vec3 c = pal(hue) * hd * (0.75 + 1.1 * lv) + mix(pal(hue + 0.28), pal(hue), exp(-back * circ / (0.5 * ln))) * tail * (0.55 + 1.2 * lv);
        c += vec3(1.0) * bell(near, hw * 0.6) * (0.25 + 0.5 * lv + 0.8 * meet);
        c += pal(hue + 0.12) * mat_track * (0.25 + 0.45 * lv * lv);
        col += c * across * 1.35;
    }
    float sun = bell(th, 0.30 + 0.10 * gBass), moon = bell(PI - th, 0.26 + 0.08 * gTre);     // a sun at the hanging point, a moon below
    col += pal(0.1 + 0.3 * gMood) * sun * (0.15 + 1.3 * gKick) + pal(0.6 + 0.3 * gMood) * moon * (0.1 + 0.9 * gTre);
    return col;
}
''')

# ------------------------------------------------------------------------------------------------ Note Wheel
VIS['note-wheel'] = dict(
    name='Note Wheel', order=44, created='2026-12-15',
    summary='The 12 notes live on the 12 pointed corners: every note that sounds sends standing waves over the ball, chords weave a living figure like sand on a ringing plate, and beams join the notes · or all notes on one spiral',
    desc='The body has 12 pointed corners and music has 12 notes, so every note lives on a corner: fifths side by side, the tritone on the opposite side of the '
         'ball. A note that sounds makes its corner bloom and sends rings over the whole ball, low notes wide, high ones fine; where the rings of a chord meet they '
         'form a standing figure, as sand does on a ringing plate (cymatics). Beams join the notes that sound together. Spiral winds all octaves up the ball in one '
         'line, one turn per octave. Uses the note analysis of Pixelboss; without it (MadMapper, the simulated beat) a chord progression plays, as loud as the '
         'spectrum. In Shared Space A sings the low half, B the high half, and their waves cross over.',
    inputs=[l('mat_nmode', 'Note Wheel Picture', ['Crystal', 'Spiral'], 0),
            f('mat_figure', 'Note Wheel Figure', 0.0, 2.0, 1.0), f('mat_fine', 'Note Wheel Fineness', 0.4, 2.0, 1.0), f('mat_bloom', 'Note Wheel Bloom', 0.0, 2.0, 1.0),
            f('mat_beams', 'Note Wheel Beams', 0.0, 2.0, 0.8), f('mat_flowout', 'Note Wheel Ring Speed', 0.0, 3.0, 1.0), f('mat_keyglow', 'Note Wheel Key Glow', 0.0, 1.0, 0.25)],
    hidden=[{'NAME': 'mat_notes', 'LABEL': 'Audio Notes', 'TYPE': 'audioFFT', 'MAX': 32}],
    help='''nmode: Crystal = every note has its own corner of the ball. Spiral = all octaves on one line that winds up the ball.
figure: How strong the waves of the notes are that fill the ball.
fine: Left = wide waves, right = fine ones.
bloom: How bright a corner blooms when its note comes in.
beams: Beams between the notes that sound together. > Picture = Crystal
flowout: How fast the rings run out from the notes. 0 = a standing figure.
keyglow: Faint glow of the notes the song keeps coming back to.''',
    tables=['noteDir'],
    glsl=r'''
// ---------- Note Wheel ----------
// the note analysis of Pixelboss: rows 0-2 the levels (low, middle, high octaves), 3-5 new notes, 6 the key, 7 = 2: it is there
float noteTex(float p, float row) { return IMG_NORM_PIXEL(mat_notes, vec2((p + 0.5) / 12.0, (row + 0.5) / 8.0)).r; }
bool gNotes = false;
vec3 note(float p) {                                         // level low, middle, high octaves
    if (gNotes) return vec3(noteTex(p, 0.0), noteTex(p, 1.0), noteTex(p, 2.0));
    float bt = beatNow(), bar = floor(bt / 8.0), root = mod(bar, 4.0);           // no analysis: a chord progression, played by the spectrum
    root = root < 0.5 ? 0.0 : (root < 1.5 ? 7.0 : (root < 2.5 ? 9.0 : 5.0));
    float r = mod(p - root + 12.0, 12.0), minor = abs(root - 9.0) < 0.5 ? 3.0 : 4.0;
    float in_ = r < 0.5 ? 1.0 : (abs(r - 7.0) < 0.5 ? 0.85 : (abs(r - minor) < 0.5 ? 0.9 : 0.0));
    float st = mod(floor(bt * 2.0), 3.0), arp = st < 0.5 ? 0.0 : (st < 1.5 ? minor : 7.0), ff = fract(bt * 2.0);
    return vec3(r < 0.5 ? clamp(gBass * 1.2, 0.0, 1.0) : 0.0, in_ * clamp(0.25 * gMusic + gMid, 0.0, 1.0), (abs(r - arp) < 0.5 ? exp(-ff * 2.2) : 0.0) * clamp(0.3 * gMusic + gTre, 0.0, 1.0));
}
float noteNew(float p) {
    if (gNotes) return max(noteTex(p, 3.0), max(noteTex(p, 4.0), noteTex(p, 5.0)));
    vec3 n = note(p);
    return max(n.z, n.y * exp(-fract(beatNow() / 8.0) * 24.0));
}
float noteKey(float p) { return gNotes ? noteTex(p, 6.0) : note(p).y; }
vec3 noteHue(float p) { return pal(mod(p * 7.0, 12.0) / 12.0); }                   // neighbours in the circle of fifths have neighbouring colours

vec3 spiral(vec3 d) {
    float bt = gPh.x * 0.25 * mat_flowout, th = ang(d, vec3(0.0, 0.0, 1.0)) / PI, az = fract(atan(d.y, d.x) / TAU - 0.03 * bt);
    float turns = 5.0, up = (1.0 - th) * turns - az;                                 // the line passes here at whole numbers
    float n = floor(up + 0.5), off = up - n, oct = clamp((n + az) / turns, 0.0, 1.0) * 3.0;
    vec3 col = vec3(0.0);
    for (int i = 0; i < 12; i++) {
        float p = float(i), dp = wrapA((az - p / 12.0) * TAU) / TAU * 12.0;
        if (abs(dp) > 1.8) continue;
        vec3 v = note(p);
        float lv = max(v.x * bell(oct - 0.5, 0.75), max(v.y * bell(oct - 1.5, 0.75), v.z * bell(oct - 2.5, 0.75))), nw = noteNew(p);
        float wd = 0.16 + 0.26 * lv + 0.1 * nw;
        float body = bell(off, wd) * bell(dp, 0.55 + 0.5 * lv);
        float wave = 0.5 + 0.5 * cos(TAU * (off * (1.3 + oct * 0.5) * mat_fine) - 5.0 * bt * sign(off));
        col += noteHue(p) * (body * (lv * 2.4 + 0.10) + mat_figure * lv * wave * wave * bell(dp, 1.0) * 0.8 + mat_keyglow * noteKey(p) * bell(dp, 0.6) * bell(off, 0.3) * 0.8);
        col += (vec3(0.6) + 0.4 * noteHue(p)) * mat_bloom * nw * lv * bell(off, 0.14) * bell(dp, 0.4) * 1.6;
    }
    float run = fract((1.0 - th) - az / turns - beatNow() / 16.0);                    // a light that climbs the spiral
    return col + pal(0.2 + 0.5 * th) * bell(off, 0.14) * (0.06 + 0.5 * exp(-run * 14.0) * gMusic);
}
vec3 vis(vec3 d) {
    gNotes = abs(noteTex(0.0, 7.0) - 2.0) < 0.01;
    if (mat_nmode == 1) return spiral(d);
    float t = gPh.x * 1.6 * mat_flowout;
    bool pair = duoShared() && mat_duo_role < 3;
    vec3 part = !pair ? vec3(1.0) : (mat_duo_role == 1 ? vec3(1.2, 1.0, 0.25) : vec3(0.25, 1.0, 1.2));    // A sings low, B high
    vec3 other = pair ? vec3(1.45) - part : vec3(0.0);
    vec3 away = pair ? d - 2.0 * duoCenter(3 - mat_duo_role) * 0.0 + duoCenter(mat_duo_role) - duoCenter(3 - mat_duo_role) : vec3(0.0);
    float far = pair ? length(away) - 1.0 : 0.0;
    float F = 0.0, Q = 0.0, wsum = 1e-3, tot = 0.0;
    vec3 hue = vec3(0.0), col = vec3(0.0);
    for (int i = 0; i < 12; i++) {
        float p = float(i), th = ang(d, noteDir(i)), nw = noteNew(p);
        vec3 raw = note(p), v = raw * part;
        float a = v.x + v.y + v.z;
        vec3 k = vec3(8.0, 12.0, 16.0) * mat_fine;
        vec3 wv = vec3(cos(k.x * th - t), cos(k.y * th - 1.3 * t), cos(k.z * th - 1.7 * t));
        float fall = exp(-th * 0.55);
        F += dot(v, wv) * fall;
        Q += dot(v, vec3(sin(k.x * th - t), sin(k.y * th - 1.3 * t), sin(k.z * th - 1.7 * t))) * fall;
        if (pair) { float e = dot(raw * other, vec3(1.0)) * exp(-far * 0.9) * 0.7; F += e * cos(6.0 * mat_fine * far - t + p); tot += e; }
        tot += a * fall;
        float w = a * exp(-th * 6.0) + 0.0005 * a;                                    // the colour of the nearest notes
        hue += noteHue(p) * w; wsum += w;
        float star = bell(th, 0.13 + 0.12 * a), halo = exp(-th * 4.5);
        col += noteHue(p) * (star * (0.10 + 1.9 * a) + mat_bloom * nw * a * halo * 1.4 + mat_keyglow * noteKey(p) * bell(th, 0.55) * 0.55);
        col += vec3(1.0) * mat_bloom * bell(th, 0.12) * nw * a * 1.2;
    }
    float rest = 1.0 - gMusic;                                                       // silence: the corners breathe, one after the other
    if (rest > 0.01) for (int i = 0; i < 12; i++) {
        float p = float(i), th = ang(d, noteDir(i)), g = pow(0.5 + 0.5 * sin(0.9 * TIME - mod(p * 7.0, 12.0) * TAU / 12.0), 4.0);
        col += rest * noteHue(p) * (0.5 * bell(th, 0.24) + 0.22 * exp(-th * 1.6) * (0.5 + 0.5 * cos(9.0 * th - 1.4 * TIME))) * (0.12 + g);
    }
    hue /= wsum;
    vec3 shoulder = pal(0.35 + 0.22 * dot(d, vec3(0.5, 0.3, 0.8)) + 0.02 * t);
    float amp = tot > 0.02 ? clamp(tot / (0.5 + tot) * 1.5, 0.0, 1.0) : 0.0;
    float z = F / max(tot, 0.15), fig = pow(clamp(0.45 + 0.95 * z, 0.0, 1.0), 3.5);   // bright crests, black still lines
    col += (hue * fig * 2.6 + shoulder * sqrt(fig) * (1.0 - smoothstep(0.0, 0.8, fig)) * 1.1) * amp * mat_figure * (0.7 + 0.6 * gKick);
    if (mat_beams > 0.0) {                                                           // beams between notes that sound together
        for (int i = 0; i < 11; i++) {
            vec3 va = note(float(i)) * part; float a = max(va.x, max(va.y, va.z));
            if (a < 0.12) continue;
            vec3 A = noteDir(i);
            for (int j = 1; j < 12; j++) {
                if (j <= i) continue;
                vec3 vb = note(float(j)) * part; float e = a * max(vb.x, max(vb.y, vb.z));
                if (e < 0.05) continue;
                vec3 B = noteDir(j), n = cross(A, B);
                if (dot(n, n) < 0.02) continue;                                       // a tritone: opposite corners, no one way between them
                n = normalize(n);
                if (dot(cross(A, d), n) < 0.0 || dot(cross(d, B), n) < 0.0) continue;
                float at = ang(A, d) / ang(A, B), run = fract(at * 1.5 - beatNow() * 0.5);
                col += mix(noteHue(float(i)), noteHue(float(j)), at) * bell(asin(clamp(dot(d, n), -1.0, 1.0)), 0.075) * e * mat_beams * (0.55 + 1.5 * exp(-run * 5.0));
            }
        }
    }
    return col;
}
''')

# ------------------------------------------------------------------------------------------------ Kaleidoscope
VIS['kaleidoscope'] = dict(
    name='Kaleidoscope', order=45, created='2026-12-15', hist=96,
    summary='The whole ball is a kaleidoscope with 24, 48 or 120 mirrors: mandalas pour endlessly out of their centres, made of the music of the last seconds, stained glass shatters on the kicks · drops change the mirrors · with two balls one pours out what the other drinks in',
    desc='The mirrors of a tetrahedron, an octahedron or an icosahedron (which are the edges of the ball\'s own 30 panels) fold one small picture over the '
         'whole ball in 24, 48 or 120 copies. Mandala: bands of light pour endlessly out of the centres while their shape turns from triangles into '
         'stars into pentagons, and what they carry is the spectrum of the last seconds, so every hit is born in the middle and travels outward. '
         'Stained Glass: shards with dark leading, one breaks on every kick. Beads: glowing drops that melt into each other. Drops in the music change the '
         'mirrors and the picture; big kicks turn the cage. Hi-hats sparkle in every copy at once, and the facets glint like a cut gem. In Shared Space A '
         'pours the mandala out and B drinks it in.',
    inputs=[l('mat_look', 'Kaleidoscope Picture', ['Change with the music', 'Mandala', 'Stained Glass', 'Beads'], 0),
            l('mat_mirrors', 'Kaleidoscope Mirrors', ['Change with the music', '24 (tetrahedron)', '48 (octahedron)', '120 (the ball\'s panels)'], 0),
            f('mat_speed', 'Kaleidoscope Speed', 0.0, 3.0, 1.0), f('mat_zoom', 'Kaleidoscope Zoom', -2.0, 2.0, 1.0), f('mat_bands', 'Kaleidoscope Bands', 0.5, 4.0, 1.7),
            f('mat_morph', 'Kaleidoscope Morph', 0.0, 2.0, 1.0), f('mat_music', 'Kaleidoscope Music Bands', 0.0, 1.0, 0.7), f('mat_seams', 'Kaleidoscope Mirror Seams', 0.0, 1.0, 0.35),
            f('mat_glints', 'Kaleidoscope Glints', 0.0, 2.0, 0.6), f('mat_spark', 'Kaleidoscope Sparkle', 0.0, 2.0, 1.0), f('mat_cage', 'Kaleidoscope Cage Turn', 0.0, 2.0, 1.0)],
    help='''look: The picture between the mirrors. Change with the music = another one on every drop, or after 16 seconds.
mirrors: How many mirrors. Fewer mirrors = bigger pictures.
speed: How fast the picture moves.
zoom: How fast the mandala pours out of the centres. Negative = it falls into them. > Picture = Mandala or Change with the music
bands: How many bands of light lie between centre and edge. > Picture = Mandala or Change with the music
morph: How much the shapes turn into one another.
music: How much the light in the bands is the music of the last seconds. 0 = steady bands. > Picture = Mandala or Change with the music
seams: Light on the mirrors, flashing on the kicks.
glints: Whole facets flash as two lights circle the ball.
spark: Hi-hat sparkles, in every copy at once.
cage: How far the mirrors turn, by themselves and on the kicks.''',
    glsl=r'''
// ---------- Kaleidoscope ----------
float histAt(float x, float sec) {                           // the spectrum sec seconds ago
    if (!gMem) return fftAt(x) * exp(-sec);
    float head = floor(mem(7.0, 0.0).z), hn = MH - MY - 3.0, a = clamp(sec * HRATE, 0.0, hn - 3.0), i = floor(a);
    float bx = clamp(x * 32.0 - 0.5, 0.0, 30.99), b0 = floor(bx), fx = bx - b0;
    float r0 = 3.0 + mod(head - i, hn), r1 = 3.0 + mod(head - i - 1.0, hn);
    return mix(mix(mem(b0, r0).r, mem(b0 + 1.0, r0).r, fx), mix(mem(b0, r1).r, mem(b0 + 1.0, r1).r, fx), a - i);
}
// the mirrors of the tetrahedron (3), octahedron (4) or icosahedron (5): fold a direction into the one cell all copies show
vec3 kNc(float sym) { float cp = cos(PI / sym); return vec3(-0.5, -cp, sqrt(0.75 - cp * cp)); }
vec3 kFold(vec3 p, vec3 nc) {
    for (int i = 0; i < 6; i++) { p.xy = abs(p.xy); p -= 2.0 * min(0.0, dot(p, nc)) * nc; }
    return p;
}
vec3 kFoldM(vec3 p, vec3 nc, out mat3 M) {                   // and remember how: q = M p, so q * M is the way back
    M = mat3(1.0);
    mat3 H = mat3(1.0) - 2.0 * mat3(nc * nc.x, nc * nc.y, nc * nc.z);
    for (int i = 0; i < 6; i++) {
        if (p.x < 0.0) { p.x = -p.x; M = mat3(-1.0, 0.0, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 1.0) * M; }
        if (p.y < 0.0) { p.y = -p.y; M = mat3(1.0, 0.0, 0.0, 0.0, -1.0, 0.0, 0.0, 0.0, 1.0) * M; }
        float dn = dot(p, nc);
        if (dn < 0.0) { p -= 2.0 * dn * nc; M = H * M; }
    }
    return p;
}
vec3 kToBody(vec3 d) {                                       // turns the mirrors onto the body's own edges
    return vec3(dot(vec3(-0.4032460, -0.7488852, 0.5258931), d), dot(vec3(-0.8802715, 0.4744698, 0.0006798), d), dot(vec3(-0.2500295, -0.4626546, -0.8505504), d));
}
float kBodySym() { return 5.0; }                             // the mirrors that are the body's own
vec3 kWander(float k, float t) { return normalize(vec3(sin(t * (0.7 + 0.13 * k) + k * 1.7), cos(t * (0.5 + 0.11 * k) + k * 2.3), sin(t * (0.6 + 0.07 * k) + k * 0.9) + 0.3)); }
float springy(float t) { return t > 2.0 ? 1.0 : 1.0 - exp(-9.0 * t) * (cos(13.0 * t) + 0.7 * sin(13.0 * t)); }

vec3 kPicture(vec3 d, float n) {                             // picture number n
    float pic = mat_look > 0 ? float(mat_look) - 1.0 : mod(n, 3.0);
    float m = mat_mirrors > 0 ? float(mat_mirrors) - 1.0 : mod(n + floor(n / 3.0) + 1.0, 3.0), sym = 3.0 + m;
    float t = gPh.x * mat_speed, sg = duoShared() && mat_duo_role == 2 ? -1.0 : 1.0;
    // the cage: the body's own mirrors stay on its edges and turn by one corner now and then; the others tumble
    vec3 p = d;
    if (abs(sym - kBodySym()) < 0.5) {
        float ks = gMem ? mem(1.0, 0.0).y : floor(TIME * 2.0), kn = floor(ks / 8.0), age = mod(ks, 8.0) < 0.5 ? hit(int(mod(ks + 4.0, 5.0))).x : 9.0;
        p = rotZ(p, -sg * floor(mat_cage + 0.5) * TAU / kBodySym() * (kn - 1.0 + springy(age)));
    } else p = rotX(rotZ(p, sg * mat_cage * (0.10 * t + 0.18 * (gPush - 0.5))), mat_cage * 0.5 * sin(0.07 * t));
    p = kToBody(p);
    vec3 nc = kNc(sym);
    mat3 M;
    vec3 q = kFoldM(p, nc, M);
    vec3 c2 = vec3(0.0, 0.0, 1.0), cT = normalize(vec3(nc.z, 0.0, -nc.x)), c3 = normalize(vec3(0.0, nc.z, -nc.y));   // the cell's corners
    float rT = ang(q, cT), r3 = ang(q, c3), r2 = ang(q, c2), big = ang(cT, c3);
    vec3 col = vec3(0.0);
    float mo = 0.16 * t * mat_morph + n * 2.1;
    if (pic < 0.5) {                                         // ---- Mandala
        vec3 w = pow(vec3(0.5) + 0.5 * cos(vec3(mo, mo - TAU / 3.0, mo + TAU / 3.0)), vec3(2.0));
        w /= w.x + w.y + w.z;
        float u = dot(w, vec3(rT, r3, r2)) / big;            // the shape: rings round one corner turn into stars round the next
        u += 0.10 * mat_morph * sin(2.5 * mo + 9.0 * (rT - r3) / big) + 0.10 * mat_morph * (vnoise(q * 5.0 / big * 0.6 + 0.3 * t) - 0.5);
        float dirz = mat_zoom < 0.0 ? -sg : sg, z = 0.42 * t * abs(mat_zoom) + 0.10 * gPush - 1.6 * gBuild * mat_build;   // a build-up breathes it back in, the drop lets it burst out
        float ph = u * mat_bands * 1.5 - z * dirz, c = 0.5 + 0.5 * cos(TAU * ph);
        float pitch = clamp(rT / (rT + r3 + 1e-3), 0.0, 1.0), sec = (dirz > 0.0 ? u : 1.1 - u) * 1.6;
        if (duoShared() && mat_duo_role == 2) sec += 0.8;    // B drinks in what A poured out a moment ago
        float v = clamp(histAt(0.03 + 0.85 * pitch, max(sec, 0.0)), 0.0, 1.0), low = clamp(histAt(0.05, max(sec, 0.0)), 0.0, 1.0);
        float lit = mix(0.75, 0.12 + 1.5 * v * v + 0.9 * low * low, mat_music);
        float hue = 0.35 * u - 0.10 * z + 0.25 * pitch + 0.3 * gMood;
        col = pal(hue) * pow(c, 2.2) * lit * 1.35 + pal(hue + 0.45) * pow(1.0 - c, 5.0) * (0.10 + 0.45 * gMid);
        col += vec3(1.0) * pow(c, 24.0) * low * 0.4;
    } else if (pic < 1.5) {                                  // ---- Stained Glass
        float kc = gMem ? mem(1.0, 0.0).y : floor(TIME * 2.0), d1 = 9.0, d2 = 9.0, id = 0.0, fresh = 0.0;
        for (int k = 0; k < 7; k++) {
            float fk = float(k), gen = floor((kc + fk) / 7.0);                          // every kick breaks one shard anew
            vec3 s = kFold(normalize(rndDir(fk * 13.1 + gen * 5.7 + 2.0) + 0.35 * vec3(sin(0.5 * t + fk), cos(0.4 * t + fk), sin(0.3 * t + 2.0 * fk))), nc);
            float e = length(q - s);
            if (e < d1) { d2 = d1; d1 = e; id = fk + gen * 7.0; fresh = mod(kc + fk, 7.0) < 0.5 ? 1.0 : 0.0; } else if (e < d2) d2 = e;
        }
        float r = h1(id * 1.7), lead = smoothstep(0.01, 0.16 * big, d2 - d1);
        float band = r < 0.34 ? gBass : (r < 0.67 ? gMid : gTre);
        col = pal(0.8 * r + 0.03 * t + 0.3 * gMood) * lead * (0.22 + 1.25 * band + 1.3 * fresh * gKick) * (1.25 - 0.9 * d1 / big);
        col += vec3(1.0) * lead * bell(d1, 0.13 * big) * (0.12 + 0.6 * band);
    } else {                                                 // ---- Beads
        float F = 0.0; vec3 c = vec3(0.0);
        for (int k = 0; k < 4; k++) {
            float fk = float(k), lv = k == 0 ? gBass : (k == 1 ? gMid : (k == 2 ? gTre : 0.5 * (gBass + gMid)));
            float e = length(q - kFold(kWander(fk, 0.55 * t), nc)), f_ = exp(-sq(e / (min(big, 0.8) * (0.10 + 0.09 * lv + 0.05 * gKick))));
            F += f_; c += pal(0.2 * fk + 0.03 * t) * f_;
        }
        c /= max(F, 1e-3);
        float edge = smoothstep(0.25, 0.55, F);
        float gap_ = -log(max(F, 1e-5));                      // rings of light round the beads, thinning out into the dark
        col = c * edge * (0.45 + 0.6 * gE + 0.6 * gKick) + c * 1.1 * exp(-0.25 * gap_) * pow(0.5 + 0.5 * cos(2.2 * gap_ - 2.2 * t), 3.0) * (1.0 - edge) * (0.3 + gMid);
        col += vec3(1.0) * smoothstep(1.1, 2.0, F) * 0.3;
    }
    float top = max(col.r, max(col.g, col.b));               // deeper blacks between the lights
    col *= smoothstep(0.0, 0.55, top) * 1.1;
    float seam = min(min(q.x, q.y), dot(q, nc)) / (0.05 + 0.05 * gKick);
    col += mat_seams * exp(-seam * seam) * pal(0.5 + 0.05 * t) * (0.18 + 1.5 * gKick);
    if (mat_glints > 0.0) {                                  // facets as flat mirrors: two lights circle the ball
        vec3 fn = (mod(n, 2.0) < 0.5 ? cT : c3) * M, L = kToBody(normalize(vec3(cos(0.33 * t), sin(0.33 * t), 0.7 * sin(0.21 * t))));
        float g = pow(abs(dot(fn, L)), 40.0);
        col += mat_glints * (sym < 3.5 ? 0.12 : (sym < 4.5 ? 0.5 : 0.9)) * g * mix(vec3(1.0), pal(0.3), 0.4) * (0.15 + 0.7 * gMid + 0.6 * gKick);
    }
    for (int k = 9; k < 12; k++) {                           // hi-hat sparkles, in every copy
        vec4 h = hit(k);
        if (h.z <= 0.0 || h.x > 0.7) continue;
        vec3 o = q - kFold(rndDir(h.y), nc);
        col += mat_spark * h.z * exp(-h.x / 0.14) * exp(-dot(o, o) / 0.006) * (vec3(0.7) + 0.6 * pal(h.w)) * 1.6;
    }
    return col;
}
vec3 vis(vec3 d) {
    float k = smoothstep(0.0, 1.4, gPic.y);
    bool same = mat_look > 0 && mat_mirrors > 0;
    vec3 col = kPicture(d, gPic.x);
    if (k < 0.999 && gPic.x > 0.5 && !same) col = mix(kPicture(d, gPic.x - 1.0), col, k) * (1.0 + 1.2 * k * (1.0 - k) * 4.0 * 0.4);
    return col;
}
''')

# ------------------------------------------------------------------------------------------------ Ink
VIS['ink'] = dict(
    name='Ink', order=47, created='2026-12-15', field=(96, 2),
    summary='Glowing ink in a real fluid: every hit squirts its colour in, jets roll up into mushrooms, collide and tear into threads, drawn along by currents like the bands of Jupiter · with two balls ink spills over from one to the other',
    desc='A real fluid simulation on the surface of the ball (the vorticity equation, no seam, no pole), and glowing ink that it carries along. Every hit '
         'squirts ink in the colour of its pitch: kicks shoot rings of jets that roll up into mushroom clouds and crash into each other, snares fire a '
         'crossing pair, hi-hats prick small bright drops. Between them run currents in opposite directions, like the bands of Jupiter, which draw everything out '
         'into threads and curls. In quiet music four slow pens go on writing. In Shared Space the hits go back and forth between the balls, and through the '
         'sides that face each other ink and swirls pass from one to the other.',
    inputs=[f('mat_jet', 'Ink Squirt', 0.0, 3.0, 1.0), f('mat_size', 'Ink Drop Size', 0.4, 2.0, 1.0), f('mat_swirl', 'Ink Swirl', 0.0, 3.0, 1.0),
            f('mat_current', 'Ink Currents', 0.0, 3.0, 1.0), f('mat_fade', 'Ink Fade Time', 0.5, 12.0, 3.0), f('mat_pens', 'Ink Quiet Pens', 0.0, 1.0, 0.5),
            f('mat_glow', 'Ink Glow', 0.0, 2.0, 0.8)],
    help='''jet: How hard the hits shoot into the liquid.
size: Size of the squirts.
swirl: How much the liquid curls. 0 = thick and lazy.
current: Strength of the currents round the ball, neighbouring ones in opposite directions.
fade: Seconds until the ink is gone.
pens: Four slow pens that draw threads of ink, also without music.
glow: Fresh ink lights up before it settles.''',
    glsl=r'''
// ---------- Ink ----------
// layer 0: vorticity, stream function (the flow runs along its contour lines), light of fresh ink; layer 1: the ink, r g b
const float STEP = 0.045;                                    // distance of the neighbours used for slopes (radians)
vec3 flowAt(vec3 n, vec3 t1, vec3 t2, float tile, out vec4 mean) {
    vec2 T = vec2(tile, 0.0);
    vec4 E = fieldAt(normalize(n + STEP * t1), T), W = fieldAt(normalize(n - STEP * t1), T), N = fieldAt(normalize(n + STEP * t2), T), S = fieldAt(normalize(n - STEP * t2), T);
    mean = E + W + N + S;
    vec3 v = (t2 * (E.g - W.g) - t1 * (N.g - S.g)) / (2.0 * STEP);
    return v * min(1.0, 4.0 / max(length(v), 1e-4));
}
// the squirts of one hit: a nozzle at c, aimed along "aim", radius r; their number and places depend on the kind of hit
void nozzle(int i, float seed, int j, float tile, out vec3 c, out vec3 aim, out float r, out float on) {
    vec3 o = rndDir(seed), u, v;
    float fj = float(j), a;
    on = 1.0;
    if (twoShared() && i < 5 && h1(seed + 2.0) < 0.6) o = normalize(duoAxis() * (tile < 0.5 ? 1.0 : -1.0) + 0.35 * o);   // often where the balls face each other
    tangents(o, u, v);
    if (i < 5) {                                             // a kick: a ring of three to five, all inwards (they crash) or all outwards
        float n = 3.0 + floor(h1(seed + 1.0) * 2.99), in_ = h1(seed + 5.0) < 0.55 ? 1.0 : -1.0, R = in_ > 0.0 ? 0.85 : 0.28;
        if (fj >= n) on = 0.0;
        a = TAU * (fj / n + h1(seed + 9.0));
        c = normalize(o * cos(R) + (u * cos(a) + v * sin(a)) * sin(R));
        aim = normalize(o - c * dot(o, c)) * in_;
        r = 0.23;
    } else if (i < 9) {                                      // a snare: a crossing pair
        if (j > 1) on = 0.0;
        a = TAU * h1(seed + 9.0) + PI * fj;
        c = normalize(o * cos(0.55) + (u * cos(a) + v * sin(a)) * sin(0.55));
        aim = normalize(cross(c, o) * 0.35 + normalize(o - c * dot(o, c)));
        r = 0.18;
    } else { if (j > 0) on = 0.0; c = o; aim = u; r = 0.12; }    // a hat: one small drop
    r *= mat_size;
}
vec3 inkOf(int i, vec4 h, float tile) { return pal(0.85 * h.w + 0.13 * h1(h.y + 4.0) + 0.02 * gPh.x + 0.12 * tile); }
vec4 stateUpdate() {
    vec2 px = floor(gl_FragCoord.xy);
    if (px.y > MY - 0.5) return memUpdate(px.x, px.y - MY);
    vec2 tl = floor(px / ON);
    if (tl.x > 1.5 || (tl.x > 0.5 && !twoMaps())) return vec4(0.0);
    float dt = clamp(TIMEDELTA, 0.0, 0.04), side = tl.x * 2.0 - 1.0;
    vec4 C = memPx(px);
    if (dt <= 0.0 || !hasMem()) return C;
    vec3 n = octDir(px - tl * ON), t1, t2;
    tangents(n, t1, t2);
    vec4 E = mem(4.0, 0.0), L = mem(3.0, 0.0), mean;
    gPh = mem(5.0, 0.0); gPal = mem(6.0, 0.0);
    vec3 vel = flowAt(n, t1, t2, tl.x, mean), b = normalize(n - vel * dt);
    if (tl.y > 0.5) {                                        // ---- the ink
        vec4 Q = fieldSharp(b, tl);
        vec3 ink = Q.rgb * exp(-dt / (mat_fade * mix(1.3, 0.7, E.w)));
        for (int i = 0; i < 12; i++) {
            vec4 h = hitFor(i, tl.x);
            if (h.z <= 0.05 || h.x < 0.0 || h.x > 0.22) continue;
            if (mem(8.0, 0.0).x > 2.0) h.z *= 0.45;          // a snare roll before a drop must not fill the ball
            vec3 c = inkOf(i, h, tl.x);
            for (int j = 0; j < 5; j++) {
                vec3 o, aim; float r, on;
                nozzle(i, h.y, j, tl.x, o, aim, r, on);
                if (on < 0.5) break;
                float e = bell(ang(n, o), r * (0.45 + 0.25 * h.z));
                ink = mix(ink, c * 1.6 * min(h.z, 1.2), clamp(e * dt * 26.0 * min(h.z * 1.6, 1.0), 0.0, 1.0));
            }
        }
        for (int i = 0; i < 4; i++) {                        // the quiet pens
            float fi = float(i), t = 1.1 * gPh.x + fi * 7.7 + tl.x * 3.1;
            vec3 o = normalize(vec3(sin(0.61 * t + fi), cos(0.47 * t + 2.0 * fi), 0.9 * sin(0.38 * t + 4.0 * fi)));
            ink = mix(ink, pal(fi / 4.0 + 0.03 * gPh.x) * 0.95, clamp(bell(ang(n, o), mix(0.15, 0.09, E.w)) * dt * mix(24.0, 9.0, E.w) * mat_pens, 0.0, 1.0));
        }
        if (twoShared()) {                                   // the sides that face each other are one pool
            float door = smoothstep(0.60, 0.95, dot(n, -duoAxis() * side));
            if (door > 0.0) ink = mix(ink, fieldAt(n - 2.0 * dot(n, duoAxis()) * duoAxis(), vec2(1.0 - tl.x, 1.0)).rgb, 0.5 * door * (1.0 - exp(-dt * 8.0)));
        }
        return vec4(clamp(ink, 0.0, 2.0), 1.0);
    }
    // ---- the liquid
    vec4 Q = fieldSharp(b, tl);
    float w = Q.r, psi = C.g, glow = Q.b * exp(-dt * 3.2);
    vec4 lap = fieldAt(normalize(b + 0.045 * t1), tl) + fieldAt(normalize(b - 0.045 * t1), tl) + fieldAt(normalize(b + 0.045 * t2), tl) + fieldAt(normalize(b - 0.045 * t2), tl) - 4.0 * Q;
    w += 0.06 * mix(1.6, 0.6, clamp(mat_swirl * 0.5, 0.0, 1.0)) * lap.r;
    psi = mix(psi, (mean.g - STEP * STEP * w) / (4.0 + 1.5 * STEP * STEP), 0.9);
    // the currents: bands in opposite directions, a little wavy; hats ruffle them
    float bandz = n.z + 0.10 * sin(3.0 * atan(n.y, n.x) + 0.23 * gPh.x + tl.x * PI) * (1.0 - n.z * n.z);
    float want = mat_current * (0.05 + 0.10 * E.w) * cos(bandz * 7.5 + tl.x * PI), pull = 1.0 - exp(-dt * 0.55);
    float push = (want - psi) * pull * 0.6;
    push += dt * mat_swirl * (0.10 + 0.55 * L.x) * (vnoise(n * 2.3 + vec3(0.21, 0.17, -0.19) * gPh.x + tl.x * 9.0) - 0.5);
    psi += push;
    w -= push * 40.0;
    for (int i = 0; i < 9; i++) {                            // the jets: each rolls up into a pair of swirls
        vec4 h = hitFor(i, tl.x);
        float a0 = max(h.x, 0.0), a1 = max(h.x + dt, 0.0);
        if (h.z <= 0.05 || a1 <= 0.0 || a0 > 0.5) continue;
        float f_ = h.z * (exp(-a0 * 13.0) - exp(-a1 * 13.0)) * mat_jet;
        for (int j = 0; j < 5; j++) {
            vec3 o, aim; float r, on;
            nozzle(i, h.y, j, tl.x, o, aim, r, on);
            if (on < 0.5) break;
            r *= 1.15;
            vec3 q = n - o, across = cross(o, aim);
            float d2 = dot(q, q), g = exp(-d2 / (2.0 * r * r)), x = dot(q, across), amp = (i < 5 ? 4.2 : 3.2) * f_;
            if (g < 0.003) continue;
            psi += amp * x * g;                              // flow along "aim" through the nozzle
            w += amp * x * g * (d2 / (r * r) - 4.0) / (r * r);
            glow += 1.2 * f_ * g;
        }
        w += mat_swirl * mat_jet * h.z * (exp(-a0 * 13.0) - exp(-a1 * 13.0)) * 9.0 * (vnoise(n * 5.5 + h.y) - 0.5);
    }
    if (twoShared()) {
        float door = smoothstep(0.60, 0.95, dot(n, -duoAxis() * side));
        if (door > 0.0) {
            vec4 O = fieldAt(n - 2.0 * dot(n, duoAxis()) * duoAxis(), vec2(1.0 - tl.x, 0.0));
            float g = 0.5 * door * (1.0 - exp(-dt * 8.0));
            w = mix(w, -O.r, g); psi = mix(psi, -O.g, g); glow = mix(glow, O.b, g);
        }
    }
    float slow = exp(-dt * mix(1.1, 0.30, clamp(mat_swirl * 0.5, 0.0, 1.0)));
    vec4 R = vec4(clamp(w * slow, -80.0, 80.0), clamp(psi * slow, -8.0, 8.0), clamp(glow, 0.0, 2.0), 1.0);
    return dot(abs(R), vec4(1.0)) < 200.0 ? R : vec4(0.0);   // a broken number must not stay in the memory
}
vec3 vis(vec3 d) {
    vec3 ink; float gl = 0.0, w = 0.0;
    if (gMem) {
        float tile = myTile();
        vec4 F, I;
        if (mat_duo_role == 3 && duoShared()) {              // a body in the middle: each side shows the ball it looks at
            vec3 ax = duoAxis(), m = d - 2.0 * dot(d, ax) * ax;
            float k = smoothstep(-0.3, 0.3, dot(d, ax));
            F = mix(fieldAt(m, vec2(0.0)), fieldAt(m, vec2(1.0, 0.0)), k); I = mix(fieldAt(m, vec2(0.0, 1.0)), fieldAt(m, vec2(1.0)), k);
        } else { F = fieldAt(d, vec2(tile, 0.0)); I = fieldAt(d, vec2(tile, 1.0)); }
        ink = I.rgb; gl = F.b; w = F.r;
    } else {                                                 // no memory (some hosts): bent noise in the palette's colours
        float t = gPh.x * 0.4; vec3 p = d;
        for (int i = 0; i < 4; i++) p += 0.5 * sin(p.yzx * 2.1 + t * vec3(0.7, -0.5, 0.6) + float(i));
        ink = pal(0.3 * p.x) * smoothstep(0.1, 0.9, 0.5 + 0.5 * sin(3.0 * p.y + 2.0 * p.x)) * (0.4 + gBass);
    }
    float mx = max(ink.r, max(ink.g, ink.b)), mn = min(ink.r, min(ink.g, ink.b));
    if (mx < 1e-3) return vec3(0.0);
    ink = max(ink - 0.75 * mn, 0.0) * mx / max(mx - 0.75 * mn, 1e-3);                 // mixed inks stay vivid
    vec3 col = ink * smoothstep(0.06, 0.55, mx) * (0.85 + 0.35 * gE);
    return col * (1.0 + mat_glow * (1.6 * gl + 0.35 * clamp(abs(w) * 0.05, 0.0, 1.0))) + vec3(1.0) * mat_glow * pow(clamp(gl, 0.0, 1.0), 2.0) * 0.3 * min(mx, 1.0);
}
''')

# ------------------------------------------------------------------------------------------------ Oscillators
VIS['oscillators'] = dict(
    name='Oscillators', order=48, created='2026-12-15', field=(96, 1),
    summary='Thousands of coupled clocks: in step the ball breathes with the beat, but every kick tears the pattern and spiral waves spin out of the wounds, chase and swallow each other until the clocks agree again · with two balls they answer each other',
    desc='The ball is a sheet of thousands of oscillators, each pulling at its neighbours (the complex Ginzburg-Landau equation, solved on the sphere). When they '
         'agree the whole ball breathes with the beat. A kick tears a pair of holes into the sheet, and out of each hole a spiral wave winds itself up, one '
         'left-handed, one right-handed; the spirals sweep over the ball in time with the beat, push each other away, swallow each other. A drop throws whole '
         'patches out of step at once. In calm music they find together again and the light settles down. In Shared Space the balls pull at each other where '
         'they face, and answer each other on alternate beats.',
    inputs=[l('mat_bpp', 'Oscillators Wave Every', ['Beat', '2 Beats', '4 Beats'], 2, [1, 2, 4]), f('mat_wave', 'Oscillators Wave Size', 0.5, 2.0, 1.0),
            f('mat_wild', 'Oscillators Wildness', 0.0, 2.0, 1.0), f('mat_tear', 'Oscillators Kick Tears', 0.0, 2.0, 1.0), f('mat_scatter', 'Oscillators Drop Scatter', 0.0, 1.0, 1.0),
            f('mat_lock', 'Oscillators Beat Lock', 0.0, 2.0, 0.5), f('mat_arms', 'Oscillators Contrast', 0.0, 1.0, 0.55), f('mat_range', 'Oscillators Hue Range', 0.0, 1.0, 0.45),
            f('mat_follow', 'Oscillators Follow Music', 0.0, 1.0, 1.0), f('mat_quiet', 'Oscillators Quiet Glow', 0.0, 1.0, 0.25)],
    help='''bpp: How often the waves pass a place on the ball.
wave: Distance from one wave to the next.
wild: How strongly the spirals wind up. 0 = everything soon falls into step.
tear: How often kicks tear new spirals into the pattern.
scatter: How far a drop in the music throws the clocks out of step.
lock: How strongly the beat pulls the clocks together when the music is calm.
arms: Left = soft waves of colour, right = narrow bright arms with black between them.
range: How many colours lie between one wave and the next.
follow: The light fades with the music. 0 = always full.
quiet: Brightness that stays when the music is quiet. > Follow Music above 0''',
    glsl=r'''
// ---------- Oscillators ----------
// the field: a complex number per place, its angle = how far ahead of the beat the clock is, its size = how well it agrees with
// its neighbours (0 in the eye of a spiral); then the light the last wave left behind
vec4 stateUpdate() {
    vec2 px = floor(gl_FragCoord.xy);
    if (px.y > MY - 0.5) return memUpdate(px.x, px.y - MY);
    vec2 tl = floor(px / ON);
    if (tl.x > 1.5 || tl.y > 0.5 || (tl.x > 0.5 && !twoMaps())) return vec4(0.0);
    vec4 C = memPx(px);
    vec3 n = octDir(px - tl * ON);
    if (C.a < 0.5 || !hasMem()) {                            // the start: a lumpy mess, spirals grow out of it by themselves
        vec2 a = vec2(vnoise(n * 2.2 + 3.0 + tl.x * 7.0), vnoise(n * 2.2 + 17.0 + tl.x * 7.0)) - 0.5;
        return vec4(a * 2.0, 0.0, 1.0);
    }
    float dt = clamp(TIMEDELTA, 0.0, 0.04);
    if (dt <= 0.0) return C;
    vec4 E = mem(4.0, 0.0), L = mem(3.0, 0.0), K = mem(1.0, 0.0), D = mem(2.0, 0.0);
    vec2 A = C.xy;
    vec3 t1, t2;
    tangents(n, t1, t2);
    const float H = 0.06;
    vec2 T = vec2(tl.x, 0.0), sum = vec2(0.0);
    for (int i = 0; i < 6; i++) {                            // the neighbours, on a hexagon
        float a = float(i) * TAU / 6.0 + 0.3;
        sum += fieldAt(normalize(n + H * (cos(a) * t1 + sin(a) * t2)), T).xy;
    }
    vec2 lap = (sum / 6.0 - A) * 4.0 / (H * H);
    float rate = 4.0, D_ = rate * 0.0030 * mat_wave * mat_wave, c = -1.35 * mat_wild * mix(0.35, 1.0, smoothstep(0.15, 0.7, E.w)), a2 = dot(A, A);
    vec2 dA = rate * (A - a2 * vec2(A.x - c * A.y, A.y + c * A.x)) + D_ * lap;        // + (1 + i c) |A|^2 A, c: louder = faster = more wound up
    dA.x += mat_lock * (0.02 + 1.1 * (1.0 - smoothstep(0.1, 0.55, E.w))) * (1.0 - A.x);        // the beat's pull; strong when the music is calm
    dA.y -= mat_lock * (0.01 + 0.6 * (1.0 - smoothstep(0.1, 0.55, E.w))) * A.y;
    A += dA * dt;
    float back = rate * c * 0.86 * dt;
    A = vec2(A.x * cos(back) - A.y * sin(back), A.y * cos(back) + A.x * sin(back));   // seen from the beat, so the sheet stays in time
    for (int i = 0; i < 9; i++) {                            // a hit tears a pair of holes: the phase runs once round each
        vec4 h = hitFor(i, tl.x);
        if (h.z <= 0.05 || !fresh(h.x, tl.x, dt)) continue;
        float chance = mat_tear * (0.06 + 0.22 * E.w) * (i < 5 ? 1.0 : 0.4) * h.z;
        if (h1(h.y + 8.0) > chance) {                        // or only pushes a patch ahead
            float g = 0.5 * h.z * bell(ang(n, rndDir(h.y)), 0.5);
            A = vec2(A.x * cos(g) - A.y * sin(g), A.y * cos(g) + A.x * sin(g));
            continue;
        }
        vec3 o = rndDir(h.y), u, v;
        tangents(o, u, v);
        float r = 0.35 + 0.35 * h1(h.y + 6.0), th = TAU * h1(h.y + 7.0);
        vec2 z = vec2(dot(n, u), dot(n, v)), s = r * vec2(cos(th), sin(th));
        float ph = atan(z.y - s.y, z.x - s.x) - atan(z.y + s.y, z.x + s.x), in_ = smoothstep(-0.2, 0.35, dot(n, o));
        ph = wrapA(ph) * in_;
        A = vec2(A.x * cos(ph) - A.y * sin(ph), A.y * cos(ph) + A.x * sin(ph)) * mix(1.0, smoothstep(0.0, 0.2, min(length(z - s), length(z + s))), in_);
    }
    if (D.z < 0.001 && mat_scatter > 0.0) {             // a drop: patches thrown out of step
        float g = mat_scatter * TAU * 1.6 * (vnoise(n * 2.4 + D.w * 7.0 + tl.x * 5.0) - 0.5);
        A = vec2(A.x * cos(g) - A.y * sin(g), A.y * cos(g) + A.x * sin(g));
    }
    if (twoShared()) {                                       // where the balls face each other the clocks are coupled too
        float side = tl.x * 2.0 - 1.0, door = smoothstep(0.55, 0.95, dot(n, -duoAxis() * side));
        if (door > 0.0) A = mix(A, fieldAt(n - 2.0 * dot(n, duoAxis()) * duoAxis(), vec2(1.0 - tl.x, 0.0)).xy, 0.5 * door * (1.0 - exp(-dt * 6.0)));
    }
    float len = length(A);
    if (!(len < 1.6)) A = len < 100.0 ? A * 1.6 / len : vec2(1.0, 0.0);
    return vec4(A, 0.0, 1.0);
}
vec3 vis(vec3 d) {
    float lag = duoShared() && mat_duo_role == 2 ? PI : 0.0, clock = TAU * beatNow() / float(mat_bpp) + lag;     // B answers on the other beat
    vec2 A;
    if (gMem) {
        if (mat_duo_role == 3 && duoShared()) {
            vec3 ax = duoAxis(), m = d - 2.0 * dot(d, ax) * ax;
            A = mix(fieldAt(m, vec2(0.0)).xy, fieldAt(m, vec2(1.0, 0.0)).xy, smoothstep(-0.3, 0.3, dot(d, ax)));
        } else A = fieldAt(d, vec2(myTile(), 0.0)).xy;
    } else {                                                 // no memory (some hosts): two spirals that wander
        vec3 a = kSpin(0.13), b_ = kSpin(-0.09);
        vec3 u, v; tangents(a, u, v);
        float ph = atan(dot(d, v), dot(d, u)) - 5.0 * ang(d, a);
        tangents(b_, u, v);
        ph -= atan(dot(d, v), dot(d, u)) - 0.0 * ang(d, b_);
        A = vec2(cos(ph), sin(ph)) * smoothstep(0.0, 0.25, min(ang(d, a), ang(d, b_)));
    }
    float amp = clamp(length(A), 0.0, 1.0), own = atan(A.y, A.x), ph = wrapA(own - clock);
    float lit = mix(1.0, clamp(gE * 1.8, 0.0, 1.0) * gMusic, mat_follow), pw = mix(1.0, 5.0, mat_arms);
    float crest = pow(0.5 + 0.5 * cos(ph), pw);
    float front = exp(-sq(wrapA(ph - 0.25) / 0.33));                                   // the bright edge that leads the wave
    float hue = mat_range * 0.45 * sin(ph) + 0.18 * d.z + 0.03 * beatNow() / 4.0 + 0.3 * gMood;
    vec3 col = pal(hue) * crest * (0.95 + 0.7 * gKick) * 1.25;
    col += pal(hue + 0.4) * pow(0.5 - 0.5 * cos(ph), pw + 1.0) * (0.03 + 0.12 * gMid);
    col += vec3(1.0) * front * (0.06 + 0.35 * gTre + 0.35 * gKick) * amp;
    col *= mix(0.25, 1.0, smoothstep(0.1, 0.7, amp));
    col += pal(hue + 0.5) * bell(amp, 0.45) * (0.35 + 0.9 * gKick);                   // the eyes of the spirals glow
    return col * mix(mat_quiet, 1.0, lit);
}
''')
VIS['oscillators']['glsl'] = VIS['oscillators']['glsl'].replace(
    'vec3 vis(vec3 d) {', 'vec3 kSpin(float s) { float t = TIME * s; return normalize(vec3(sin(t * 2.0 + s * 40.0), cos(t * 1.7), 0.8 * sin(t * 1.3 + 1.0))); }\nvec3 vis(vec3 d) {', 1)


def table(name):
    """A geometry table of the sphere (tools/bodies.py swaps them for other bodies by their name)."""
    if name == 'noteDir':                                    # the 12 notes on the 12 pointed corners: fifths side by side, C on top
        rows = re.findall(r'vec3\(([^)]*)\)', table('spike'))
        order = [0, 11, 4, 7, 5, 10, 1, 2, 9, 6, 8, 3]
        return bodies._table('vec3', 'noteDir', 'i', [[float(x) for x in rows[k].split(',')] for k in order],
                             'where note i (C, C#, D ..) lives')
    src = open(os.path.join(ROOT, 'tools/tables.glsl'), encoding='utf-8').read()
    return bodies.FN_RE(name).search(src).group(0)


def make(slug, v, mapping):
    src = duo.strip(open(os.path.join(ROOT, 'shaders/noise/isf/Droid_Noise_%s.fs' % mapping), encoding='utf-8').read())   # tools/build.py puts the Duo Modes in again
    m = HEADER_RE.search(src)
    head, body = json.loads(m.group(1)), src[m.end():]
    name = v['name']
    look_in = [i for i in LOOK_IN if i['NAME'] not in v.get('without', ())]
    head['DESCRIPTION'] = '%s: on the rhombic triacontahedron sphere (%s). %s Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres.%s' % (
        name, MAP[mapping], v['desc'], TAIL[mapping])
    keep = {i['NAME']: i for i in head['INPUTS']}
    own = [i for i in v['inputs'] if not i['LABEL'].startswith('Audio ')]
    sound = [i for i in v['inputs'] if i['LABEL'].startswith('Audio ')]
    duo_in = [i for i in head['INPUTS'] if i['LABEL'].split(' ')[0] in ('Duo', 'Mapping', 'Matrix')]
    sound += [i for i in look_in if i['LABEL'].startswith('Audio ')]
    head['INPUTS'] = own + [i for i in look_in if i not in sound] + [keep['mat_bright']] + [keep[n] for n in ('mat_fft', 'mat_gain', 'mat_thresh', 'mat_kicks')] + sound + \
        v.get('hidden', []) + [keep['mat_host_beat']] + BEAT_IN + duo_in
    on, layers = v.get('field', (0, 0))
    my = on * layers
    w, h = (max(on * 2, 32), my + 3 + v.get('hist', 0))
    head['PASSES'] = [{'TARGET': 'lubbuf', 'PERSISTENT': True, 'FLOAT': True, 'WIDTH': str(w), 'HEIGHT': str(h)}, {}]
    if v.get('imported'):
        head['IMPORTED'] = {k: {'PATH': p} for k, p in v['imported'].items()}
    code = 'const float MW = %d.0, MH = %d.0, MY = %d.0;%s\n' % (w, h, my, ' const float ON = %d.0;' % on if on else '')
    code += COMMON + ''.join('\n' + table(n) + '\n' for n in v.get('tables', []))
    if on:
        code += FIELD
    code += v['glsl']
    if 'vec4 stateUpdate()' not in code:
        code += 'vec4 stateUpdate() { vec2 px = floor(gl_FragCoord.xy); return memUpdate(px.x, px.y); }\n'
    code += v.get('look', LOOK)
    a = body.index('// ---------- the noise ----------')
    s = body.index('vec4 noiseColor(vec3 dir) {')
    e = body.index('\n}\n', s) + 3
    body = (body[:a] + code + body[e:]).replace('return noiseColor(dir);', 'return lubColor(dir);')
    sig = 'vec4 materialColorForPixel(vec2 texCoord) {\n'
    assert body.count(sig) == 1 and 'noiseColor' not in body, mapping
    body = body.replace(sig, sig + '    if (PASSINDEX == 0) return stateUpdate();                 // pass 0: the memory\n')
    out = os.path.join(ROOT, 'shaders/%s/isf/Droid_%s_%s.fs' % (slug, name.replace(' ', ''), mapping))
    os.makedirs(os.path.dirname(out), exist_ok=True)
    with open(out, 'w', encoding='utf-8') as fh:
        fh.write('/*' + json.dumps(head, indent=4, ensure_ascii=False) + '*/' + body)


def write_help():
    """The control texts of these shaders in shaders/help.txt, one section each."""
    p = os.path.join(ROOT, 'shaders/help.txt')
    s = open(p, encoding='utf-8').read()
    for v in VIS.values():
        name = v['name']
        s = re.sub(r'\n## ' + re.escape(name) + r'\n(?:(?!## ).*\n?)*', '\n', s)
        s = s.rstrip('\n') + '\n\n## ' + name + '\n' + v['help'].strip() + '\n' + HELP
    open(p, 'w', encoding='utf-8').write(s)


def publish(folder, v, summary, text):
    """Writes a shader that stands on this frame but has a generator of its own (Rain, Ferrofluid ..): .fs files, summary, control texts."""
    for mp in MAP:
        make(folder, v, mp)
    p = os.path.join(ROOT, 'shaders', folder, 'shader.json')
    sh = json.load(open(p, encoding='utf-8'))
    sh['summary'] = summary
    with open(p, 'w', encoding='utf-8') as fh:
        json.dump(sh, fh, indent=2, ensure_ascii=False)
        fh.write('\n')
    p = os.path.join(ROOT, 'shaders/help.txt')
    s = open(p, encoding='utf-8').read()
    s, n = re.subn(r'(\n## %s\n)(?:(?!## ).*\n)*' % re.escape(v['name']), lambda m: m.group(1) + text.strip() + '\n' + HELP_LOOK + '\n', s, count=1)
    assert n == 1, folder
    open(p, 'w', encoding='utf-8').write(s)
    print('ok', v['name'])


HELP_LOOK = '''palette: The colours. Journey wanders through all palettes, one step on every drop in the music.
hue: Moves all colours along the palette.
build: The light starts to pulse when the kick stays away in a build-up, and bursts when it comes back.
'''
HELP = '''palette: The colours. Journey wanders through all palettes, one step on every drop in the music.
hue: Moves all colours along the palette.
build: The light starts to pulse when the kick stays away in a build-up, and bursts when it comes back.
chunk: Fewer, bigger, softer LEDs, all the way right = the 3 rings of the lubdub badge. 0 = off.
dot: Size of the bigger LEDs. > Chunk above 0
'''

if __name__ == '__main__':
    for slug, v in VIS.items():
        for mp in MAP:
            make(slug, v, mp)
        with open(os.path.join(ROOT, 'shaders/%s/shader.json' % slug), 'w', encoding='utf-8') as fh:
            json.dump({'name': v['name'], 'summary': v['summary'], 'created': v['created'], 'order': v['order']}, fh, indent=2, ensure_ascii=False)
            fh.write('\n')
    write_help()
    print('ok')
