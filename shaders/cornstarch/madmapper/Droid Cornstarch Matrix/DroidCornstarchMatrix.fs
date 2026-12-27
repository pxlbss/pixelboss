/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "Cornstarch: on the rhombic triacontahedron sphere (LED matrix atlas, 30 droidmatrix fixtures). Cornstarch and water on a loud speaker: solid when it is hit, liquid when it is left alone. A pale blob throws up fat fingers with every kick, strikes a new pose on each one and hops along. One, two, or a colony of 4, 6 or 12 that covers the ball like tiles; every creature has a body and a dance of its own, and each colour listens to another instrument. In a breakdown it slumps into a puddle, on a drop the fingers grab the whole ball. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "NAME": "mat_squeeze",
            "LABEL": "Creature/Squeeze",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_variety",
            "LABEL": "Creature/Variety",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.8
        },
        {
            "NAME": "mat_fingers",
            "LABEL": "Creature/Fingers",
            "TYPE": "float",
            "MIN": 5.0,
            "MAX": 9.0,
            "DEFAULT": 7.0
        },
        {
            "NAME": "mat_len",
            "LABEL": "Creature/Reach",
            "TYPE": "float",
            "MIN": 0.3,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_fat",
            "LABEL": "Creature/Fatness",
            "TYPE": "float",
            "MIN": 0.6,
            "MAX": 1.6,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_count",
            "LABEL": "Creature/Population",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3,
                4,
                5
            ],
            "LABELS": [
                "One",
                "Two",
                "Four",
                "Six",
                "Twelve",
                "New on every Drop"
            ],
            "DEFAULT": 3
        },
        {
            "NAME": "mat_puddle",
            "LABEL": "Creature/Puddle",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_dance",
            "LABEL": "Creature/Dance",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_crawl",
            "LABEL": "Creature/Crawl",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_palette",
            "LABEL": "Color/Palette",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3,
                4,
                5,
                6
            ],
            "LABELS": [
                "Journey",
                "Spectrum",
                "Aurora",
                "Ember",
                "Deep Sea",
                "Neon",
                "Opal"
            ],
            "DEFAULT": 0
        },
        {
            "NAME": "mat_hue",
            "LABEL": "Color/Shift",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "NAME": "mat_bright",
            "LABEL": "Master/Brightness",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_fft",
            "LABEL": "Audio/Spectrum",
            "TYPE": "audioFFT",
            "MAX": 32
        },
        {
            "NAME": "mat_gain",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 6.0,
            "DEFAULT": 1.2,
            "LABEL": "Audio/Gain"
        },
        {
            "NAME": "mat_thresh",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.15,
            "LABEL": "Audio/Bass Threshold"
        },
        {
            "NAME": "mat_kicks",
            "TYPE": "bool",
            "DEFAULT": true,
            "LABEL": "Audio/Detected Kicks"
        },
        {
            "NAME": "mat_kick",
            "LABEL": "Audio/Kick Jump",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_knobs",
            "LABEL": "Audio/Snare Knobs",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.5,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_shiver",
            "LABEL": "Audio/Hat Shiver",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_burst",
            "LABEL": "Audio/Drop Grab",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.5,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_build",
            "LABEL": "Audio/Build & Drop",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_host_beat",
            "TYPE": "bool",
            "DEFAULT": false,
            "LABEL": "Beat/From Player"
        },
        {
            "NAME": "mat_kick_age",
            "LABEL": "Beat/Kick Age",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 10.0,
            "DEFAULT": 10.0
        },
        {
            "NAME": "mat_snare_age",
            "LABEL": "Beat/Snare Age",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 10.0,
            "DEFAULT": 10.0
        },
        {
            "NAME": "mat_hat_age",
            "LABEL": "Beat/Hat Age",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 10.0,
            "DEFAULT": 10.0
        },
        {
            "LABEL": "Duo/Role",
            "NAME": "mat_duo_role",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3
            ],
            "LABELS": [
                "Single",
                "Sphere A",
                "Sphere B",
                "Centre"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Duo/Mode",
            "NAME": "mat_duo_mode",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3,
                4,
                5,
                6
            ],
            "LABELS": [
                "Shared Space",
                "Mirror",
                "Echo",
                "Unison",
                "Call & Response",
                "Split Frequencies",
                "Handover"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Duo/Distance",
            "NAME": "mat_duo_dist",
            "TYPE": "float",
            "MIN": 2.0,
            "MAX": 10.0,
            "DEFAULT": 3.0
        },
        {
            "LABEL": "Duo/Axis Angle",
            "NAME": "mat_duo_angle",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 360.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Duo/Echo Beats",
            "NAME": "mat_duo_echo",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 16.0,
            "DEFAULT": 2.0
        },
        {
            "LABEL": "Duo/Turn Kicks",
            "NAME": "mat_duo_turn",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 16.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Duo/Handover Beats",
            "NAME": "mat_duo_pass",
            "TYPE": "float",
            "MIN": 2.0,
            "MAX": 64.0,
            "DEFAULT": 8.0
        },
        {
            "LABEL": "Duo/Contrast",
            "NAME": "mat_duo_contrast",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.9
        },
        {
            "LABEL": "Duo/Beat Clock (player)",
            "NAME": "mat_duo_host_beat",
            "TYPE": "float",
            "MIN": -1.0,
            "MAX": 1000000.0,
            "DEFAULT": -1.0
        },
        {
            "LABEL": "Duo/Kick Clock (player)",
            "NAME": "mat_duo_host_kick",
            "TYPE": "float",
            "MIN": -1.0,
            "MAX": 1000000.0,
            "DEFAULT": -1.0
        },
        {
            "NAME": "mat_flipy",
            "TYPE": "bool",
            "DEFAULT": false,
            "LABEL": "Mapping/Flip Y"
        },
        {
            "LABEL": "Mapping/Show Panels",
            "NAME": "mat_debug",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Matrix/Flip X",
            "NAME": "mat_mx_flipx",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Matrix/Flip Y",
            "NAME": "mat_mx_flipy",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Matrix/Transpose",
            "NAME": "mat_mx_transpose",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Matrix/Snake",
            "NAME": "mat_mx_snake",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Matrix/Swap Grid X/Y",
            "NAME": "mat_mx_swap",
            "TYPE": "bool",
            "DEFAULT": true
        },
        {
            "LABEL": "Matrix/Test LED 1-8-64",
            "NAME": "mat_mx_test",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "NAME": "mat_mx_aa_x",
            "TYPE": "float",
            "MIN": -0.5,
            "MAX": 0.5,
            "DEFAULT": 0.0,
            "LABEL": "Matrix/Sub-LED X (player)"
        },
        {
            "NAME": "mat_mx_aa_y",
            "TYPE": "float",
            "MIN": -0.5,
            "MAX": 0.5,
            "DEFAULT": 0.0,
            "LABEL": "Matrix/Sub-LED Y (player)"
        }
    ],
    "PASSES": [
        {
            "TARGET": "lubbuf",
            "PERSISTENT": true,
            "FLOAT": true,
            "WIDTH": "32",
            "HEIGHT": "28"
        },
        {}
    ]
}*/

const float PI  = 3.14159265;
const float TAU = 6.28318531;

// ---------- Duo: two spheres that correspond ----------
vec3 duoAxis() { float a = radians(mat_duo_angle); return vec3(cos(a), sin(a), 0.0); }   // line from A to B (horizontal)
vec3 duoCenter(int role) {                                   // world position of a sphere (radius 1)
    if (role == 1) return -duoAxis() * mat_duo_dist * 0.5;
    if (role == 2) return  duoAxis() * mat_duo_dist * 0.5;
    return vec3(0.0);
}
bool duoShared() { return mat_duo_role > 0 && mat_duo_mode == 0; }
float duoShift() { return (mat_duo_role >= 2 && mat_duo_mode == 2) ? mat_duo_echo * (mat_duo_role == 3 ? 0.5 : 1.0) : 0.0; }   // echo, in beats (centre body: half)
vec3 duoTurn(vec3 d, float deg) { float a = radians(deg), c = cos(a), s = sin(a); return vec3(c * d.x - s * d.y, s * d.x + c * d.y, d.z); }   // around the vertical axis
vec3 duoDir(vec3 dir) {
    if (mat_duo_role == 0) return dir;
    if (mat_duo_mode == 0) return duoTurn(dir, mat_duo_role == 2 ? 180.0 : mat_duo_role == 3 ? 90.0 : 0.0);   // shared: A shows the front of the pattern, B the back, undistorted; what leaves A on the right enters B on the left
    if (mat_duo_mode == 1 && mat_duo_role == 2) { vec3 a = duoAxis(); return dir - 2.0 * dot(dir, a) * a; }   // mirror
    return dir;
}

// ---------- Audio ----------
// Droid Player beat detection in use (the player sets mat_host_beat; "Detected Kicks" switches it off)
bool hostBeat() { return mat_host_beat && mat_kicks; }
float fftRaw(float x) {
    return clamp(IMG_NORM_PIXEL(mat_fft, vec2(clamp(x, 0.0, 1.0), 0.5)).r * mat_gain, 0.0, 1.5);
}
// >>> duo modes: generated by tools/duo.py
// Duo Modes 4 to 6: both spheres show the same shader, but take turns, share the music, or pass the energy on
vec3 gDuoDir = vec3(0.0, 0.0, 1.0);                          // true place of this LED on its sphere
bool gDuoLit = false;                                        // a picture, not a test pattern
bool duoPlay() { return mat_duo_role > 0 && mat_duo_mode > 3; }
// whose turn it is (x: 1 = A, 2 = B), for how long (y), and how long a turn lasts (z)
vec3 duoWho() {
    bool call = mat_duo_mode == 4;
    float n = call ? max(floor(mat_duo_turn + 0.5), 1.0) : max(floor(mat_duo_pass + 0.5), 2.0);
    float host = call ? mat_duo_host_kick : mat_duo_host_beat, c = host >= 0.0 ? host : TIME * 2.0;
    float k = floor((c + 0.001) / n);
    return vec3(1.0 + mod(k, 2.0), max(c - k * n, 0.0), n);
}
// how much of the music a sphere hears
float duoHear(int role) {
    if (mat_duo_mode == 5) return 1.0;
    vec3 w = duoWho();
    if (role == 3) return 0.7;
    bool mine = abs(float(role) - w.x) < 0.5;
    if (mat_duo_mode == 4) return mine ? 1.0 : 1.0 - 0.95 * mat_duo_contrast;
    return mine ? max(mix(0.55, 1.15, w.y / w.z), 1.15 * exp(-w.y * 0.5)) : 1.0 - 0.95 * mat_duo_contrast;
}
float fftAt(float x) {
    if (PASSINDEX == 0) return fftRaw(x);                    // the shared memory hears everything
    if (!duoPlay()) return fftRaw(x);
    if (mat_duo_mode == 5) {                                 // A dances to the bass alone, B to the hi-hats alone: what a shader does on a kick, B does on a hat
        if (mat_duo_role == 1) return fftRaw(clamp(x, 0.0, 1.0) * 0.35);
        if (mat_duo_role == 2) return min(fftRaw(0.64 + 0.3 * clamp(x, 0.0, 1.0)) * 1.4, 1.5);
        return fftRaw(0.2 + 0.4 * clamp(x, 0.0, 1.0));
    }
    return min(fftRaw(x) * duoHear(mat_duo_role), 1.5);
}
// <<< duo modes
// is there music? 0 = silence. The picture only dips between the hits while something is playing
float music() { return smoothstep(0.03, 0.15, (fftRaw(0.03) + fftRaw(0.12) + fftRaw(0.3) + fftRaw(0.55) + fftRaw(0.75)) / 5.0); }
// kick on the whole picture: darker between the kicks, so the hit has room to stand out (a = amount)
float hitLevel(float a, float kick) { return mix(1.0, mix(1.0 - 0.6 * a, 1.0 + 0.4 * a, kick), music()); }

// ---------- helpers ----------
vec3 hsv(float h, float s, float v) {
    vec3 p = abs(fract(vec3(h) + vec3(0.0, 2.0 / 3.0, 1.0 / 3.0)) * 6.0 - 3.0);
    return v * mix(vec3(1.0), clamp(p - 1.0, 0.0, 1.0), s);
}
float h1(float n) { return fract(sin(n * 12.9898 + 4.1) * 43758.5453); }
float hash3(vec3 p) {
    p = fract(p * 0.3183099 + vec3(0.1, 0.2, 0.3));
    p *= 17.0;
    return fract(p.x * p.y * p.z * (p.x + p.y + p.z));
}
float vnoise(vec3 x) {
    vec3 i = floor(x);
    vec3 f = fract(x);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(mix(hash3(i + vec3(0, 0, 0)), hash3(i + vec3(1, 0, 0)), f.x),
                   mix(hash3(i + vec3(0, 1, 0)), hash3(i + vec3(1, 1, 0)), f.x), f.y),
               mix(mix(hash3(i + vec3(0, 0, 1)), hash3(i + vec3(1, 0, 1)), f.x),
                   mix(hash3(i + vec3(0, 1, 1)), hash3(i + vec3(1, 1, 1)), f.x), f.y), f.z);
}
float sq(float x) { return x * x; }
float wrapA(float a) { return a - TAU * floor((a + PI) / TAU); }   // angle into -PI .. PI

const float MW = 32.0, MH = 28.0, MY = 0.0;
// ---------- shared by all shaders of tools/make_lubdub.py ----------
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

vec4 lubColor(vec3 dir) {
    listen();
    vec3 d = dir;                                            // Shared Space: the true place; Mirror: B is A's mirror image
    if (mat_duo_mode == 1 && mat_duo_role == 2) { vec3 a = duoAxis(); d = dir - 2.0 * dot(dir, a) * a; }
    vec3 col = max(vis(d), 0.0);
    float bt = beatNow(), pulse = exp(-fract(bt * (gBuild > 0.6 ? 2.0 : 1.0)) * 2.5);
    col *= mix(1.0, 0.62 + 0.75 * pulse, clamp(0.8 * gBuild * mat_build, 0.0, 1.0));   // the build-up: the light starts to breathe, then pant
    col *= 1.0 + 1.4 * mat_build * exp(-gDrop * 2.2) * gMusic;                          // the drop
    col *= 1.5 * mat_bright;
    float mx = max(col.r, max(col.g, col.b));                                            // soft limit that keeps the colour: only real white turns white
    return vec4(mix(1.0 - exp(-col), col * (1.0 - exp(-mx)) / max(mx, 1e-4), 0.8), 1.0);
}

mat3 panelM(int i) {   // columns: start corner S, run direction e1, next column e2 (inradius = 1)
    if (i == 0) return mat3(0.0862, -0.6438, -0.8507, -0.5854, -0.2816, 0.3253, -0.0870, 0.6440, -0.3248);   // A1
    if (i == 1) return mat3(0.0862, -0.6438, -0.8507, 0.6396, -0.1165, 0.3245, -0.5854, -0.2816, 0.3253);   // A2
    if (i == 2) return mat3(0.1403, -1.0419, -0.2010, 0.5854, 0.2816, -0.3253, 0.0005, -0.0001, 0.7265);   // A3
    if (i == 3) return mat3(-0.4987, -0.9255, 0.2011, -0.0005, 0.0001, -0.7265, 0.6396, -0.1165, 0.3245);   // A4
    if (i == 4) return mat3(-0.4987, -0.9255, 0.2011, -0.4485, 0.4700, 0.3253, -0.0005, 0.0001, -0.7265);   // A5
    if (i == 5) return mat3(-0.3077, -0.5720, 0.8508, -0.6396, 0.1165, -0.3245, 0.4485, -0.4700, -0.3253);   // A6
    if (i == 6) return mat3(-0.3077, -0.5720, 0.8508, 0.4485, -0.4700, -0.3253, 0.3085, 0.5720, 0.3248);   // A7
    if (i == 7) return mat3(-0.3077, -0.5720, 0.8508, 0.3085, 0.5720, 0.3248, -0.6396, 0.1165, -0.3245);   // A8
    if (i == 8) return mat3(0.6387, -0.1162, -0.8511, 0.0870, -0.6440, 0.3248, -0.6396, 0.1165, -0.3245);   // B1
    if (i == 9) return mat3(0.3077, 0.5723, -0.8508, 0.6396, -0.1165, 0.3245, -0.3085, -0.5720, -0.3248);   // B2
    if (i == 10) return mat3(0.6387, -0.1162, -0.8511, 0.3085, 0.5720, 0.3248, 0.0870, -0.6440, 0.3248);   // B3
    if (i == 11) return mat3(0.7263, -0.7604, 0.2003, -0.0005, 0.0001, -0.7265, 0.3085, 0.5720, 0.3248);   // B4
    if (i == 12) return mat3(1.0343, -0.1883, -0.2015, -0.0870, 0.6440, -0.3248, 0.0005, -0.0001, 0.7265);   // B5
    if (i == 13) return mat3(0.9478, 0.4557, 0.2002, -0.4485, 0.4700, 0.3253, 0.0870, -0.6440, 0.3248);   // B6
    if (i == 14) return mat3(0.7263, -0.7604, 0.2003, 0.3085, 0.5720, 0.3248, -0.5854, -0.2816, 0.3253);   // B7
    if (i == 15) return mat3(0.4494, -0.4699, 0.8503, 0.5854, 0.2816, -0.3253, -0.4485, 0.4700, 0.3253);   // B8
    if (i == 16) return mat3(-0.4494, 0.4702, -0.8502, 0.3085, 0.5720, 0.3248, 0.4485, -0.4700, -0.3253);   // C1
    if (i == 17) return mat3(0.4987, 0.9257, -0.2010, 0.4485, -0.4700, -0.3253, -0.6396, 0.1165, -0.3245);   // C2
    if (i == 18) return mat3(0.9478, 0.4557, 0.2002, -0.0005, 0.0001, -0.7265, -0.4485, 0.4700, 0.3253);   // C3
    if (i == 19) return mat3(-0.1403, 1.0421, 0.2011, 0.6396, -0.1165, 0.3245, -0.0005, 0.0001, -0.7265);   // C4
    if (i == 20) return mat3(-0.7263, 0.7606, -0.2002, 0.0005, -0.0001, 0.7265, 0.5854, 0.2816, -0.3253);   // C5
    if (i == 21) return mat3(-0.0862, 0.6441, 0.8508, 0.5854, 0.2816, -0.3253, -0.6396, 0.1165, -0.3245);   // C6
    if (i == 22) return mat3(0.5863, 0.2816, 0.8503, -0.0870, 0.6440, -0.3248, -0.5854, -0.2816, 0.3253);   // C7
    if (i == 23) return mat3(-0.5863, -0.2814, -0.8502, -0.4485, 0.4700, 0.3253, 0.5854, 0.2816, -0.3253);   // D1
    if (i == 24) return mat3(-0.5863, -0.2814, -0.8502, 0.0870, -0.6440, 0.3248, -0.4485, 0.4700, 0.3253);   // D2
    if (i == 25) return mat3(-0.7263, 0.7606, -0.2002, 0.5854, 0.2816, -0.3253, -0.3085, -0.5720, -0.3248);   // D3
    if (i == 26) return mat3(-0.7263, 0.7606, -0.2002, -0.3085, -0.5720, -0.3248, 0.0005, -0.0001, 0.7265);   // D4
    if (i == 27) return mat3(-1.0343, 0.1885, 0.2016, -0.0005, 0.0001, -0.7265, 0.0870, -0.6440, 0.3248);   // D5
    if (i == 28) return mat3(-0.6387, 0.1165, 0.8512, -0.0870, 0.6440, -0.3248, -0.3085, -0.5720, -0.3248);   // D6
    return mat3(-0.0862, 0.6441, 0.8508, -0.6396, 0.1165, -0.3245, 0.0870, -0.6440, 0.3248);   // D7
}


// Per-panel orientation fix for the matrix fixtures (a panel mounted turned or mirrored)
float panelOrient(int i) {
    return 0.0;
}

vec2 panelFix(vec2 l, int i) {
    float o = panelOrient(i);
    if (o >= 3.5) { l.x = 1.0 - l.x; o -= 4.0; }
    if (o > 0.5 && o < 1.5) l = vec2(1.0 - l.y, l.x);
    else if (o > 1.5 && o < 2.5) l = vec2(1.0 - l.x, 1.0 - l.y);
    else if (o > 2.5) l = vec2(l.y, 1.0 - l.x);
    return clamp(l, 0.0, 0.999);
}
// matrix fixture: tile pixel -> LED number k (data order) -> position on the panel
vec2 matrixToUV(vec2 local, out float k) {
    float mc = min(floor(local.x * 8.0), 7.0), mr = min(floor(local.y * 8.0), 7.0);
    if (mat_mx_flipx) mc = 7.0 - mc;
    if (mat_mx_flipy) mr = 7.0 - mr;
    if (mat_mx_transpose) { float t_ = mc; mc = mr; mr = t_; }
    k = mr * 8.0 + ((mat_mx_snake && mod(mr, 2.0) > 0.5) ? 7.0 - mc : mc);
    float r = floor(k / 8.0), c = mod(k, 8.0);
    float cc = mod(r, 2.0) > 0.5 ? 7.0 - c : c;              // panels are wired column by column in a serpentine
    return vec2((cc + 0.5 + mat_mx_aa_x) / 8.0, (r + 0.5 + mat_mx_aa_y) / 8.0);   // + sub-LED offset (player antialiasing)
}
vec4 matrixTest(float k) {
    if (k < 0.5) return vec4(1.0);                              // LED 1: white
    if (k < 7.5) return vec4(vec3(0.3), 1.0);                   // LED 2-8: grey (first column)
    if (k > 62.5) return vec4(1.0, 0.0, 0.0, 1.0);              // LED 64: red
    return vec4(0.0, 0.0, 0.0, 1.0);
}
// LED atlas: 6 x 5 tiles, each tile is one panel (A1 … D7), u along the run direction, v towards the next column
void atlasLookup(vec2 tc, out int pi, out vec2 uv) {
    vec2 c = vec2(tc.x, mat_flipy ? tc.y : 1.0 - tc.y) * vec2(6.0, 5.0);
    vec2 cell = clamp(floor(c), vec2(0.0), vec2(5.0, 4.0));
    float k_;
    uv = matrixToUV(panelFix(c - cell, int(cell.y) * 6 + int(cell.x)), k_);
    pi = int(cell.y) * 6 + int(cell.x);
}
vec4 debugPanels(int pi, vec3 dir) {
    vec3 c = hsv(float(pi) / 30.0, 0.8, 0.8);
    if (dir.z > 0.93) c = vec3(1.0);                 // white = hanging point
    return vec4(c, 1.0);
}

vec4 duoPicture(vec2 texCoord) {
    if (PASSINDEX == 0) return stateUpdate();                 // pass 0: the memory
    int pi; vec2 uv;
    atlasLookup(texCoord, pi, uv);
    if (mat_mx_test) { vec2 c_ = vec2(texCoord.x, mat_flipy ? texCoord.y : 1.0 - texCoord.y) * vec2(6.0, 5.0); float kk; matrixToUV(panelFix(c_ - floor(c_), int(floor(c_.y)) * 6 + int(floor(c_.x))), kk); return matrixTest(kk); }
    mat3 P = panelM(pi);
    vec3 dir = normalize(P[0] + P[1] * uv.x + P[2] * uv.y);   // true position of the LED on the body
    gDuoDir = dir; gDuoLit = !mat_debug;                       // duo modes: the place before any Duo turn
    if (mat_debug) return debugPanels(pi, dir);
    float colat = acos(clamp(dir.z, -1.0, 1.0)) / PI;          // 0 = hanging point, 1 = bottom

    return lubColor(dir);
}

// >>> duo modes: generated by tools/duo.py
// the light of the mode, over the finished picture, so it also shows in shaders that hardly listen to the music
vec3 duoLight(vec3 c) {
    float k = mat_duo_contrast;
    vec3 ax = vec3(cos(radians(mat_duo_angle)), sin(radians(mat_duo_angle)), 0.0);      // from A to B
    if (mat_duo_mode == 5) {
        float lo = (fftRaw(0.02) + fftRaw(0.05) + fftRaw(0.09)) / 3.0;
        float mi = (fftRaw(0.25) + fftRaw(0.32) + fftRaw(0.4)) / 3.0;
        float hi = (fftRaw(0.66) + fftRaw(0.72) + fftRaw(0.8)) / 3.0;
        float on = smoothstep(0.03, 0.15, (lo + mi + hi) / 3.0) * k;                       // in silence both are simply lit
        if (mat_duo_role == 1) return c * mix(1.0, 0.2 + 1.15 * smoothstep(0.1, 0.9, lo), on);        // A: heavy, the whole ball at once
        if (mat_duo_role == 3) return c * mix(1.0, 0.4 + 0.8 * smoothstep(0.1, 0.8, mi), on);
        vec3 q = floor(gDuoDir * 13.0) + 0.5;                                                         // B: nervous, small patches glitter
        float h = fract(sin(dot(q, vec3(12.99, 78.23, 37.72)) + mod(floor(TIME * 16.0), 512.0) * 4.13) * 43758.5453);
        return c * mix(1.0, (0.25 + 1.2 * smoothstep(0.05, 0.7, hi)) * (0.5 + 1.6 * h * h), on);
    }
    vec3 w = duoWho();
    bool mine = abs(float(mat_duo_role) - w.x) < 0.5;
    if (mat_duo_mode == 4) {                                 // one speaks and flares up, the other listens in the dark
        if (mat_duo_role == 3) return c * mix(1.0, 0.45 + 0.6 * exp(-w.y * 3.5), k);
        return c * mix(1.0, mine ? 1.0 + 0.5 * exp(-w.y * 3.5) : 0.04 + 0.7 * exp(-w.y * 6.0), k);
    }
    // Handover: the energy grows on one sphere, gathers on the side that faces the other, jumps over and bursts there
    float l, edge = 0.0;
    if (mat_duo_role == 3) {                                 // a body in the middle: the spark crosses it
        bool soon = w.y > w.z * 0.5;
        float q = soon ? w.y - w.z : w.y;
        float s = dot(gDuoDir, ax) * ((w.x < 1.5) == soon ? 1.0 : -1.0);
        edge = exp(-pow((s - q * 4.0) / 0.3, 2.0));
        l = 0.3;
    } else {
        float s = dot(gDuoDir, ax) * (mat_duo_role == 1 ? 1.0 : -1.0);                     // 1 = the side that faces the other sphere
        if (mine) {
            float f = 1.15 - 2.3 * min(w.y / 0.8, 1.0);                                     // the spark runs in from the near side
            float lit = smoothstep(f - 0.12, f + 0.12, s);
            edge = exp(-pow((s - f) / 0.16, 2.0)) * (1.0 - smoothstep(0.6, 0.9, w.y));
            l = (0.4 + 0.6 * w.y / w.z + 1.0 * exp(-w.y * 1.1)) * lit;                      // burst, calm down, charge again
            float e = clamp(w.y - w.z + 1.0, 0.0, 1.0), g = -1.2 + 2.3 * e * e;             // the last beat: everything moves to the near side
            l *= smoothstep(g - 0.12, g + 0.12, s) * (1.0 + 0.9 * e);
            edge = max(edge, e * exp(-pow((s - g) / 0.16, 2.0)));
        } else l = 0.04;                                      // empty, waits for the spark
    }
    vec3 spark = mix(vec3(1.0), c / max(max(c.r, max(c.g, c.b)), 1e-3), 0.35);
    return c * mix(1.0, l, k) + spark * edge * 0.6 * k * min(mat_bright, 1.0);
}
vec4 materialColorForPixel(vec2 texCoord) {
    if (mat_mx_swap) texCoord = vec2(1.0 - texCoord.y, 1.0 - texCoord.x);   // input shows the grid transposed
    vec4 c = duoPicture(texCoord);
    if (gDuoLit && duoPlay()) c.rgb = duoLight(c.rgb);
    return c;
}
// <<< duo modes
