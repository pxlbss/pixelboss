/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "Sound-reactive scan planes for the rhombic triacontahedron sphere (LED matrix atlas, 30 droidmatrix fixtures), built from the Planes pattern of Lines. Sound Planes: parallel planes scan vertically, horizontally or both at once, each scan moved by its own part of the music (e.g. kick drives the vertical scan, bass the horizontal one), with a wobble that follows the music. BZA: every kick sends one plane down the sphere, every bass hit one plane across it, claps and hi-hats send dimmer rings over the surface. Hits are detected in a small persistent state pass (ISF PASSES); hosts without persistent buffers fall back to planes that follow the level envelope. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "LABEL": "Scan/Mode",
            "NAME": "mat_mode",
            "TYPE": "long",
            "VALUES": [
                0,
                1
            ],
            "LABELS": [
                "Sound Planes",
                "BZA"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Scan/Direction",
            "NAME": "mat_scan",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Vertical",
                "Horizontal",
                "Both"
            ],
            "DEFAULT": 2
        },
        {
            "LABEL": "Scan/Count",
            "NAME": "mat_count",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 8.0,
            "DEFAULT": 3.0
        },
        {
            "LABEL": "Scan/Width (LEDs)",
            "NAME": "mat_width",
            "TYPE": "float",
            "MIN": 0.3,
            "MAX": 4.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Scan/Softness",
            "NAME": "mat_soft",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Scan/Horizontal Angle",
            "NAME": "mat_hangle",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 360.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Motion/Speed",
            "NAME": "mat_speed",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Motion/Vertical Drive",
            "NAME": "mat_vdrive",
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
                "Constant",
                "Amplitude",
                "Bass",
                "Kick",
                "Mids",
                "Highs"
            ],
            "DEFAULT": 3
        },
        {
            "LABEL": "Motion/Horizontal Drive",
            "NAME": "mat_hdrive",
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
                "Constant",
                "Amplitude",
                "Bass",
                "Kick",
                "Mids",
                "Highs"
            ],
            "DEFAULT": 2
        },
        {
            "LABEL": "Motion/Drive Amount",
            "NAME": "mat_drive_amt",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 6.0,
            "DEFAULT": 3.0
        },
        {
            "LABEL": "Wobble/Amount",
            "NAME": "mat_wob",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.3
        },
        {
            "LABEL": "Wobble/Drive",
            "NAME": "mat_wob_drive",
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
                "Constant",
                "Amplitude",
                "Bass",
                "Kick",
                "Mids",
                "Highs"
            ],
            "DEFAULT": 4
        },
        {
            "LABEL": "Wobble/Waves",
            "NAME": "mat_wob_waves",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 8.0,
            "DEFAULT": 3.0
        },
        {
            "LABEL": "Wobble/Speed",
            "NAME": "mat_wob_speed",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "BZA/Travel Time",
            "NAME": "mat_travel",
            "TYPE": "float",
            "MIN": 0.15,
            "MAX": 3.0,
            "DEFAULT": 0.7
        },
        {
            "LABEL": "BZA/Kick Direction",
            "NAME": "mat_kdir",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Down",
                "Up",
                "Alternate"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "BZA/Bass Direction",
            "NAME": "mat_bdir",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3
            ],
            "LABELS": [
                "Left to Right",
                "Right to Left",
                "Alternate",
                "Random Angle"
            ],
            "DEFAULT": 2
        },
        {
            "LABEL": "BZA/Ring Source",
            "NAME": "mat_ring_src",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Claps",
                "Hi-Hats",
                "Claps + Hi-Hats"
            ],
            "DEFAULT": 2
        },
        {
            "LABEL": "BZA/Ring Level",
            "NAME": "mat_ring_level",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.35
        },
        {
            "LABEL": "BZA/Trail",
            "NAME": "mat_trail",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.3
        },
        {
            "NAME": "mat_fft",
            "LABEL": "Audio/Spectrum",
            "TYPE": "audioFFT",
            "MAX": 32
        },
        {
            "LABEL": "Audio/Gain",
            "NAME": "mat_gain",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 6.0,
            "DEFAULT": 1.5
        },
        {
            "LABEL": "Audio/Kick Sensitivity",
            "NAME": "mat_kick_sens",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Audio/Bass Sensitivity",
            "NAME": "mat_bass_sens",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Audio/Ring Sensitivity",
            "NAME": "mat_ring_sens",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Audio/React Brightness",
            "NAME": "mat_audio_react",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.3
        },
        {
            "LABEL": "Audio/React Width",
            "NAME": "mat_audio_width",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Color/Vertical",
            "NAME": "mat_vcolor",
            "TYPE": "color",
            "DEFAULT": [
                1.0,
                1.0,
                1.0,
                1.0
            ]
        },
        {
            "LABEL": "Color/Horizontal",
            "NAME": "mat_hcolor",
            "TYPE": "color",
            "DEFAULT": [
                1.0,
                1.0,
                1.0,
                1.0
            ]
        },
        {
            "LABEL": "Color/Rings",
            "NAME": "mat_rcolor",
            "TYPE": "color",
            "DEFAULT": [
                1.0,
                1.0,
                1.0,
                1.0
            ]
        },
        {
            "LABEL": "Color/Background",
            "NAME": "mat_background",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 0.3,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Master/Brightness",
            "NAME": "mat_bright",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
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
            "LABEL": "Mapping/Flip Y",
            "NAME": "mat_flipy",
            "TYPE": "bool",
            "DEFAULT": false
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
            "TARGET": "evbuf",
            "PERSISTENT": true,
            "FLOAT": true,
            "WIDTH": "32",
            "HEIGHT": "1"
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
// turns this sphere's direction + time into the world point + time the effect is evaluated at
vec3 duoPoint(vec3 dir, inout float s) {
    if (mat_duo_role == 0) return dir;
    if (mat_duo_mode == 0) return duoCenter(mat_duo_role) + dir;                       // shared space
    if (mat_duo_role == 2 && mat_duo_mode == 1) { vec3 a = duoAxis(); return dir - 2.0 * dot(dir, a) * a; }   // mirror
    if (mat_duo_role >= 2 && mat_duo_mode == 2) s -= mat_duo_echo * (mat_duo_role == 3 ? 0.5 : 1.0);   // echo (the centre body: half the delay)
    return dir;
}

float duoShift() { return (mat_duo_role >= 2 && mat_duo_mode == 2) ? mat_duo_echo * (mat_duo_role == 3 ? 0.5 : 1.0) : 0.0; }   // echo, in beats (centre body: half)
vec3 duoTurn(vec3 d, float deg) { float a = radians(deg), c = cos(a), s = sin(a); return vec3(c * d.x - s * d.y, s * d.x + c * d.y, d.z); }   // around the vertical axis
vec3 duoDir(vec3 dir) {
    if (mat_duo_role == 0) return dir;
    if (mat_duo_mode == 0) return duoTurn(dir, mat_duo_role == 2 ? 180.0 : mat_duo_role == 3 ? 90.0 : 0.0);   // shared: A shows the front of the pattern, B the back, undistorted; what leaves A on the right enters B on the left
    if (mat_duo_mode == 1 && mat_duo_role == 2) { vec3 a = duoAxis(); return dir - 2.0 * dot(dir, a) * a; }   // mirror
    return dir;
}
const float LEDU = 0.08;          // spacing of two LEDs on the sphere (radians, approx.)

float fftRaw(float x) { return clamp(IMG_NORM_PIXEL(mat_fft, vec2(clamp(x, 0.0, 1.0), 0.5)).r * mat_gain, 0.0, 1.5); }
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
float tri(float x) { return abs(fract(x * 0.5) * 2.0 - 1.0) * 2.0 - 1.0; }          // triangle wave -1..1
float line_(float d, float w) { return 1.0 - smoothstep(w, w + mat_soft * LEDU + 1e-4, d); }   // hard line, optionally soft

mat3 panelM(int i) {
    if (i == 0) return mat3(0.0862, -0.6438, -0.8507, -0.5854, -0.2816, 0.3253, -0.0870, 0.6440, -0.3248);
    if (i == 1) return mat3(0.0862, -0.6438, -0.8507, 0.6396, -0.1165, 0.3245, -0.5854, -0.2816, 0.3253);
    if (i == 2) return mat3(0.1403, -1.0419, -0.2010, 0.5854, 0.2816, -0.3253, 0.0005, -0.0001, 0.7265);
    if (i == 3) return mat3(-0.4987, -0.9255, 0.2011, -0.0005, 0.0001, -0.7265, 0.6396, -0.1165, 0.3245);
    if (i == 4) return mat3(-0.4987, -0.9255, 0.2011, -0.4485, 0.4700, 0.3253, -0.0005, 0.0001, -0.7265);
    if (i == 5) return mat3(-0.3077, -0.5720, 0.8508, -0.6396, 0.1165, -0.3245, 0.4485, -0.4700, -0.3253);
    if (i == 6) return mat3(-0.3077, -0.5720, 0.8508, 0.4485, -0.4700, -0.3253, 0.3085, 0.5720, 0.3248);
    if (i == 7) return mat3(-0.3077, -0.5720, 0.8508, 0.3085, 0.5720, 0.3248, -0.6396, 0.1165, -0.3245);
    if (i == 8) return mat3(0.6387, -0.1162, -0.8511, 0.0870, -0.6440, 0.3248, -0.6396, 0.1165, -0.3245);
    if (i == 9) return mat3(0.3077, 0.5723, -0.8508, 0.6396, -0.1165, 0.3245, -0.3085, -0.5720, -0.3248);
    if (i == 10) return mat3(0.6387, -0.1162, -0.8511, 0.3085, 0.5720, 0.3248, 0.0870, -0.6440, 0.3248);
    if (i == 11) return mat3(0.7263, -0.7604, 0.2003, -0.0005, 0.0001, -0.7265, 0.3085, 0.5720, 0.3248);
    if (i == 12) return mat3(1.0343, -0.1883, -0.2015, -0.0870, 0.6440, -0.3248, 0.0005, -0.0001, 0.7265);
    if (i == 13) return mat3(0.9478, 0.4557, 0.2002, -0.4485, 0.4700, 0.3253, 0.0870, -0.6440, 0.3248);
    if (i == 14) return mat3(0.7263, -0.7604, 0.2003, 0.3085, 0.5720, 0.3248, -0.5854, -0.2816, 0.3253);
    if (i == 15) return mat3(0.4494, -0.4699, 0.8503, 0.5854, 0.2816, -0.3253, -0.4485, 0.4700, 0.3253);
    if (i == 16) return mat3(-0.4494, 0.4702, -0.8502, 0.3085, 0.5720, 0.3248, 0.4485, -0.4700, -0.3253);
    if (i == 17) return mat3(0.4987, 0.9257, -0.2010, 0.4485, -0.4700, -0.3253, -0.6396, 0.1165, -0.3245);
    if (i == 18) return mat3(0.9478, 0.4557, 0.2002, -0.0005, 0.0001, -0.7265, -0.4485, 0.4700, 0.3253);
    if (i == 19) return mat3(-0.1403, 1.0421, 0.2011, 0.6396, -0.1165, 0.3245, -0.0005, 0.0001, -0.7265);
    if (i == 20) return mat3(-0.7263, 0.7606, -0.2002, 0.0005, -0.0001, 0.7265, 0.5854, 0.2816, -0.3253);
    if (i == 21) return mat3(-0.0862, 0.6441, 0.8508, 0.5854, 0.2816, -0.3253, -0.6396, 0.1165, -0.3245);
    if (i == 22) return mat3(0.5863, 0.2816, 0.8503, -0.0870, 0.6440, -0.3248, -0.5854, -0.2816, 0.3253);
    if (i == 23) return mat3(-0.5863, -0.2814, -0.8502, -0.4485, 0.4700, 0.3253, 0.5854, 0.2816, -0.3253);
    if (i == 24) return mat3(-0.5863, -0.2814, -0.8502, 0.0870, -0.6440, 0.3248, -0.4485, 0.4700, 0.3253);
    if (i == 25) return mat3(-0.7263, 0.7606, -0.2002, 0.5854, 0.2816, -0.3253, -0.3085, -0.5720, -0.3248);
    if (i == 26) return mat3(-0.7263, 0.7606, -0.2002, -0.3085, -0.5720, -0.3248, 0.0005, -0.0001, 0.7265);
    if (i == 27) return mat3(-1.0343, 0.1885, 0.2016, -0.0005, 0.0001, -0.7265, 0.0870, -0.6440, 0.3248);
    if (i == 28) return mat3(-0.6387, 0.1165, 0.8512, -0.0870, 0.6440, -0.3248, -0.3085, -0.5720, -0.3248);
    return mat3(-0.0862, 0.6441, 0.8508, -0.6396, 0.1165, -0.3245, 0.0870, -0.6440, 0.3248);
}
vec3 faceN(int i) {
    if (i == 0) return vec3(-0.2501, -0.4626, -0.8506);
    if (i == 1) return vec3(0.1133, -0.8430, -0.5259);
    if (i == 2) return vec3(0.4333, -0.9012, -0.0004);
    if (i == 3) return vec3(-0.1792, -0.9838, 0.0001);
    if (i == 4) return vec3(-0.7233, -0.6905, 0.0005);
    if (i == 5) return vec3(-0.4032, -0.7488, 0.5260);
    if (i == 6) return vec3(0.0708, -0.5210, 0.8506);
    if (i == 7) return vec3(-0.4732, -0.2277, 0.8510);
    if (i == 8) return vec3(0.3625, -0.3800, -0.8510);
    if (i == 9) return vec3(0.4732, 0.2280, -0.8509);
    if (i == 10) return vec3(0.8365, -0.1523, -0.5263);
    if (i == 11) return vec3(0.8803, -0.4743, -0.0006);
    if (i == 12) return vec3(0.9910, 0.1337, -0.0007);
    if (i == 13) return vec3(0.7670, 0.3686, 0.5252);
    if (i == 14) return vec3(0.5879, -0.6152, 0.5253);
    if (i == 15) return vec3(0.5178, -0.0942, 0.8503);
    if (i == 16) return vec3(-0.0708, 0.5212, -0.8505);
    if (i == 17) return vec3(0.4032, 0.7489, -0.5259);
    if (i == 18) return vec3(0.7232, 0.6907, -0.0004);
    if (i == 19) return vec3(0.1792, 0.9838, 0.0000);
    if (i == 20) return vec3(-0.4332, 0.9013, 0.0004);
    if (i == 21) return vec3(-0.1132, 0.8430, 0.5259);
    if (i == 22) return vec3(0.2500, 0.4628, 0.8505);
    if (i == 23) return vec3(-0.5178, 0.0944, -0.8503);
    if (i == 24) return vec3(-0.7671, -0.3684, -0.5252);
    if (i == 25) return vec3(-0.5878, 0.6154, -0.5252);
    if (i == 26) return vec3(-0.8802, 0.4745, 0.0007);
    if (i == 27) return vec3(-0.9911, -0.1335, 0.0007);
    if (i == 28) return vec3(-0.8365, 0.1525, 0.5264);
    return vec3(-0.3624, 0.3802, 0.8509);
}
vec3 spike(int i) {
    if (i == 0) return vec3(0.0000, 0.0000, 1.0000);
    if (i == 1) return vec3(0.0000, 0.0010, -1.0000);
    if (i == 2) return vec3(-0.8059, -0.3871, 0.4479);
    if (i == 3) return vec3(-0.6181, 0.6467, 0.4469);
    if (i == 4) return vec3(0.1201, -0.8868, 0.4462);
    if (i == 5) return vec3(0.4252, 0.7874, 0.4463);
    if (i == 6) return vec3(0.8800, -0.1608, 0.4470);
    if (i == 7) return vec3(-0.8800, 0.1600, -0.4472);
    if (i == 8) return vec3(-0.4256, -0.7871, -0.4465);
    if (i == 9) return vec3(-0.1202, 0.8866, -0.4467);
    if (i == 10) return vec3(0.6178, -0.6471, -0.4468);
    return vec3(0.8057, 0.3881, -0.4475);
}
vec3 zoneAxis(int j) {
    if (j == 0) return vec3(-0.8800, 0.1600, -0.4472);
    if (j == 1) return vec3(-0.8059, -0.3871, 0.4479);
    if (j == 2) return vec3(-0.6181, 0.6467, 0.4469);
    if (j == 3) return vec3(-0.4256, -0.7871, -0.4465);
    if (j == 4) return vec3(-0.1202, 0.8866, -0.4467);
    return vec3(-0.0000, 0.0000, 1.0000);
}



// ---------- Audio bands (32 log bands, 30 Hz – 16 kHz) ----------
float band(float a, float b) {
    return (fftAt(a) + fftAt(mix(a, b, 0.333)) + fftAt(mix(a, b, 0.667)) + fftAt(b)) * 0.25;
}
float bSub()   { return band(0.0, 0.11); }    // 30 – 60 Hz: kick body
float bBass()  { return band(0.13, 0.30); }   // 65 – 180 Hz: bass line
float bMid()   { return band(0.38, 0.62); }   // 330 Hz – 1.5 kHz
float bClap()  { return band(0.56, 0.76); }   // 1 – 3.5 kHz: claps, snares
float bHat()   { return band(0.78, 0.95); }   // 4 – 12 kHz: hi-hats, shakers
float bAll()   { return band(0.0, 0.95); }
// Drive: 0 Constant, 1 Amplitude, 2 Bass, 3 Kick, 4 Mids, 5 Highs
float driveLevel(int d) {
    if (d == 1) return clamp(bAll() * 1.6, 0.0, 1.0);
    if (d == 2) return smoothstep(0.08, 0.7, bBass());
    if (d == 3) return smoothstep(0.15, 0.8, bSub());
    if (d == 4) return smoothstep(0.05, 0.6, bMid());
    if (d == 5) return smoothstep(0.04, 0.5, bHat());
    return 1.0;
}
// speed factor of a drive: constant = 1, otherwise nearly still in silence and racing on the sound
float driveSpeed(int d) { return d == 0 ? 1.0 : 0.12 + mat_drive_amt * driveLevel(d); }

// ---------- State (pass 1 writes it, persistent; 32 x 1 float pixels) ----------
// x = ch*8 + 0: control (r disarmed, g next slot 0..5, b seconds since last hit, a level floor)
// x = ch*8 + 1..6: events (r age in s, g strength, b random seed, a active)     ch 0 kick, 1 bass, 2 rings
// x = 24: r vertical phase, g horizontal phase, b wobble phase, a = 1 (state works)
const float NSLOT = 6.0;
vec4 st(float x) { return IMG_NORM_PIXEL(evbuf, vec2((x + 0.5) / 32.0, 0.5)); }
bool hasState() { return st(24.0).a > 0.5; }
float hash1(float n) { return fract(sin(n * 12.9898) * 43758.5453); }

float chLevel(float ch) {
    if (ch < 0.5) return bSub();
    if (ch < 1.5) return bBass();
    if (mat_ring_src == 0) return bClap();
    if (mat_ring_src == 1) return bHat();
    return max(bClap(), bHat());
}
float chThr(float ch) {
    float s = ch < 0.5 ? mat_kick_sens : (ch < 1.5 ? mat_bass_sens : mat_ring_sens);
    return mix(0.45, 0.04, s);
}
bool chTrig(float ch) {                       // onset this frame: level jumps above its floor
    vec4 C = st(ch * 8.0);
    float L = chLevel(ch);
    float refr = ch < 0.5 ? 0.12 : (ch < 1.5 ? 0.16 : 0.1);
    return C.r < 0.5 && L - C.a > chThr(ch) && C.b > refr && L > 0.06;
}
vec4 stateUpdate() {
    float x = floor(gl_FragCoord.x);
    float dt = clamp(TIMEDELTA, 0.0, 0.1);
    vec4 P = st(x);
    if (x > 23.5) {
        if (x > 24.5) return vec4(0.0);
        float fw = mat_wob_drive == 0 ? 1.0 : 0.2 + 2.0 * driveLevel(mat_wob_drive);
        return vec4(fract(P.r + dt * mat_speed * 0.5 * driveSpeed(mat_vdrive)),
                    fract(P.g + dt * mat_speed * 0.5 * driveSpeed(mat_hdrive)),
                    fract(P.b + dt * mat_wob_speed * 0.25 * fw), 1.0);
    }
    float ch = floor(x / 8.0), k = x - ch * 8.0;
    vec4 C = st(ch * 8.0);
    float L = chLevel(ch);
    bool trig = chTrig(ch);
    if (ch > 0.5 && ch < 1.5) trig = trig && !chTrig(0.0) && st(0.0).b > 0.1;   // a kick is not also a bass hit
    if (k < 0.5) {
        float dis = trig ? 1.0 : ((L - C.a < chThr(ch) * 0.5 || C.b > 0.2) ? 0.0 : C.r);
        float fl = mix(C.a, L, clamp(dt * (L < C.a ? 12.0 : 1.5), 0.0, 1.0));   // floor: falls fast, rises slowly
        return vec4(dis, trig ? mod(C.g + 1.0, NSLOT) : C.g, trig ? 0.0 : min(C.b + dt, 30.0), fl);
    }
    if (k > NSLOT + 0.5) return vec4(0.0);
    if (trig && abs(k - 1.0 - C.g) < 0.5) return vec4(0.0, clamp(L, 0.0, 1.5), hash1(TIME * 7.13 + ch * 3.7), 1.0);
    if (P.a < 0.5) return vec4(0.0);
    float age = P.r + dt;
    return age < 20.0 ? vec4(age, P.g, P.b, 1.0) : vec4(0.0);
}
// event j of a channel; without the state buffer one event per channel follows the level envelope
vec4 ev(float ch, float j) {
    if (hasState()) return st(ch * 8.0 + 1.0 + j);
    if (j > 0.5) return vec4(0.0);
    float L = chLevel(ch);
    float env = smoothstep(chThr(ch) * 0.5, chThr(ch) * 0.5 + 0.5, L);
    return vec4((1.0 - env) * mat_travel, L, 0.37 * ch + 0.11, env > 0.02 ? 1.0 : 0.0);
}

// ---------- Drawing ----------
vec3 hAxis(float extraDeg) { float a = radians(mat_hangle + extraDeg); return vec3(cos(a), sin(a), 0.0); }
float hRange(vec3 H) { return 1.0 + (duoShared() ? abs(dot(H, duoAxis())) * mat_duo_dist * 0.5 : 0.0); }
float wobble(vec3 p, vec3 A, float ph) {      // displacement of a plane with normal A
    vec3 b1 = normalize(cross(A, abs(A.z) < 0.9 ? vec3(0.0, 0.0, 1.0) : vec3(1.0, 0.0, 0.0)));
    vec3 b2 = cross(A, b1);
    float az = atan(dot(p, b2), dot(p, b1));
    float lvl = mat_wob_drive == 0 ? 1.0 : driveLevel(mat_wob_drive);
    return mat_wob * 0.18 * lvl * sin(floor(mat_wob_waves + 0.5) * az + ph * TAU);
}
float trailOf(float behind) { return behind > 0.0 ? exp(-behind / (0.05 + 0.6 * mat_trail)) * mat_trail * 0.55 : 0.0; }

vec4 scanShade(vec3 dir0, vec3 dir) {
    vec3 p = duoShared() ? duoCenter(mat_duo_role) + dir0 : dir;      // world point (shared space: through both spheres)
    vec4 ph = hasState() ? st(24.0) : vec4(fract(TIME * mat_speed * 0.15), fract(TIME * mat_speed * 0.15 + 0.5), fract(TIME * mat_wob_speed * 0.25), 0.0);
    float wph = ph.b;
    float w0 = mat_width * LEDU * 0.5;
    vec3 Z = vec3(0.0, 0.0, 1.0);
    vec3 col = vec3(0.0);
    if (mat_mode == 0) {
        // Sound Planes: parallel planes, vertical and / or horizontal scan, each driven by its own part of the music
        float per = 2.0 / mat_count;
        float lv = driveLevel(mat_vdrive), lh = driveLevel(mat_hdrive);
        if (!hasState()) { ph.r += 0.25 * mat_drive_amt * lv * float(mat_vdrive > 0); ph.g += 0.25 * mat_drive_amt * lh * float(mat_hdrive > 0); }
        if (mat_scan != 1) {
            float h = p.z + wobble(p, Z, wph);
            float d = abs(fract(h / per - ph.r) - 0.5) * per;
            float m = line_(d, w0 * (1.0 + mat_audio_width * lv));
            col += mat_vcolor.rgb * m * mix(1.0, 0.15 + 0.85 * lv, mat_audio_react);
        }
        if (mat_scan != 0) {
            vec3 H = hAxis(0.0);
            float h = dot(p, H) / hRange(H) + wobble(p, H, wph + 0.37);
            float d = abs(fract(h / per - ph.g) - 0.5) * per;
            float m = line_(d, w0 / hRange(H) * (1.0 + mat_audio_width * lh));
            col += mat_hcolor.rgb * m * mix(1.0, 0.15 + 0.85 * lh, mat_audio_react);
        }
    } else {
        // BZA: every kick sends a plane down (vertical scan), every bass hit a plane across (horizontal scan),
        // claps and hats send dimmer rings over the surface
        float T = max(mat_travel, 0.05);
        for (int i = 0; i < 6; i++) {
            float j = float(i);
            vec4 e = ev(0.0, j);                                  // kick -> vertical
            if (e.a > 0.5 && e.r < T * 1.6) {
                float u = e.r / T;
                bool up = mat_kdir == 1 || (mat_kdir == 2 && mod(j, 2.0) > 0.5);
                float zp = up ? -1.06 + 2.12 * u : 1.06 - 2.12 * u;
                float dd = p.z + wobble(p, Z, wph + j * 0.21) - zp;
                float v = line_(abs(dd), w0) * step(u, 1.0) + trailOf(up ? -dd : dd) * clamp(1.6 - u, 0.0, 1.0);
                col += mat_vcolor.rgb * v * (0.55 + 0.45 * clamp(e.g * 1.4, 0.0, 1.0));
            }
            e = ev(1.0, j);                                       // bass -> horizontal
            if (e.a > 0.5 && e.r < T * 1.6) {
                float u = e.r / T;
                bool rl = mat_bdir == 1 || ((mat_bdir == 2 || mat_bdir == 3) && mod(j, 2.0) > 0.5);
                vec3 H = hAxis(mat_bdir == 3 ? e.b * 360.0 : 0.0);
                float R = hRange(H) + 0.06;
                float xp = rl ? R - 2.0 * R * u : -R + 2.0 * R * u;
                float dd = dot(p, H) + wobble(p, H, wph + 0.37 + j * 0.21) - xp;
                float v = line_(abs(dd), w0) * step(u, 1.0) + trailOf(rl ? dd : -dd) * clamp(1.6 - u, 0.0, 1.0);
                col += mat_hcolor.rgb * v * (0.55 + 0.45 * clamp(e.g * 1.4, 0.0, 1.0));
            }
            e = ev(2.0, j);                                       // claps / hats -> rings, dimmer
            if (e.a > 0.5 && e.r < T) {
                float u = e.r / T;
                float a = e.b * TAU, z = fract(e.b * 7.31) * 1.6 - 0.8;
                vec3 c = vec3(cos(a) * sqrt(1.0 - z * z), sin(a) * sqrt(1.0 - z * z), z);
                float d = abs(acos(clamp(dot(dir, c), -1.0, 1.0)) - u * PI * 0.95);
                col += mat_rcolor.rgb * line_(d, w0 * 1.2) * (1.0 - u) * mat_ring_level * (0.6 + 0.4 * clamp(e.g * 1.4, 0.0, 1.0));
            }
        }
    }
    col = max(col, vec3(mat_background));
    return vec4(min(col, vec3(1.0)) * mat_bright, 1.0);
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
vec4 duoPicture(vec2 texCoord) {
    if (PASSINDEX == 0) return stateUpdate();                 // pass 1: hit detection + event memory
    vec2 c = vec2(texCoord.x, mat_flipy ? texCoord.y : 1.0 - texCoord.y) * vec2(6.0, 5.0);
    vec2 cell = clamp(floor(c), vec2(0.0), vec2(5.0, 4.0));
    float k_;
    vec2 uv = matrixToUV(panelFix(c - cell, int(cell.y) * 6 + int(cell.x)), k_);
    if (mat_mx_test) return matrixTest(k_);
    int pi = int(cell.y) * 6 + int(cell.x);
    mat3 P = panelM(pi);
    vec3 dir = normalize(P[0] + P[1] * uv.x + P[2] * uv.y);
    gDuoDir = dir; gDuoLit = !mat_debug;                       // duo modes: the place before any Duo turn
    if (mat_debug) return vec4(dir.z > 0.93 ? vec3(1.0) : vec3(0.15 + 0.6 * fract(float(pi) * 0.618)), 1.0);
    return scanShade(dir, duoDir(dir));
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
