/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "Equalizer: on the rhombic triacontahedron sphere (LED matrix atlas, 30 droidmatrix fixtures). Four ways to see the frequencies. Sunflower: 32 bands sit like the seeds of a sunflower whose arms wind and unwind; each is a whirl of nested squares that swells with its band, pushes its neighbours aside and turns a quarter on every hit, the inner rings trailing behind. Spiral: all frequencies on one ribbon from the bass pole to the treble pole; a needle writes the last bar into it, so a steady beat becomes a standing figure. Ridges: the spectrum as mountain lines that roll over the ball. Meter: every panel is one band and fills up. Every band is measured against its own loudest, so quiet ones move as much as loud ones. In Shared Space the bass of both balls sits where they face each other. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "NAME": "mat_view",
            "LABEL": "View/Style",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3,
                4
            ],
            "LABELS": [
                "Change on Drop",
                "Sunflower",
                "Spiral",
                "Ridges",
                "Meter"
            ],
            "DEFAULT": 0
        },
        {
            "NAME": "mat_size",
            "LABEL": "View/Size",
            "TYPE": "float",
            "MIN": 0.4,
            "MAX": 1.8,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_wind",
            "LABEL": "View/Winding",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_spin",
            "LABEL": "View/Spin",
            "TYPE": "float",
            "MIN": -3.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_run",
            "LABEL": "View/Flow Speed",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_roam",
            "LABEL": "View/Axis Sway",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.5,
            "DEFAULT": 0.6
        },
        {
            "NAME": "mat_peak",
            "LABEL": "Meter/Peak Hold",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_lag",
            "LABEL": "Sunflower/Twist",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_turns",
            "LABEL": "Spiral/Turns",
            "TYPE": "float",
            "MIN": 4.0,
            "MAX": 10.0,
            "DEFAULT": 7.0
        },
        {
            "NAME": "mat_lines",
            "LABEL": "Ridges/Lines",
            "TYPE": "float",
            "MIN": 5.0,
            "MAX": 14.0,
            "DEFAULT": 9.0
        },
        {
            "NAME": "mat_fill",
            "LABEL": "Meter/Fill",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Up, row by row",
                "Out from the centre",
                "Up, level like water"
            ],
            "DEFAULT": 0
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
            "DEFAULT": 1
        },
        {
            "NAME": "mat_flow",
            "LABEL": "Color/Drift",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 1.0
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
            "NAME": "mat_low",
            "LABEL": "Audio/Lowest Band",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 0.5,
            "DEFAULT": 0.0
        },
        {
            "NAME": "mat_high",
            "LABEL": "Audio/Highest Band",
            "TYPE": "float",
            "MIN": 0.5,
            "MAX": 1.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_burst",
            "LABEL": "Audio/Drop Burst",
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
            "NAME": "mat_bpm",
            "LABEL": "Beat/BPM",
            "TYPE": "float",
            "MIN": 40.0,
            "MAX": 240.0,
            "DEFAULT": 120.0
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
            "HEIGHT": "274"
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

const float MW = 32.0, MH = 274.0, MY = 0.0;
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

mat3 eqPanel(int i) {   // columns: start corner, run direction, next column (inradius 1)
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

float bandRank(int i) {   // 0 = lowest panel (bass) .. 29 = top (treble)
    if (i == 0) return 0.0;
    if (i == 1) return 6.0;
    if (i == 2) return 13.0;
    if (i == 3) return 12.0;
    if (i == 4) return 11.0;
    if (i == 5) return 20.0;
    if (i == 6) return 26.0;
    if (i == 7) return 25.0;
    if (i == 8) return 1.0;
    if (i == 9) return 2.0;
    if (i == 10) return 7.0;
    if (i == 11) return 14.0;
    if (i == 12) return 15.0;
    if (i == 13) return 22.0;
    if (i == 14) return 21.0;
    if (i == 15) return 27.0;
    if (i == 16) return 3.0;
    if (i == 17) return 8.0;
    if (i == 18) return 16.0;
    if (i == 19) return 17.0;
    if (i == 20) return 18.0;
    if (i == 21) return 23.0;
    if (i == 22) return 28.0;
    if (i == 23) return 4.0;
    if (i == 24) return 5.0;
    if (i == 25) return 9.0;
    if (i == 26) return 19.0;
    if (i == 27) return 10.0;
    if (i == 28) return 24.0;
    return 29.0;
}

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
