#!/usr/bin/env python3
"""Ferrofluid: one black body, one magnet, one light. Generates shaders/ferrofluid/isf/*.fs; change the shader here, not in the .fs files.
Run from the repository root:  python3 tools/make_ferrofluid.py && python3 tools/build.py

It shares its frame with tools/make_lubdub.py: the memory of hits, loudness and drops, the palettes and the map of the sphere.
The snap is real (Rosensweig instability): every place on the ball keeps the height a of its spikes, which follows
a' = m a + 2 a^2 - a^3 + spreading. Below m = 0 a smooth surface stays smooth, but spikes that stand only fall below m = -1.
"""
import make_lubdub as L
from make_lubdub import f

GLSL = r'''
// ---------- Ferrofluid ----------
// The map of the sphere: r = height of the spikes.  Row 3, x = 0, 1: how strong the magnet of ball A, B is
float hush() {                                               // a breakdown: the kick stays away and the music plays on
    float w = mem(8.0, 0.0).x;
    return smoothstep(2.0, 4.0, w) * (1.0 - smoothstep(50.0, 59.0, w)) * step(0.5, mem(1.0, 0.0).y) * step(0.03, loudness());
}
vec3 magnetAt(float tile, float ph) {                        // where the magnet is, behind the surface: it glides
    float a = 0.31 * ph * mat_glide;
    if (twoShared()) {                                       // two balls: each is the magnet of the other
        vec3 to = duoAxis() * (tile < 0.5 ? 1.0 : -1.0), u, v; tangents(duoAxis(), u, v);
        return normalize(to + 0.75 * (u * sin(a * 1.3) + v * sin(a * 0.9 + 1.0)));
    }
    return normalize(vec3(cos(a) , sin(a), 0.75 * sin(a * 0.71 + 0.6)));
}
vec4 stateUpdate() {
    vec2 px = floor(gl_FragCoord.xy);
    float dt = clamp(TIMEDELTA, 0.0, 0.04);
    if (px.y > MY + 2.5) {
        float t = px.x;
        if (t > 1.5 || (t > 0.5 && !twoMaps()) || !hasMem()) return vec4(0.0);
        vec4 M = mem(t, 3.0), E = mem(4.0, 0.0), D = mem(2.0, 0.0);
        float kick = 0.0, hear = mat_duo_role > 0 && mat_duo_mode > 3 ? (mat_duo_mode == 5 ? 1.0 : duoHear(t < 0.5 ? 1 : 2)) : 1.0;
        for (int i = 0; i < 5; i++) { vec4 h = hitFor(i, t); if (h.z > 0.05 && fresh(h.x, t, dt)) kick = max(kick, h.z); }
        float rest = (0.15 + 0.38 * E.w + 0.10 * mem(3.0, 0.0).x) * hear * step(0.03, loudness()) * (1.0 - hush());
        float now = M.x + (rest - M.x) * (1.0 - exp(-dt * (rest > M.x ? 4.0 : 5.5)));
        return vec4(min(now + 0.85 * kick * mat_kick * (1.0 - 0.75 * hush()), 2.2), kick, 0.0, 1.0);
    }
    if (px.y > MY - 0.5) return memUpdate(px.x, px.y - MY);
    vec2 tl = floor(px / ON);
    if (tl.x > 1.5 || tl.y > 0.5 || (tl.x > 0.5 && !twoMaps()) || !hasMem()) return vec4(0.0);
    vec3 n = octDir(px - tl * ON), u, v; tangents(n, u, v);
    float e = 3.2 / ON;
    vec4 C = memPx(px), X = 0.25 * (fieldAt(normalize(n + u * e), tl) + fieldAt(normalize(n - u * e), tl) + fieldAt(normalize(n + v * e), tl) + fieldAt(normalize(n - v * e), tl));
    vec4 M = mem(tl.x, 3.0), D = mem(2.0, 0.0);
    vec3 at = magnetAt(tl.x, mem(5.0, 0.0).x);
    float r = ang(n, at), drop = D.w > 0.5 ? mat_burst * exp(-max(D.z - 1.6, 0.0) * 1.6) : 0.0;
    float m = -1.75 + mat_field * M.x * 3.3 * exp(-sq(r / (0.62 + 0.40 * M.x))) + 3.6 * min(drop, 1.3);       // the field here, against the tipping point 0
    float a = C.r;
    float k = dt * 16.0;                                     // what pulls down goes under the line: that cannot overshoot
    a = (a + k * (max(m, 0.0) * a + 2.0 * a * a) + dt * 0.35) / (1.0 + k * (a * a + max(-m, 0.0))) + (X.r - C.r) * (1.0 - exp(-dt * 9.0));
    return vec4(clamp(a, 0.0, 3.2), 0.0, 0.0, 1.0);
}

vec3 vis(vec3 d) {
    float tile = myTile(), t = gPh.x, base = 0.30 * gMood + 0.010 * t, sg = tile > 0.5 ? -1.0 : 1.0;
    vec3 at = magnetAt(tile, gPh.x), ax = twoShared() ? duoAxis() * sg : vec3(0.0, 0.0, 1.0), e1, e2;
    vec4 F = gMem ? fieldAt(d, vec2(tile, 0.0)) : vec4(2.4 * smoothstep(0.9, 0.2, ang(d, at) / (0.6 + 0.9 * gBass)), 0.0, 0.0, 0.0);
    float A = clamp(F.r / 2.6, 0.0, 1.15), pulse = 0.0, far = ang(d, at);
    for (int i = 0; i < 5; i++) { vec4 h = hit(i); if (h.z > 0.0 && h.x < 0.7) pulse = max(pulse, h.z * bell(far - 5.0 * h.x, 0.42) * exp(-h.x * 2.2)); }   // the tug runs outwards through the spikes
    pulse *= mat_kick;

    // the spikes stand in even rows that climb the ball in spirals, born at one pole and swallowed at the other
    tangents(ax, e1, e2);
    vec3 q = vec3(dot(d, e1), dot(d, e2), dot(d, ax));
    float N = floor(mat_count + 0.5), s = 0.10 * t * mat_climb * N / 48.0, s0 = floor(s), fr = s - s0, near = 9.0, next = 9.0;
    vec3 site = ax;
    for (int i = 0; i < 90; i++) {
        float k = float(i); if (k > N + 0.5) break;
        float z = 1.0 - 2.0 * (k - 0.5 + fr) / N;
        if (abs(z) > 1.0 || abs(z - q.z) > 0.75) continue;
        float id = mod(k - s0, 6765.0), a = mod(id * 2.3999632, TAU) + mat_twist * 1.3 * z + 0.05 * t, rr = sqrt(1.0 - z * z);
        vec3 p = vec3(rr * cos(a), rr * sin(a), z);
        float c = length(p - q);
        if (c < near) { next = near; near = c; site = p; } else next = min(next, c);
    }
    site = e1 * site.x + e2 * site.y + ax * site.z;
    float R = 0.5 * (near + next), gap = 1.9 / sqrt(N), x = clamp(near / max(R, 0.02), 0.0, 1.0);                                // 0 = tip, 1 = in the valley
    vec3 out_ = d - site; out_ -= d * dot(out_, d); out_ /= max(length(out_), 1e-3);
    float flank = smoothstep(0.0, 0.05, near) * (1.0 - smoothstep(0.45, 0.95, x / (0.45 + 0.55 * min(A, 1.0) + 0.30 * pulse))), up = smoothstep(0.08, 0.40, A);

    // the light only shows where the liquid moves: slopes that lean to the lamp shine, those that lean away take the colour
    float la = 0.17 * t * mat_lamp + 0.8;
    vec3 lamp = normalize(vec3(cos(la) * sg, sin(la), 0.55 + 0.25 * sin(0.4 * la)));
    vec3 c1 = mix(pal(base), vec3(1.0), 0.65), c2 = pal(base + 0.45);
    vec3 away = d - at; away -= d * dot(away, d); away /= max(length(away), 0.08);
    vec3 w = d * 3.8 + vec3(0.21, -0.17, 0.13) * (t + 0.9 * TIME) + 0.9 * sin(d.yzx * 2.3 + vec3(0.19, 0.23, -0.16) * t);
    vec3 swell = vec3(cos(w.x + sin(w.y)), cos(w.y + sin(w.z)), cos(w.z + sin(w.x))); swell -= d * dot(swell, d);        // slow swells all over
    float ring = 0.0, bent = far + 0.10 * swell.x + 0.07 * swell.y;                        // ripples: every kick sends a wave train out from the magnet
    for (int i = 0; i < 5; i++) {
        vec4 h = hit(i); if (h.z <= 0.0 || h.x > 2.2) continue;
        float gap = 1.0; for (int j = 0; j < 5; j++) { vec4 o = hit(j); if (j != i && o.z > 0.0) gap = min(gap, abs(o.x - h.x)); }
        float x_ = bent - 1.55 * h.x;
        ring += h.z * smoothstep(0.20, 0.34, gap) * sin(x_ * 11.0) * bell(x_ + 0.12, 0.30) * exp(-h.x * 1.1) * smoothstep(0.0, 0.15, h.x);
    }
    float pull = gMem ? mem(tile, 3.0).x : gBass, tense = 0.9 * gBuild + 0.35 * gMid;
    float bulge = (0.45 * pull + 0.9 * gBuild) * far / 0.45 * bell(far, 0.55 + 0.25 * gBuild) * 1.6;                      // the liquid heaps up over the magnet
    float shiver = tense * sin(far * 15.0 - 16.0 * TIME) * bell(far, 0.45 + 0.7 * gBuild);                            // and trembles before it snaps
    vec3 lean = swell * 0.36 + away * (1.15 * mat_ripple * ring + bulge + 0.8 * shiver);
    vec3 tl = lamp - d * dot(lamp, d); float sl = length(tl), over = 1.0 - smoothstep(0.15, 0.55, sl); tl /= max(sl, 0.05);      // over: the lamp stands right above
    float shine = dot(lean, tl) * (1.0 - 0.6 * over) + 0.35 * over * length(lean);
    float g1 = min(max(shine, 0.0) * 2.1, 1.35), g2 = min(max(-shine, 0.0) * 2.1, 1.25);          // thin, sharp highlights on black, as on oil
    vec3 mirror = c1 * g1 * g1 * g1 * g1 * 0.42 + c2 * g2 * g2 * g2 * g2 * 0.42;
    mirror = min(mirror, vec3(1.1)) * 0.78;
    float lit = dot(out_, tl), day = 0.55 + 0.45 * dot(d, lamp);
    float s1 = mix(pow(max(lit, 0.0), 4.5), 0.30, over), s2 = mix(pow(max(-lit, 0.0), 6.0), 0.12, over), ridge = 1.0 - 0.45 * x;        // a thin streak down the side
    vec3 spike = flank * ridge * (c1 * s1 * (0.30 + 1.0 * day) * 1.35 + c2 * s2 * (1.25 - 0.65 * day) * 1.2);
    float tip = bell(near, 0.085) * (0.65 + 0.8 * gTre * mat_glint + 1.5 * pulse);
    spike += (c1 * 0.6 + vec3(0.45)) * tip * smoothstep(0.3, 0.9, A);
    spike *= (0.20 + 0.70 * A) * (0.72 + 0.95 * pulse);
    return 1.3 * mix(mirror, spike, up);
}
'''

FERRO = dict(
    name='Ferrofluid', field=(64, 1), hist=1, look=L.PLAIN, without=('mat_chunk', 'mat_dot'),
    desc='Ferrofluid as it really behaves: one black liquid body, one magnet behind it, one light. Below a tipping point the surface is black and smooth, and '
         'only its movement catches the light: slow swells, ripples from every kick, a trembling bulge over the magnet. When the bass pushes the field past that point a crown of spikes snaps up, in even rows that climb the ball in spirals, and follows the magnet; they '
         'only melt when the field gets much weaker. In a breakdown it melts and the bulge grows, on a drop the whole ball locks into spikes. In Shared Space each ball is the magnet of the other.',
    inputs=[f('mat_count', 'Spikes Count', 24.0, 84.0, 48.0), f('mat_climb', 'Spikes Climb', -4.0, 4.0, 1.0), f('mat_twist', 'Spikes Spiral', -3.0, 3.0, 1.0),
            f('mat_glint', 'Spikes Tip Glint', 0.0, 2.0, 1.0), f('mat_field', 'Magnet Strength', 0.0, 2.0, 1.0), f('mat_glide', 'Magnet Glide', 0.0, 4.0, 1.0),
            f('mat_lamp', 'Light Travel', -4.0, 4.0, 1.0), f('mat_kick', 'Audio Kick Pull', 0.0, 2.0, 1.0), f('mat_ripple', 'Audio Kick Ripples', 0.0, 2.0, 1.0),
            f('mat_burst', 'Audio Drop Burst', 0.0, 1.5, 1.0)])

HELP = '''count: How many spikes there are. Few = big ones.
climb: How fast the spikes climb the ball. Left of the middle = down.
twist: How far their rows wind round the ball.
glint: Light on the tips with the hi-hats.
field: How strong the magnet is. Left = nearly always smooth, right = spikes everywhere.
glide: How fast the magnet moves, with the crown behind it.
lamp: How fast the light moves round the ball.
kick: How hard a kick pulls on the liquid.
ripple: Waves that run over the liquid with every kick.
burst: When the music drops, the whole ball locks into spikes.
'''

if __name__ == '__main__':
    L.publish('ferrofluid', dict(FERRO, glsl=GLSL), 'One black liquid, one magnet, one light: black and smooth until the bass makes a crown of spikes snap up and climb the ball in spirals · '
              'melts in breakdowns, locks solid on the drop', HELP)
