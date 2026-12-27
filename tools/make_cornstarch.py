#!/usr/bin/env python3
"""Cornstarch: the creature that stands up when cornstarch and water sit on a loud speaker. Generates shaders/cornstarch/isf/*.fs; change the shader here, not in the .fs files.
Run from the repository root:  python3 tools/make_cornstarch.py && python3 tools/build.py

It shares its frame with tools/make_lubdub.py: the memory of hits, loudness and drops, the palettes.
The stuff is shear-thickening: a kick makes it stiff (springy, quick, it holds a pose), left alone it is a thick liquid that slumps.
Every finger is a damped spring in the memory whose stiffness is that of the stuff.
"""
import make_lubdub as L
from make_lubdub import f

GLSL = r'''
// ---------- Cornstarch ----------
// The memory keeps one creature per ball.   t = 0, 1: ball A, B
// Row 3, x = t: where the first creature is, how fast it hops;  x = 2 + t: where it looks;  x = 4 + t: kicks so far, how stiff the stuff is, how much stands up, the drop
// Row 4 + j, creature j: x = i + 12 t: finger i: length, its speed, bend, its speed;  x = 24 + t: its hits so far, how stiff it is
// Row 16 + j: x = i + 12 t: how hard finger i is pressed
const int NF = 9;
float hush() {                                               // a breakdown: the kick stays away and the music plays on
    float w = mem(8.0, 0.0).x;
    return smoothstep(1.2, 3.0, w) * (1.0 - smoothstep(50.0, 59.0, w)) * step(0.5, mem(1.0, 0.0).y);
}
float kickFor(float t, float dt) {
    float k = 0.0;
    for (int i = 0; i < 12; i++) {
        if (i > 4 && !(i > 8 && mat_duo_role > 0 && mat_duo_mode == 5)) continue;
        vec4 h = hitFor(i, t); if (h.z > 0.05 && fresh(h.x, t, dt)) k = max(k, h.z);
    }
    return k;
}
float fingers() { return max(floor(mat_fingers + 0.5), 5.0); }
float gPop = 2.0, gSize = 1.0, gWide = 1.0, gN = 7.0;                 // how many creatures, how big, how thick their fingers are
void setPopulation() {
    float m = float(mat_count);
    if (m > 4.5) { float k = mod(hasMem() ? mem(2.0, 0.0).w : floor(TIME / 24.0), 4.0); m = k < 0.5 ? 1.0 : (k < 1.5 ? 3.0 : (k < 2.5 ? 4.0 : 2.0)); }     // another one on every drop: 2, 6, 12, 4
    gN = fingers();
    if (m < 0.5) gPop = 1.0;
    else if (m > 3.5) { gPop = 12.0; gSize = 0.50; gWide = 1.45; gN = 5.0; }                                // as many fingers as neighbours, or twice as many
    else if (m > 2.5) { gPop = 6.0; gSize = 0.70; gWide = 1.05; gN = 8.0; }           // never 4 fingers: bent, they make a swastika
    else if (m > 1.5) { gPop = 4.0; gSize = 0.82; gWide = 1.10; gN = 6.0; }
}
vec3 seat(float k) {                                         // where creature k sits: a pole, one or two rings, a pole (tetrahedron, octahedron, icosahedron)
    if (k < 0.5) return vec3(0.0, 0.0, 1.0);
    if (k > gPop - 1.5 && gPop != 4.0) return vec3(0.0, 0.0, -1.0);
    float m = gPop > 11.5 ? 5.0 : (gPop > 5.5 ? 4.0 : 3.0), z = gPop > 11.5 ? (k < 5.5 ? 0.4472136 : -0.4472136) : (gPop > 5.5 ? 0.0 : -1.0 / 3.0);
    float a = TAU * (k - 1.0 + (k > 5.5 ? 0.5 : 0.0)) / m, r = sqrt(1.0 - z * z);
    return vec3(r * cos(a), r * sin(a), z);
}
float hueOf(float k) {
    if (gPop < 2.5) return 0.45 * k;
    if (gPop < 4.5) return 0.25 * k;
    if (gPop < 6.5) return k < 0.5 || k > 4.5 ? 0.0 : (1.0 + mod(k, 2.0)) / 3.0;                            // those opposite each other share a colour
    return k < 0.5 || k > 10.5 ? 0.0 : (1.0 + mod(k < 5.5 ? k - 1.0 : k - 3.0, 5.0)) / 6.0;
}
// every creature is somebody: which instrument it dances to (those of one colour share it), how many fingers, how big
float who(float k, float n) { return h1(k * 13.7 + n * 5.1 + 2.3); }
vec2 dirA(float a) { return vec2(cos(a), sin(a)); }
vec3 seatNow(float k, float ph) {                            // everyone strolls about a little
    return normalize(seat(k) + (gPop > 2.5 ? 0.17 * gSize * mat_variety : 0.0) * sin(ph * vec3(0.31, 0.37, 0.29) + k * vec3(2.1, 3.7, 5.3)));
}
vec3 northOf(vec3 c) {                                       // the plane round a creature: x towards a neighbour, y = cross(c, x)
    vec3 X = abs(c.z) < 0.93 ? vec3(0.0, 0.0, 1.0) : (c.z < 0.0 && gPop > 11.5 ? vec3(cos(PI / 5.0), sin(PI / 5.0), 0.0) : vec3(1.0, 0.0, 0.0));
    return normalize(X - c * dot(X, c));
}
vec4 bodyOf(float j, float ph) {                             // its fingers, size, thickness, how far it has turned
    float n = clamp(floor(gN + mat_variety * 5.0 * (fract(j * 0.618034 + 0.9) - 0.6) + 0.5), 5.0, 9.0);
    return vec4(n, gSize * (1.0 + 0.36 * mat_variety * (who(j, 2.0) - 0.5)), mat_fat * gWide * pow(gN / n, 0.6) * mix(1.0, 0.86 + 0.42 * who(j, 5.0), mat_variety),
                (gPop > 2.5 ? step(0.02, mat_variety) : 1.0) * TAU * who(j, 6.0) + mat_variety * (who(j, 7.0) - 0.5) * 0.5 * ph);
}
float fingerAt(float i, float j, vec4 M) { return TAU * (i + (gPop > 2.5 ? mix(0.18, 0.45 * h1(i * 7.7 + j * 3.3), mat_variety) : 0.45 * h1(i * 7.7 + j * 3.3))) / M.x + M.w; }
vec2 toPlane(vec3 l, vec3 c, vec3 X, float size) {
    vec2 q = vec2(dot(l, X), dot(l, cross(c, X)));
    return q * acos(clamp(dot(l, c), -1.0, 1.0)) / max(length(q), 1e-4) / size;
}
vec3 fromPlane(vec2 q, vec3 c, vec3 X, float size) {
    float r = max(length(q), 1e-4); q /= r; r *= size;
    return c * cos(r) + (X * q.x + cross(c, X) * q.y) * sin(r);
}
float roleOf(float k) {                                      // 0 kick, 1 snare, 2 hats
    if (mat_variety < 0.25 || (mat_duo_role > 0 && mat_duo_mode == 5)) return 0.0;
    float r = gPop < 4.5 ? mod(k, 3.0) : (gPop < 6.5 ? floor(hueOf(k) * 3.0 + 0.5) : mod(floor(hueOf(k) * 6.0 + 0.5), 3.0));
    if (r > 1.5) return mem(2.0, 0.0).x < 3.0 ? 2.0 : 0.0;   // no such sound in the music: it takes the kick
    return r > 0.5 && mem(1.0, 0.0).z < 4.0 ? 1.0 : 0.0;
}
float hitOf(float role, float t, float dt) {
    if (role < 0.5) return kickFor(t, dt);
    float k = 0.0;
    for (int i = 5; i < 12; i++) {
        if ((i > 8) != (role > 1.5)) continue;
        vec4 h = hitFor(i, t); if (h.z > 0.05 && fresh(h.x, t, dt)) k = max(k, h.z);
    }
    return role > 1.5 ? 0.6 * k : k;
}
vec4 stateUpdate() {
    vec2 px = floor(gl_FragCoord.xy);
    float dt = clamp(TIMEDELTA, 0.0, 0.04);
    if (px.y > MY - 0.5 && px.y < MY + 2.5) return memUpdate(px.x, px.y - MY);
    if (!hasMem()) return vec4(0.0);
    if (px.y < MY + 3.5) {
        if (px.x > 5.5) return vec4(0.0);
        float t = mod(px.x, 2.0), k = kickFor(t, dt);
        vec4 P = mem(t, 3.0), F = mem(2.0 + t, 3.0), Q = mem(4.0 + t, 3.0);
        if (px.x > 3.5) {
            float hear = mat_duo_role > 0 && mat_duo_mode > 3 && mat_duo_mode != 5 ? duoHear(t < 0.5 ? 1 : 2) : 1.0;
            float want = clamp(0.25 + 0.75 * mem(4.0, 0.0).w, 0.0, 1.0) * step(0.03, loudness()) * hear * (1.0 - hush());
            float D = mem(2.0, 0.0).w > 0.5 ? mat_burst * exp(-mem(2.0, 0.0).z * 0.55) : 0.0;
            return vec4(mod(Q.x + (k > 0.0 ? 1.0 : 0.0), 960.0), max(max(Q.y * exp(-dt / 0.45), 0.45 * Q.z), min(k, 1.0)), Q.z + (want - Q.z) * (1.0 - exp(-dt * (want > Q.z ? 5.0 : 1.1))), D);
        }
        if (length(P.xyz) < 0.5) { P = vec4(normalize(vec3(t < 0.5 ? 0.35 : -0.35, t < 0.5 ? -0.9 : 0.9, 0.1)), 0.0); F = vec4(0.0, 0.0, 1.0, 0.0); }
        // it crawls in hops: a kick throws it forward, then it sticks
        float v = max(P.w * exp(-dt * 7.0), 1.5 * k), go = (v + 0.03) * dt * mat_crawl;
        vec3 p = normalize(P.xyz + F.xyz * go), aim = vec3(-p.y, p.x, -1.2 * p.z);                       // round the belt, where people see it
        if (twoShared()) { vec3 to = duoAxis() * (t < 0.5 ? 1.0 : -1.0); aim = cross(to, p) + (dot(to, p) - 0.55) * -2.0 * to; }   // two balls: it stays on the side of the other one
        aim -= p * dot(aim, p);
        vec3 fw = F.xyz - p * dot(F.xyz, p); fw = normalize(fw + aim * go * 1.2);
        return px.x < 1.5 ? vec4(p, v) : vec4(normalize(fw - p * dot(fw, p)), 0.0);
    }
    float row = px.y - MY - 4.0, j = mod(row, 12.0), t = px.x > 23.5 ? px.x - 24.0 : floor(px.x / 12.0), i = px.x - 12.0 * t;
    if (t > 1.5 || row > 23.5 || (row > 11.5 && px.x > 23.5)) return vec4(0.0);
    {
        setPopulation();
        vec4 X = mem(px.x, 4.0 + j), Q = mem(4.0 + t, 3.0), J = mem(24.0 + t, 4.0 + j);
        float role = roleOf(j), k = hitOf(role, t, dt), n = J.x + (k > 0.0 ? 1.0 : 0.0), s = max(max(J.y * exp(-dt / 0.45), 0.45 * Q.z), min(k, 1.0));
        if (px.x > 23.5) return vec4(mod(n, 960.0), s, 0.0, 1.0);
        if (i > 8.5) return vec4(0.0);
        // they push each other: what touches this finger shortens it, bends it aside and makes it swell
        float ph = mem(5.0, 0.0).x; vec4 M = bodyOf(j, ph);
        if (i > M.x - 0.5 || j > gPop - 0.5) return vec4(0.0);
        vec3 me = seatNow(j, ph), cx = northOf(me);
        float a0 = fingerAt(i, j, M), l3 = X.x / 3.0;
        vec2 p2 = 0.16 * dirA(a0) + l3 * (dirA(a0 + 0.25 * X.z) + dirA(a0 + 0.8 * X.z)), p3 = p2 + l3 * dirA(a0 + 1.2 * X.z), shove = vec2(0.0);
        for (int oi = 0; oi < 12; oi++) {
            float o = float(oi); if (o > gPop - 0.5) break;
            if (abs(o - j) < 0.5) continue;
            vec3 co = seatNow(o, ph), ox = northOf(co); vec4 N = bodyOf(o, ph);
            if (gPop > 5.5 && dot(me, co) < -0.3) continue;
            float R_ = N.y / M.y;
            vec2 w3 = p3 - toPlane(co, me, cx, M.y); float e = 0.17 * M.z + 0.38 * R_ - length(w3);                  // the body of the other
            if (e > 0.0) shove += normalize(w3 + 1e-4) * e;
            for (int fi = 0; fi < NF; fi++) {
                float g = float(fi); if (g > N.x - 0.5) break;
                vec4 Y = mem(g + 12.0 * t, 4.0 + o); float b0 = fingerAt(g, o, N), m3 = Y.x / 3.0;
                vec2 o2 = 0.16 * dirA(b0) + m3 * (dirA(b0 + 0.25 * Y.z) + dirA(b0 + 0.8 * Y.z)), o3 = o2 + m3 * dirA(b0 + 1.2 * Y.z);
                o2 = toPlane(fromPlane(o2, co, ox, N.y), me, cx, M.y); o3 = toPlane(fromPlane(o3, co, ox, N.y), me, cx, M.y);
                float rr = (0.17 * M.z + 0.17 * N.z * R_) * 0.85;
                vec2 w = p3 - o3; e = rr - length(w); if (e > 0.0) shove += normalize(w + 1e-4) * e;                       // tip to tip
                w = p3 - o2; e = rr - length(w); if (e > 0.0) shove += normalize(w + 1e-4) * e;
                w = p2 - o3; e = rr - length(w); if (e > 0.0) shove += normalize(w + 1e-4) * e * 0.6;
                w = p3 - 0.5 * (o2 + o3); e = rr - length(w); if (e > 0.0) shove += normalize(w + 1e-4) * e;
            }
        }
        shove *= min(1.0, 0.35 / max(length(shove), 1e-4));
        vec2 ahead = dirA(a0 + 1.0 * X.z);
        float back = min(dot(shove, ahead), 0.0), aside = dot(shove, vec2(-ahead.y, ahead.x));
        if (row > 11.5) { float was = mem(px.x, 4.0 + row).x; return vec4(was + (clamp(4.0 * length(shove), 0.0, 1.0) - was) * (1.0 - exp(-dt * 9.0)), 0.0, 0.0, 1.0); }
        float own = step(0.25, mat_variety) * j, r1 = h1(i * 3.1 + floor(n / 2.0) * 1.7 + t * 9.0 + own * 4.3), r2 = h1(i * 5.3 + n * 2.3 + t * 5.0 + own * 7.9);
        if (gPop > 2.5) { r1 = mix(0.5, r1, 0.3 + 0.7 * mat_variety); r2 = mix(0.5, r2, 0.3 + 0.7 * mat_variety); }      // without variety they are nearly alike and fit together
        float side = mod(n + floor(2.0 * who(own, 3.0)), 2.0) < 0.5 ? 1.0 : -1.0, act = mod(floor(n / (role > 1.5 ? 32.0 : 16.0)) + own, 4.0);
        // the dance: a new pose on every kick, a new figure every 16
        float B = 0.75 * side, len = 1.0;                                                                       // sway: all lean left, all lean right
        if (act > 2.5) { B = mod(n, 4.0) < 1.5 ? 0.8 : -0.8; }                                           // twist
        else if (act > 1.5) { B = side * (mod(i, 2.0) < 0.5 ? 0.7 : -0.7); }                             // clap: neighbours meet, neighbours part
        else if (act > 0.5) { B = 0.5 * side; len = 0.55 + 0.75 * step(mod(i + n, 3.0), 0.5); }            // pump: every third finger in turn (never every other one: 4 long ones of 8 make a swastika)
        B = (B + 0.5 * (r2 - 0.5)) * mat_dance;
        if (role > 1.5) B *= 0.7;
        float w = mix(2.2, 15.0 * mix(1.0, 0.7 + 0.6 * who(j, 4.0), mat_variety), s), c = mix(5.0, 0.55 * w, s);                                           // stiff: a spring that rings; left alone: syrup
        float want = mat_len * mix(1.0, 1.28 - 0.55 * who(j, 5.0), mat_variety) * (Q.z * (0.58 + 0.45 * r1) * len + 0.95 * min(Q.w, 1.2));
        float L_ = X.x, v = X.y + dt * w * w * (want - X.x) - dt * c * X.y + 2.6 * k * mat_kick * (0.4 + r2) + dt * 300.0 * back;
        float b_ = X.z, u = X.w + dt * w * w * (B * smoothstep(0.0, 0.3, Q.z) - X.z) - dt * c * X.w + dt * 520.0 * aside / max(X.x, 0.35);
        L_ += dt * v; b_ += dt * u;
        return vec4(clamp(L_, 0.0, 2.2), L_ < 0.0 ? 0.0 : clamp(v, -12.0, 12.0), clamp(b_, -1.35, 1.35), clamp(u, -30.0, 30.0));
    }
}

vec2 gJ[108];                                                // 3 creatures x 9 fingers x 4 joints, on the plane round each of them
vec4 gC[3];                                                  // the three nearest: where, which
vec4 gM[3];                                                  // their fingers, size, thickness, body
float gS[3];                                                 // how stiff they are
vec3 gP, gF, gR; float gStiff = 0.0;
float gPuff = 0.0;                                           // loud music and above all a drop blow them up until they are jammed together
float gT[27];                                                // how much every finger has swollen
void setCreatures(vec3 d) {
    float t = myTile();
    setPopulation();
    vec4 P = vec4(cos(0.2 * TIME), sin(0.2 * TIME), 0.0, 0.0), F = vec4(0.0, 0.0, 1.0, 0.0);
    if (gMem) { P = mem(t, 3.0); F = mem(2.0 + t, 3.0); vec4 Q = mem(4.0 + t, 3.0); gPuff = gPop > 2.5 ? mat_squeeze * (0.028 * Q.z + 0.045 * gKick * Q.z + 0.20 * min(Q.w, 1.2)) : 0.0; }
    gP = normalize(P.xyz); gF = normalize(F.xyz - gP * dot(F.xyz, gP)); gR = cross(gP, gF);
    vec3 l = vec3(dot(d, gF), dot(d, gR), dot(d, gP)), best = vec3(-9.0);
    vec4 c1 = vec4(0.0, 0.0, 1.0, -1.0), c2 = c1, c3 = c1;
    for (int i = 0; i < 12; i++) {
        float k = float(i); if (k > gPop - 0.5) break;
        vec4 c = vec4(seatNow(k, gPh.x), k); float x = dot(l, c.xyz);
        if (x > best.x) { best = vec3(x, best.xy); c3 = c2; c2 = c1; c1 = c; }
        else if (x > best.y) { best = vec3(best.x, x, best.y); c3 = c2; c2 = c; }
        else if (x > best.z) { best.z = x; c3 = c; }
    }
    for (int s = 0; s < 3; s++) {
        vec4 c = s == 0 ? c1 : (s == 1 ? c2 : c3);
        float j = max(c.w, 0.0), all_ = 0.0;
        vec4 M = bodyOf(j, gPh.x); float n = M.x;
        gC[s] = c; gS[s] = gMem ? mem(24.0 + t, 4.0 + j).y : clamp(gKick, 0.0, 1.0);
        for (int i = 0; i < NF; i++) {
            float k = float(i); if (k > n - 0.5) break;
            vec4 X = gMem ? mem(k + 12.0 * t, 4.0 + j) : vec4(0.35 + 0.5 * gKick + 0.2 * sin(k * 2.0 + TIME + j), 0.0, 0.8 * sin(TIME * PI + k + j), 0.0);
            gT[s * 9 + i] = 1.0 + 0.40 * mat_squeeze * (gMem ? mem(k + 12.0 * t, 16.0 + j).x : 0.0);
            float a = fingerAt(k, j, M), b = X.z + mat_shiver * 0.22 * gTre * sin(TIME * 34.0 + k * 2.4 + j), l3 = X.x / 3.0;
            vec2 p = 0.16 * dirA(a);
            gJ[s * 36 + i * 4] = p; p += l3 * dirA(a + 0.25 * b); gJ[s * 36 + i * 4 + 1] = p; p += l3 * dirA(a + 0.8 * b); gJ[s * 36 + i * 4 + 2] = p; p += l3 * dirA(a + 1.2 * b); gJ[s * 36 + i * 4 + 3] = p;
            all_ += X.x;
        }
        gM[s] = vec4(n, M.y, M.z, 0.56 - 0.26 * clamp(all_ / n / 0.55, 0.0, 1.0) + 1.6 * gPuff);      // what stands up is missing in the puddle
    }
}
float smin(float a, float b, float k) { float h = max(k - abs(a - b), 0.0) / k; return min(a, b) - h * h * k * 0.25; }
float capsule(vec2 q, vec2 a, vec2 b, float ra, float rb) {
    vec2 e = b - a; float h = clamp(dot(q - a, e) / max(dot(e, e), 1e-5), 0.0, 1.0);
    return length(q - a - e * h) - mix(ra, rb, h);
}
float dome(float dist, float r) { float x = clamp(1.0 + dist / r, 0.0, 1.0); return r * sqrt(max(1.0 - x * x, 0.0)); }   // dist: to the edge, below 0 inside
vec2 join(vec2 a, vec2 b, float k) { return vec2(smin(a.x, b.x, k), -smin(-a.y, -b.y, k * 0.35)); }
float gTwin = 0.0;
vec2 creature(vec3 d) {                                      // x: distance to the edge of the nearest creature, below 0 inside; y: how high it stands
    vec3 l = vec3(dot(d, gF), dot(d, gR), dot(d, gP));
    vec4 A[3];                                               // distance to its edge, height, how far from its middle
    for (int s = 0; s < 3; s++) {
        A[s] = vec4(9.0, 0.0, 9.0, 0.0);
        vec4 c = gC[s], M = gM[s]; if (c.w < -0.5) continue;
        vec2 q = toPlane(l, c.xyz, northOf(c.xyz), M.y);
        float melt = mix(0.34, 0.09, gS[s]), b = length(q) - M.w;
        vec2 D = vec2(b, 0.55 * dome(b, M.w));
        for (int i = 0; i < NF; i++) {
            if (float(i) > M.x - 0.5) break;
            vec2 j0 = gJ[s * 36 + i * 4], j1 = gJ[s * 36 + i * 4 + 1], j2 = gJ[s * 36 + i * 4 + 2], j3 = gJ[s * 36 + i * 4 + 3];
            float W = M.z * gT[s * 9 + i], r0 = 0.15 * M.z + gPuff, r1 = 0.115 * W + gPuff, r2 = 0.17 * W + gPuff;
            float a1 = capsule(q, j0, j1, r0, r1), a2 = capsule(q, j1, j2, r1, r1), a3 = capsule(q, j2, j3, r1, r2), a = min(a1, min(a2, a3));       // knobbly heads
            D = join(D, vec2(a, max(dome(a1, r0), max(dome(a2, r1), dome(a3, r2) * 1.15)) + 0.07 * clamp(length(j3) * 1.6, 0.0, 1.0) * step(a, 0.0)), melt);
        }
        A[s] = vec4(D * M.y, length(q) * M.y, 0.0);
    }
    // nobody overlaps: every place belongs to the one that is deeper there, and they press flat against each other, a dark seam between them
    vec2 D = vec2(9.0, 0.0); float first = 9.0;
    for (int s = 0; s < 3; s++) {
        if (gC[s].w < -0.5) continue;
        float mine = A[s].x + 0.30 * A[s].z, other = 9.0;
        for (int o = 0; o < 3; o++) { if (o != s && gC[o].w > -0.5) other = min(other, A[o].x + 0.30 * A[o].z); }
        float wall = 0.5 * (mine - other) + 0.035;
        vec2 E_ = vec2(max(A[s].x, wall), A[s].y * smoothstep(0.0, 0.09, -wall));
        if (mine < first) { first = mine; D = vec2(E_.x, E_.x < 0.0 ? E_.y : 0.0); gTwin = hueOf(gC[s].w); gStiff = gS[s]; }
    }
    for (int i = 5; i < 9; i++) {                            // snares: a knob pops out of the puddle and sinks back
        vec4 h = hit(i); if (h.z <= 0.0 || h.x > 0.9) continue;
        float r = 0.27 * (gPop > 2.5 ? 0.0 : 1.0) * mat_knobs * min(h.z, 1.1) * smoothstep(0.0, 0.05, h.x) * exp(-h.x * 2.6);
        if (r > 0.05) { float k = ang(d, rndDir(h.y)) - r; D = join(D, vec2(k, dome(k, r)), 0.12); }
    }
    return D;
}
vec3 vis(vec3 d) {
    setCreatures(d);
    float t = gPh.x, base = 0.30 * gMood + 0.010 * t, e = 0.06;
    vec3 u, v; tangents(d, u, v);
    vec2 C = creature(d); float tw = gTwin, stiff = gStiff;
    vec3 G = u * (creature(normalize(d + u * e)).y - creature(normalize(d - u * e)).y) + v * (creature(normalize(d + v * e)).y - creature(normalize(d - v * e)).y);
    G /= 2.0 * e; G *= min(1.0, 1.6 / max(length(G), 1e-3));
    vec3 lamp = normalize(vec3(0.6 * cos(0.13 * t), 0.6 * sin(0.13 * t), 0.8)), tl = lamp - d * dot(lamp, d); tl /= max(length(tl), 0.3);
    vec3 n = normalize(d - G * 0.75), L_ = normalize(d * 0.75 + tl);
    float lit = max(dot(n, L_), 0.0), mask = smoothstep(0.02, -0.05, C.x), high = clamp(C.y / (0.24 * gSize), 0.0, 1.0);
    vec3 hue = pal(base + tw), deep = pal(base + 0.20 + tw), pale = mix(hue, vec3(1.0, 0.95, 0.86), 0.34);
    vec3 col = pale * pow(lit, 1.7) * (0.35 + 0.75 * high) * (0.95 + 0.55 * stiff) + deep * (1.0 - lit) * 0.55;
    col += vec3(0.7) * (1.0 - stiff) * pow(lit, 24.0) * high;                                             // wet when it is calm, dull when it is hard
    // the puddle round it: every kick shoves a wave away from the creature, in the shape it has
    float wave = 0.0, far = max(C.x, 0.0);
    for (int i = 0; i < 5; i++) {
        vec4 h = hit(i); if (h.z <= 0.0 || h.x > 1.6) continue;
        float gap = 1.0; for (int j = 0; j < 5; j++) { vec4 o = hit(j); if (j != i && o.z > 0.0) gap = min(gap, abs(o.x - h.x)); }      // not for the rolls
        wave = max(wave, smoothstep(0.18, 0.32, gap) * h.z * bell(far - 0.04 - 1.25 * h.x, 0.10 + 0.05 * h.x) * exp(-h.x * 1.9));
    }
    float shiver = 0.5 + 0.5 * sin(d.x * 9.0 + 2.0 * sin(d.y * 7.0 + 3.0 * t)) * sin(d.z * 9.0 + 2.0 * sin(d.x * 6.0 - 2.0 * t));
    vec3 pud = deep * (0.50 * mat_puddle * wave + 0.09 * mat_puddle * exp(-far * 1.1) * mix(1.0, 2.2 * shiver * shiver, clamp(gBass + gBuild, 0.0, 1.0)));
    pud *= smoothstep(0.0, 0.07, C.x + 0.02);                                                             // a dark line round the creature
    return mix(pud, col, mask);
}
'''

CORN = dict(
    name='Cornstarch', field=(0, 0), hist=25, look=L.PLAIN, without=('mat_chunk', 'mat_dot'),
    desc='Cornstarch and water on a loud speaker: solid when it is hit, liquid when it is left alone. A pale blob throws up fat fingers with every kick, strikes a new pose on '
         'each one and hops along. One, two, or a colony of 4, 6 or 12 that covers the ball like tiles; every creature has a body and a dance of its own, and each colour listens to another instrument. In a breakdown it slumps into a puddle, on a drop the fingers grab the whole ball.',
    inputs=[f('mat_squeeze', 'Creature Squeeze', 0.0, 2.0, 1.0), f('mat_variety', 'Creature Variety', 0.0, 1.0, 0.8), f('mat_fingers', 'Creature Fingers', 5.0, 9.0, 7.0), f('mat_len', 'Creature Reach', 0.3, 2.0, 1.0), f('mat_fat', 'Creature Fatness', 0.6, 1.6, 1.0),
            L.l('mat_count', 'Creature Population', ['One', 'Two', 'Four', 'Six', 'Twelve', 'New on every Drop'], 3), f('mat_puddle', 'Creature Puddle', 0.0, 2.0, 1.0), f('mat_dance', 'Creature Dance', 0.0, 2.0, 1.0), f('mat_crawl', 'Creature Crawl', 0.0, 3.0, 1.0),
            f('mat_kick', 'Audio Kick Jump', 0.0, 2.0, 1.0), f('mat_knobs', 'Audio Snare Knobs', 0.0, 1.5, 1.0), f('mat_shiver', 'Audio Hat Shiver', 0.0, 2.0, 1.0),
            f('mat_burst', 'Audio Drop Grab', 0.0, 1.5, 1.0)])

HELP = '''squeeze: They never overlap, they push. This is how much they swell with the music, until they are jammed against each other.
variety: How different the creatures are: size, fingers, poses, and the instrument they dance to (one colour the kick, one the snare, one the hi-hats). 0 = all alike, in step.
fingers: How many fingers it has. > Population One or Two
len: How far the fingers reach.
fat: How thick the fingers are.
count: How many creatures share the ball. Four, Six and Twelve cover it like tiles and dance as one. New on every Drop changes the number when the music drops.
puddle: Light of the puddle round it and of the waves that every kick sends through it.
dance: How far it leans on every kick. 0 = it stands straight.
crawl: How far it hops with every kick. 0 = it stays where it is.
kick: How hard a kick makes the fingers jump.
knobs: Knobs that pop up with the snare.
shiver: The fingers tremble with the hi-hats.
burst: When the music drops, the fingers grab the whole ball.
'''

if __name__ == '__main__':
    L.publish('cornstarch', dict(CORN, glsl='\n' + L.FIELD[L.FIELD.index('// is this hit'):] + GLSL), 'The creature from cornstarch on a loud speaker: kicks make it solid, it throws up fat fingers, strikes poses and hops along · a colony of up to 12, every one with a body, a dance and an instrument of its own · '
              'left alone it slumps into a puddle, on the drop it grabs the whole ball', HELP)
