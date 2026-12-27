/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "Harmonograph: on the rhombic triacontahedron sphere (LED matrix atlas, 30 droidmatrix fixtures). A thread of light woven round the whole ball by two pendulums, as the harmonographs of the 19th century drew the sound of musical intervals: a fifth swings 3:2, a major third 5:4. This one draws the interval that the music plays (the two strongest notes; without the note analysis of Pixelboss one figure after the other). Glowing pens race along the thread, the mids make it hum like a string, the crossings spark with the hi-hats, and an afterglow drifts off like smoke. Every kick pushes the pendulums, so the figure swings open and settles. In a breakdown it closes to a single trembling ring, and the drop flings it open into a new figure. In Shared Space each ball has its own interval, they turn against each other, and the pens leap from one to the other. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "NAME": "mat_figures",
            "LABEL": "Pendulum/Figure",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3,
                4,
                5,
                6,
                7
            ],
            "LABELS": [
                "From the music",
                "1:2 octave",
                "5:8",
                "4:7 seventh",
                "3:5 sixth",
                "4:5 third",
                "2:3 fifth",
                "5:7 tritone"
            ],
            "DEFAULT": 0
        },
        {
            "NAME": "mat_bars",
            "LABEL": "Pendulum/New Figure Every",
            "TYPE": "long",
            "VALUES": [
                2,
                4,
                8,
                16
            ],
            "LABELS": [
                "2 Bars",
                "4 Bars",
                "8 Bars",
                "16 Bars"
            ],
            "DEFAULT": 4
        },
        {
            "NAME": "mat_swing",
            "LABEL": "Pendulum/Opening",
            "TYPE": "float",
            "MIN": 0.2,
            "MAX": 1.4,
            "DEFAULT": 1.1
        },
        {
            "NAME": "mat_nest",
            "LABEL": "Pendulum/Nested Lines",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.5,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_turn",
            "LABEL": "Pendulum/Turning",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_lean",
            "LABEL": "Pendulum/Sway",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_pens",
            "LABEL": "Thread/Pens",
            "TYPE": "long",
            "VALUES": [
                1,
                2,
                3,
                4,
                6
            ],
            "LABELS": [
                "1",
                "2",
                "3",
                "4",
                "6"
            ],
            "DEFAULT": 3
        },
        {
            "NAME": "mat_pace",
            "LABEL": "Thread/Pen Speed",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_tail",
            "LABEL": "Thread/Pen Tail",
            "TYPE": "float",
            "MIN": 0.1,
            "MAX": 4.0,
            "DEFAULT": 1.1
        },
        {
            "NAME": "mat_line",
            "LABEL": "Thread/Glow",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.5
        },
        {
            "NAME": "mat_thick",
            "LABEL": "Thread/Thickness",
            "TYPE": "float",
            "MIN": 0.6,
            "MAX": 2.5,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_ghost",
            "LABEL": "Afterglow/Amount",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_after",
            "LABEL": "Afterglow/Time",
            "TYPE": "float",
            "MIN": 0.1,
            "MAX": 4.0,
            "DEFAULT": 0.9
        },
        {
            "NAME": "mat_smoke",
            "LABEL": "Afterglow/Drift",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_spread",
            "LABEL": "Color/Spread",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.5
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
            "NAME": "mat_push",
            "LABEL": "Audio/Kick Push",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_hum",
            "LABEL": "Audio/Hum",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.8
        },
        {
            "NAME": "mat_knots",
            "LABEL": "Audio/Crossing Sparks",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.8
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
            "NAME": "mat_notes",
            "LABEL": "Audio/Notes",
            "TYPE": "audioFFT",
            "MAX": 32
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
            "WIDTH": "192",
            "HEIGHT": "103"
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

const float MW = 192.0, MH = 103.0, MY = 96.0; const float ON = 96.0;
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
