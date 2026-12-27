#!/usr/bin/env python3
"""Rain: a thunderstorm on the ball. Generates shaders/rain/isf/*.fs; change the shader here, not in the .fs files.
Run from the repository root:  python3 tools/make_rain.py && python3 tools/build.py

It shares its frame with tools/make_lubdub.py: the memory of hits, loudness and drops, the palettes and
the map of the sphere. The drops are real: 48 per ball live in the state pass, each with a place, a mass and a speed.
"""
import make_lubdub as L
from make_lubdub import f

GLSL = r'''
// ---------- Rain ----------
// The memory below the usual rows, for ball t (0 = A or a single one, 1 = B):
//   row 3 + 2t  x = 0..47: the drops: place (unit vector), mass (0 = gone)
//               x = 48: the pool: how far up it reaches (radians from the bottom), its slosh and the speed of that, gravity
//   row 4 + 2t  x = 0..47: speed (0 = it clings), colour, its own random number, seconds since it landed on the ball / in the pool
// and the map of the sphere: r = how wet, g = colour of the water
const float ND = 48.0;
vec4 dropA(float i, float t) { return mem(i, 3.0 + 2.0 * t); }
vec4 dropB(float i, float t) { return mem(i, 4.0 + 2.0 * t); }
vec3 downAt(vec3 p) { vec3 v = p * p.z - vec3(0.0, 0.0, 1.0); float l = length(v); return l > 0.02 ? v / l : vec3(1.0, 0.0, 0.0); }
// the kick stays away and the music plays on: a breakdown, 0..1
float hush() {
    float w = mem(8.0, 0.0).x;
    return smoothstep(2.4, 4.5, w) * (1.0 - smoothstep(50.0, 59.0, w)) * step(0.5, mem(1.0, 0.0).y) * step(0.03, loudness());
}
float poolLine(vec3 d, vec4 W, float t) {                    // how far up the water stands on this side of the ball: it leans and has waves
    float a = atan(d.y, d.x);
    float lean = duoShared() ? dot(d, duoAxis()) : cos(a - 0.21 * gPh.x);
    return W.x + 0.55 * W.y * lean * min(W.x * 2.0, 1.0) + 0.045 * W.x * (sin(3.0 * a + 1.7 * t) + sin(5.0 * a - 2.3 * t));
}
vec4 poolUpdate(float tile, float dt) {
    vec4 W = dropA(ND, tile), E = mem(4.0, 0.0), D = mem(2.0, 0.0);
    float hu = hush() * mat_freeze, side = tile * 2.0 - 1.0;
    float want = mat_puddle * (0.42 + 0.50 * E.w) * mix(1.0, 0.55, hu);
    if (twoShared()) want *= 1.0 + 0.45 * side * sin(gPh.x * 0.35);                      // one body of water: when it rises here it falls there
    float level = mix(W.x, want, clamp(dt * 0.7, 0.0, 1.0)), y = W.y, v = W.z;
    for (int i = 0; i < 5; i++) {
        vec4 h = hitFor(i, tile);
        if (h.z > 0.05 && fresh(h.x, tile, dt)) v += 1.9 * h.z * (mod(floor(h.y / 7.31), 2.0) < 0.5 ? 1.0 : -1.0);          // kicks push it to and fro
    }
    v += (-26.0 * y - 2.2 * v) * dt;
    y += v * dt;
    float g = mix(1.0, -0.07, hu) + (D.w > 0.5 ? 1.3 * exp(-D.z * 1.1) : 0.0);          // a breakdown stops the rain in the air, the drop slams it down
    return vec4(clamp(level, 0.0, 2.0), clamp(y, -1.0, 1.0), clamp(v, -9.0, 9.0), g);
}
vec4 dropUpdate(float i, float row) {
    float t = floor(row / 2.0), dt = clamp(TIMEDELTA, 0.0, 0.05);
    bool first = mod(row, 2.0) < 0.5;
    if (i > ND + 0.5 || (t > 0.5 && !twoMaps())) return vec4(0.0);
    gPh = mem(5.0, 0.0);
    if (i > ND - 0.5) return first ? poolUpdate(t, dt) : vec4(0.0);
    vec4 A = dropA(i, t), B = dropB(i, t), E = mem(4.0, 0.0), W = dropA(ND, t);
    vec3 p = A.xyz;
    float m = A.w, s = B.x, hue = B.y, sd = B.z, age = min(B.w + dt, 60.0);
    float tick = mod(TIME * 61.7, 977.0), r = h1(i * 1.71 + tick + 37.0 * t), hu = hush() * mat_freeze;
    float kick = 0.0;
    for (int k = 0; k < 5; k++) { vec4 h = hitFor(k, t); if (h.z > 0.05 && fresh(h.x, t, dt)) kick = max(kick, h.z); }
    if (!hasMem()) return vec4(0.0);
    if (m <= 0.0) {                                          // a free place: sooner or later a new drop comes down here
        float hear = mat_duo_role > 0 && mat_duo_mode > 3 ? (mat_duo_mode == 5 ? 1.0 : duoHear(t < 0.5 ? 1 : 2)) : 1.0;
        float rate = mat_rainfall * (0.14 + 2.6 * E.w * E.w * hear + 1.0 * hu);
        if (age < 0.6 || r > 1.0 - exp(-rate * dt) + 0.30 * kick * mat_rainfall) return first ? vec4(p, 0.0) : vec4(0.0, hue, sd, age);
        float a = TAU * h1(r * 91.0 + i), z = sqrt(1.0 - 0.97 * h1(r * 57.0 + 2.0 * i)), q = h1(r * 33.0 + 5.0 * i);
        p = vec3(sqrt(1.0 - z * z) * vec2(cos(a), sin(a)), z);                           // it comes from straight above
        m = 0.16 + 0.60 * q * q; s = 0.0; sd = h1(r * 17.0 + 3.0 * i); hue = sd; age = 0.0;
        return first ? vec4(p, m) : vec4(s, hue, sd, age);
    }
    float hold = 0.5 + 2.6 * sd;                             // how long it clings, if no kick shakes it loose
    if (s == 0.0 && (m > 0.62 || age > hold || (kick > 0.0 && age > 0.05 && r < 0.75 * mat_shake))) s = 0.2;
    vec3 dn = downAt(p), sideways = cross(p, dn);
    float slope = max(sqrt(max(1.0 - p.z * p.z, 0.0)), 0.28);
    if (s != 0.0) {
        float grip = vnoise(p * 4.3 + sd * 19.0);            // it sticks here and slips there
        float vt = mat_fall * (0.40 + 2.6 * m) * (0.25 + 1.35 * smoothstep(0.25, 0.7, grip)) * slope * W.w;
        s = mix(s, vt, 1.0 - exp(-dt * (abs(W.w) < 0.6 ? 5.0 : 3.2)));
        if (abs(s) < 1e-4) s = 1e-4;
        s += 1.3 * kick * mat_shake * mat_fall * max(W.w, 0.0) * slope;      // every kick gives the running drops a shove
        float wind = mat_wind * (0.7 * sin(0.23 * gPh.x) + 0.5 * sin(0.61 * gPh.x + 2.0));
        float bend = mat_meander * 2.6 * (vnoise(p * 3.4 + vec3(sd * 7.0, 3.0, sd * 13.0)) - 0.5) + wind;
        p = normalize(p + (dn * cos(bend) + sideways * sin(bend)) * s * dt);
        float wet = fieldAt(p, vec2(t, 0.0)).r;
        m += abs(s) * dt * (0.10 * wet - 0.13);              // it leaves water behind, and drinks what others left
    }
    m += dt * (0.10 * hu + (s == 0.0 ? 0.06 * E.w : 0.0));
    float rad = 0.055 + 0.055 * m;
    for (int j = 0; j < 48; j++) {                           // two that touch become one
        float fj = float(j);
        if (abs(fj - i) < 0.5) continue;
        vec4 O = dropA(fj, t);
        if (O.w <= 0.0 || length(O.xyz - A.xyz) > rad + 0.05 * O.w) continue;
        if (O.w > A.w || (O.w == A.w && fj < i)) return first ? vec4(p, 0.0) : vec4(0.0, hue, sd, 10.0);
        m += 0.5 * O.w;
        if (s == 0.0) s = 0.2;
    }
    float up = acos(clamp(-p.z, -1.0, 1.0));
    if (up < W.x * 0.9) return first ? vec4(p, 0.0) : vec4(0.0, hue, sd, 0.0);           // into the pool: rings start here
    if (m < 0.05) return first ? vec4(p, 0.0) : vec4(0.0, hue, sd, 10.0);
    return first ? vec4(p, min(m, 1.3)) : vec4(s, hue, sd, age);
}
vec4 stateUpdate() {
    vec2 px = floor(gl_FragCoord.xy);
    if (px.y > MY + 2.5) return dropUpdate(px.x, px.y - MY - 3.0);
    if (px.y > MY - 0.5) return memUpdate(px.x, px.y - MY);
    vec2 tl = floor(px / ON);
    if (tl.x > 1.5 || tl.y > 0.5 || (tl.x > 0.5 && !twoMaps()) || !hasMem()) return vec4(0.0);
    float dt = clamp(TIMEDELTA, 0.0, 0.05);
    vec3 n = octDir(px - tl * ON);
    float g = clamp(dropA(ND, tl.x).w, -0.2, 1.5);
    vec4 C = memPx(px), Q = fieldSharp(normalize(n - downAt(n) * dt * g * (0.05 + 0.55 * C.r)), tl);        // the film creeps down too, the more the wetter
    float wet = Q.r * exp(-dt / max(mat_dry, 0.05)), hue = Q.g;
    for (int i = 0; i < 48; i++) {
        vec4 A = dropA(float(i), tl.x);
        if (A.w <= 0.0 || dot(A.xyz, n) < 0.93) continue;
        vec4 B = dropB(float(i), tl.x);
        if (B.x == 0.0) continue;
        float w = bell(length(n - A.xyz), (0.045 + 0.05 * sqrt(A.w)) * mat_size), v = min(0.40 + 0.6 * A.w, 1.0) * w;
        if (v > wet) { hue = mix(hue, B.y, clamp(2.0 * w, 0.0, 1.0)); wet = v; }
    }
    return vec4(clamp(wet, 0.0, 1.0), hue, 0.0, 1.0);
}

// ---- lightning: a jagged way down from the cloud, with branches ----
float jag(float x, float s) { float i = floor(x), k = fract(x); return mix(h1(i * 3.1 + s), h1(i * 3.1 + 3.1 + s), k) - 0.5; }
float boltAt(vec3 d, float s, float lon0, float reach) {
    float th = ang(d, vec3(0.0, 0.0, 1.0)), a = atan(d.y, d.x), sn = max(sin(th), 0.12), li = 0.0;
    for (int b = 0; b < 4; b++) {
        float fb = float(b), from_ = b == 0 ? 0.0 : 0.35 + 0.5 * h1(s + 7.0 * fb), to = b == 0 ? reach : min(from_ + 0.45 + 0.7 * h1(s + 5.0 * fb), reach);
        if (th < from_ || th > to + 0.1) continue;
        float zig = 0.62 * jag(th * 3.4, s) + 0.26 * jag(th * 9.0, s + 50.0), root = 0.62 * jag(from_ * 3.4, s) + 0.26 * jag(from_ * 9.0, s + 50.0);
        float off = b == 0 ? zig : root + (h1(s + fb) < 0.5 ? -1.0 : 1.0) * (th - from_) * (0.7 + 0.5 * h1(s + 3.0 * fb)) + 0.5 * jag(th * 7.0, s + 9.0 * fb) - 0.5 * jag(from_ * 7.0, s + 9.0 * fb);
        float x = abs(wrapA(a - lon0 - off * smoothstep(0.0, 0.4, th))) * sn, k = b == 0 ? 1.0 : 0.6 * (1.0 - (th - from_) / max(to - from_, 0.1) * 0.7);
        li += k * (bell(x, 0.060) * 1.7 + 0.14 * exp(-x * 9.0)) * (1.0 - smoothstep(to - 0.05, to + 0.1, th));
    }
    return li;
}

vec3 vis(vec3 d) {
    float tile = myTile(), t = gPh.x, th = ang(d, vec3(0.0, 0.0, 1.0)), up = PI - th;
    vec3 col = vec3(0.0), white = vec3(0.85, 0.93, 1.0);
    vec4 W = gMem ? dropA(ND, tile) : vec4(0.4, 0.0, 0.0, 1.0);
    float line = poolLine(d, W, t), under = smoothstep(-0.05, 0.05, line - up), dry = 1.0 - under;
    float base = 0.30 * gMood + 0.012 * t;

    // the thunder: on every fourth big kick, and always when the music drops
    float flash = 0.0, bolt = 0.0;
    vec3 near = duoAxis() * (mat_duo_role == 2 ? -1.0 : 1.0);
    bool pair = duoShared() && mat_duo_role < 3;
    for (int i = 0; i < 5; i++) {
        vec4 h = hit(i);
        if (h.z <= 0.0 || h.x > 0.75) continue;
        float n = mod(floor(h.y / 7.31), 4.0);
        bool big = gDrop < 0.8 && abs(h.x - gDrop) < 0.06;
        if (!(big || (n < 0.5 && gE > 0.45 && gBuild < 0.02)) || mat_thunder <= 0.0) continue;
        float e = (exp(-h.x * 13.0) + 0.75 * exp(-sq((h.x - 0.17) / 0.045)) + 0.30 * exp(-h.x * 5.0)) * h.z * (big ? 1.5 : 1.0);
        float lon = pair ? atan(near.y, near.x) : TAU * h1(h.y + 1.0);
        flash += e;
        bolt += e * boltAt(d, h.y, lon, pair ? 1.65 : PI - W.x);
        if (!pair) bolt += e * boltAt(d, h.y + 11.0, lon + 2.4, 1.2 + 0.9 * h1(h.y));
        else bolt += e * (bell(ang(d, near), 0.13) * 1.6 + 0.12 * bell(ang(d, near), 0.4));      // it leaps over to the other ball
    }
    flash = min(flash, 1.3) * mat_thunder; bolt = min(bolt, 2.5) * mat_thunder;

    // the cloud round the hanging point rumbles with the bass
    float cl = vnoise(d * 3.1 + vec3(0.13, 0.09, 0.05) * t) * 0.65 + vnoise(d * 6.5 - vec3(0.1, 0.17, 0.0) * t) * 0.35;
    float cloud = smoothstep(1.15, 0.1, th + 0.9 * (cl - 0.5)) * smoothstep(0.22, 0.75, cl + 0.12);
    col += cloud * mat_cloud * (pal(base + 0.55 + 0.25 * cl) * (0.10 + 0.75 * gBass * gBass + 0.35 * gBuild) + white * flash * 0.30);

    // wet trails: light that runs down in them
    if (gMem) {
        vec4 F = fieldAt(d, vec2(tile, 0.0));
        float run = 0.55 + 0.9 * pow(vnoise(vec3(d.xy * 5.0, th * 4.0 - 1.6 * t)), 2.0);
        vec3 c = pal(base + mat_spread * (F.g - 0.5));
        float wet = pow(F.r, 1.25);
        col += dry * wet * (c * run * (0.85 + 0.6 * gE) + white * flash * 0.35);
        for (int i = 0; i < 48; i++) {
            vec4 A = dropA(float(i), tile);
            vec4 B = dropB(float(i), tile);
            if (A.w > 0.0) {
                if (dot(A.xyz, d) < 0.72) continue;
                vec3 o = d - A.xyz, dn = downAt(A.xyz);
                float y = dot(o, dn), x = length(o - dn * y), r0 = (0.058 + 0.062 * sqrt(A.w)) * mat_size, sp = abs(B.x);
                float len = y * sign(B.x + 1e-6) < 0.0 ? 1.0 + 1.1 * min(sp, 2.5) : 1.0;             // stretched behind, round in front
                float shiver = B.x == 0.0 || W.w < 0.3 ? 1.0 + 0.16 * sin(17.0 * TIME + 40.0 * B.z) * (0.4 + gMid) : 1.0;
                float q = sq(x / (r0 * shiver)) + sq(y / (r0 * len)), body = exp(-q), core = exp(-q * 4.5);
                vec3 dc = pal(base + mat_spread * (B.y - 0.5));
                col += dry * (dc * body * (0.65 + 0.8 * min(sp, 1.5) + 0.5 * gKick + 0.8 * (1.0 - clamp(W.w, 0.0, 1.0))) + white * core * mat_shine * (0.35 + 0.35 * sp + 1.6 * flash));
                if (B.w < 0.35) {                                                                 // where it hits the ball: a small crown
                    float u = (length(o) - 1.0 * B.w) / 0.06;
                    col += dry * (0.6 * dc + 0.25 * white) * exp(-u * u) * exp(-B.w * 9.0) * (0.5 + gE);
                }
            } else if (B.w < 1.6 && under > 0.0) {                                              // rings in the pool where one fell in
                float e = length(d - A.xyz), u = (e - 0.75 * B.w) / 0.075;
                col += under * (pal(base + 0.5) + 0.5 * white) * exp(-u * u) * exp(-B.w * 2.6) * 0.75 * mat_rings;
                col += under * white * bell(e, 0.10) * exp(-B.w * 12.0) * 0.8 * mat_rings;
            }
        }
    } else {                                                 // no memory (some hosts): simple streams
        float a = atan(d.y, d.x) / TAU * 18.0, ci = floor(a), x = fract(a) - 0.5 - 0.25 * sin(th * 5.0 + ci * 1.7);
        float y = fract(th * 0.45 - TIME * (0.22 + 0.25 * h1(ci)) + h1(ci + 9.0));
        col += dry * pal(base + mat_spread * (h1(ci + 4.0) - 0.5)) * bell(x, 0.24) * (exp(-(1.0 - y) * 5.0) + bell(y - 0.97, 0.04)) * (0.4 + gBass);
    }

    // snares: a splash with a crown of droplets. Hats: glints of spray
    for (int i = 5; i < 9; i++) {
        vec4 h = hit(i);
        if (h.z <= 0.0 || h.x > 0.7) continue;
        vec3 s = rndDir(h.y); s = normalize(vec3(s.xy, 0.75 * abs(s.z)));
        vec3 u, v; tangents(s, u, v);
        float e = ang(d, s), a = atan(dot(d, v), dot(d, u)), R = 0.75 * (1.0 - exp(-h.x * 4.5));
        float beads = 0.35 + 0.65 * pow(0.5 + 0.5 * cos(a * 9.0 + h.y), 2.0);
        float k = mat_splash * h.z * exp(-h.x * 5.0);
        col += dry * k * (pal(base + 0.4) * 1.9 + white * 0.25) * (bell(e - R, 0.07) * mix(1.0, beads, smoothstep(0.05, 0.25, h.x)) + 1.3 * bell(e, 0.13) * exp(-h.x * 16.0));
    }
    for (int i = 9; i < 12; i++) {
        vec4 h = hit(i);
        if (h.z <= 0.0 || h.x > 0.5) continue;
        vec3 c = floor(d * 8.0), o = fract(d * 8.0) - 0.5;
        float on = step(0.90, hash3(c + mod(h.y, 97.0)));
        col += dry * mat_spray * on * exp(-dot(o, o) * 7.0) * h.z * exp(-h.x * 9.0) * (white * 0.35 + pal(base + 0.5) * 1.3);
    }

    // the pool: deep colour, a net of light on it, a bright edge
    if (line > 0.01) {
        float deep = clamp((line - up) / max(line, 0.05), 0.0, 1.0);
        vec3 q = d * 4.2 + vec3(0.12, -0.1, 0.0) * t + 0.35 * sin(d.yxz * 6.0 + 0.9 * t);
        float net = 1.0 - abs(2.0 * vnoise(q) - 1.0), net2 = 1.0 - abs(2.0 * vnoise(q * 1.6 + 5.0 - 0.2 * t) - 1.0);
        float caustic = pow(net * net2, 3.0);
        col += under * (pal(base + 0.5 + 0.12 * deep) * (0.10 + 0.14 * gBass + 1.7 * caustic * (0.45 + 0.6 * gE)) + white * flash * (0.10 + 0.5 * caustic));
        col += (pal(base + 0.45) * 0.7 + white * 0.25) * bell(up - line, 0.055) * smoothstep(0.02, 0.12, line) * (0.45 + 0.7 * gKick);
    }
    return col + (white * 0.75 + pal(base + 0.6) * 0.5) * bolt * 1.6 + pal(base + 0.55) * flash * 0.012;
}
'''

RAIN = dict(
    name='Rain', field=(96, 1), hist=4, look=L.PLAIN, without=('mat_chunk', 'mat_dot'),
    desc='A thunderstorm. Every drop is real: it lands, clings, swells, breaks loose, winds its way down the ball, swallows the drops it meets, leaves a wet '
         'trail and falls into the pool at the bottom, where rings spread. The louder the music the harder it rains. Kicks shake the drops loose and make the '
         'pool slosh, snares splash, hi-hats are spray, the bass rumbles in the cloud round the hanging point, and lightning strikes on big kicks. In a '
         'breakdown the rain stops in mid-air, trembles and creeps upwards, until the drop slams it all down. In Shared Space both balls stand in one storm: '
         'lightning leaps from one to the other, and when the water rises here it falls there.',
    inputs=[f('mat_rainfall', 'Rain Amount', 0.0, 3.0, 1.0), f('mat_size', 'Rain Drop Size', 0.5, 2.0, 1.0), f('mat_fall', 'Rain Fall Speed', 0.2, 3.0, 1.0),
            f('mat_meander', 'Rain Meander', 0.0, 2.0, 1.0), f('mat_wind', 'Rain Wind', 0.0, 1.5, 0.3), f('mat_dry', 'Rain Trail Time', 0.1, 5.0, 1.1),
            f('mat_shine', 'Rain Drop Shine', 0.0, 2.0, 0.9), f('mat_puddle', 'Pool Depth', 0.0, 2.0, 1.0), f('mat_rings', 'Pool Rings', 0.0, 2.0, 1.0),
            f('mat_cloud', 'Storm Cloud', 0.0, 2.0, 0.8), f('mat_thunder', 'Storm Lightning', 0.0, 2.0, 1.0), f('mat_spread', 'Color Spread', 0.0, 1.0, 0.45),
            f('mat_shake', 'Audio Kick Shake', 0.0, 1.3, 1.0), f('mat_splash', 'Audio Snare Splash', 0.0, 2.0, 0.9), f('mat_spray', 'Audio Hat Spray', 0.0, 2.0, 0.8),
            f('mat_freeze', 'Audio Breakdown Freeze', 0.0, 1.0, 1.0)])

HELP = '''rainfall: How hard it rains. Loud music makes it rain harder by itself.
size: How big the drops are.
fall: How fast the drops run down.
meander: Left = straight down, right = they wind their way like rain on a window.
wind: Gusts that blow the drops sideways.
dry: Seconds until a wet trail is dry.
shine: White light in the drops.
puddle: How high the pool at the bottom stands. Loud music fills it.
rings: Rings in the pool where the drops fall in.
cloud: The cloud at the top, which rumbles with the bass.
thunder: Lightning on big kicks and when the music drops. 0 = no flashes.
spread: How many colours the drops have.
shake: How many clinging drops a kick shakes loose, and how hard it pushes the running ones.
splash: Splashes on the snares.
spray: Fine glints on the hi-hats.
freeze: In a breakdown the rain stops in mid-air and creeps up, until the drop. 0 = it rains on.
'''

if __name__ == '__main__':
    L.publish('rain', dict(RAIN, glsl=GLSL), 'A thunderstorm: real drops cling, break loose on the kicks, wind down the ball and ring in the pool · lightning on the big hits · '
              'in a breakdown the rain hangs in mid-air until the drop', HELP)
