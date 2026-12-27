/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "Fire effects for the rhombic triacontahedron sphere (LED matrix atlas, 30 droidmatrix fixtures). Fireballs fly through 3D space and skim or cut through the body with a flaming comet tail in warm colours; a burning front (shell scan), a fireball that hits and turns into flames, inferno, meteor shower, orbit and embers. Flames rise towards the hanging point. 5 palettes, kick flare, bass height. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "LABEL": "Effect/Effect",
            "NAME": "mat_effect",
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
                "Fireball",
                "Fire Wave",
                "Ignite",
                "Inferno",
                "Meteor Shower",
                "Orbit",
                "Embers",
                "Auto Mix"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Effect/Cycle Beats",
            "NAME": "mat_cycle_beats",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 32.0,
            "DEFAULT": 8.0
        },
        {
            "LABEL": "Fireball/Size",
            "NAME": "mat_size",
            "TYPE": "float",
            "MIN": 0.1,
            "MAX": 1.0,
            "DEFAULT": 0.45
        },
        {
            "LABEL": "Fireball/Altitude",
            "NAME": "mat_alt",
            "TYPE": "float",
            "MIN": -0.6,
            "MAX": 0.6,
            "DEFAULT": 0.05
        },
        {
            "LABEL": "Fireball/Tail",
            "NAME": "mat_tail",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.5,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Fireball/Flicker",
            "NAME": "mat_flicker",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Fire/Flame Height",
            "NAME": "mat_height",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.55
        },
        {
            "LABEL": "Fire/Flow",
            "NAME": "mat_flow",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Fire/Turbulence",
            "NAME": "mat_turb",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.4
        },
        {
            "LABEL": "Fire/Embers",
            "NAME": "mat_embers",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.5,
            "DEFAULT": 0.25
        },
        {
            "LABEL": "Fire/Base Glow",
            "NAME": "mat_glow",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 0.5,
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
            "LABEL": "Audio/Kick Flare",
            "NAME": "mat_kick_flare",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.8
        },
        {
            "LABEL": "Audio/Bass Height",
            "NAME": "mat_bass_height",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.5,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Audio/Kick Sparks",
            "NAME": "mat_kick_sparks",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.7
        },
        {
            "LABEL": "Color/Palette",
            "NAME": "mat_palette",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3,
                4
            ],
            "LABELS": [
                "Fire",
                "Blue Flame",
                "Toxic Green",
                "Purple Plasma",
                "Tint Color"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Color/Tint",
            "NAME": "mat_tint",
            "TYPE": "color",
            "DEFAULT": [
                1.0,
                0.35,
                0.1,
                1.0
            ]
        },
        {
            "LABEL": "Color/Heat",
            "NAME": "mat_heat",
            "TYPE": "float",
            "MIN": 0.2,
            "MAX": 2.0,
            "DEFAULT": 1.0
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
const vec3 UP = vec3(0.0, 0.0, 1.0);    // the hanging point is up, flames rise towards it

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
float hash1(float n) { return fract(sin(mod(n, 4096.0) * 12.9898 + 0.731) * 43758.5453); }
float hash3(vec3 p) {
    p = fract(p * 0.3183099 + vec3(0.1, 0.2, 0.3));
    p *= 17.0;
    return fract(p.x * p.y * p.z * (p.x + p.y + p.z));
}
float vnoise(vec3 x) {
    vec3 i = floor(x), f = fract(x);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(mix(hash3(i), hash3(i + vec3(1, 0, 0)), f.x), mix(hash3(i + vec3(0, 1, 0)), hash3(i + vec3(1, 1, 0)), f.x), f.y),
               mix(mix(hash3(i + vec3(0, 0, 1)), hash3(i + vec3(1, 0, 1)), f.x), mix(hash3(i + vec3(0, 1, 1)), hash3(i + vec3(1, 1, 1)), f.x), f.y), f.z);
}
float fbm(vec3 p) {
    float a = 0.5, s = 0.0;
    for (int i = 0; i < 4; i++) { s += a * vnoise(p); p = p * 2.07 + vec3(1.7, 9.2, 3.1); a *= 0.5; }
    return s / 0.9375;
}
vec3 randDir(float seed) {
    float z = hash1(seed * 1.31) * 2.0 - 1.0, a = hash1(seed * 2.17 + 5.0) * TAU;
    return vec3(sqrt(1.0 - z * z) * cos(a), sqrt(1.0 - z * z) * sin(a), z);
}
float ang(vec3 a, vec3 b) { return acos(clamp(dot(a, b), -1.0, 1.0)); }
float wrapPI(float a) { return mod(a + PI, TAU) - PI; }

// heat 0..1 (+ > 1 = white hot) -> colour
vec3 palette(float h) {
    h = max(h, 0.0);
    float a = smoothstep(0.0, 0.45, h), b = smoothstep(0.25, 0.8, h), c = smoothstep(0.8, 1.25, h);
    vec3 col;
    if (mat_palette == 0) col = vec3(a, b * 0.85, c * 0.8);                    // fire: red -> orange -> yellow -> white
    else if (mat_palette == 1) col = vec3(c * 0.9, b * 0.9, a);                // blue flame
    else if (mat_palette == 2) col = vec3(b * 0.7, a, c * 0.8);                // toxic green
    else if (mat_palette == 3) col = vec3(a, c * 0.8, b);                      // purple plasma
    else col = mix(mat_tint.rgb * a, vec3(1.0), c * 0.8);                      // tint colour with a white core
    return col + vec3(max(h - 1.0, 0.0));
}

// flame noise: moves upward (towards the hanging point), turbulence = scale
float flames(vec3 dir, float s) {
    float sc = 2.5 + 4.0 * mat_turb;
    return fbm(dir * sc - UP * s * mat_flow * 0.9 + vec3(0.0, s * 0.13, 0.0));
}

// ---------- fireball in 3D: a hot ball flies along a straight path, its tail is a cone behind it ----------
float fireball(vec3 dir, vec3 C, vec3 V, float R, float tailLen, float s) {
    float n = flames(dir, s) - 0.5;
    vec3 q = dir - C;
    float ball = 1.0 - smoothstep(R * 0.25, R * (1.0 + 0.5 * mat_flicker * n), length(q));
    float k = clamp(dot(q, -V), 0.0, tailLen);                 // how far back along the tail
    float t = k / max(tailLen, 1e-3);
    float r = R * mix(1.0, 0.35, t) * (1.0 + 0.9 * mat_flicker * n);
    float tail = (1.0 - smoothstep(r * 0.2, r, length(q + V * k))) * (1.0 - t) * step(0.0, dot(q, -V));
    tail *= 0.75 + 0.5 * mat_flicker * n;
    return max(ball * 1.25, tail * 0.95);
}
float gHit = 0.0;                                                // the kick: the fireballs swell with it
// 1) Fire Wave: the shell scan as a burning front, flames and embers stay behind it
float fxWave(vec3 dir, float seed, float p, float s) {
    vec3 c = randDir(seed) * 2.4;
    float n = flames(dir, s);
    float d = mix(1.25, 3.7, p) - length(dir - c) + (n - 0.5) * 0.35 * mat_flicker;   // > 0 = already burnt
    float edge = 1.0 - smoothstep(0.0, 0.07 + 0.2 * mat_size, abs(d));
    float behind = d > 0.0 ? exp(-d / max(mat_tail * 0.9, 0.02)) * (0.35 + 0.9 * n) : 0.0;
    return max(edge * 1.2, behind);
}
// 2) Ignite: a fireball shoots in, hits the body and turns into flames that spread and die down
float fxIgnite(vec3 dir, float seed, float p, float s) {
    vec3 T = randDir(seed);
    T = normalize(T + vec3(0.0, 0.0, -0.4));                      // prefer the lower half, flames have room to rise
    float hitT = 0.3;
    if (p < hitT) {
        vec3 V = normalize(-T + 0.35 * normalize(cross(T, randDir(seed + 2.0))));
        vec3 C = mix(T - V * 3.2, T, p / hitT);
        return fireball(dir, C, V, mat_size, mat_tail * 2.0, s);
    }
    float q = (p - hitT) / (1.0 - hitT);
    float a = ang(dir, T);
    float flash = (1.0 - smoothstep(0.0, 0.12, q)) * (1.0 - smoothstep(0.0, mat_size * 1.5 + q * 2.0, a)) * 1.4;
    float rise = max(dot(dir - T, UP), 0.0);                      // flames reach further upwards
    float reach = (0.2 + 0.85 * smoothstep(0.0, 0.5, q)) * (0.4 + mat_height) * (1.0 + 1.3 * rise);
    float fuel = (1.0 - smoothstep(reach * 0.4, reach, a)) * (1.0 - smoothstep(0.55, 1.0, q));
    float n = flames(dir, s);
    float fire = smoothstep(0.25, 1.0, n * 1.3 * fuel + fuel * 0.1);
    return max(flash, fire * 0.95);
}
// 3) Inferno: the whole body burns from the bottom up
float fxInferno(vec3 dir, float s, float bass) {
    float h = 0.5 * (1.0 + dir.z);                                // 0 = bottom, 1 = hanging point
    float level = clamp(mat_height + mat_bass_height * bass * 0.6, 0.0, 1.4);
    float n = flames(dir, s);
    float base = 1.0 - smoothstep(0.0, level + 0.05, h);
    return smoothstep(0.2, 1.0, n * (0.3 + 1.25 * base) + base * 0.12) * 0.95;
}
// comet on the surface along a great circle (used by Meteor Shower and Orbit)
float surfComet(vec3 dir, vec3 n, float head, float w, float tailAng, float s) {
    vec3 b1 = normalize(cross(n, abs(n.z) < 0.9 ? UP : vec3(1.0, 0.0, 0.0)));
    vec3 b2 = cross(n, b1);
    float off = asin(clamp(dot(dir, n), -1.0, 1.0));
    float phi = atan(dot(dir, b2), dot(dir, b1));
    float dl = wrapPI(head - phi);                                 // > 0 = behind the head
    float nn = flames(dir, s) - 0.5;
    float t = clamp(dl / max(tailAng, 1e-3), 0.0, 1.0);
    w *= 1.0 + 0.7 * gHit;
    float width = w * mix(1.0, 0.3, t) * (1.0 + 0.8 * mat_flicker * nn);
    float tail = dl >= 0.0 ? (1.0 - t) * (1.0 - smoothstep(width * 0.2, width, abs(off))) : 0.0;
    float hd = length(vec2(dl, off));
    float headv = 1.0 - smoothstep(w * 0.3, w * 1.2, hd);
    return max(headv * 1.3, tail * (0.8 + 0.4 * mat_flicker * nn));
}
// 0) Fireball: a hot ball flies around the body on a great circle and drags a curved flaming tail;
//    altitude > 0 lifts it off the surface (smaller spot), < 0 sinks it into the body (bigger, shell-scan look)
float fxFireball(vec3 dir, float seed, float p, float s) {
    vec3 n = randDir(seed);
    float head = hash1(seed + 4.0) * TAU + (p - 0.1) * PI * 1.6;
    float w = sqrt(max(mat_size * mat_size - mat_alt * abs(mat_alt), 0.0004));
    return surfComet(dir, n, head, w, mat_tail * 3.0, s) * (1.0 - smoothstep(0.9, 1.0, p)) * smoothstep(0.0, 0.05, p);
}
// 4) Meteor Shower: several small fireballs streak across the surface
float fxMeteors(vec3 dir, float seed, float p, float s) {
    float m = 0.0;
    for (int k = 0; k < 5; k++) {
        float sk = seed + float(k) * 17.3;
        float start = hash1(sk + 1.0) * 0.5;
        float q = (p - start) / 0.5;
        if (q < 0.0 || q > 1.0) continue;
        vec3 n = randDir(sk);
        float head = hash1(sk + 4.0) * TAU + q * PI * 1.2;
        m = max(m, surfComet(dir, n, head, mat_size * 0.45, mat_tail * 1.8, s) * (1.0 - smoothstep(0.85, 1.0, q)));
    }
    return m;
}
// 5) Orbit: one big fireball circles the body endlessly, its orbit slowly tilts
float fxOrbit(vec3 dir, float s) {
    vec3 n = normalize(vec3(sin(s * 0.031) * 0.8, cos(s * 0.023) * 0.8, 1.0));
    return surfComet(dir, n, s * mat_flow * 0.35, mat_size * 0.8, mat_tail * 3.0, s);
}
// 6) Embers: glowing sparks drift upwards and flicker out
float fxEmbers(vec3 dir, float s, float amount) {
    vec3 p = dir * 9.0 - UP * s * mat_flow * 0.6;
    vec3 cell = floor(p);
    float r = hash3(cell);
    vec3 jit = vec3(hash3(cell + 7.1), hash3(cell + 3.3), hash3(cell + 5.9));
    float d = length(fract(p) - jit);
    float on = step(1.0 - amount * 0.35, r);
    float flick = 0.55 + 0.45 * sin(s * 9.0 + r * 60.0);
    return on * flick * (1.0 - smoothstep(0.15, 0.5, d)) * 1.1;
}

float effect(int id, vec3 dir, float seed, float p, float s, float bass) {
    if (id == 0) return fxFireball(dir, seed, p, s);
    if (id == 1) return fxWave(dir, seed, p, s);
    if (id == 2) return fxIgnite(dir, seed, p, s);
    if (id == 3) return fxInferno(dir, s, bass);
    if (id == 4) return fxMeteors(dir, seed, p, s);
    if (id == 5) return fxOrbit(dir, s);
    return fxEmbers(dir, s, 1.0);
}

vec4 fireShade(vec3 dir) {
    float s = mat_sync ? (TIME - 0.5 * duoShift() / max(mat_speed, 0.01)) * mat_speed * 2.0 : (TIME - 0.5 * duoShift() / max(mat_speed, 0.01)) * mat_speed * 2.0;                          // in beats
    float bass = (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0;
    float kick = smoothstep(mat_thresh, mat_thresh + 0.35, bass);
    if (hostBeat()) kick = mat_onset;              // Droid Player: the detected kick

    gHit = mat_kick_flare * kick * music();

    float cyc = max(mat_cycle_beats, 0.5);
    float x = s / cyc;
    float e = floor(x), p = fract(x);
    float seed = e * 7.31 + 1.0;
    int id = mat_effect;
    float env = 1.0;
    if (mat_effect >= 7) {                                           // auto mix: a new fire effect every cycle
        id = int(hash1(seed * 0.77) * 6.99);
        env = smoothstep(0.0, 0.06, p) * (1.0 - smoothstep(0.94, 1.0, p));
        if (id == 0 || id == 1 || id == 2 || id == 4) env = 1.0;      // these start and end by themselves
    }
    float heat = effect(id, dir, seed, p, s, bass) * env;
    if (mat_embers > 0.0 && id != 6) heat = max(heat, fxEmbers(dir, s, mat_embers) * 0.8);
    float spk = mat_kick_sparks * kick * music();                    // the kick throws sparks
    if (spk > 0.02) heat = max(heat, fxEmbers(dir, s, min(0.4 + spk, 1.0)) * smoothstep(0.0, 0.5, spk));
    heat *= mat_heat * hitLevel(0.8 * mat_kick_flare, kick) * (1.0 + 0.6 * mat_kick_flare * kick);
    heat = max(heat, mat_glow * (0.5 + 0.5 * flames(dir, s * 0.3)));   // smouldering base glow

    return vec4(palette(heat) * mat_bright, 1.0);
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
    return fireShade(dir);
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
