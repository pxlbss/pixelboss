#!/usr/bin/env python3
"""Harmonograph: a thread of light woven round the ball. Generates shaders/harmonograph/isf/*.fs; change the shader here, not in the .fs files.
Run from the repository root:  python3 tools/make_harmonograph.py && python3 tools/build.py

It stands on the frame of tools/make_lubdub.py. The state pass keeps two real pendulums, the thread as a row
of points, and the afterglow as a map of the sphere.
"""
import make_lubdub as L
from make_lubdub import f, l

GLSL = r'''
// ---------- Harmonograph ----------
// The memory below the usual rows, for ball t (0 = A or a single one, 1 = B):
//   row 3 + 2t  x = 0  the pendulums: how far they swing (radians), its speed, how far the other one leans, its speed
//               x = 1  the figure: turns of the one, turns of the other pendulum, seconds since it changed, figures so far
//               x = 2  how far the pens have come (rounds of the thread), slow turning, the hum of the thread, the bar of the last change
//   row 4 + 2t  x = 0..191: the thread: 192 points (unit vectors), brightness
// and the map of the sphere: the afterglow, r g b
const float NT = 191.0;
vec4 st(float x, float t) { return mem(x, 3.0 + 2.0 * t); }
float beatBase() { return mat_duo_host_beat >= 0.0 ? mat_duo_host_beat : TIME * 2.0; }
float hush() {                                               // the kick stays away and the music plays on: a breakdown, 0..1
    float w = mem(8.0, 0.0).x;
    return smoothstep(2.4, 4.5, w) * (1.0 - smoothstep(50.0, 59.0, w)) * step(0.5, mem(1.0, 0.0).y) * step(0.03, loudness());
}
// the figures are musical intervals: the one pendulum swings x times while the other swings y times
vec2 figureOf(float k) {
    if (k < 0.5) return vec2(1.0, 2.0);                      // octave
    if (k < 1.5) return vec2(5.0, 8.0);                      // semitone (or its other half): rough, dense
    if (k < 2.5) return vec2(4.0, 7.0);                      // whole tone, seventh
    if (k < 3.5) return vec2(3.0, 5.0);                      // minor third, major sixth
    if (k < 4.5) return vec2(4.0, 5.0);                      // major third
    if (k < 5.5) return vec2(2.0, 3.0);                      // fifth, fourth
    return vec2(5.0, 7.0);                                   // tritone
}
float noteLv(float p) { vec2 q = vec2((p + 0.5) / 12.0, 0.0); return IMG_NORM_PIXEL(mat_notes, vec2(q.x, 1.5 / 8.0)).r + 0.6 * IMG_NORM_PIXEL(mat_notes, vec2(q.x, 2.5 / 8.0)).r + 0.5 * IMG_NORM_PIXEL(mat_notes, vec2(q.x, 6.5 / 8.0)).r; }
float interval(float n) {                                    // between the two strongest notes, 0..6; without the note analysis: one after the other
    if (abs(IMG_NORM_PIXEL(mat_notes, vec2(0.5 / 12.0, 7.5 / 8.0)).r - 2.0) > 0.01) return mod(n * 5.0 + 3.0, 7.0);
    float a = -1.0, b_ = -1.0, la = 0.05, lb = 0.05;
    for (int i = 0; i < 12; i++) {
        float p = float(i), v = noteLv(p);
        if (v > la) { b_ = a; lb = la; a = p; la = v; } else if (v > lb) { b_ = p; lb = v; }
    }
    if (a < 0.0 || b_ < 0.0) return mod(n * 5.0 + 3.0, 7.0);
    float d = abs(a - b_);
    return min(d, 12.0 - d);
}
vec4 pendulum(float x, float t) {
    vec4 S = st(x, t), E = mem(4.0, 0.0), L3 = mem(3.0, 0.0), D = mem(2.0, 0.0);
    float dt = clamp(TIMEDELTA, 0.0, 0.04), hu = hush();
    if (!hasMem() || st(1.0, t).y < 0.5) return x < 0.5 ? vec4(0.8, 0.0, 0.0, 0.0) : (x < 1.5 ? vec4(2.0, 3.0, 0.0, 1.0 + 3.0 * t) : vec4(0.0));
    float hear = mat_duo_role > 0 && mat_duo_mode > 3 ? (mat_duo_mode == 5 ? 1.0 : duoHear(t < 0.5 ? 1 : 2)) : 1.0;
    if (x < 0.5) {
        float open = mat_swing * mix(0.72 + 0.36 * E.w, 0.24, hu) * (D.w > 0.5 ? 1.0 + 0.25 * exp(-D.z) : 1.0);       // a breakdown: it closes to a single ring
        for (int i = 0; i < 9; i++) {
            vec4 h = hitFor(i, t);
            if (h.z <= 0.05 || !fresh(h.x, t, dt)) continue;
            float way = mod(floor(h.y / 7.31), 2.0) < 0.5 ? 1.0 : -1.0;
            if (i < 5) { S.y += mat_push * 2.6 * h.z * (1.0 - 0.8 * hu); S.w += mat_push * 1.5 * h.z * way * (1.0 - 0.8 * hu); } else S.w -= mat_push * 1.0 * h.z * way;
        }
        S.y += ((open - S.x) * 46.0 - 4.2 * S.y) * dt; S.x += S.y * dt;
        S.w += (-S.z * 30.0 - 2.4 * S.w) * dt; S.z += S.w * dt;
        return vec4(clamp(S.x, 0.03, 1.50), clamp(S.y, -9.0, 9.0), clamp(S.z, -0.9, 0.9), clamp(S.w, -9.0, 9.0));
    }
    float bar = floor(beatBase() / max(float(mat_bars) * 4.0, 1.0));
    if (x < 1.5) {
        bool now_ = (bar != st(2.0, t).w && S.z > 1.0) || (D.w > 0.5 && fresh(D.z, 0.0, dt));                        // a new figure
        if (mat_figures > 0) { vec2 f_ = figureOf(float(mat_figures) - 1.0); return f_ == S.xy ? vec4(S.xy, min(S.z + dt, 600.0), S.w) : vec4(f_, 0.0, S.w); }
        if (!now_ || (bar == st(2.0, t).w && D.z > 0.001)) return vec4(S.xy, min(S.z + dt, 600.0), S.w);
        float k = interval(S.w);
        if (twoShared() && t > 0.5) k = mod(k + 3.0, 7.0);
        vec2 f_ = figureOf(k);
        if (f_ == S.xy) f_ = figureOf(mod(k + 1.0 + mod(S.w, 5.0), 7.0));
        return vec4(f_, 0.0, mod(S.w + 1.0, 600.0));
    }
    if (x < 2.5) {
        float sp = mat_pace * (0.10 + 0.22 * E.w * hear) * (1.0 - 0.6 * hu) + 0.35 * exp(-mem(1.0, 0.0).x * 7.0) * step(0.05, L3.x) * mat_pace * hear;
        return vec4(mod(S.x + dt * sp, 2.0), mod(S.y + dt * mat_turn * (0.10 + 0.30 * E.w + 0.5 * hu), TAU * 20.0), mix(S.z, mat_hum * (L3.y * 0.9 + 0.8 * hu * L3.z + 0.25 * L3.x), clamp(dt * 14.0, 0.0, 1.0)), bar);
    }
    return vec4(0.0);
}
float roundsOf(vec2 F) { return F.x + F.y < 3.5 ? 4.0 : (F.x + F.y < 6.5 ? 3.0 : (F.x + F.y < 8.5 ? 2.0 : 1.0)); }
vec3 threadAt(float u, float t) {                            // u = 0..1 once along the thread
    vec4 P = st(0.0, t), F = st(1.0, t), R = st(2.0, t);
    float dirn = twoShared() && t > 0.5 ? -1.0 : 1.0, N = roundsOf(F.xy), a = TAU * F.x * u * N, c = TAU * F.y * u * N * dirn;
    float hum = 0.10 * R.z * sin(TAU * 34.0 * u) * sin(TIME * 31.0);                                                    // the thread hums like a string
    float b_ = P.x * (1.0 - (N > 1.5 ? 0.62 : 0.0) * mat_nest * (0.5 - 0.5 * cos(TAU * u))) + hum;               // simple figures go round more often, with a smaller swing each time
    vec3 v = vec3(sin(b_), 0.0, cos(b_));
    v = rotZ(v, c + 0.35 * R.y);
    v = rotX(v, PI * 0.5 + 0.55 * P.z);
    v = rotZ(v, a * dirn + R.y);
    return rotX(rotZ(v, 0.31 * R.y), mat_lean * (0.55 * sin(0.23 * R.y) + 0.35 * P.z + 0.9 * clamp(1.0 - P.x * 1.6, 0.0, 1.0) * sin(0.9 * R.y)));                                 // the whole figure sways
}
float litAt(float u, float t) {                              // the pens: the thread glows where they have just been
    vec4 F = st(1.0, t), R = st(2.0, t);
    float n = float(mat_pens), len = (F.x + F.y) * roundsOf(F.xy), back;
    if (twoShared()) back = mod(R.x + 2.0 - (u + t), 2.0 / n);                                                         // round A, then on to B
    else back = mod(R.x - u + 2.0, 1.0 / n);
    float tail = exp(-back * len / max(mat_tail * 1.4, 0.05));
    float drawn = smoothstep(0.0, 0.05, F.z * 0.75 - back * n * 0.6);
    if (mem(2.0, 0.0).w > 0.5 && mem(2.0, 0.0).z < F.z + 0.1) drawn = 1.0;                                              // but the drop flings it open at once          // a new figure is drawn, it does not just appear
    return (mat_line + (1.4 - mat_line * 0.5) * tail) * drawn + 1.6 * exp(-back * len * 11.0);
}
vec3 hueOf(float u, float t) { return pal(0.3 * gPal.w + 0.012 * gPh.x + mat_spread * (0.5 - 0.5 * cos(TAU * u)) + 0.35 * t * (twoShared() ? 1.0 : 0.0)); }
// the light of the thread at d: colour, and how many strands meet here
vec3 threadLight(vec3 d, float t, float w, out float meet) {
    vec3 col = vec3(0.0), a = mem(0.0, 4.0 + 2.0 * t).xyz;
    float la = mem(0.0, 4.0 + 2.0 * t).w, sum = 0.0, sq_ = 0.0, run = 0.0;
    for (int i = 1; i < 192; i++) {
        vec4 Q = mem(float(i), 4.0 + 2.0 * t);
        vec3 b_ = Q.xyz, ba = b_ - a, da = d - a;
        if (dot(da, da) < 0.36) {
            float k = clamp(dot(da, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0), l_ = length(da - ba * k), e = bell(l_, w), g = e + 0.10 * exp(-l_ * 9.0), lit = mix(la, Q.w, k);
            if (e > run) run = e;                            // the brightest place of the strand that passes here
            col = max(col, hueOf((float(i) - 1.0 + k) / NT, t) * g * lit);
            if (e < 0.02 && run > 0.05) { sum += run; sq_ += run * run; run = 0.0; }
        } else if (run > 0.05) { sum += run; sq_ += run * run; run = 0.0; }
        a = b_; la = Q.w;
    }
    if (run > 0.05) { sum += run; sq_ += run * run; }
    meet = max(sum * sum - sq_, 0.0) * 0.5;
    return col;
}
vec4 stateUpdate() {
    vec2 px = floor(gl_FragCoord.xy);
    float dt = clamp(TIMEDELTA, 0.0, 0.04);
    if (px.y > MY + 2.5) {
        float row = px.y - MY - 3.0, t = floor(row / 2.0);
        if (t > 0.5 && !twoMaps()) return vec4(0.0);
        if (mod(row, 2.0) < 0.5) return pendulum(px.x, t);
        float u = px.x / NT;
        return px.x > NT + 0.5 ? vec4(0.0) : vec4(threadAt(u, t), litAt(u, t));
    }
    if (px.y > MY - 0.5) return memUpdate(px.x, px.y - MY);
    vec2 tl = floor(px / ON);
    if (tl.x > 1.5 || tl.y > 0.5 || (tl.x > 0.5 && !twoMaps()) || !hasMem()) return vec4(0.0);
    gPh = mem(5.0, 0.0); gPal = mem(6.0, 0.0);
    vec3 n = octDir(px - tl * ON);
    // the afterglow drifts off the thread like smoke, up and down to the poles and round, and changes its colour on the way
    vec3 ax = vec3(0.0, 0.0, 1.0), drift = (ax - n * n.z) * sign(n.z) * 0.22 + cross(ax, n) * 0.25 + 0.25 * (vec3(vnoise(n * 2.5 + 0.2 * gPh.x), vnoise(n * 2.5 + 7.0), vnoise(n * 2.5 + 13.0 - 0.2 * gPh.x)) - 0.5);
    vec3 old = fieldSharp(normalize(n - drift * mat_smoke * dt), vec2(tl.x, 0.0)).rgb * exp(-dt / max(mat_after, 0.05));
    old = mix(old, old.brg, clamp(dt * 0.35, 0.0, 1.0));
    float meet;
    return vec4(clamp(max(old, threadLight(n, tl.x, 0.050 * mat_thick, meet) * 0.8), 0.0, 3.0), 1.0);
}
vec3 vis(vec3 d) {
    float t = myTile(), meet = 0.0;
    vec3 col = vec3(0.0);
    if (!gMem) {                                             // no memory (some hosts): the plain figure
        float w = 0.075 * mat_thick, b_ = mat_swing * (0.8 + 0.2 * gBass);
        vec3 a = vec3(0.0);
        for (int i = 0; i < 129; i++) {
            float u = float(i) / 128.0;
            vec3 p = rotZ(rotX(rotZ(vec3(sin(b_), 0.0, cos(b_)), TAU * 5.0 * u), PI * 0.5), TAU * 3.0 * u + 0.2 * TIME);
            if (i > 0) { vec3 ba = p - a, da = d - a; float l_ = length(da - ba * clamp(dot(da, ba) / dot(ba, ba), 0.0, 1.0)); col = max(col, pal(mat_spread * (0.5 - 0.5 * cos(TAU * u))) * bell(l_, w) * (0.4 + exp(-mod(TIME * 0.3 - u + 1.0, 0.5) * 8.0))); }
            a = p;
        }
        return col * 1.2;
    }
    vec3 now_ = threadLight(d, t, 0.068 * mat_thick, meet);
    vec3 glow = fieldAt(d, vec2(t, 0.0)).rgb;
    float hot = max(now_.r, max(now_.g, now_.b));
    col = glow * glow * 0.55 * mat_ghost + glow * 0.05 * mat_ghost + now_ * (1.15 + 0.5 * gKick);
    col += vec3(1.0) * smoothstep(1.3, 2.6, hot) * 0.9;                                                                // the pens are white hot
    col += (now_ + 0.35 * vec3(hot)) * min(meet, 1.0) * mat_knots * (0.25 + 1.3 * gTre + 0.9 * gKick);                 // sparks where strands cross
    return col;
}
'''

HARMO = dict(
    name='Harmonograph', field=(96, 1), hist=4, look=L.PLAIN, without=('mat_chunk', 'mat_dot'),
    hidden=[{'NAME': 'mat_notes', 'LABEL': 'Audio Notes', 'TYPE': 'audioFFT', 'MAX': 32}],
    desc='A thread of light woven round the whole ball by two pendulums, as the harmonographs of the 19th century drew the sound of musical intervals: a fifth '
         'swings 3:2, a major third 5:4. This one draws the interval that the music plays (the two strongest notes; without the note analysis of Pixelboss one figure '
         'after the other). Glowing pens race along the thread, the mids make it hum like a string, the crossings spark with the hi-hats, and an afterglow drifts '
         'off like smoke. Every kick pushes the pendulums, so the figure swings open and settles. In a breakdown it closes to a single trembling ring, and the '
         'drop flings it open into a new figure. In Shared Space each ball has its own interval, they turn against each other, and the pens leap from one to the other.',
    inputs=[l('mat_figures', 'Pendulum Figure', ['From the music', '1:2 octave', '5:8', '4:7 seventh', '3:5 sixth', '4:5 third', '2:3 fifth', '5:7 tritone'], 0),
            l('mat_bars', 'Pendulum New Figure Every', ['2 Bars', '4 Bars', '8 Bars', '16 Bars'], 4, [2, 4, 8, 16]),
            f('mat_swing', 'Pendulum Opening', 0.2, 1.4, 1.1), f('mat_nest', 'Pendulum Nested Lines', 0.0, 1.5, 1.0), f('mat_turn', 'Pendulum Turning', 0.0, 3.0, 1.0), f('mat_lean', 'Pendulum Sway', 0.0, 2.0, 1.0),
            l('mat_pens', 'Thread Pens', ['1', '2', '3', '4', '6'], 3, [1, 2, 3, 4, 6]), f('mat_pace', 'Thread Pen Speed', 0.0, 3.0, 1.0), f('mat_tail', 'Thread Pen Tail', 0.1, 4.0, 1.1),
            f('mat_line', 'Thread Glow', 0.0, 1.0, 0.5), f('mat_thick', 'Thread Thickness', 0.6, 2.5, 1.0), f('mat_ghost', 'Afterglow Amount', 0.0, 2.0, 1.0),
            f('mat_after', 'Afterglow Time', 0.1, 4.0, 0.9), f('mat_smoke', 'Afterglow Drift', 0.0, 3.0, 1.0), f('mat_spread', 'Color Spread', 0.0, 1.0, 0.5),
            f('mat_push', 'Audio Kick Push', 0.0, 2.0, 1.0), f('mat_hum', 'Audio Hum', 0.0, 2.0, 0.8), f('mat_knots', 'Audio Crossing Sparks', 0.0, 2.0, 0.8)])

HELP = '''figures: Which figure is woven. From the music = the interval between the two strongest notes.
bars: How often a new figure comes. A drop in the music always brings one. > Figure = From the music
swing: How far the figure opens. Left = a narrow band, right = the whole ball.
nest: Simple figures go round several times, each time with a smaller swing. 0 = one line only.
turn: How fast the figure turns.
lean: How far the whole figure sways.
pens: How many pens race along the thread.
pace: How fast the pens run. Loud music and kicks push them on.
tail: How long the thread shines behind a pen.
line: Light of the whole thread between the pens.
thick: Thickness of the thread.
ghost: Brightness of the afterglow.
after: Seconds until the afterglow is gone.
smoke: How far the afterglow drifts away, like smoke.
spread: How many colours lie along the thread.
push: How hard a kick pushes the pendulums.
hum: The thread trembles like a string with the middle tones.
knots: Sparks where the thread crosses itself, with the hi-hats and kicks.
'''

if __name__ == '__main__':
    L.publish('harmonograph', dict(HARMO, glsl=GLSL), 'A thread of light woven round the whole ball: it draws the musical interval that is playing · kicks swing it open, the thread hums, '
              'pens race along it · with two balls the pens leap across', HELP)
