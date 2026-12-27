#!/usr/bin/env python3
"""Equalizer: four ways to see the frequencies. Generates shaders/equalizer/isf/*.fs; change the shader here, not in the .fs files.
Run from the repository root:  python3 tools/make_equalizer.py && python3 tools/build.py

It shares its frame with tools/make_lubdub.py: the memory of hits, loudness and drops, and the palettes.
"""
import make_lubdub as L
from make_lubdub import f, l

GLSL = r'''
// ---------- Equalizer ----------
const float GRID = 8.0; 
const float PANELS = 30.0;
// The memory below the usual rows. 32 columns = 32 bands, bass to treble
//   rows 3 .. 258   how loud each band was, against its own loudest: a ring of HN rows, HRATE a second
//   rows R0 + 7 t   ball t (0 = A or a single one, 1 = B): 0..4 the band's whirl: size, angle, speed of the size (each row trails the one before it)
//                   5: the angle it turns to, seconds since it turned, glow, peak hold    6: how far its rings have run
//   row R0 + 14     x = 0: views shown so far, seconds since the change
const float HN = 256.0, R0 = 259.0, NB = 32.0;
float hush() {                                               // a breakdown: the kick stays away and the music plays on
    float w = mem(8.0, 0.0).x;
    return smoothstep(2.4, 4.5, w) * (1.0 - smoothstep(50.0, 59.0, w)) * step(0.5, mem(1.0, 0.0).y) * step(0.03, loudness());
}
float bandX(float b) { return clamp(mix(mat_low, mat_high, b / (NB - 1.0)), 0.0, 1.0); }
float lvlNow(float b) {                                      // quiet bands count as much as loud ones: each is measured against its own peak
    float x = bandX(b) * 31.0, i = floor(x);
    vec3 v = mix(mem(i, 2.0).xyz, mem(min(i + 1.0, 31.0), 2.0).xyz, x - i);
    float pk = max(v.z, 0.05);
    return clamp(0.42 * v.x / pk + 1.25 * max(v.x - v.y, 0.0) / pk, 0.0, 1.15) * smoothstep(0.03, 0.09, v.z);
}
float histRow(float b, float k) { return mem(b, 3.0 + mod(k, HN)).x; }
float lvlAgo(float b, float s) {                             // level of band b (may lie between two), s seconds ago
    b = clamp(b, 0.0, NB - 1.0);
    float h = mem(7.0, 0.0).z - 1.0 - clamp(s * HRATE, 0.0, HN - 3.0), k = floor(h), b0 = floor(b), b1 = min(b0 + 1.0, NB - 1.0), u = b - b0;
    return mix(mix(histRow(b0, k), histRow(b1, k), u), mix(histRow(b0, k + 1.0), histRow(b1, k + 1.0), u), h - k);
}
float earOf(float b, float t) {                              // Duo Modes: which band ball t hears in the place of band b
    if (mat_duo_role > 0 && mat_duo_mode == 5) return t < 0.5 ? b * 0.35 : 20.0 + b * 0.35;
    return b;
}
float beatSec() { return 60.0 / clamp(mat_bpm, 40.0, 240.0); }                                // the past is kept in real seconds, the beats follow the BPM
float lateOf(float t) { return mat_duo_role > 0 && mat_duo_mode == 2 && t > 0.5 ? min(mat_duo_echo * beatSec(), 3.0) : 0.0; }
float hearOf(float t) { return mat_duo_role > 0 && (mat_duo_mode == 4 || mat_duo_mode == 6) ? duoHear(t < 0.5 ? 1 : 2) : 1.0; }
bool twoMaps() { return mat_duo_role > 0 && mat_duo_mode != 1 && mat_duo_mode != 3; }
float myTile() { return mat_duo_role == 2 && twoMaps() ? 1.0 : 0.0; }

vec4 whirl(float b, float row) {
    float t = floor(row / 7.0), k = row - 7.0 * t, dt = clamp(TIMEDELTA, 0.0, 0.05);
    if (b > NB - 0.5 || (t > 0.5 && !twoMaps()) || !hasMem()) return vec4(0.0);
    float o = R0 + 7.0 * t;
    vec4 S = mem(b, R0 + row), T = mem(b, o + 5.0), D = mem(2.0, 0.0);
    float drop = D.w > 0.5 ? exp(-max(D.z - 0.5, 0.0) * 2.5) * mat_burst : 0.0, hu = hush();
    float lv = lateOf(t) > 0.0 ? lvlAgo(b, lateOf(t)) : lvlNow(earOf(b, t));
    lv = lv * hearOf(t) + 0.9 * min(drop, 1.2);
    bool turn = (T.y > 0.17 && lv > T.w + 0.16 && lv > 0.42) || (newDrop() && T.y > 0.05);
    bool wrap = T.x > 40.0;                                  // all rows of a band step back together
    if (k < 0.5) {
        float v = S.z + ((lv - S.x) * 260.0 - 21.0 * S.z) * dt;              // it swells like a spring
        float a = S.y + (T.x - S.y) * (1.0 - exp(-dt * 11.0));
        return vec4(clamp(S.x + v * dt, 0.0, 1.8), wrap ? a - 32.0 : a, clamp(v, -30.0, 30.0), 1.0);
    }
    if (k < 4.5) {                                           // the inner rings trail behind the outer ones: that twists the whirl
        vec4 Q = mem(b, R0 + row - 1.0);
        float a = S.y + (Q.y - S.y) * (1.0 - exp(-dt * 9.0 / max(mat_lag, 0.05)));
        return vec4(S.x + (Q.x - S.x) * (1.0 - exp(-dt * 16.0)), wrap ? a - 32.0 : a, 0.0, 1.0);
    }
    if (k < 5.5) {
        float want = T.x + dt * 0.9 * hu * (0.4 + b / NB);   // in a breakdown they drift, the next hit brings them back in line
        if (turn) want = floor(want + 0.5) + 1.0;
        return vec4(wrap ? want - 32.0 : want, turn ? 0.0 : min(T.y + dt, 60.0), turn ? 1.0 : T.z * exp(-dt * 6.0), mix(T.w, lv, 1.0 - exp(-dt * (lv > T.w ? 5.0 : 9.0))));
    }
    return vec4(mod(S.x + dt * mat_run * (0.25 + 1.6 * lv), 64.0), max(lv, S.y - dt * 0.45), 0.0, 1.0);
}
vec4 stateUpdate() {
    vec2 px = floor(gl_FragCoord.xy);
    if (px.y < 2.5) return memUpdate(px.x, px.y);
    if (px.y < R0 - 0.5) {
        float dt = clamp(TIMEDELTA, 0.0, 0.1), h0 = floor(mem(7.0, 0.0).z), h1_ = floor(mem(7.0, 0.0).z + dt * HRATE), back = mod(h1_ - (px.y - 3.0), HN);
        return back < h1_ - h0 - 0.5 ? vec4(lvlNow(px.x), 0.0, 0.0, 1.0) : memPx(px);
    }
    if (px.y < R0 + 13.5) return whirl(px.x, px.y - R0);
    if (px.x > 0.5 || !hasMem()) return vec4(0.0);
    vec4 V = mem(0.0, R0 + 14.0);
    if (newDrop() || (V.y > 48.0 && heavyKick())) return vec4(mod(V.x + 1.0, 600.0), 0.0, 0.0, 1.0);
    return vec4(V.x, min(V.y + clamp(TIMEDELTA, 0.0, 0.1), 600.0), 0.0, 1.0);
}

// ---- the views. q = the place on the ball, seen from the axis: bass sits at q.z = 1, treble at -1 ----
float level(float b) { return gMem ? lvlAgo(earOf(b, myTile()), lateOf(myTile())) * hearOf(myTile()) : clamp(fftAt(bandX(b)), 0.0, 1.0); }
float levelAgo(float b, float s) { return gMem ? lvlAgo(earOf(b, myTile()), s + lateOf(myTile())) * hearOf(myTile()) : clamp(fftAt(bandX(b)), 0.0, 1.0) * (0.6 + 0.4 * cos(s * 12.0)); }
vec3 tone(float x) { return pal(x * 0.83 + 0.012 * gPh.x * mat_flow); }                        // bass .. treble = once along the rainbow

// Sunflower: the bands sit like the seeds of a sunflower. Each is a whirl of nested squares, the louder ones push the others aside
vec3 sunflower(vec3 q, float grow) {
    float tile = myTile(), best = -9.0, bi = 0.0, bf = 0.0; vec2 bp = vec2(0.0);
    float gold = 2.39996 + 0.050 * mat_wind * sin(0.21 * gPh.x) + 0.02 * mat_wind * sin(0.083 * gPh.x + 1.0);      // the arms wind and unwind
    for (int i = 0; i < 32; i++) {
        float b = float(i), x = b / (NB - 1.0), z = 1.0 - 2.0 * (b + 0.5) / NB;
        if (abs(acos(clamp(q.z, -1.0, 1.0)) - acos(z)) > 1.0) continue;
        float a = b * gold, r = sqrt(1.0 - z * z);
        vec3 c = vec3(r * cos(a), r * sin(a), z);
        float dd = dot(q, c);
        if (dd < 0.45) continue;
        vec3 e1 = vec3(-sin(a), cos(a), 0.0), e2 = cross(c, e1);
        vec4 W = gMem ? mem(b, R0 + 7.0 * tile) : vec4(level(b), floor(beatNow()) + smoothstep(0.0, 0.4, fract(beatNow())), 0.0, 1.0);
        float big = mix(0.78, 0.46, sqrt(x)) * mat_size, s = (0.15 + big * W.x) * grow, an = W.y * PI * 0.5;
        vec2 p = vec2(dot(q, e1), dot(q, e2)) / dd, pr = vec2(cos(an) * p.x - sin(an) * p.y, sin(an) * p.x + cos(an) * p.y);
        float rr = mix(length(pr), max(abs(pr.x), abs(pr.y)), 0.85), in_ = s - rr;
        if (in_ > best) { best = in_; bi = b; bp = p; bf = big; }
    }
    vec3 col = vec3(0.0);
    if (best < -0.12) return col;
    float x = bi / (NB - 1.0), o = R0 + 7.0 * tile, step_ = 0.20, lag = 0.0, was = best;
    if (gMem) {                                              // how deep in the whirl is this place? walk inwards, ring by ring
        for (int j = 1; j <= 8; j++) {
            float u = float(j) * 0.5, k = floor(u);
            vec4 W = mix(mem(bi, o + min(k, 4.0)), mem(bi, o + min(k + 1.0, 4.0)), u - k);
            float an = W.y * PI * 0.5; vec2 pr = vec2(cos(an) * bp.x - sin(an) * bp.y, sin(an) * bp.x + cos(an) * bp.y);
            float in_ = (0.15 + bf * W.x) * grow - mix(length(pr), max(abs(pr.x), abs(pr.y)), 0.85) - step_ * u;
            if (in_ < 0.0) { lag = u - 0.5 * in_ / min(in_ - was, -1e-4); break; }
            was = in_; lag = u;
        }
    } else lag = max(best, 0.0) / step_;
    vec4 T = gMem ? mem(bi, o + 5.0) : vec4(0.0), R = gMem ? mem(bi, o + 6.0) : vec4(TIME, 0.0, 0.0, 0.0);
    float lv = gMem ? mem(bi, o).x : level(bi);
    float ring = 0.5 + 0.5 * cos(PI * (lag - 2.0 * R.x)), body = smoothstep(-0.05, 0.03, best);
    ring = smoothstep(0.22, 0.78, ring);
    vec3 c1 = tone(x + 0.05 * lag), c2 = tone(x + 0.30);
    col += body * (c1 * ring * (0.30 + 0.95 * lv) + c2 * (1.0 - ring) * 0.10 * lv);
    col += (c1 * 0.8 + vec3(0.35)) * bell(best - 0.03, 0.055) * (0.05 + 0.30 * lv + 1.1 * T.z);
    return col;
}

// Spiral: all frequencies on one ribbon, wound from the bass pole to the treble pole. Every turn holds the last bar, written by a needle that goes round once a bar
vec3 spiral(vec3 q, float grow) {
    float th = acos(clamp(q.z, -1.0, 1.0)), az = atan(q.y, q.x) / TAU, bt = beatNow() / 4.0, turns = floor(mat_turns + 0.5), sp = PI / turns;
    float spin = az - bt * 0.25 * mat_wind;                  // the ribbon screws along, the frequencies stay where they are
    vec3 col = vec3(0.0);
    float u = th / sp - spin, n0 = floor(u + 0.5);
    for (int j = -1; j <= 1; j++) {
        float n = n0 + float(j), mid = (n + spin) * sp;      // the middle of this turn, at this azimuth
        if (mid < -0.3 * sp || mid > PI + 0.3 * sp) continue;
        float x = clamp(mid / PI, 0.0, 1.0), ago = fract(bt - az), sec = ago * 4.0 * beatSec();
        float lv = levelAgo(x * (NB - 1.0), sec) * grow, fresh_ = exp(-ago * 2.2);
        float w = sp * min(0.07 + 0.62 * lv * mat_size, 0.40), e = abs(th - mid), in_ = smoothstep(w + 0.035, w - 0.035, e);
        vec3 c = tone(x);
        float core = 0.5 + 0.5 * cos(TAU * (e / 0.24 - 0.6 * bt * mat_run * 4.0));                 // where it is wide, light runs out from its middle
        col = max(col, in_ * c * (0.14 + (0.35 + 1.0 * fresh_) * lv) * mix(1.0, 0.45 + 0.75 * core, smoothstep(0.10, 0.22, w)));
        col += (c + vec3(0.5)) * bell(e - w, 0.05) * lv * (0.06 + 0.55 * fresh_ * fresh_);
    }
    float needle = fract(bt - az); needle = min(needle, 1.0 - needle) * TAU * sin(th);
    return col + vec3(1.0) * bell(needle, 0.05) * (0.07 + 0.25 * gKick);
}

// Ridges: the spectrum as a mountain line, bass in front, treble behind. A new line is born at one pole all the time and rolls over the ball
vec3 ridges(vec3 q, float grow) {
    float th = acos(clamp(q.z, -1.0, 1.0)), az = abs(wrapA(atan(q.y, q.x) - 0.05 * gPh.x * mat_wind)) / PI;
    // one line is born on every beat (or every second or half one), so a steady groove becomes a steady mountain range
    float sp = PI / floor(mat_lines + 0.5), per = mat_run < 0.75 ? 2.0 : (mat_run < 1.75 ? 1.0 : 0.5), bt = beatNow() / per - 0.12, fr = fract(bt);
    float b = az * (NB - 1.0), j0 = floor(th / sp - fr);
    vec3 col = vec3(0.0);
    for (int j = 6; j >= 0; j--) {                           // from the nearest line to the ones behind it
        float base = (j0 + float(j) + fr) * sp, sec = (base / sp - 0.12) * per * beatSec();
        if (base < 0.0 || base < th - 0.10 || base > PI + 1.0) continue;
        float l0 = levelAgo(b - 3.0, sec), l1 = levelAgo(b - 1.4, sec), l2 = levelAgo(b, sec), l3 = levelAgo(b + 1.4, sec), l4 = levelAgo(b + 3.0, sec);
        float lv = 0.12 * (l0 + l4) + 0.24 * (l1 + l3) + 0.28 * l2, slope = (0.5 * (l4 - l0) + (l3 - l1)) / 5.8;
        float up = lv * 0.62 * mat_size * grow * smoothstep(0.0, 0.5, base) * (1.0 - 0.35 * base / PI), top = base - up;
        if (th < top - 0.10) continue;
        float age = base / PI, steep = slope * 0.62 * mat_size * (NB - 1.0) / PI / max(sin(th), 0.25), e = (th - top) / sqrt(1.0 + steep * steep), line = bell(e, 0.066), under = step(0.0, e) * exp(-(th - top) / 0.22);
        vec3 c = tone(az * 0.9 + 0.12 * age);
        float a = clamp(smoothstep(-0.05, 0.03, e), 0.0, 1.0);
        vec3 here = c * (line * (0.22 + 1.25 * lv) + under * 0.30 * lv) + vec3(1.0) * line * lv * lv * 0.45 * exp(-age * 2.0);
        return col + here * (1.0 - 0.45 * age);              // it hides what lies behind it
    }
    return col;
}

// Meter: every panel is one band and fills up
vec3 meter(vec3 d, float grow) {
    float best = -2.0, r = 0.0; mat3 Q = eqPanel(0);
    for (int i = 0; i < 30; i++) {
        mat3 Pi = eqPanel(i);
        float dd = dot(d, normalize(Pi[0] + 0.5 * Pi[1] + 0.5 * Pi[2]));
        if (dd > best) { best = dd; Q = Pi; r = bandRank(i); }
    }
    vec3 cn = Q[0] + 0.5 * Q[1] + 0.5 * Q[2], x = d * (dot(cn, cn) / dot(d, cn)) - Q[0];
    float g11 = dot(Q[1], Q[1]), g12 = dot(Q[1], Q[2]), g22 = dot(Q[2], Q[2]), b1 = dot(x, Q[1]), b2 = dot(x, Q[2]), det = g11 * g22 - g12 * g12;
    vec2 pv = vec2(g22 * b1 - g12 * b2, g11 * b2 - g12 * b1) / det;                             // 0..1 across the panel
    float h, m = 0.5 / GRID;
    if (mat_fill == 0) {                                     // up, row by row
        bool alongU = abs(Q[1].z) >= abs(Q[2].z);
        float a = alongU ? pv.x : pv.y;
        if ((alongU ? Q[1].z : Q[2].z) < 0.0) a = 1.0 - a;
        h = (a - m) / (1.0 - 2.0 * m);
    } else if (mat_fill == 2) {                              // up like water
        float a = m, c = 1.0 - m, z0 = Q[0].z + a * Q[1].z + a * Q[2].z, z1 = Q[0].z + c * Q[1].z + a * Q[2].z, z2 = Q[0].z + a * Q[1].z + c * Q[2].z, z3 = Q[0].z + c * Q[1].z + c * Q[2].z;
        float zl = min(min(z0, z1), min(z2, z3)), zh = max(max(z0, z1), max(z2, z3));
        h = ((Q[0] + x).z - zl) / max(zh - zl, 1e-3);
    } else h = max(abs(pv.x - 0.5), abs(pv.y - 0.5)) * 2.0 / (1.0 - 2.0 * m);                   // out from the centre
    h = clamp(h, 0.0, 1.0);
    float fx = (r + 0.5) / PANELS, b = fx * (NB - 1.0), lv = level(b) * grow, pk = lv;
    for (int k = 1; k < 12; k++) { float s = float(k) * 0.1; pk = max(pk, levelAgo(b, s) * grow - 0.6 * s * s); }                      // peak hold, falls like a ball
    vec3 c = tone(fx);
    float lit = smoothstep(h - 0.05, h + 0.05, lv), e = min(min(pv.x, 1.0 - pv.x), min(pv.y, 1.0 - pv.y));
    return c * lit * (0.45 + 0.65 * h) * (1.0 + 0.5 * gKick) + c * 0.035 + c * 0.05 * smoothstep(0.1, 0.05, e) + mix(c, vec3(1.0), 0.4) * bell(h - pk, 0.08) * step(0.05, pk) * 0.45 * mat_peak;
}

vec3 vis(vec3 d) {
    float n = floor(TIME / 32.0), age = TIME - n * 32.0;
    if (gMem) { vec4 V = mem(0.0, R0 + 14.0); n = V.x; age = V.y; }
    int view = mat_view;
    if (view == 0) view = 1 + int(mod(n, 3.0) + 0.5); else age = 9.0;
    float grow = 1.0 - exp(-age * 6.0) * cos(age * 11.0);    // a new view springs up
    // the axis from bass to treble. Two balls: the bass of both sits where they face each other
    bool two = duoShared();
    float w = 0.13 * gPh.x, sg = two && mat_duo_role == 2 ? -1.0 : 1.0;
    vec3 ax = two ? duoAxis() * sg : vec3(0.0, 0.0, -1.0), t1, t2;
    tangents(ax, t1, t2);
    ax = normalize(ax + mat_roam * (two ? 0.35 : 0.75) * (t1 * cos(w) + t2 * sin(w) * sg));
    if (view == 4) return meter(d, 1.0);
    tangents(two ? duoAxis() : vec3(0.0, 0.0, 1.0), t1, t2);
    t1 = normalize(t1 - ax * dot(t1, ax)); t2 = cross(ax, t1);
    float turn = 0.045 * gPh.x * mat_spin;
    vec3 q = rotZ(vec3(dot(d, t1), dot(d, t2), dot(d, ax)), -turn);
    if (view == 1) return sunflower(q, grow);
    if (view == 2) return spiral(q, grow);
    return ridges(q, grow);
}
'''

LOOKS = [dict(i, DEFAULT=1) if i['NAME'] == 'mat_palette' else i for i in L.LOOK_IN]
EQ = dict(
    name='Equalizer', hist=271, hidden=[f('mat_bpm', 'Beat BPM', 40.0, 240.0, 120.0)], look=L.PLAIN, without=('mat_chunk', 'mat_dot', 'mat_palette'), tables=['eqPanel', 'bandRank'],
    desc='Four ways to see the frequencies. Sunflower: 32 bands sit like the seeds of a sunflower whose arms wind and unwind; each is a whirl of nested squares that swells '
         'with its band, pushes its neighbours aside and turns a quarter on every hit, the inner rings trailing behind. Spiral: all frequencies on one ribbon from the bass pole to the '
         'treble pole; a needle writes the last bar into it, so a steady beat becomes a standing figure. Ridges: the spectrum as mountain lines that roll over the ball. '
         'Meter: every panel is one band and fills up. Every band is measured against its own loudest, so quiet ones move as much as loud ones. In Shared Space the bass of both '
         'balls sits where they face each other.',
    inputs=[l('mat_view', 'View Style', ['Change on Drop', 'Sunflower', 'Spiral', 'Ridges', 'Meter'], 0),
            f('mat_size', 'View Size', 0.4, 1.8, 1.0), f('mat_wind', 'View Winding', 0.0, 3.0, 1.0), f('mat_spin', 'View Spin', -3.0, 3.0, 1.0),
            f('mat_run', 'View Flow Speed', 0.0, 3.0, 1.0), f('mat_roam', 'View Axis Sway', 0.0, 1.5, 0.6), f('mat_peak', 'Meter Peak Hold', 0.0, 2.0, 1.0),
            f('mat_lag', 'Sunflower Twist', 0.0, 3.0, 1.0), f('mat_turns', 'Spiral Turns', 4.0, 10.0, 7.0), f('mat_lines', 'Ridges Lines', 5.0, 14.0, 9.0),
            l('mat_fill', 'Meter Fill', ['Up, row by row', 'Out from the centre', 'Up, level like water'], 0),
            LOOKS[0], f('mat_flow', 'Color Drift', 0.0, 4.0, 1.0),
            f('mat_low', 'Audio Lowest Band', 0.0, 0.5, 0.0), f('mat_high', 'Audio Highest Band', 0.5, 1.0, 1.0), f('mat_burst', 'Audio Drop Burst', 0.0, 1.5, 1.0)])

HELP = '''view: Which view you see. Change on Drop goes through Sunflower, Spiral and Ridges, one step whenever the music drops. Meter is the classic equalizer: one band per panel.
size: How far a loud band swells.
wind: Sunflower: how much the arms wind and unwind. Spiral: how fast the ribbon screws along. Ridges: how fast the mountains turn round the ball. > not for Meter
spin: Turns the whole picture. Left of the middle = the other way round. > not for Meter
run: How fast the rings run. Ridges: a new line every second beat, every beat or twice a beat. > not for Meter
roam: How far the axis from bass to treble leans and wanders. 0 = the bass stays at the bottom. > not for Meter
peak: Light where a band had its last peak. > Style = Meter
lag: How far the inner rings trail behind when a band turns. > Style = Sunflower
turns: How often the ribbon goes round the ball. > Style = Spiral
lines: How many mountain lines there are. > Style = Ridges
fill: How the panels fill up. > Style = Meter
flow: How fast the colours move along the bands.
low: The deepest tone shown.
high: The highest tone shown.
burst: When the music drops, all bands swell at once.
'''

if __name__ == '__main__':
    L.publish('equalizer', dict(EQ, glsl=GLSL), 'See the frequencies four ways: a sunflower of whirls, one long spiral, rolling mountain lines, or meters on the panels · every band '
              'moves, from bass to treble · a new view on every drop', HELP)
