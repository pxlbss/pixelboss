/*{
    "DESCRIPTION": "Droid Draw: 6 drawn element(s) in a quarter of each rhombus (16 LEDs, split along the diagonals), filled into all 4 quarters and all 30 panels and animated. LED matrix atlas, 30 droidmatrix fixtures. Use \"Test LED 1-8-64\" to check the matrix order.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "LABEL": "Element Select",
            "NAME": "mat_elem",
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
                "Arrow",
                "Diagonals",
                "Full",
                "Edge",
                "Dots",
                "Hook"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Element Symmetry",
            "NAME": "mat_sym",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "As Drawn",
                "Rotate",
                "Mirror"
            ],
            "DEFAULT": 1
        },
        {
            "LABEL": "Element Auto Cycle",
            "NAME": "mat_elem_cycle",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Element Cycle Beats",
            "NAME": "mat_elem_beats",
            "TYPE": "float",
            "MIN": 1,
            "MAX": 64,
            "DEFAULT": 8
        },
        {
            "LABEL": "Motion Animation",
            "NAME": "mat_anim",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3,
                4,
                5,
                6,
                7,
                8,
                9
            ],
            "LABELS": [
                "Hold",
                "Spin",
                "Grow",
                "Draw",
                "Wave",
                "Spikes",
                "Sparkle",
                "Flip",
                "Shuffle",
                "Spectrum"
            ],
            "DEFAULT": 1
        },
        {
            "LABEL": "Motion Step Beats",
            "NAME": "mat_step",
            "TYPE": "float",
            "MIN": 0.25,
            "MAX": 8,
            "DEFAULT": 1
        },
        {
            "LABEL": "Motion Count",
            "NAME": "mat_count",
            "TYPE": "float",
            "MIN": 0.5,
            "MAX": 4,
            "DEFAULT": 1
        },
        {
            "LABEL": "Motion Tail",
            "NAME": "mat_tail",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 1,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Motion Density",
            "NAME": "mat_density",
            "TYPE": "float",
            "MIN": 0.05,
            "MAX": 1,
            "DEFAULT": 0.35
        },
        {
            "LABEL": "Motion Auto Cycle",
            "NAME": "mat_cycle",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Motion Cycle Beats",
            "NAME": "mat_cycle_beats",
            "TYPE": "float",
            "MIN": 4,
            "MAX": 128,
            "DEFAULT": 32
        },
        {
            "LABEL": "Motion Speed",
            "NAME": "mat_speed",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 4,
            "DEFAULT": 1
        },
        {
            "LABEL": "Motion BPM Sync",
            "NAME": "mat_sync",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "NAME": "mat_fft",
            "LABEL": "Audio Spectrum",
            "TYPE": "audioFFT",
            "MAX": 32
        },
        {
            "LABEL": "Audio Gain",
            "NAME": "mat_gain",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 6,
            "DEFAULT": 1.5
        },
        {
            "LABEL": "Audio Bass Threshold",
            "NAME": "mat_thresh",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 1,
            "DEFAULT": 0.15
        },
        {
            "NAME": "mat_kicks",
            "TYPE": "bool",
            "DEFAULT": true,
            "LABEL": "Audio Detected Kicks"
        },
        {
            "NAME": "mat_host_beat",
            "TYPE": "bool",
            "DEFAULT": false,
            "LABEL": "Beat From Player"
        },
        {
            "NAME": "mat_onset",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0,
            "LABEL": "Beat Onset"
        },
        {
            "LABEL": "Audio React Brightness",
            "NAME": "mat_audio_react",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 1,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Color Mode",
            "NAME": "mat_cmode",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3,
                4
            ],
            "LABELS": [
                "Solid",
                "Alternate Quarters",
                "Vertical Gradient",
                "Rainbow",
                "Rows"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Color Color",
            "NAME": "mat_color",
            "TYPE": "color",
            "DEFAULT": [
                1,
                0.722,
                0.42,
                1
            ]
        },
        {
            "LABEL": "Color Color B",
            "NAME": "mat_color2",
            "TYPE": "color",
            "DEFAULT": [
                0.576,
                0.643,
                1,
                1
            ]
        },
        {
            "LABEL": "Color Hue Speed",
            "NAME": "mat_hue_speed",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 4,
            "DEFAULT": 1
        },
        {
            "LABEL": "Color Background",
            "NAME": "mat_background",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 0.3,
            "DEFAULT": 0
        },
        {
            "LABEL": "Color Invert",
            "NAME": "mat_invert",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Master Brightness",
            "NAME": "mat_bright",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 2,
            "DEFAULT": 1
        },
        {
            "LABEL": "Duo Role",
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
            "LABEL": "Duo Mode",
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
            "LABEL": "Duo Distance",
            "NAME": "mat_duo_dist",
            "TYPE": "float",
            "MIN": 2,
            "MAX": 10,
            "DEFAULT": 3
        },
        {
            "LABEL": "Duo Axis Angle",
            "NAME": "mat_duo_angle",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 360,
            "DEFAULT": 0
        },
        {
            "LABEL": "Duo Echo Beats",
            "NAME": "mat_duo_echo",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 16,
            "DEFAULT": 2
        },
        {
            "LABEL": "Duo Turn Kicks",
            "NAME": "mat_duo_turn",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 16.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Duo Handover Beats",
            "NAME": "mat_duo_pass",
            "TYPE": "float",
            "MIN": 2.0,
            "MAX": 64.0,
            "DEFAULT": 8.0
        },
        {
            "LABEL": "Duo Contrast",
            "NAME": "mat_duo_contrast",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.9
        },
        {
            "LABEL": "Duo Beat Clock (player)",
            "NAME": "mat_duo_host_beat",
            "TYPE": "float",
            "MIN": -1.0,
            "MAX": 1000000.0,
            "DEFAULT": -1.0
        },
        {
            "LABEL": "Duo Kick Clock (player)",
            "NAME": "mat_duo_host_kick",
            "TYPE": "float",
            "MIN": -1.0,
            "MAX": 1000000.0,
            "DEFAULT": -1.0
        },
        {
            "LABEL": "Mapping Flip Y",
            "NAME": "mat_flipy",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Mapping Show Panels",
            "NAME": "mat_debug",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Matrix Flip X",
            "NAME": "mat_mx_flipx",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Matrix Flip Y",
            "NAME": "mat_mx_flipy",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Matrix Transpose",
            "NAME": "mat_mx_transpose",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Matrix Snake",
            "NAME": "mat_mx_snake",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Matrix Swap Grid X/Y",
            "NAME": "mat_mx_swap",
            "TYPE": "bool",
            "DEFAULT": true
        },
        {
            "LABEL": "Matrix Test LED 1-8-64",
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
            "LABEL": "Matrix Sub-LED X (player)"
        },
        {
            "NAME": "mat_mx_aa_y",
            "TYPE": "float",
            "MIN": -0.5,
            "MAX": 0.5,
            "DEFAULT": 0.0,
            "LABEL": "Matrix Sub-LED Y (player)"
        }
    ]
}*/

const float PI  = 3.14159265;
const float TAU = 6.28318531;

// ---------- Duo: two spheres that correspond ----------

// Droid Player beat detection in use (the player sets mat_host_beat; "Detected Kicks" switches it off)
bool hostBeat() { return mat_host_beat && mat_kicks; }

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
    if (mat_duo_mode == 0) return duoTurn(dir, mat_duo_role == 2 ? 144.0 : mat_duo_role == 3 ? 90.0 : 0.0);   // shared: A shows the front of the pattern, B the back, undistorted; 144 degrees: B's panels fit the pattern too
    if (mat_duo_mode == 1 && mat_duo_role == 2) { vec3 a = duoAxis(); return dir - 2.0 * dot(dir, a) * a; }   // mirror
    return dir;
}
const vec3 A5 = vec3(0.525731, -0.000000, 0.850651);     // 5-fold axis (corner of the fundamental triangle)
const vec3 NC = vec3(-0.500000, -0.809017, 0.309017);     // third mirror plane of the icosahedral group

// body frame -> icosahedral fold frame (the 12 spikes lie exactly on the 5-fold axes)
vec3 toFold(vec3 d) {
    return vec3(dot(vec3(0.766764, 0.368348, 0.525731), d), dot(vec3(-0.433019, 0.901385, 0.000000), d), dot(vec3(-0.473886, -0.227651, 0.850651), d));
}
// fold into the fundamental triangle (120-fold symmetry)
vec3 icoFold(vec3 p) {
    for (int i = 0; i < 5; i++) {
        p.xy = abs(p.xy);
        p -= 2.0 * min(0.0, dot(p, NC)) * NC;
    }
    return p;
}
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

int elemCount() { return 6; }
float elemMask(int e, int q) {
    if (e == 0) { // Arrow
        if (q == 0) return 61960.0;
        if (q == 1) return 0.0;
        if (q == 2) return 0.0;
        return 0.0;
    }
    if (e == 1) { // Diagonals
        if (q == 0) return 55489.0;
        if (q == 1) return 0.0;
        if (q == 2) return 0.0;
        return 0.0;
    }
    if (e == 2) { // Full
        if (q == 0) return 65535.0;
        if (q == 1) return 0.0;
        if (q == 2) return 0.0;
        return 0.0;
    }
    if (e == 3) { // Edge
        if (q == 0) return 127.0;
        if (q == 1) return 0.0;
        if (q == 2) return 0.0;
        return 0.0;
    }
    if (e == 4) { // Dots
        if (q == 0) return 8234.0;
        if (q == 1) return 0.0;
        if (q == 2) return 0.0;
        return 0.0;
    }
    if (e == 5) { // Hook
        if (q == 0) return 61583.0;
        if (q == 1) return 0.0;
        if (q == 2) return 0.0;
        return 0.0;
    }
    return 0.0;
}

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
float hash1(float n) { return fract(sin(n * 12.9898 + 4.1414) * 43758.5453); }
vec3 hsv2rgb(vec3 c) { vec3 p = abs(fract(c.xxx + vec3(0.0, 2.0 / 3.0, 1.0 / 3.0)) * 6.0 - 3.0); return c.z * mix(vec3(1.0), clamp(p - 1.0, 0.0, 1.0), c.y); }
float bitAt(float m, float idx) { return mod(floor(m / exp2(idx)), 2.0); }

// one LED of an element: quarter q, row b (0 = panel edge, 3 = next to the centre), offset o along the row.
// Symmetry: 0 every quarter as drawn, 1 quarter 0 rotated into all four, 2 quarter 0 mirrored at the diagonals
float elemPix(int e, int q, float b, float o, int sym, out float idx) {
    int qq = sym == 0 ? q : 0;
    float oo = o;
    if (sym == 2 && (q == 1 || q == 3)) oo = 6.0 - 2.0 * b - o;
    idx = 8.0 * b - b * b + oo;                                   // drawing order 0..15
    return bitAt(elemMask(e, qq), idx);
}
float trail(float x) { return pow(clamp(1.0 - x, 0.0, 1.0), 1.0 + 7.0 * (1.0 - mat_tail)); }

vec4 drawShade(int pi, vec2 uv, vec3 dir, vec3 pc) {
    float s = mat_sync ? (TIME - 0.5 * duoShift() / max(mat_speed, 0.01)) * mat_speed * 2.0 : (TIME - 0.5 * duoShift() / max(mat_speed, 0.01)) * mat_speed;
    float B = max(mat_step, 0.0625);
    float st = floor(s / B), ph = fract(s / B);
    float bass = (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0;
    float kick = smoothstep(mat_thresh, mat_thresh + 0.35, bass);
    if (hostBeat()) kick = mat_onset;              // Droid Player: the detected kick
    int NEc = elemCount();
    int anim = mat_anim;
    if (mat_cycle) anim = int(mod(floor(s / mat_cycle_beats), 10.0));
    int e = mat_elem;
    if (mat_elem_cycle) e = int(mod(floor(s / mat_elem_beats), float(NEc)));
    if (e >= NEc) e = NEc - 1;

    // which quarter: the diagonals split the 8 x 8 LEDs into 4 triangles of 7 + 5 + 3 + 1
    float I = min(floor(uv.x * 8.0), 7.0), J = min(floor(uv.y * 8.0), 7.0);
    int q = 0; float b = 0.0, o = 0.0;
    for (int r = 0; r < 4; r++) {
        if (J <= I && I + J <= 6.0) { q = r; b = J; o = I - J; }
        float t_ = I; I = J; J = 7.0 - t_;
    }
    float fq = float(q);
    float tile = float(pi) * 4.0 + fq;                            // 120 quarters on the sphere

    if (anim == 8) {                                              // Shuffle: random element and flip per quarter
        e = int(min(floor(hash1(tile * 1.37 + st * 17.11) * float(NEc)), float(NEc) - 1.0));
        if (hash1(tile * 3.1 + st * 5.7) > 0.5) o = 6.0 - 2.0 * b - o;
    }
    float idx;
    float m = elemPix(e, q, b, o, mat_sym, idx);

    if (anim == 1) {                                              // Spin: one quarter walks around the centre
        float age = mod(mod(st, 4.0) - fq + 4.0, 4.0);
        m *= age < 0.5 ? 1.0 : pow(mat_tail, age) * (1.0 - 0.5 * ph);
    } else if (anim == 2) {                                       // Grow: rows from the edge to the centre and back
        float l = 4.0 * (1.0 - abs(1.0 - 2.0 * fract(s / (8.0 * B))));
        m *= clamp(l - b, 0.0, 1.0);
    } else if (anim == 3) {                                       // Draw: LED by LED in drawing order
        m *= step(idx, mod(st, 20.0) - 0.5);
    } else if (anim == 4) {                                       // Wave: down from the hanging point
        m *= trail(fract(s / (4.0 * B) + dir.z * 0.5 * mat_count));
    } else if (anim == 5) {                                       // Spikes: rings around the 12 five-fold spikes
        float d = acos(clamp(dot(icoFold(toFold(dir)), A5), -1.0, 1.0));
        m *= trail(fract(s / (4.0 * B) - d * 1.6 * mat_count));
    } else if (anim == 6) {                                       // Sparkle: random quarters flash and fade
        m *= step(hash1(tile * 7.13 + st * 3.71), mat_density) * trail(ph);
    } else if (anim == 7) {                                       // Flip: neighbouring quarters swap to the negative
        if (mod(st + fq, 2.0) > 0.5) m = 1.0 - m;
    } else if (anim == 9) {                                       // Spectrum: row b follows one band
        float band = b < 0.5 ? 0.03 : (b < 1.5 ? 0.12 : (b < 2.5 ? 0.3 : 0.6));
        m *= smoothstep(mat_thresh * 0.3, mat_thresh * 0.3 + 0.3, fftAt(band));
    }
    if (mat_invert) m = 1.0 - m;

    vec3 col = mat_color.rgb;
    if (mat_cmode == 1) col = mod(fq, 2.0) > 0.5 ? mat_color2.rgb : mat_color.rgb;
    else if (mat_cmode == 2) col = mix(mat_color2.rgb, mat_color.rgb, dir.z * 0.5 + 0.5);
    else if (mat_cmode == 3) col = hsv2rgb(vec3(fract(atan(pc.y, pc.x) / TAU + pc.z * 0.25 + s * 0.03 * mat_hue_speed), 0.85, 1.0));
    else if (mat_cmode == 4) col = mix(mat_color.rgb, mat_color2.rgb, b / 3.0);
    float level = mix(1.0, 0.15 + 0.85 * kick, mat_audio_react * music()) * mat_bright;
    return vec4(mix(vec3(mat_background), col, m) * level, 1.0);
}

vec4 duoPicture(vec2 texCoord) {
    if (mat_mx_swap) texCoord = vec2(1.0 - texCoord.y, 1.0 - texCoord.x);   // input shows the grid transposed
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
    vec3 pc = duoDir(normalize(P[0] + 0.5 * P[1] + 0.5 * P[2]));
    dir = duoDir(dir);
    return drawShade(pi, uv, dir, pc);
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
    vec4 c = duoPicture(texCoord);
    if (gDuoLit && duoPlay()) c.rgb = duoLight(c.rgb);
    return c;
}
// <<< duo modes
void main() {
    gl_FragColor = materialColorForPixel(isf_FragNormCoord.xy);
}
