#!/usr/bin/env python3
"""Generate shaders/oil/isf/Droid_Oil_<Mapping>.fs from the Noise shader's frame
(audio, Duo, mapping and matrix code stay the same; only the effect is new).
Run from the repository root:  python3 tools/make_oil.py && python3 tools/build.py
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
DROP = ('mat_onset', 'mat_onset_age', 'mat_onset_count', 'mat_swell', 'mat_push', 'mat_pump', 'mat_music_flow', 'mat_spin_bass')

DESC = ('Oil in a dark liquid on the rhombic triacontahedron sphere ({map}). A real fluid simulation, not noise: '
        'the vorticity equation (2D Navier-Stokes) is solved on the surface of the ball, without seam or pole, and the oil is '
        'carried along, stretched into threads and pulls itself together again. Viscosity goes from thin like petrol to thick '
        'like honey. The beat makes the turbulence: every kick shoots jets into the liquid that roll up into vortices, the '
        'bass stirs it, the hi-hats ruffle it. The simulation lives in a persistent state pass (ISF PASSES); hosts without '
        'persistent buffers show a simpler oil pattern without real flow. Duo section for two spheres.')


def f(name, label, mn, mx, d):
    return {'NAME': name, 'LABEL': label, 'TYPE': 'float', 'MIN': mn, 'MAX': mx, 'DEFAULT': d}


def l(name, label, labels, d=0):
    return {'NAME': name, 'LABEL': label, 'TYPE': 'long', 'VALUES': list(range(len(labels))), 'LABELS': labels, 'DEFAULT': d}


def c(name, label, rgb):
    return {'NAME': name, 'LABEL': label, 'TYPE': 'color', 'DEFAULT': rgb + [1.0]}


EFFECT_INPUTS = [
    f('mat_turb', 'Audio Kick Turbulence', 0.0, 3.0, 1.0),
    f('mat_bass_stir', 'Audio Bass Stir', 0.0, 3.0, 1.0),
    f('mat_hats', 'Audio Hat Ripples', 0.0, 3.0, 0.6),
    f('mat_kick_light', 'Audio Kick Light', 0.0, 2.0, 0.8),
    f('mat_visc', 'Fluid Viscosity', 0.0, 1.0, 0.35),
    f('mat_speed', 'Fluid Speed', 0.0, 3.0, 1.0),
    f('mat_stir', 'Fluid Stir', 0.0, 3.0, 1.0),
    f('mat_jet', 'Fluid Jet Size', 0.1, 0.7, 0.32),
    f('mat_amount', 'Oil Amount', 0.0, 1.0, 0.42),
    f('mat_scale', 'Oil Blob Size', 0.0, 1.0, 0.5),
    f('mat_tension', 'Oil Tension', 0.0, 1.0, 0.5),
    f('mat_gloss', 'Look Gloss', 0.0, 2.0, 0.8),
    f('mat_rim', 'Look Edge Light', 0.0, 2.0, 0.6),
    f('mat_deep', 'Look Liquid Light', 0.0, 2.0, 0.35),
    l('mat_palette', 'Color Palette', ['Amber', 'Petrol', 'Oil Film', 'Ink', 'Magma', 'Tint A/B'], 0),
    f('mat_hue', 'Color Hue', 0.0, 1.0, 0.0),
    c('mat_tint', 'Color Tint A', [1.0, 0.55, 0.08]),
    c('mat_tint2', 'Color Tint B', [0.0, 0.12, 0.35]),
    f('mat_bright', 'Master Brightness', 0.0, 2.0, 1.0),
]
PASSES = [{'TARGET': 'oilbuf', 'PERSISTENT': True, 'FLOAT': True, 'WIDTH': '256', 'HEIGHT': '129'}, {}]

EFFECT = r'''// ---------- the oil ----------
// Smooth 3D value noise with a random gradient, about -1 .. 1
vec3 nGrad(vec3 i) {
    vec3 q = vec3(dot(i, vec3(127.1, 311.7, 74.7)), dot(i, vec3(269.5, 183.3, 246.1)), dot(i, vec3(113.5, 271.9, 124.6)));
    return normalize(fract(sin(q) * 43758.5453) * 2.0 - 1.0 + 1e-4);
}
float gnoise(vec3 x) {
    vec3 i = floor(x);
    vec3 f = fract(x);
    vec3 u = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
    float n000 = dot(nGrad(i + vec3(0, 0, 0)), f - vec3(0, 0, 0));
    float n100 = dot(nGrad(i + vec3(1, 0, 0)), f - vec3(1, 0, 0));
    float n010 = dot(nGrad(i + vec3(0, 1, 0)), f - vec3(0, 1, 0));
    float n110 = dot(nGrad(i + vec3(1, 1, 0)), f - vec3(1, 1, 0));
    float n001 = dot(nGrad(i + vec3(0, 0, 1)), f - vec3(0, 0, 1));
    float n101 = dot(nGrad(i + vec3(1, 0, 1)), f - vec3(1, 0, 1));
    float n011 = dot(nGrad(i + vec3(0, 1, 1)), f - vec3(0, 1, 1));
    float n111 = dot(nGrad(i + vec3(1, 1, 1)), f - vec3(1, 1, 1));
    return 1.6 * mix(mix(mix(n000, n100, u.x), mix(n010, n110, u.x), u.y),
                     mix(mix(n001, n101, u.x), mix(n011, n111, u.x), u.y), u.z);
}

// ---- State (pass 0 writes it, persistent, 256 x 129 float pixels) ----
// Two square maps of the whole sphere side by side (octahedral projection): left sphere A or a single sphere, right sphere B.
//   r = vorticity, g = stream function (the flow runs along its contour lines), b = oil (-1 liquid .. 1 oil), a = light carried by the flow
// Top row, x = 0: r level floor, g kick age of the player in the last frame, b seconds since the last kick, a number of kicks (0 .. 599)
//          x = 1: r smoothed bass, g smoothed highs, a = 1 (the state works);  x = 8, 9: r how much oil there is on A / B
//          x = 2..7: the last six kicks: r age in s, g random seed, b strength, a = 1
const float ON = 128.0;
const float STEP = 0.036;                                    // distance of the neighbours used for slopes (radians)
vec4 oilPx(vec2 p) { return IMG_NORM_PIXEL(oilbuf, (p + 0.5) / vec2(256.0, 129.0)); }
vec4 ctl(float x) { return oilPx(vec2(x, ON)); }
bool hasState() { return ctl(1.0).a > 0.5; }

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
vec4 cellAt(vec2 i, float tile) {                            // one pixel; over the border the map folds onto itself, so there is no seam
    if (i.x < 0.0) i = vec2(-1.0 - i.x, ON - 1.0 - i.y);
    else if (i.x > ON - 1.0) i = vec2(2.0 * ON - 1.0 - i.x, ON - 1.0 - i.y);
    if (i.y < 0.0) i = vec2(ON - 1.0 - i.x, -1.0 - i.y);
    else if (i.y > ON - 1.0) i = vec2(ON - 1.0 - i.x, 2.0 * ON - 1.0 - i.y);
    return oilPx(vec2(i.x + tile * ON, i.y));
}
vec4 fieldAt(vec3 d, float tile) {                           // bilinear
    vec2 p = octPos(d), i = floor(p + 1e-4), f = clamp(p - i, 0.0, 1.0);
    return mix(mix(cellAt(i, tile), cellAt(i + vec2(1, 0), tile), f.x),
               mix(cellAt(i + vec2(0, 1), tile), cellAt(i + vec2(1, 1), tile), f.x), f.y);
}
vec4 cubicW(float t) {
    return vec4(((-0.5 * t + 1.0) * t - 0.5) * t, (1.5 * t - 2.5) * t * t + 1.0, ((-1.5 * t + 2.0) * t + 0.5) * t, (0.5 * t - 0.5) * t * t);
}
vec4 cubicRow(vec2 i, vec4 w, float tile) {
    return cellAt(i + vec2(-1, 0), tile) * w.x + cellAt(i, tile) * w.y + cellAt(i + vec2(1, 0), tile) * w.z + cellAt(i + vec2(2, 0), tile) * w.w;
}
vec4 fieldSharp(vec3 d, float tile) {                        // bicubic, limited to its neighbours: carries fine threads without blurring them
    vec2 p = octPos(d), i = floor(p + 1e-4), f = clamp(p - i, 0.0, 1.0);
    vec4 wx = cubicW(f.x), wy = cubicW(f.y);
    vec4 s = cubicRow(i + vec2(0, -1), wx, tile) * wy.x + cubicRow(i, wx, tile) * wy.y + cubicRow(i + vec2(0, 1), wx, tile) * wy.z + cubicRow(i + vec2(0, 2), wx, tile) * wy.w;
    vec4 a = cellAt(i, tile), b = cellAt(i + vec2(1, 0), tile), c = cellAt(i + vec2(0, 1), tile), e = cellAt(i + vec2(1, 1), tile);
    return clamp(s, min(min(a, b), min(c, e)), max(max(a, b), max(c, e)));
}
void tangents(vec3 n, out vec3 t1, out vec3 t2) {
    t1 = normalize(cross(abs(n.z) < 0.9 ? vec3(0.0, 0.0, 1.0) : vec3(1.0, 0.0, 0.0), n));
    t2 = cross(n, t1);
}
vec3 rndDir(float s) {
    float z = h1(s) * 2.0 - 1.0, a = h1(s + 3.7) * TAU;
    return vec3(sqrt(max(1.0 - z * z, 0.0)) * vec2(cos(a), sin(a)), z);
}

float bassNow() { return (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0; }
float highNow() { return (fftAt(0.78) + fftAt(0.86) + fftAt(0.94)) / 3.0; }

// where the oil gathers: a slow noise. World point, so in shared space both spheres dip into the same liquid
float oilSource(vec3 p, float t) {
    float k = mix(3.4, 1.1, mat_scale);
    float n = gnoise(p * k + vec3(0.13, -0.09, 0.05) * t) + 0.45 * gnoise(p * k * 2.1 + vec3(4.1, 7.3, 1.9) - vec3(0.07, 0.11, -0.12) * t);
    return clamp(n * 1.8 + (mat_amount - 0.5) * 2.6, -1.0, 1.0);
}

// kicks: from the player's beat detection, otherwise a jump of the bass level
bool newKick() {
    vec4 K = ctl(0.0);
    if (!hasState()) return false;
    if (hostBeat()) return mat_kick_age < K.g - 0.01;
    float L = bassNow();
    return L - K.r > 0.05 + 0.6 * mat_thresh && K.b > 0.16;
}
float oilMean(float tile) {                                  // average over 48 points spread evenly over the sphere
    float m = 0.0;
    for (int i = 0; i < 48; i++) {
        float z = 1.0 - (float(i) + 0.5) / 24.0, a = float(i) * 2.399963;
        m += fieldAt(vec3(sqrt(1.0 - z * z) * vec2(cos(a), sin(a)), z), tile).b;
    }
    return m / 48.0;
}
vec4 controlUpdate(float x) {
    float dt = clamp(TIMEDELTA, 0.0, 0.1);
    vec4 K = ctl(0.0);
    bool kick = newKick();
    if (x < 0.5) {
        float L = bassNow();
        float fl = kick ? L : mix(K.r, L, clamp(dt * (L < K.r ? 12.0 : 1.5), 0.0, 1.0));    // floor: falls fast, rises slowly
        return vec4(fl, mat_kick_age, kick ? 0.0 : min(K.b + dt, 30.0), kick ? mod(K.a + 1.0, 600.0) : K.a);
    }
    if (x < 1.5) {
        vec4 S = ctl(1.0);
        float b = bassNow(), h = highNow();
        return vec4(mix(S.r, b, clamp(dt * (b > S.r ? 18.0 : 5.0), 0.0, 1.0)), mix(S.g, h, clamp(dt * (h > S.g ? 30.0 : 9.0), 0.0, 1.0)), 0.0, 1.0);
    }
    if (x > 9.5) return vec4(0.0);
    if (x > 7.5) return vec4(mix(ctl(x).r, oilMean(x - 8.0), 0.2), 0.0, 0.0, 1.0);
    vec4 E = ctl(x);
    if (kick && abs(mod(K.a, 6.0) - (x - 2.0)) < 0.5) return vec4(0.0, K.a * 7.31 + 1.0, hostBeat() ? 1.0 : clamp(0.5 + bassNow(), 0.5, 1.2), 1.0);
    return E.a < 0.5 ? vec4(0.0) : vec4(min(E.r + dt, 30.0), E.gba);
}

vec4 fluidUpdate(vec2 px) {
    float tile = px.x < ON ? 0.0 : 1.0;
    if (tile > 0.5 && (mat_duo_role == 0 || mat_duo_mode == 1 || mat_duo_mode == 3)) return vec4(0.0);   // sphere B needs its own liquid only sometimes
    vec3 n = octDir(vec2(px.x - tile * ON, px.y));
    float dtr = clamp(TIMEDELTA, 0.0, 0.05), dt = dtr * mat_speed;
    bool shared = mat_duo_role > 0 && mat_duo_mode == 0;
    float side = tile * 2.0 - 1.0;
    vec3 wp = shared ? n + duoAxis() * mat_duo_dist * 0.5 * side : n;
    float visc = mat_visc * mat_visc;

    vec3 t1, t2;
    tangents(n, t1, t2);
    vec4 C = cellAt(vec2(px.x - tile * ON, px.y), tile);
    if (dtr <= 0.0) return C;
    vec4 E = fieldAt(normalize(n + STEP * t1), tile), W = fieldAt(normalize(n - STEP * t1), tile);
    vec4 N = fieldAt(normalize(n + STEP * t2), tile), S = fieldAt(normalize(n - STEP * t2), tile);

    // flow = the stream function's slope turned by 90 degrees: it can never pile up or thin out
    vec3 vel = (t2 * (E.g - W.g) - t1 * (N.g - S.g)) / (2.0 * STEP);
    vel *= min(1.0, 4.0 / max(length(vel), 1e-4));
    vec3 b = normalize(n - vel * dt);                                                       // where this bit of liquid was one frame ago
    vec4 Q = fieldSharp(b, tile);
    vec4 lap = (fieldAt(normalize(b + 0.03 * t1), tile) + fieldAt(normalize(b - 0.03 * t1), tile)
              + fieldAt(normalize(b + 0.03 * t2), tile) + fieldAt(normalize(b - 0.03 * t2), tile) - 4.0 * Q);      // and how its neighbours differed

    float w = Q.r, psi = C.g, oil = Q.b, glow = Q.a;

    // viscosity: neighbours drag each other along, and the whole flow slows down
    float nu = mix(0.0004, 0.009, visc), drag = mix(0.12, 3.2, visc);
    w += min(nu * dt / 0.0009, 0.2) * lap.r;
    // the stream function follows the vorticity (one relaxation step per frame, started from the last frame)
    psi = mix(psi, (E.g + W.g + N.g + S.g - STEP * STEP * w) / (4.0 + 1.5 * STEP * STEP), 0.9);

    // slow stirring that never stops, stronger with the bass
    vec4 A = ctl(1.0);
    float bass = smoothstep(0.08, 0.9, A.r);
    // Duo Modes 4 to 6: each sphere has its own liquid and gets its own share of the music
    float hear = duoPlay() ? duoHear(tile < 0.5 ? 1 : 2) : 1.0;
    bool split = duoPlay() && mat_duo_mode == 5;                                            // A: bass and kicks, B: hi-hats
    float lows = split ? (tile < 0.5 ? 1.2 : 0.1) : hear, highs = split ? (tile < 0.5 ? 0.0 : 4.0) : hear;
    float st = mat_stir * 3.0 * (1.0 - 0.4 * visc) + lows * mat_bass_stir * 3.2 * bass * (1.0 - 0.4 * visc);
    float push = dt * st * 0.09 * gnoise(wp * 1.7 + vec3(0.21, 0.17, -0.19) * TIME * mat_speed + 9.0);
    psi += push;
    w -= push * 25.0;
    // hi-hats: small ripples
    push = dt * highs * mat_hats * smoothstep(0.05, 0.7, A.g) * 0.5 * gnoise(n * 6.0 + floor(TIME * 8.0) * 1.37);
    psi += push;
    w -= push * 400.0;

    // kicks: jets that roll up into pairs of vortices, and a burst of small eddies around them
    float dly = (mat_duo_mode == 2 && tile > 0.5) ? mat_duo_echo * 0.5 : 0.0;                 // echo: sphere B gets the kicks later
    for (int i = 0; i < 6; i++) {
        vec4 K = ctl(2.0 + float(i));
        float a0 = max(K.r - dly, 0.0), a1 = max(K.r + dtr - dly, 0.0);
        if (K.a < 0.5 || a1 <= 0.0 || a0 > 0.6) continue;
        float hit = K.b * (exp(-a0 * 14.0) - exp(-a1 * 14.0));                              // share of the push that falls into this frame
        float seed = K.g;
        if (duoPlay()) { hit *= lows; seed += tile * 31.7; }
        if (shared) {                                                                       // the kicks go back and forth between the spheres
            bool mine = (mod(floor(seed / 7.31 + 0.01), 2.0) < 0.5) == (tile < 0.5);
            hit *= mine ? 1.15 : 0.35;
            seed += tile * 31.7;
        }
        float near = 0.0;
        for (int j = 0; j < 4; j++) {
            float s = seed + float(j) * 13.7;
            vec3 c = rndDir(s);
            if (j == 0 && shared) c = normalize(-duoAxis() * side + 0.5 * rndDir(s));       // the first jet starts where the spheres face each other
            float r = mat_jet * (0.7 + 0.6 * h1(s + 1.1)) * mix(0.85, 1.35, visc);
            vec3 q = n - c;
            float d2 = dot(q, q);
            float g = exp(-d2 / (2.0 * r * r));
            vec3 across = normalize(cross(c, rndDir(s + 5.3)) + 1e-4);
            float x = dot(q, across);
            float amp = mat_turb * 2.3 * hit * mix(1.5, 0.9, visc);
            psi += amp * x * g;
            w += amp * x * g * (d2 / (r * r) - 4.0) / (r * r);
            near = max(near, exp(-d2 / (4.0 * r * r)));
        }
        w += mat_turb * hit * near * 16.0 * (1.0 - 0.8 * visc) * gnoise(n * 4.5 + seed);
        glow += mat_kick_light * hit * near * 1.3;
    }
    // shared space: the sides that face each other are one pool, seen from both spheres. Oil, light and swirls pass through
    if (shared) {
        vec3 ax = duoAxis();
        float door = smoothstep(0.62, 0.95, dot(n, -ax * side));
        if (door > 0.0) {
            vec4 O = fieldAt(n - 2.0 * dot(n, ax) * ax, 1.0 - tile);
            float g = 0.5 * door * (1.0 - exp(-dtr * 9.0));
            oil = mix(oil, O.b, g);
            glow = mix(glow, O.a, g);
            w = mix(w, -O.r, g);                                                             // mirrored: swirls turn the other way
            psi = mix(psi, -O.g, g);
        }
    }
    float slow = exp(-drag * dt);
    w = clamp(w * slow, -80.0, 80.0);
    psi = clamp(psi * slow, -8.0, 8.0);

    // oil and liquid do not mix: Tension pulls threads back into drops with a clean edge; slowly new oil wells up
    float pull = mix(0.3, 4.5, mat_tension) * mix(0.7, 1.5, mat_visc);           // thick oil holds together, thin oil tears into threads
    float more = clamp(1.6 * ((mat_amount * 2.0 - 1.0) * 0.85 - ctl(8.0 + tile).r), -0.9, 0.9);    // keeps the amount of oil where Oil Amount wants it
    oil += dt * (pull * oil + (pull + 0.8) * more) * (1.0 - oil * oil) + min(dt * (1.2 + 1.3 * pull), 0.2) * lap.b;
    oil += (oilSource(wp, TIME * mat_speed) - oil) * (1.0 - exp(-dt * mix(0.4, 0.9, mat_tension)));
    glow = clamp(glow * exp(-dtr * 2.6), 0.0, 2.0);
    vec4 R = vec4(w, psi, clamp(oil, -1.3, 1.3), glow);
    return dot(abs(R), vec4(1.0)) < 200.0 ? R : vec4(0.0);                                   // a broken number must not stay in the memory
}
vec4 stateUpdate() {
    vec2 px = floor(gl_FragCoord.xy);
    return px.y > ON - 0.5 ? controlUpdate(px.x) : fluidUpdate(px);
}

void oilPalette(float k, float film, out vec3 oilC, out vec3 hotC, out vec3 deepC) {     // k: 0 edge .. 1 middle of the oil
    float h = mat_hue;
    if (mat_palette == 0) { oilC = hsv(mix(0.035, 0.095, k) + h, 0.96, mix(0.45, 1.0, k)); hotC = hsv(0.115 + h, 0.62, 1.0); deepC = hsv(0.99 + h, 0.95, 0.10); }            // Amber
    else if (mat_palette == 1) { oilC = hsv(mix(0.60, 0.47, k) + h, 0.92, mix(0.5, 0.9, k)); hotC = hsv(0.13 + h, 0.6, 1.0); deepC = hsv(0.76 + h, 0.95, 0.16); }           // Petrol
    else if (mat_palette == 2) { oilC = hsv(fract(film + h), 0.8, 0.9); hotC = vec3(1.0, 0.95, 0.85); deepC = hsv(0.70 + h, 0.9, 0.07); }                                   // Oil Film
    else if (mat_palette == 3) { oilC = h > 0.001 ? hsv(h, 0.75, mix(0.6, 1.0, k)) : vec3(0.92, 0.95, 1.0) * mix(0.55, 0.9, k); hotC = vec3(1.0); deepC = vec3(0.0); }      // Ink
    else if (mat_palette == 4) { oilC = hsv(mix(0.94, 0.02, k) + h, 0.98, mix(0.4, 1.0, k)); hotC = hsv(0.09 + h, 0.7, 1.0); deepC = hsv(0.80 + h, 0.95, 0.12); }           // Magma
    else { oilC = mat_tint.rgb * mix(0.5, 1.0, k); hotC = mix(mat_tint.rgb, vec3(1.0), 0.6); deepC = mat_tint2.rgb; }                                                       // Tint A/B
}

vec4 oilColor(vec3 dir) {
    vec3 d = dir;
    float tile = 0.0;
    if (mat_duo_role == 2) {
        if (mat_duo_mode == 1) { vec3 a = duoAxis(); d = dir - 2.0 * dot(dir, a) * a; }       // mirror
        else if (mat_duo_mode != 3) tile = 1.0;
    }
    vec3 t1, t2;
    tangents(d, t1, t2);
    float e = 0.05;
    vec4 F, e1, e2, e3, e4;
    vec2 g;                                                                                  // slope of the oil's surface
    if (hasState()) {
        F = fieldAt(d, tile);
        e1 = fieldAt(normalize(d + e * t1), tile); e2 = fieldAt(normalize(d - e * t1), tile);
        e3 = fieldAt(normalize(d + e * t2), tile); e4 = fieldAt(normalize(d - e * t2), tile);
        g = vec2(e1.b - e2.b, e3.b - e4.b);
        if (mat_duo_role == 3 && duoShared()) {                                              // body in the middle: the side to A shows A's near side, the side to B shows B's
            vec3 ax = duoAxis();
            float x = dot(dir, ax), k = smoothstep(-0.3, 0.3, x);
            vec3 m = dir - 2.0 * x * ax;
            F = mix(fieldAt(m, 0.0), fieldAt(m, 1.0), k);
            tangents(m, t1, t2);
            e1 = mix(fieldAt(normalize(m + e * t1), 0.0), fieldAt(normalize(m + e * t1), 1.0), k); e2 = mix(fieldAt(normalize(m - e * t1), 0.0), fieldAt(normalize(m - e * t1), 1.0), k);
            e3 = mix(fieldAt(normalize(m + e * t2), 0.0), fieldAt(normalize(m + e * t2), 1.0), k); e4 = mix(fieldAt(normalize(m - e * t2), 0.0), fieldAt(normalize(m - e * t2), 1.0), k);
            g = vec2(e1.b - e2.b, e3.b - e4.b);
            t1 -= 2.0 * dot(t1, ax) * ax; t2 -= 2.0 * dot(t2, ax) * ax;
        }
        F = 0.4 * F + 0.15 * (e1 + e2 + e3 + e4);                                            // one LED sees a small patch, so fine threads do not flicker
    } else {                                                                                 // no memory (some hosts): bent noise, pushed by the bass
        vec3 p = (duoShared() ? duoCenter(mat_duo_role) : vec3(0.0)) + d;
        float t = TIME * mat_speed, bass = smoothstep(0.08, 0.9, bassNow());
        vec3 bend = (0.45 + 0.35 * bass * mat_turb) * vec3(gnoise(p * 1.9 + 0.2 * t), gnoise(p * 1.9 + 5.0 - 0.17 * t), gnoise(p * 1.9 + 11.0 + 0.13 * t));
        float o = oilSource(p + bend, t);
        F = vec4(0.0, bend.x * 0.5, o, 0.5 * mat_kick_light * bass);
        g = vec2(oilSource(p + bend + e * t1, t) - oilSource(p + bend - e * t1, t), oilSource(p + bend + e * t2, t) - oilSource(p + bend - e * t2, t));
    }
    float in_ = smoothstep(-0.30, 0.35, F.b);                                                // 1 = oil
    float k = smoothstep(-0.1, 1.05, F.b);
    float edge = clamp(length(g) * 0.9, 0.0, 1.0);

    // the drops bulge: a light from above glints on their upper edge
    vec3 nrm = normalize(d - (t1 * g.x + t2 * g.y) * 0.9);
    vec3 L = normalize(vec3(0.35, -0.25, 0.9));
    vec3 V = d;
    float glint = pow(max(dot(nrm, normalize(L + V)), 0.0), 14.0) * smoothstep(0.1, 0.6, edge) * (0.2 + 0.8 * in_);

    vec3 oilC, hotC, deepC;
    oilPalette(k, 0.55 * F.b + 0.35 * F.g + 0.25 * d.z + 0.02 * TIME, oilC, hotC, deepC);
    float shade = 0.62 + 0.38 * dot(nrm, L);                                                 // round body
    vec3 col = deepC * mat_deep * 2.0 * (1.0 - in_) + oilC * in_ * shade;
    col += oilC * mat_rim * 0.8 * edge * in_;
    col += hotC * mat_gloss * glint * 1.3;
    float hot = F.a;                                                                         // light of the kicks, carried along by the flow
    col += mix(oilC, hotC, 0.7 * clamp(hot, 0.0, 1.0) * in_) * hot * (0.22 + 0.78 * in_);
    col = 1.0 - exp(-col * 1.7 * mat_bright);                                                // soft limit
    return vec4(col, 1.0);
}
'''


def make(mapping):
    src = duo.strip(open(os.path.join(ROOT, 'shaders/noise/isf/Droid_Noise_%s.fs' % mapping), encoding='utf-8').read())      # tools/build.py puts the Duo Modes in again
    m = HEADER_RE.search(src)
    head, body = json.loads(m.group(1)), src[m.end():]
    head['DESCRIPTION'] = DESC.format(map={'Equirect': 'equirect mapping, north pole = hanging point',
                                            'Atlas': 'LED atlas, 6 x 5 tiles',
                                            'Matrix': 'LED matrix, 30 droidmatrix fixtures'}[mapping])
    keep = [i for i in head['INPUTS'] if i['LABEL'].split(' ')[0] in KEEP_GROUPS and i['NAME'] not in DROP]
    k = next(n for n, i in enumerate(keep) if i['NAME'] == 'mat_host_beat')
    keep.insert(k + 1, f('mat_kick_age', 'Beat Kick Age', 0.0, 10.0, 10.0))
    k = max(n for n, i in enumerate(keep) if i['LABEL'].split(' ')[0] in ('Audio', 'Beat')) + 1
    # new Audio controls next to the shared ones
    a_new = [i for i in EFFECT_INPUTS if i['LABEL'].startswith('Audio ')]
    rest = [i for i in EFFECT_INPUTS if i not in a_new]
    head['INPUTS'] = rest[:7] + keep[:k] + a_new + rest[7:] + keep[k:]
    head['PASSES'] = PASSES
    a = body.index('// ---------- the noise ----------')
    s = body.index('vec4 noiseColor(vec3 dir) {')
    e = body.index('\n}\n', s) + 3
    body = body[:a] + EFFECT + body[e:]
    body = body.replace('return noiseColor(dir);', 'return oilColor(dir);')
    sig = 'vec4 materialColorForPixel(vec2 texCoord) {\n'
    assert body.count(sig) == 1 and 'noiseColor' not in body, mapping
    body = body.replace(sig, sig + '    if (PASSINDEX == 0) return stateUpdate();                 // pass 0: one step of the fluid simulation\n')
    out = os.path.join(ROOT, 'shaders/oil/isf/Droid_Oil_%s.fs' % mapping)
    os.makedirs(os.path.dirname(out), exist_ok=True)
    with open(out, 'w', encoding='utf-8') as fh:
        fh.write('/*' + json.dumps(head, indent=4, ensure_ascii=False) + '*/' + body)


if __name__ == '__main__':
    for mp in ('Equirect', 'Atlas', 'Matrix'):
        make(mp)
    with open(os.path.join(ROOT, 'shaders/oil/shader.json'), 'w', encoding='utf-8') as fh:
        json.dump({'name': 'Oil',
                   'summary': 'Real fluid dynamics: oil drifts, curls and pulls into drops in a dark liquid, from thin like petrol to thick like honey · every kick shoots jets in that roll up into turbulence, the bass stirs',
                   'created': '2026-12-23', 'order': 49}, fh, indent=2, ensure_ascii=False)
        fh.write('\n')
    print('ok')
