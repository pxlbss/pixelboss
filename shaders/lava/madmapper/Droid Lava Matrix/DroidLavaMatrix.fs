/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "A lava lamp inside the rhombic triacontahedron sphere (LED matrix atlas, 30 droidmatrix fixtures). Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red. A pool of wax lies in the bottom cap, the bulb heats it, blobs swell, neck off and rise slowly as stretched drops, cool and flatten at the top and sink back. Soft subsurface glow, light from below, glowing liquid. Pulse: Breath or Heartbeat on the BPM grid (with a heat wave climbing up), or Bass / Kick from the audio. 8 palettes, Color Auto Cycle crossfades through them. Duo: shared space puts each blob in sphere A or B; mirror, echo, unison. 1 beat = 0.5 s.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "LABEL": "Lava/Blobs",
            "NAME": "mat_count",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 8.0,
            "DEFAULT": 6.0
        },
        {
            "LABEL": "Lava/Size",
            "NAME": "mat_size",
            "TYPE": "float",
            "MIN": 0.15,
            "MAX": 0.6,
            "DEFAULT": 0.3
        },
        {
            "LABEL": "Lava/Goo",
            "NAME": "mat_goo",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Lava/Pool",
            "NAME": "mat_pool",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Lava/Depth",
            "NAME": "mat_depth",
            "TYPE": "float",
            "MIN": 0.7,
            "MAX": 1.25,
            "DEFAULT": 0.95
        },
        {
            "LABEL": "Flow/Speed",
            "NAME": "mat_flow",
            "TYPE": "float",
            "MIN": 0.1,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Flow/Stretch",
            "NAME": "mat_stretch",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.8
        },
        {
            "LABEL": "Flow/Wobble",
            "NAME": "mat_wobble",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Pulse/Mode",
            "NAME": "mat_pulse_mode",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3,
                4
            ],
            "LABELS": [
                "Off",
                "Breath",
                "Heartbeat",
                "Bass",
                "Kick"
            ],
            "DEFAULT": 1
        },
        {
            "LABEL": "Pulse/Amount",
            "NAME": "mat_pulse",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Pulse/Beats",
            "NAME": "mat_pulse_beats",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 16.0,
            "DEFAULT": 4.0
        },
        {
            "LABEL": "Pulse/Heat Wave",
            "NAME": "mat_heatwave",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Look/Softness",
            "NAME": "mat_soft",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Look/Core Glow",
            "NAME": "mat_core",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Look/Bulb Light",
            "NAME": "mat_bulb",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Look/Rim",
            "NAME": "mat_rim",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.35
        },
        {
            "LABEL": "Look/Halo",
            "NAME": "mat_halo",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.5,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Look/Liquid",
            "NAME": "mat_liquid",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.4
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
            "LABEL": "Audio/Kick Burst",
            "NAME": "mat_burst",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.7
        },
        {
            "LABEL": "Audio/Bass Heat",
            "NAME": "mat_bass_heat",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.6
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
            "NAME": "mat_onset_age",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 10.0,
            "DEFAULT": 10.0,
            "LABEL": "Beat/Onset Age"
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
                4,
                5,
                6,
                7
            ],
            "LABELS": [
                "Classic",
                "Magma",
                "Purple Haze",
                "Toxic",
                "Ocean",
                "Sunset",
                "Rainbow",
                "Tint A/B"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Color/Variety",
            "NAME": "mat_variety",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.3
        },
        {
            "LABEL": "Color/Auto Cycle",
            "NAME": "mat_cycle",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Color/Cycle Beats",
            "NAME": "mat_cycle_beats",
            "TYPE": "float",
            "MIN": 8.0,
            "MAX": 128.0,
            "DEFAULT": 32.0
        },
        {
            "LABEL": "Color/Tint A",
            "NAME": "mat_tint",
            "TYPE": "color",
            "DEFAULT": [
                1.0,
                0.3,
                0.05,
                1.0
            ]
        },
        {
            "LABEL": "Color/Tint B",
            "NAME": "mat_tint2",
            "TYPE": "color",
            "DEFAULT": [
                0.35,
                0.0,
                0.4,
                1.0
            ]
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

// ---------- colour auto cycle: one palette every "Cycle Beats" (1 beat = 0.5 s, 120 BPM) ----------

// Droid Player beat detection in use (the player sets mat_host_beat; "Detected Kicks" switches it off)
bool hostBeat() { return mat_host_beat && mat_kicks; }

float cyX() { return TIME * 2.0 / max(mat_cycle_beats, 1.0); }
float cyStep() { return floor(cyX()); }
const int MAXB = 8;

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
vec3 hsv(float h, float s, float v) {
    vec3 p = abs(fract(vec3(h) + vec3(0.0, 2.0 / 3.0, 1.0 / 3.0)) * 6.0 - 3.0);
    return v * mix(vec3(1.0), clamp(p - 1.0, 0.0, 1.0), s);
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

// ---------- Lava lamp ----------
// The sphere is the lamp: z = up (hanging point). A pool of wax lies in the bottom cap, the bulb heats it,
// blobs swell, neck off, rise slowly as stretched drops, cool and flatten at the top and sink back.

// 0 Classic, 1 Magma, 2 Purple Haze, 3 Toxic, 4 Ocean, 5 Sunset, 6 Rainbow (per blob), 7 Tint A/B
void palette(int i, float hue, out vec3 cool, out vec3 hot, out vec3 liquid) {
    if (i == 0)      { cool = vec3(1.00, 0.16, 0.02); hot = vec3(1.00, 0.62, 0.12); liquid = vec3(0.55, 0.05, 0.22); }
    else if (i == 1) { cool = vec3(0.55, 0.02, 0.00); hot = vec3(1.00, 0.50, 0.04); liquid = vec3(0.16, 0.02, 0.00); }
    else if (i == 2) { cool = vec3(0.45, 0.06, 1.00); hot = vec3(1.00, 0.30, 0.75); liquid = vec3(0.02, 0.10, 0.45); }
    else if (i == 3) { cool = vec3(0.25, 1.00, 0.02); hot = vec3(0.85, 1.00, 0.20); liquid = vec3(0.00, 0.22, 0.30); }
    else if (i == 4) { cool = vec3(0.00, 0.35, 1.00); hot = vec3(0.20, 1.00, 0.85); liquid = vec3(0.10, 0.00, 0.35); }
    else if (i == 5) { cool = vec3(1.00, 0.04, 0.35); hot = vec3(1.00, 0.55, 0.05); liquid = vec3(0.22, 0.00, 0.45); }
    else if (i == 6) { cool = hsv(hue, 0.95, 1.0); hot = hsv(hue + 0.07, 0.55, 1.0); liquid = vec3(0.10, 0.02, 0.24); }
    else             { cool = mat_tint.rgb; hot = mix(mat_tint.rgb, vec3(1.0), 0.45); liquid = mat_tint2.rgb; }
}
// the palette, or with Color Auto Cycle a slow crossfade through the first 6 palettes
void lavaColors(float hue, out vec3 cool, out vec3 hot, out vec3 liquid) {
    if (!mat_cycle) { palette(mat_palette, hue, cool, hot, liquid); return; }
    float x = cyX(), n = floor(x);
    float t = smoothstep(0.6, 1.0, fract(x));                                 // lava is slow: long crossfade
    vec3 c1, h1, l1, c2, h2, l2;
    palette(int(mod(n, 6.0)), hue, c1, h1, l1);
    palette(int(mod(n + 1.0, 6.0)), hue, c2, h2, l2);
    cool = mix(c1, c2, t); hot = mix(h1, h2, t); liquid = mix(l1, l2, t);
}

// blob i: life cycle phase u (0 = sits in the pool, 0.5 = top), centre, vertical speed (-1..1), temperature
void blobState(int i, float s, out vec3 c, out float vel, out float temp) {
    float fi = float(i);
    float h1 = hash1(fi * 3.1 + 1.0), h2 = hash1(fi * 5.7 + 2.0), h3 = hash1(fi * 7.3 + 3.0), h4 = hash1(fi * 9.1 + 4.0), h5 = hash1(fi * 2.3 + 5.0);
    float period = mix(26.0, 54.0, h1) / max(mat_flow, 0.05);                 // in beats: a full rise and fall
    float u = fract(s / period + h2);
    float hh = 0.5 - 0.5 * cos(TAU * u);
    hh = hh * hh * (3.0 - 2.0 * hh);                                          // lingers in the pool and under the top
    float top = mix(0.25, 0.92, h3);                                          // some blobs turn back half way
    float dep = mat_depth - 0.4 * max(0.95 - mat_depth, 0.0);                 // small = deep inside, only the thick blobs reach the wall
    float z = mix(-0.98, top, hh) * dep;
    vel = sin(TAU * u);
    temp = 0.5 + 0.5 * cos(TAU * (u + 0.07));                                 // hot when it leaves the pool, coolest after the top
    float a = h4 * TAU + 0.25 * sin(s * 0.021 * mat_flow + h5 * TAU) + s * 0.006 * (h5 - 0.5) * mat_flow;
    float rxy = sqrt(max(dep * dep - z * z, 0.0));
    c = vec3(rxy * cos(a), rxy * sin(a), z);
    if (duoShared()) c += duoCenter(h5 > 0.5 ? 2 : 1);                        // shared space: every blob lives in sphere A or B
}

// metaball field of all blobs + the pool; also the mean temperature and blob hue at p
float lavaField(vec3 p, float s, float swell, out float temp, out float hue) {
    int cnt = int(mat_count);
    float n = mix(4.0, 1.6, mat_goo);                                         // lower falloff = more goo, earlier necks
    float st = mat_stretch + 4.0 * max(mat_stretch - 0.8, 0.0);               // upper half: long threads
    float F = 0.0, T = 0.0;
    vec2 H = vec2(0.0);
    for (int i = 0; i < MAXB; i++) {
        if (i >= cnt) break;
        vec3 c; float vel, tp;
        blobState(i, s, c, vel, tp);
        vec3 q = p - c;
        // drops: stretched along the way they move, the tail behind longer than the nose
        float tail = q.z * vel < 0.0 ? 1.25 : 0.35;
        q.z /= 1.0 + st * abs(vel) * tail;
        q.xy *= 1.0 + 0.2 * st * abs(vel);
        q.z *= 1.0 + 0.35 * (1.0 - tp) * (1.0 - abs(vel));                    // cooled blobs flatten under the top
        float R = mat_size * (0.75 + 0.5 * hash1(float(i) * 11.3)) * (0.85 + 0.3 * tp) * (1.0 + swell);
        float f = pow(R / (length(q) + 1e-3), n);
        F += f; T += f * tp;
        float hb = hash1(float(i) * 4.7 + 0.3) * TAU;
        H += f * vec2(cos(hb), sin(hb));
    }
    // the pool in the bottom cap, its surface slowly heaving
    float pu = max(mat_pool - 0.5, 0.0);
    float lvl = -1.02 + 0.5 * mat_pool + 2.8 * pu * pu +                      // full: the ball is half full of wax
                0.07 * (vnoise(vec3(p.xy * 2.2, s * 0.06 * mat_flow)) - 0.5) * 2.0 + 0.08 * swell;
    float Rp = 0.12 + 0.2 * mat_goo;
    float d = p.z - lvl;
    float fp = mat_pool > 0.001 ? pow(Rp / (max(d, -0.5 * Rp) + Rp), n) : 0.0;
    F += fp; T += fp;
    H += fp * vec2(cos(s * 0.013), sin(s * 0.013));                           // the pool slowly changes hue (Rainbow)
    temp = T / max(F, 1e-4);
    hue = atan(H.y, H.x + 1e-5) / TAU;
    return F;
}

// turns a colour around the grey axis (a = radians)
vec3 hueTurn(vec3 c, float a) {
    vec3 k = vec3(0.57735);
    return max(c * cos(a) + cross(k, c) * sin(a) + k * dot(k, c) * (1.0 - cos(a)), 0.0);
}

vec4 lavaShade(vec3 dir) {
    float s = TIME * mat_speed * 2.0;                                         // in beats (1 beat = 0.5 s at speed 1)
    float bass = (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0;
    float kick = smoothstep(mat_thresh, mat_thresh + 0.35, bass);
    if (hostBeat()) kick = mat_onset * (mat_thresh > 0.15 ? smoothstep(0.6 * (mat_thresh - 0.15), mat_thresh, bass) : 1.0);   // Droid Player: the detected kick, if the bass is loud enough
    vec3 p = duoPoint(dir, s);

    // pulse: Off, Breath, Heartbeat (both on the BPM grid), Bass, Kick
    float ph = fract(s / max(mat_pulse_beats, 0.25));
    float pv = 0.0, wave = -9.0;
    if (mat_pulse_mode == 1) { pv = 0.5 - 0.5 * cos(TAU * ph); pv *= pv; wave = ph; }
    else if (mat_pulse_mode == 2) {                                           // lub-dub
        float a = ph * 6.0, b = max(ph - 0.16, 0.0) * 6.0;
        pv = max(a * exp(1.0 - a), 0.7 * (ph > 0.16 ? b * exp(1.0 - b) : 0.0));
        pv = pow(clamp(pv, 0.0, 1.0), 1.5); wave = ph;
    }
    else if (mat_pulse_mode == 3) pv = clamp(smoothstep(mat_thresh, mat_thresh + 0.5, bass), 0.0, 1.0);
    else if (mat_pulse_mode == 4) pv = kick;
    if (mat_pulse_mode > 2) pv *= music();
    float pk = mat_pulse + 1.4 * max(mat_pulse - 0.5, 0.0);                   // upper half: the pulse gets violent
    float pa = clamp(pv * pk + 0.7 * mat_burst * kick * music() + 0.5 * mat_bass_heat * bass, 0.0, 2.2);   // the wax swells and heats up with the music
    float swell = 0.32 * pa;

    // convection: the space flows upwards and curls, so the outlines never look like plain spheres
    vec3 fl = vec3(0.0, 0.0, -s * 0.05 * mat_flow);
    float wb = mat_wobble + 2.0 * max(mat_wobble - 0.6, 0.0);                 // upper half: the wax tears and curls
    vec3 pw = p + wb * 0.24 * (vec3(vnoise(p * 1.7 + fl), vnoise(p * 1.7 + fl + 5.2), vnoise(p * 1.7 + fl + 9.7)) - 0.5)
                + wb * 0.08 * (vec3(vnoise(p * 4.1 + fl * 2.0), vnoise(p * 4.1 + fl * 2.0 + 3.3), 0.5) - 0.5);

    float temp, hue, t2, h2;
    float F = lavaField(pw, s, swell, temp, hue);
    float L = log(max(F, 1e-6));                                              // 0 = wax surface
    float Ld = log(max(lavaField(pw - vec3(0.0, 0.0, 0.16), s, swell, t2, h2), 1e-6));

    vec3 cool, hot, liquid;
    lavaColors(hue, cool, hot, liquid);
    float vs = sin(TAU * hue), vari = 0.5 * vs * mat_variety;                 // per-blob shade

    // heat wave: a warm band climbs from the pool on every pulse (Breath / Heartbeat); the wax bulges where it passes
    float lz = dir.z;                                                          // bulb at the bottom of this sphere
    float wd = (lz + 1.15 - 2.5 * wave) / 0.24;
    float hwave = wave > -1.0 ? exp(-wd * wd) * (1.0 - wave * wave) * min(2.0 * mat_pulse, 1.0) * mat_heatwave * mat_heatwave : 0.0;
    L += 0.9 * hwave;

    float su = max(mat_soft - 0.5, 0.0);
    float e = 0.02 + 0.57 * mat_soft + 5.0 * su * su;                         // 0 = cut out, 1 = fog
    float body = smoothstep(-e, e * 0.6, L);
    float core = smoothstep(0.0, 1.8, L);                                     // thick wax: the light scatters inside
    float under = clamp((L - Ld) * 1.6, 0.0, 1.0);                            // faces turned to the bulb
    float rimW = 0.05 + 0.21 * mat_soft;
    float rim = exp(-(L * L) / (rimW * rimW));

    float reach = mix(2.4, 0.9, clamp(pa, 0.0, 1.0));                         // the pulse lets the light climb higher
    float bulb = exp(-(lz + 1.0) * reach);

    float band = hwave;
    float kw = hostBeat() ? mat_onset_age / 0.8 : 9.0;                        // every kick sends its own heat wave up
    if (kw < 1.0) { float kz = (lz + 1.15 - 2.5 * kw) / 0.26; band += 1.4 * mat_burst * exp(-kz * kz) * (1.0 - kw); }

    float heat = clamp(0.55 * temp + 0.45 * core * mat_core + 0.6 * band + 0.3 * pa + vari, 0.0, 1.0);
    vec3 wax = mix(cool, hot, heat);
    wax = mix(wax, mix(hot, vec3(1.0), 0.3), 2.2 * max(mat_core - 0.6, 0.0) * core);   // Core Glow: up = the thick wax glows from inside
    wax = mix(wax, cool, 1.2 * max(0.6 - mat_core, 0.0));                     // down = dull, cold wax
    wax = hueTurn(wax, 3.4 * vs * max(mat_variety - 0.3, 0.0));                 // Variety: every blob its own colour
    float bu = max(mat_bulb - 0.6, 0.0) / 0.4, bl = min(mat_bulb / 0.6, 1.0);  // Bulb Light: 0 = evenly lit, 1 = only the bulb, dark top
    float lit = mix(1.0, bulb, 0.62 * mat_bulb + 0.33 * bu) * (mix(0.7, 0.55 + 0.8 * core, min(mat_core / 0.6, 1.0)) * (1.0 + 0.6 * core * max(mat_core - 0.6, 0.0) / 0.4) + 0.55 * under * mat_bulb) * (1.0 + 0.8 * bu * bulb);
    float ro = max(mat_rim - 0.35, 0.0) / 0.65;                               // Rim: upper half = the wax goes dark, its outline stays
    vec3 waxC = wax * lit * (1.0 + 1.2 * band) * (1.0 - 0.85 * ro);

    // the liquid: lit from below, shimmering slowly, glowing around the wax
    float sh = vnoise(dir * 3.2 + vec3(0.0, 0.0, -s * 0.09 * mat_flow));
    vec3 liq = liquid * mat_liquid * (0.25 + 1.1 * mix(0.35, bulb, bl) + 0.35 * sh) * (1.0 + 0.35 * pa) * mix(1.0, bulb, 0.85 * bu);
    liq += hot * hwave * 0.55;
    float halo = smoothstep(-2.2, -e, L) * (1.0 - body);
    liq += wax * halo * halo * mat_halo * 0.55 * (0.6 + 0.6 * bulb) * (1.0 - 0.6 * ro);

    vec3 c = mix(liq, waxC, body);
    c += mix(hot, vec3(1.0), 0.35) * rim * (mat_rim + 1.6 * ro * ro) * (0.35 + 0.65 * max(max(bulb, under), ro)) * 0.7;
    if (mat_pulse_mode > 0) c *= mix(1.0, 0.45 + 0.95 * pv, min(0.9 * mat_pulse, 0.85) * (mat_pulse_mode > 2 ? music() : 1.0));   // the light pulses too
    c *= mat_bright * (1.0 + 0.35 * pa) * hitLevel(0.7 * mat_burst, kick);
    c = 1.0 - exp(-c * 1.35);                                                 // soft limit, keeps colours on the LEDs
    return vec4(c, 1.0);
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
    return lavaShade(dir);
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
