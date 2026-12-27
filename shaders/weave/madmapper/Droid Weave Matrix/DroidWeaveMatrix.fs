/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "Alternating, tile-connecting patterns for the rhombic triacontahedron sphere (LED matrix atlas, 30 droidmatrix fixtures). 8 patterns whose lines run continuously across the panel borders (zone weave, truchet arcs, rosettes, zone lines, pentagon and triangle cells, interference, ring chain). Patterns alternate on a beat cycle and melt into each other with a blurred crossfade. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "LABEL": "Sequence/Mode",
            "NAME": "mat_mode",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3
            ],
            "LABELS": [
                "Cycle All",
                "Shuffle",
                "A <-> B",
                "Hold A"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Sequence/Pattern A",
            "NAME": "mat_pat_a",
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
                "Zone Weave",
                "Truchet Arcs",
                "Rosettes",
                "Zone Lines",
                "Pentagon Cells",
                "Triangle Cells",
                "Interference",
                "Ring Chain"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Sequence/Pattern B",
            "NAME": "mat_pat_b",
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
                "Zone Weave",
                "Truchet Arcs",
                "Rosettes",
                "Zone Lines",
                "Pentagon Cells",
                "Triangle Cells",
                "Interference",
                "Ring Chain"
            ],
            "DEFAULT": 4
        },
        {
            "LABEL": "Sequence/Cycle Beats",
            "NAME": "mat_cycle_beats",
            "TYPE": "float",
            "MIN": 2.0,
            "MAX": 64.0,
            "DEFAULT": 16.0
        },
        {
            "LABEL": "Sequence/Blend",
            "NAME": "mat_blend",
            "TYPE": "float",
            "MIN": 0.05,
            "MAX": 1.0,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Sequence/Blur",
            "NAME": "mat_blur",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Sequence/Transition",
            "NAME": "mat_trans",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3
            ],
            "LABELS": [
                "Fade",
                "Wipe Down",
                "From Spikes",
                "Panel by Panel"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Pattern/Width (LEDs)",
            "NAME": "mat_width",
            "TYPE": "float",
            "MIN": 0.3,
            "MAX": 4.0,
            "DEFAULT": 1.3
        },
        {
            "LABEL": "Pattern/Softness",
            "NAME": "mat_soft",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.15
        },
        {
            "LABEL": "Pattern/Density",
            "NAME": "mat_density",
            "TYPE": "float",
            "MIN": 0.6,
            "MAX": 1.8,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Pattern/Flow",
            "NAME": "mat_flow",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.5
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
            "LABEL": "Motion/BPM Sync",
            "NAME": "mat_sync",
            "TYPE": "bool",
            "DEFAULT": false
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
            "LABEL": "Audio/Bass Threshold",
            "NAME": "mat_thresh",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.15
        },
        {
            "NAME": "mat_kicks",
            "TYPE": "bool",
            "DEFAULT": true,
            "LABEL": "Audio/Detected Kicks"
        },
        {
            "NAME": "mat_host_beat",
            "TYPE": "bool",
            "DEFAULT": false,
            "LABEL": "Beat/From Player"
        },
        {
            "NAME": "mat_onset",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0,
            "LABEL": "Beat/Onset"
        },
        {
            "LABEL": "Audio/React Brightness",
            "NAME": "mat_audio_react",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.45
        },
        {
            "LABEL": "Audio/Blur on Kick",
            "NAME": "mat_audio_blur",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.3
        },
        {
            "LABEL": "Audio/Width on Kick",
            "NAME": "mat_audio_width",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.5,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Color/Color A",
            "NAME": "mat_color",
            "TYPE": "color",
            "DEFAULT": [
                1.0,
                1.0,
                1.0,
                1.0
            ]
        },
        {
            "LABEL": "Color/Color B",
            "NAME": "mat_color2",
            "TYPE": "color",
            "DEFAULT": [
                1.0,
                0.55,
                0.2,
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
const float LEDU = 0.08;               // roughly one LED pitch (angle / panel units)
const int NPAT = 8;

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
vec3 triAxis(int i) {
    if (i == 0) return vec3(-0.5972, 0.1089, 0.7947);
    if (i == 1) return vec3(-0.2877, -0.5345, 0.7947);
    if (i == 2) return vec3(-0.0810, 0.6018, 0.7945);
    if (i == 3) return vec3(0.4196, -0.4395, 0.7942);
    if (i == 4) return vec3(0.5476, 0.2629, 0.7944);
    if (i == 5) return vec3(-0.5477, -0.2626, -0.7944);
    if (i == 6) return vec3(-0.4195, 0.4394, -0.7943);
    if (i == 7) return vec3(0.0807, -0.6016, -0.7947);
    if (i == 8) return vec3(0.2875, 0.5350, -0.7944);
    if (i == 9) return vec3(0.5972, -0.1082, -0.7947);
    if (i == 10) return vec3(-0.9663, 0.1760, 0.1877);
    if (i == 11) return vec3(-0.4662, -0.8645, 0.1878);
    if (i == 12) return vec3(-0.8855, -0.4253, -0.1869);
    if (i == 13) return vec3(-0.1313, 0.9735, 0.1873);
    if (i == 14) return vec3(-0.6787, 0.7101, -0.1875);
    if (i == 15) return vec3(0.6783, -0.7105, 0.1872);
    if (i == 16) return vec3(0.1310, -0.9735, -0.1875);
    if (i == 17) return vec3(0.8854, 0.4256, 0.1870);
    if (i == 18) return vec3(0.4658, 0.8647, -0.1878);
    return vec3(0.9663, -0.1761, -0.1876);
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
float hash1(float n) { return fract(sin(n * 12.9898) * 43758.5453); }
float ang(vec3 a, vec3 b) { return acos(clamp(dot(a, b), -1.0, 1.0)); }

// soft line: w = half width, b = blur; wider blur keeps roughly the same energy
float line_(float d, float w, float b) {
    float v = 1.0 - smoothstep(max(w - 0.5 * b, 0.0), w + b + 1e-4, d);
    return v * mix(1.0, (w + 0.02) / (w + 0.5 * b + 0.02), 0.6);
}
// repeating contour lines of a scalar field (period sp, phase ph)
float contour(float f, float sp, float ph) { return abs(fract(f / sp - ph + 0.5) - 0.5) * sp; }

// 0) Zone Weave: parallel circles around the 6 zone axes, woven over / under
float pWeave(vec3 dir, float s, float w, float b) {
    float spc = 0.85 / mat_density;
    float gap = w + b + LEDU * 0.9;
    float n[6]; float d[6];
    for (int k = 0; k < 6; k++) {
        float ph = s * mat_flow * 0.06 * (mod(float(k), 2.0) < 0.5 ? 1.0 : -1.0);
        float ck = asin(clamp(dot(dir, zoneAxis(k)), -1.0, 1.0)) / spc + ph;
        n[k] = floor(ck + 0.5); d[k] = abs(ck - n[k]) * spc;
    }
    float m = 0.0;
    for (int k = 0; k < 6; k++) {
        float cut = 1.0;
        for (int j = 0; j < 6; j++) {
            if (j == k) continue;
            // pairwise over/under: alternates from crossing to crossing
            bool jOnTop = mod(n[k] + n[j] + float(k + j), 2.0) < 0.5 ? (j < k) : (j > k);
            if (jOnTop) cut = min(cut, smoothstep(w, gap, d[j]));
        }
        m = max(m, line_(d[k], w, b) * cut);
    }
    return m;
}

// 1) Truchet Arcs: quarter arcs around the panel corners meet at the edge midpoints of the neighbours
float truchetSet(vec3 p, mat3 P, float o, float r, float w, float b) {
    vec3 c0 = o < 0.5 ? P[0] : P[0] + P[1];
    vec3 c1 = o < 0.5 ? P[0] + P[1] + P[2] : P[0] + P[2];
    float d = min(abs(length(p - c0) - r), abs(length(p - c1) - r));
    float m = line_(d, w, b);
    if (mat_density > 1.25) {            // two extra arcs, symmetric so they still connect
        float dd = 0.27 * r * 2.0;
        float d2 = min(min(abs(length(p - c0) - r - dd), abs(length(p - c0) - r + dd)),
                       min(abs(length(p - c1) - r - dd), abs(length(p - c1) - r + dd)));
        m = max(m, line_(d2, w, b));
    }
    return m;
}
float pTruchet(int pi, vec2 uv, float s, float w, float b) {
    mat3 P = panelM(pi);
    vec3 p = P[0] + P[1] * uv.x + P[2] * uv.y;
    float r = 0.5 * length(P[1]);
    float per = 4.0 / max(mat_flow, 0.05);                        // beats between flips
    float t = s / per + hash1(float(pi) + 3.1);                   // each panel flips at its own moment
    float e = floor(t);
    float o0 = step(0.5, hash1(float(pi) * 7.13 + e));
    float o1 = step(0.5, hash1(float(pi) * 7.13 + e + 1.0));
    float f = smoothstep(0.75, 1.0, fract(t));
    return mix(truchetSet(p, P, o0, r, w, b), truchetSet(p, P, o1, r, w, b), f);
}

// 2) Rosettes: interlocking circles around the 12 spikes and the 20 three-fold corners
float pRosettes(vec3 dir, float s, float w, float b) {
    float br = sin(s * mat_flow * TAU / 16.0);
    float r5 = (0.50 + 0.12 * br) / mat_density;
    float r3 = (0.22 - 0.07 * br) / mat_density;
    float d = 10.0;
    for (int i = 0; i < 12; i++) d = min(d, abs(ang(dir, spike(i)) - r5));
    for (int i = 0; i < 20; i++) d = min(d, abs(ang(dir, triAxis(i)) - r3));
    return line_(d, w, b);
}

// 3) Zone Lines: lines parallel to the panel edges, they continue as closed belts around the body
float pZoneLines(int pi, vec2 uv, float s, float w, float b) {
    mat3 P = panelM(pi);
    float h = length(cross(P[1], P[2])) / length(P[1]);            // perpendicular distance per unit u / v
    float a = 0.5 * fract(s * mat_flow * 0.0625);                   // lines open from the middle to the edges
    float a2 = mat_density > 1.2 ? fract(a / 0.5 + 0.5) * 0.5 : a;
    float du = min(abs(abs(uv.x - 0.5) - a), abs(abs(uv.x - 0.5) - a2)) * h;
    float dv = min(abs(abs(uv.y - 0.5) - a), abs(abs(uv.y - 0.5) - a2)) * h;
    return line_(min(du, dv), w, b);
}

// 4/5) Cells: Voronoi borders plus nested copies that move inwards
float cells(float a1, float a2, float s, float spc, float w, float b) {
    float e = 0.5 * (a2 - a1);                                       // distance to the cell border
    return line_(contour(e, spc, s * mat_flow * 0.08), w, b);
}
float pPentagons(vec3 dir, float s, float w, float b) {
    float a1 = 9.0, a2 = 9.0;
    for (int i = 0; i < 12; i++) { float a = ang(dir, spike(i)); if (a < a1) { a2 = a1; a1 = a; } else if (a < a2) a2 = a; }
    return cells(a1, a2, s, 0.30 / mat_density, w, b);
}
float pTriangles(vec3 dir, float s, float w, float b) {
    float a1 = 9.0, a2 = 9.0;
    for (int i = 0; i < 20; i++) { float a = ang(dir, triAxis(i)); if (a < a1) { a2 = a1; a1 = a; } else if (a < a2) a2 = a; }
    return cells(a1, a2, s, 0.24 / mat_density, w, b);
}

// 6) Interference: waves from all 12 spikes, the zero lines form a flowing net
float pInterference(vec3 dir, float s, float w, float b) {
    float f = 5.5 * mat_density;
    float v = 0.0; vec3 g = vec3(0.0);
    for (int i = 0; i < 12; i++) {
        float dirSign = mod(float(i), 2.0) < 0.5 ? 1.0 : -1.0;
        vec3 c = spike(i);
        float ph = ang(dir, c) * f - s * mat_flow * 0.8 * dirSign;
        v += cos(ph);
        g += f * sin(ph) * normalize(c - dir * dot(dir, c) + 1e-5);   // analytic gradient
    }
    return line_(abs(v) / max(length(g), f * 0.5), w, b);            // |v| / |gradient| = distance to the zero line
}

// 7) Ring Chain: a ring around every panel centre, neighbouring rings touch at the shared edge midpoint
float pRings(vec3 dir, float s, float w, float b) {
    float r = (0.314 + 0.09 * sin(s * mat_flow * TAU / 16.0)) / mat_density;
    float d = 10.0;
    for (int i = 0; i < 30; i++) d = min(d, abs(ang(dir, faceN(i)) - r));
    return line_(d, w, b);
}

float pattern(int id, vec3 dir, int pi, vec2 uv, float s, float w, float b) {
    if (id == 0) return pWeave(dir, s, w, b);
    if (id == 1) return pTruchet(pi, uv, s, w, b);
    if (id == 2) return pRosettes(dir, s, w, b);
    if (id == 3) return pZoneLines(pi, uv, s, w, b);
    if (id == 4) return pPentagons(dir, s, w, b);
    if (id == 5) return pTriangles(dir, s, w, b);
    if (id == 6) return pInterference(dir, s, w, b);
    return pRings(dir, s, w, b);
}
// which pattern plays in slot n of the sequence
int seqPattern(float n) {
    if (mat_mode == 0) return int(mod(n, float(NPAT)));                  // cycle all
    if (mat_mode == 1) return int(mod(n * 5.0, float(NPAT)));            // shuffle (never repeats back to back)
    if (mat_mode == 2) return mod(n, 2.0) < 0.5 ? mat_pat_a : mat_pat_b; // A <-> B
    return mat_pat_a;                                                     // hold A
}

vec4 weaveShade(vec3 dir, int pi, vec2 uv) {
    float s = mat_sync ? (TIME - 0.5 * duoShift() / max(mat_speed, 0.01)) * mat_speed * 2.0 : (TIME - 0.5 * duoShift() / max(mat_speed, 0.01)) * mat_speed;
    float bass = (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0;
    float kick = smoothstep(mat_thresh, mat_thresh + 0.35, bass);
    if (hostBeat()) kick = mat_onset;              // Droid Player: the detected kick

    // sequence position and transition
    float cyc = max(mat_cycle_beats, 0.5);
    float n = floor(s / cyc), f = fract(s / cyc);
    float k = smoothstep(1.0 - clamp(mat_blend, 0.02, 1.0), 1.0, f);
    float g = 0.0;                                                       // where the transition starts first
    if (mat_trans == 1) g = 0.5 * (1.0 - dir.z);                          // from the hanging point down
    if (mat_trans == 2) { float a = 9.0; for (int i = 0; i < 12; i++) a = min(a, ang(dir, spike(i))); g = clamp(a / 0.65, 0.0, 1.0); }
    if (mat_trans == 3) g = hash1(float(pi) * 3.7 + n);                   // panel by panel
    float W = mat_trans == 0 ? 0.0 : 1.3;
    float kk = smoothstep(0.0, 1.0, k * (1.0 + W) - g * W);

    // blur peaks in the middle of the transition, kicks add some too
    float blur = (mat_soft + mat_blur * 3.5 * 4.0 * kk * (1.0 - kk) + mat_audio_blur * 2.0 * kick) * LEDU;
    float w = mat_width * LEDU * 0.5 * (1.0 + mat_audio_width * kick);

    int pa = seqPattern(n), pb = seqPattern(n + 1.0);
    vec3 ca = mod(n, 2.0) < 0.5 ? mat_color.rgb : mat_color2.rgb;
    vec3 cb = mod(n, 2.0) < 0.5 ? mat_color2.rgb : mat_color.rgb;
    vec3 col = vec3(0.0);
    if (kk < 0.999) col += ca * pattern(pa, dir, pi, uv, s, w, blur) * (1.0 - kk);
    if (kk > 0.001) col += cb * pattern(pb, dir, pi, uv, s, w, blur) * kk;

    float level = mix(1.0, 0.15 + 0.85 * kick, mat_audio_react * music()) * mat_bright;
    col = max(col, vec3(mat_background)) * level;
    return vec4(col, 1.0);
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
    dir = duoDir(dir);
    return weaveShade(dir, pi, uv);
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
