/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "A gear train on the ball: shader for the rhombic triacontahedron sphere (LED matrix atlas, 30 droidmatrix fixtures). Works in 3D on the sphere, so there is no seam and no pole distortion. Five meshing gears with 8, 6, 12, 4 and 10 teeth tick one tooth per 8th note, locked to the beat, so they come round at different rates; each marker tooth flashes at the top, sparks fly where the teeth engage. Each gear belongs to an instrument (kick, snare, hats, kick, level); the kick jolts the driver and the jolt runs through the train. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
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
            "NAME": "mat_follow",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.5,
            "DEFAULT": 0.6,
            "LABEL": "Audio/Gears Follow Instruments"
        },
        {
            "NAME": "mat_hitboost",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 6.0,
            "DEFAULT": 0.8,
            "LABEL": "Audio/Hit Boost"
        },
        {
            "NAME": "mat_jolt",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.25,
            "DEFAULT": 0.7,
            "LABEL": "Audio/Kick Jolt"
        },
        {
            "NAME": "mat_host_beat",
            "TYPE": "bool",
            "DEFAULT": false,
            "LABEL": "Beat/From Player"
        },
        {
            "NAME": "mat_kick",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0,
            "LABEL": "Beat/Kick"
        },
        {
            "NAME": "mat_kick_act",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 1.0,
            "LABEL": "Beat/Kick Activity"
        },
        {
            "NAME": "mat_snare",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0,
            "LABEL": "Beat/Snare"
        },
        {
            "NAME": "mat_snare_act",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 1.0,
            "LABEL": "Beat/Snare Activity"
        },
        {
            "NAME": "mat_hat",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0,
            "LABEL": "Beat/Hat"
        },
        {
            "NAME": "mat_hat_act",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 1.0,
            "LABEL": "Beat/Hat Activity"
        },
        {
            "NAME": "mat_gears",
            "TYPE": "float",
            "MIN": 3.0,
            "MAX": 5.0,
            "DEFAULT": 5.0,
            "LABEL": "Gears/Count"
        },
        {
            "NAME": "mat_size",
            "TYPE": "float",
            "MIN": 0.7,
            "MAX": 1.3,
            "DEFAULT": 1.0,
            "LABEL": "Gears/Size"
        },
        {
            "NAME": "mat_rate",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "1 tooth per beat",
                "1 tooth per 8th",
                "1 tooth per 16th"
            ],
            "DEFAULT": 1,
            "LABEL": "Gears/Tick"
        },
        {
            "NAME": "mat_snap",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.8,
            "LABEL": "Gears/Tick Snap"
        },
        {
            "NAME": "mat_spring",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.5,
            "LABEL": "Gears/Spring"
        },
        {
            "NAME": "mat_marker",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 6.0,
            "DEFAULT": 1.0,
            "LABEL": "Gears/Marker Flash"
        },
        {
            "NAME": "mat_sparks",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 6.0,
            "DEFAULT": 0.8,
            "LABEL": "Gears/Mesh Sparks"
        },
        {
            "NAME": "mat_spin",
            "TYPE": "float",
            "MIN": -1.0,
            "MAX": 1.0,
            "DEFAULT": 0.05,
            "LABEL": "Motion/Spin"
        },
        {
            "NAME": "mat_hue",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.1,
            "LABEL": "Color/Hue"
        },
        {
            "NAME": "mat_spread",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.5,
            "LABEL": "Color/Gear Spread"
        },
        {
            "NAME": "mat_sat",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.6,
            "LABEL": "Color/Saturation"
        },
        {
            "NAME": "mat_metal",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.6,
            "LABEL": "Color/Metal Shine"
        },
        {
            "NAME": "mat_bright",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0,
            "LABEL": "Master/Brightness"
        },
        {
            "NAME": "mat_base",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 0.5,
            "DEFAULT": 0.01,
            "LABEL": "Master/Base Glow"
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
    if (!duoPlay()) return fftRaw(x);
    if (mat_duo_mode == 5) {                                 // A dances to the bass alone, B to the hi-hats alone: what a shader does on a kick, B does on a hat
        if (mat_duo_role == 1) return fftRaw(clamp(x, 0.0, 1.0) * 0.35);
        if (mat_duo_role == 2) return min(fftRaw(0.64 + 0.3 * clamp(x, 0.0, 1.0)) * 1.4, 1.5);
        return fftRaw(0.2 + 0.4 * clamp(x, 0.0, 1.0));
    }
    return min(fftRaw(x) * duoHear(mat_duo_role), 1.5);
}
// <<< duo modes
vec3 dirFromHash(float n) {                                     // a random direction
    float h1 = fract(sin(n * 12.9898 + 4.1) * 43758.5453), h2 = fract(sin(n * 78.233 + 1.7) * 24634.6345);
    float z = h1 * 2.0 - 1.0, a = h2 * TAU, r = sqrt(max(0.0, 1.0 - z * z));
    return vec3(r * cos(a), r * sin(a), z);
}
float wrapA(float a) { return mod(a + PI, TAU) - PI; }      // angle into -PI .. PI

// ---------- helpers ----------
vec3 hsv(float h, float s, float v) {
    vec3 p = abs(fract(vec3(h) + vec3(0.0, 2.0 / 3.0, 1.0 / 3.0)) * 6.0 - 3.0);
    return v * mix(vec3(1.0), clamp(p - 1.0, 0.0, 1.0), s);
}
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
float fbm(vec3 p) {
    float a = 0.5, s = 0.0;
    for (int i = 0; i < 4; i++) { s += a * vnoise(p); p = p * 2.03 + vec3(1.7, 9.2, 3.1); a *= 0.5; }
    return s;
}
vec3 rotZ(vec3 p, float a) {
    float c = cos(a), s = sin(a);
    return vec3(c * p.x - s * p.y, s * p.x + c * p.y, p.z);
}

// the 12 five-fold corners of the body in equirect coordinates (north pole = hanging point)
vec3 spike(int i) {
    if (i == 0)  return vec3( 0.0000,  0.0000,  1.0000);
    if (i == 1)  return vec3( 0.0000,  0.0010, -1.0000);
    if (i == 2)  return vec3(-0.8059, -0.3871,  0.4479);
    if (i == 3)  return vec3(-0.6181,  0.6467,  0.4469);
    if (i == 4)  return vec3( 0.1201, -0.8868,  0.4462);
    if (i == 5)  return vec3( 0.4252,  0.7874,  0.4463);
    if (i == 6)  return vec3( 0.8800, -0.1608,  0.4470);
    if (i == 7)  return vec3(-0.8800,  0.1600, -0.4472);
    if (i == 8)  return vec3(-0.4256, -0.7871, -0.4465);
    if (i == 9)  return vec3(-0.1202,  0.8866, -0.4467);
    if (i == 10) return vec3( 0.6178, -0.6471, -0.4468);
    return              vec3( 0.8057,  0.3881, -0.4475);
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
    int pi; vec2 uv;
    atlasLookup(texCoord, pi, uv);
    if (mat_mx_test) { vec2 c_ = vec2(texCoord.x, mat_flipy ? texCoord.y : 1.0 - texCoord.y) * vec2(6.0, 5.0); float kk; matrixToUV(panelFix(c_ - floor(c_), int(floor(c_.y)) * 6 + int(floor(c_.x))), kk); return matrixTest(kk); }
    mat3 P = panelM(pi);
    vec3 dir = normalize(P[0] + P[1] * uv.x + P[2] * uv.y);   // true position of the LED on the body
    gDuoDir = dir; gDuoLit = !mat_debug;                       // duo modes: the place before any Duo turn
    if (mat_debug) return debugPanels(pi, dir);
    float colat = acos(clamp(dir.z, -1.0, 1.0)) / PI;          // 0 = hanging point, 1 = bottom

    dir = duoDir(dir);

    float t = TIME - 0.5 * duoShift();
    bool hb = hostBeat();
    float beats = t * 2.0;                                       // 1 beat = 0.5 TIME (follows BPM Sync / Auto BPM)
    float bassK = smoothstep(mat_thresh, mat_thresh + 0.35, (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0);
    float level = clamp((fftAt(0.03) + fftAt(0.15) + fftAt(0.35) + fftAt(0.6)) * 0.25 * 1.6, 0.0, 1.0);
    vec3 act = hb ? vec3(mat_kick_act, mat_snare_act, mat_hat_act) : vec3(1.0);
    vec3 pulse = hb ? vec3(mat_kick, mat_snare, mat_hat) : vec3(bassK, 0.0, 0.0);

    // the clock: the driver advances one tooth per tick and snaps into place with a little spring
    float s = beats * (mat_rate == 0 ? 1.0 : mat_rate == 1 ? 2.0 : 4.0);
    float x = fract(s);
    float snap = 1.0 - exp(-x * 12.0) * cos(x * 25.0 * mat_spring);
    float tick = floor(s) + mix(x, snap, mat_snap);

    float tp = 0.42 * mat_size;                                  // tooth pitch along the rim (radians, ~5 LEDs)
    float h = tp * 0.4;                                          // tooth height
    int ng = int(mat_gears + 0.5);
    // the train: gear 0 sits here, each next gear is reached by turning and stepping along the surface
    float a0 = t * mat_spin * 0.1;
    vec3 c = normalize(vec3(cos(a0), sin(a0), 0.05));
    vec3 e1 = normalize(cross(vec3(0.0, 0.0, 1.0), c));
    vec3 e2 = cross(c, e1);
    float T = 8.0;
    float th = tick * TAU / T + mat_jolt * pulse.x * 0.35 * TAU / T;   // the kick jolts the driver
    vec3 col = vec3(0.0);
    for (int i = 0; i < 5; i++) {
        if (i >= ng) break;
        float fi = float(i);
        float R = T * tp / TAU;
        int ins = (i == 0 || i == 3) ? 0 : (i == 1) ? 1 : (i == 2) ? 2 : 3;
        float a = ins == 0 ? act.x : ins == 1 ? act.y : ins == 2 ? act.z : level;
        float p = ins == 0 ? pulse.x : ins == 1 ? pulse.y : ins == 2 ? pulse.z : 0.0;
        float on = mix(1.0, 0.25 + 0.75 * a, mat_follow);
        float hue = mat_hue + mat_spread * fi / 5.0;
        float d = acos(clamp(dot(dir, c), -1.0, 1.0));
        if (d < R + h) {
            float phi = atan(dot(dir, e2), dot(dir, e1));
            float tooth = smoothstep(-0.25, 0.25, cos(T * (phi - th)));
            float redge = R - h * 0.5 + h * tooth;
            float body = smoothstep(redge + 0.025, redge - 0.025, d);
            float S = T >= 8.0 ? 5.0 : 3.0;                      // spokes with windows between them
            float win = smoothstep(0.32 * R, 0.42 * R, d) * smoothstep(0.78 * R, 0.68 * R, d)
                      * smoothstep(0.25, -0.1, cos(S * (phi - th)));
            float hub = smoothstep(0.16 * R, 0.1 * R, d);
            float sheen = 0.55 + 0.45 * mat_metal * cos(phi - t * 0.4 - fi);   // brushed metal catching the light
            float rim = exp(-pow((d - redge + 0.035) / 0.025, 2.0));
            // the marker tooth flashes as it passes the top of its gear: one flash per revolution
            vec3 up = normalize(vec3(0.0, 0.0, 1.0) - c * c.z + vec3(1e-4));
            float phiUp = atan(dot(up, e2), dot(up, e1));
            float mk = exp(-pow(wrapA(phi - th) * T, 2.0) * 1.5) * smoothstep(0.65 * R, 0.85 * R, d);
            float atTop = exp(-pow(wrapA(th - phiUp) * T, 2.0) * 0.8);
            float face = body * (1.0 - 0.85 * win) * sheen * (0.45 + 0.55 * level + mat_hitboost * p);
            col += hsv(hue, mat_sat, face * on);
            col += hsv(hue, mat_sat * 0.5, body * rim * 0.5 * on);
            col += vec3(1.0, 0.95, 0.8) * hub * 0.6 * on;
            col += mat_marker * hsv(hue + 0.5, mat_sat, mk * body * (0.5 + 2.0 * atTop)) * on;
            col += mat_marker * hsv(hue + 0.5, mat_sat * 0.6, body * atTop * 0.35) * on;
        }
        if (i + 1 >= ng) break;
        // step to the next gear: turn, walk along the surface, keep the teeth meshing
        float beta = (i == 0) ? 0.45 : (i == 1) ? -0.55 : (i == 2) ? 0.5 : -0.45;   // the chain winds round the ball
        float Tn = (i == 0) ? 6.0 : (i == 1) ? 12.0 : (i == 2) ? 4.0 : 10.0;
        float Rn = Tn * tp / TAU;
        vec3 hout = cos(beta) * e1 + sin(beta) * e2;
        // sparks where the teeth engage, on every tick
        vec3 pc = c * cos(R) + hout * sin(R);
        float dd = acos(clamp(dot(dir, pc), -1.0, 1.0));
        col += mat_sparks * vec3(1.0, 0.85, 0.5) * exp(-dd * dd / (0.003 + 0.012 * max(mat_sparks - 0.8, 0.0))) * exp(-x * 8.0) * (0.6 + pulse.x);
        float st = R + Rn;
        vec3 cn = c * cos(st) + hout * sin(st);
        vec3 hn = -c * sin(st) + hout * cos(st);
        float thn = -(T / Tn) * (th - beta) + PI + PI / Tn;
        c = cn; e1 = hn; e2 = cross(c, e1); T = Tn; th = thn;
    }
    col += mat_base * hsv(mat_hue, mat_sat, 1.0);
    col = 1.0 - exp(-col * 1.4 * mat_bright);                   // soft limit
    return vec4(col, 1.0);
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
