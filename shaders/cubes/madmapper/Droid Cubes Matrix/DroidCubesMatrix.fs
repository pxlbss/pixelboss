/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "Cubes on the 20 corners where three panels meet (LED matrix atlas, 30 droidmatrix fixtures). Each such corner reads as the corner of a cube; the shader lights it like one, spins the light, flips it inside out like a Necker cube and lets whole cubes jump around the sphere. Modes Tumbling Blocks, Whole Cubes, Wireframe, Cubes on Blocks. Duo section for two spheres. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red. Auto Cycle steps through the 4 modes. One step every \"Cycle Beats\" (1 beat = 0.5 s).",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "LABEL": "Cubes/Mode",
            "NAME": "mat_mode",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3
            ],
            "LABELS": [
                "Tumbling Blocks",
                "Whole Cubes",
                "Wireframe",
                "Cubes on Blocks"
            ],
            "DEFAULT": 1
        },
        {
            "LABEL": "Cubes/Auto Cycle",
            "NAME": "mat_cycle",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Cubes/Cycle Beats",
            "NAME": "mat_cycle_beats",
            "TYPE": "float",
            "DEFAULT": 16.0,
            "MIN": 2.0,
            "MAX": 64.0
        },
        {
            "LABEL": "Cubes/Count",
            "NAME": "mat_count",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 8.0,
            "DEFAULT": 8.0
        },
        {
            "LABEL": "Cubes/Jump Beats",
            "NAME": "mat_jump",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 32.0,
            "DEFAULT": 8.0
        },
        {
            "LABEL": "Cubes/Stagger",
            "NAME": "mat_stagger",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 0.8,
            "DEFAULT": 0.4
        },
        {
            "LABEL": "Cubes/Blocks Level",
            "NAME": "mat_base",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.25
        },
        {
            "LABEL": "Shading/Contrast",
            "NAME": "mat_contrast",
            "TYPE": "float",
            "MIN": 0.2,
            "MAX": 1.0,
            "DEFAULT": 0.75
        },
        {
            "LABEL": "Shading/Light Angle",
            "NAME": "mat_light_angle",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 360.0,
            "DEFAULT": 30.0
        },
        {
            "LABEL": "Shading/Light Height",
            "NAME": "mat_light_height",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 80.0,
            "DEFAULT": 25.0
        },
        {
            "LABEL": "Shading/Edge",
            "NAME": "mat_edge",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Shading/Edge Glow",
            "NAME": "mat_edge_glow",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Shading/Edge Width (LEDs)",
            "NAME": "mat_edge_w",
            "TYPE": "float",
            "MIN": 0.5,
            "MAX": 3.0,
            "DEFAULT": 1.0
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
            "LABEL": "Motion/Spin",
            "NAME": "mat_spin",
            "TYPE": "float",
            "MIN": -2.0,
            "MAX": 2.0,
            "DEFAULT": 0.25
        },
        {
            "LABEL": "Motion/Spin Wave",
            "NAME": "mat_spin_wave",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Motion/Flip Beats",
            "NAME": "mat_flip_beats",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 16.0,
            "DEFAULT": 4.0
        },
        {
            "LABEL": "Motion/Flip Spread",
            "NAME": "mat_flip_spread",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.3
        },
        {
            "LABEL": "Motion/Flip Softness",
            "NAME": "mat_flip_soft",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.5,
            "DEFAULT": 0.5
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
            "NAME": "mat_spin_bass",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1000.0,
            "DEFAULT": 0.0,
            "LABEL": "Beat/Spin Bass"
        },
        {
            "LABEL": "Audio/Kick Flip",
            "NAME": "mat_kick_flip",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.7
        },
        {
            "LABEL": "Audio/Bass Pop",
            "NAME": "mat_bass_pop",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.4
        },
        {
            "LABEL": "Audio/Kick Flash",
            "NAME": "mat_kick_flash",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Audio/Bass Light Spin",
            "NAME": "mat_music_spin",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.5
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
                "White",
                "Duotone A/B",
                "Escher Wood",
                "Neon Faces",
                "Rainbow Cubes"
            ],
            "DEFAULT": 2
        },
        {
            "LABEL": "Color/Color A",
            "NAME": "mat_color",
            "TYPE": "color",
            "DEFAULT": [
                0.4,
                0.85,
                1.0,
                1.0
            ]
        },
        {
            "LABEL": "Color/Color B",
            "NAME": "mat_color2",
            "TYPE": "color",
            "DEFAULT": [
                0.05,
                0.0,
                0.25,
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

// ---------- auto cycle: one step every "Cycle Beats" (1 beat = 0.5 s, 120 BPM) ----------

// Droid Player beat detection in use (the player sets mat_host_beat; "Detected Kicks" switches it off)
bool hostBeat() { return mat_host_beat && mat_kicks; }

float cyX() { return TIME * 2.0 / max(mat_cycle_beats, 1.0); }
float cyStep() { return floor(cyX()); }
int cyPick(int user, float n) { return mat_cycle ? int(mod(cyStep(), n)) : user; }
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


// ---------- Droid Cubes ----------
// 20 corners of the body have three panels meeting at an obtuse angle. Seen from outside,
// those three rhombi read as the corner of a cube. The shader lights every cube corner
// like a real cube (top, left and right face in three brightnesses), and plays with it:
// the light spins round, the cube flips inside out (Necker cube), cubes jump around the sphere.
vec2 panelTris(int i) {   // the two 3-panel corners of panel i: at uv (0,0) and at uv (1,1)
    if (i == 0) return vec2(7.0, 5.0);
    if (i == 1) return vec2(7.0, 16.0);
    if (i == 2) return vec2(16.0, 15.0);
    if (i == 3) return vec2(11.0, 16.0);
    if (i == 4) return vec2(11.0, 12.0);
    if (i == 5) return vec2(1.0, 11.0);
    if (i == 6) return vec2(1.0, 3.0);
    if (i == 7) return vec2(1.0, 0.0);
    if (i == 8) return vec2(9.0, 7.0);
    if (i == 9) return vec2(8.0, 9.0);
    if (i == 10) return vec2(9.0, 19.0);
    if (i == 11) return vec2(15.0, 19.0);
    if (i == 12) return vec2(19.0, 17.0);
    if (i == 13) return vec2(17.0, 4.0);
    if (i == 14) return vec2(15.0, 3.0);
    if (i == 15) return vec2(3.0, 4.0);
    if (i == 16) return vec2(6.0, 8.0);
    if (i == 17) return vec2(18.0, 8.0);
    if (i == 18) return vec2(17.0, 18.0);
    if (i == 19) return vec2(13.0, 18.0);
    if (i == 20) return vec2(14.0, 13.0);
    if (i == 21) return vec2(2.0, 13.0);
    if (i == 22) return vec2(4.0, 2.0);
    if (i == 23) return vec2(5.0, 6.0);
    if (i == 24) return vec2(5.0, 12.0);
    if (i == 25) return vec2(14.0, 6.0);
    if (i == 26) return vec2(14.0, 10.0);
    if (i == 27) return vec2(10.0, 12.0);
    if (i == 28) return vec2(0.0, 10.0);
    return vec2(2.0, 0.0);
}
// 5 ways to put 8 whole cubes on the sphere without two cubes sharing a panel.
// returns the place of corner v in set k (0..7), or -1 if v is not in the set
float setMember(int k, int v) {
    if (k == 0) {
        if (v == 0) return 0.0;
        if (v == 3) return 1.0;
        if (v == 6) return 2.0;
        if (v == 9) return 3.0;
        if (v == 12) return 4.0;
        if (v == 13) return 5.0;
        if (v == 16) return 6.0;
        if (v == 17) return 7.0;
        return -1.0;
    }
    if (k == 1) {
        if (v == 0) return 0.0;
        if (v == 4) return 1.0;
        if (v == 5) return 2.0;
        if (v == 9) return 3.0;
        if (v == 11) return 4.0;
        if (v == 14) return 5.0;
        if (v == 15) return 6.0;
        if (v == 18) return 7.0;
        return -1.0;
    }
    if (k == 2) {
        if (v == 1) return 0.0;
        if (v == 2) return 1.0;
        if (v == 7) return 2.0;
        if (v == 8) return 3.0;
        if (v == 12) return 4.0;
        if (v == 14) return 5.0;
        if (v == 15) return 6.0;
        if (v == 17) return 7.0;
        return -1.0;
    }
    if (k == 3) {
        if (v == 1) return 0.0;
        if (v == 4) return 1.0;
        if (v == 5) return 2.0;
        if (v == 8) return 3.0;
        if (v == 10) return 4.0;
        if (v == 13) return 5.0;
        if (v == 16) return 6.0;
        if (v == 19) return 7.0;
        return -1.0;
    }
    if (k == 4) {
        if (v == 2) return 0.0;
        if (v == 3) return 1.0;
        if (v == 6) return 2.0;
        if (v == 7) return 3.0;
        if (v == 10) return 4.0;
        if (v == 11) return 5.0;
        if (v == 18) return 6.0;
        if (v == 19) return 7.0;
        return -1.0;
    }
    return -1.0;
}
int findPanel(vec3 d) {
    int best = 0; float bd = -2.0;
    for (int i = 0; i < 30; i++) { float x = dot(d, faceN(i)); if (x > bd) { bd = x; best = i; } }
    return best;
}
vec2 panelUV(vec3 d, mat3 P) {
    vec3 n = cross(P[1], P[2]);
    vec3 q = d * (dot(P[0], n) / dot(d, n)) - P[0];
    float a11 = dot(P[1], P[1]), a12 = dot(P[1], P[2]), a22 = dot(P[2], P[2]);
    float b1 = dot(q, P[1]), b2 = dot(q, P[2]), det = a11 * a22 - a12 * a12;
    return vec2((b1 * a22 - b2 * a12) / det, (a11 * b2 - a12 * b1) / det);
}
vec3 cubePalette(int face, float shade, float cubeHue) {
    if (mat_palette == 0) return vec3(shade);                                             // white
    if (mat_palette == 1) return mix(mat_color2.rgb, mat_color.rgb, shade);               // duotone A/B
    if (mat_palette == 2) {                                                               // escher: wood tones
        vec3 a = vec3(0.22, 0.09, 0.03), b = vec3(0.85, 0.5, 0.2), c = vec3(1.0, 0.9, 0.7);
        return shade < 0.5 ? mix(a, b, shade * 2.0) : mix(b, c, shade * 2.0 - 1.0);
    }
    if (mat_palette == 3) return hsv(float(face) / 3.0 + 0.6, 0.85, 0.25 + 0.75 * shade); // neon: each face its own hue
    return hsv(cubeHue, 0.8, shade);                                                      // rainbow: each cube its own hue
}

vec4 cubeShade(vec3 dir) {
    float s = TIME * mat_speed * 2.0;                                                 // in beats
    float bass = (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0;
    float kick = smoothstep(mat_thresh, mat_thresh + 0.35, bass);
    if (hostBeat()) kick = mat_onset;              // Droid Player: the detected kick
    vec3 d = dir;
    if (mat_duo_role > 0) {
        if (mat_duo_mode == 0 && mat_duo_role == 2) s -= mat_jump * 0.5;                       // shared: relay, cubes hop over
        else if (mat_duo_mode != 0) { float s2 = s; d = duoPoint(dir, s2); s = s2; }      // mirror / echo / unison
    }

    int pi = findPanel(d);
    mat3 P = panelM(pi);
    vec2 uv = clamp(panelUV(d, P), 0.0, 1.0);
    vec2 tr = panelTris(pi);
    bool nearA = uv.x + uv.y < 1.0;                                     // half of the rhombus nearest corner (0,0)

    // which cube does this point belong to?
    float epoch = floor(s / max(mat_jump, 0.25));
    float ph = fract(s / max(mat_jump, 0.25));
    int cset = int(mod(hash1(epoch * 3.17 + 0.5) * 5.0, 5.0));
    float rot = floor(hash1(epoch * 7.31 + 1.7) * 8.0);
    int cnt = int(mat_count + 0.5);
    float cv = -1.0, order = 0.0;
    bool whole = false;
    if (cyPick(mat_mode, 4.0) == 1 || cyPick(mat_mode, 4.0) == 2 || cyPick(mat_mode, 4.0) == 3) {                                   // whole cubes: 3 full panels each
        for (int k = 0; k < 2; k++) {
            int v = int(k == 0 ? tr.x : tr.y);
            float m = setMember(cset, v);
            if (m < 0.0) continue;
            float r = mod(m + rot, 8.0);
            if (r < float(cnt)) { cv = float(v); order = r; whole = true; }
        }
    }
    if (cv < 0.0 && (cyPick(mat_mode, 4.0) == 0 || cyPick(mat_mode, 4.0) == 3)) cv = nearA ? tr.x : tr.y;            // tumbling blocks: every corner, half panels
    float dim = (cyPick(mat_mode, 4.0) == 3 && !whole) ? mat_base : 1.0;
    if (cv < 0.0) return vec4(vec3(mat_background), 1.0);
    int vi = int(cv);
    vec3 v = triAxis(vi);

    // cube frame: up on the sphere surface, then left/right
    vec3 up = normalize(vec3(0.0, 0.0, 1.0) - v * v.z);
    vec3 rt = cross(up, v);
    vec3 c = faceN(pi);
    vec3 t = normalize(c - v * dot(c, v));                              // from the corner towards this face
    float fa = atan(dot(t, rt), dot(t, up));                            // which of the 3 faces (angle round the corner)
    int face = int(mod(floor((fa + PI) / TAU * 3.0 + 0.5), 3.0));

    // build-up: cubes appear one after another inside a jump
    float appear = 1.0;
    if (whole && mat_stagger > 0.0) {
        float t0 = order / max(float(cnt), 1.0) * mat_stagger;
        appear = smoothstep(t0, t0 + 0.08, ph) * (1.0 - smoothstep(0.92, 1.0, ph) * step(0.01, mat_stagger));
    }

    // Necker flip: convex corner <-> hollow corner. Through 0 the cube goes flat.
    float flip = 1.0;
    if (mat_flip_beats > 0.0) {
        float x = s / mat_flip_beats + hash1(cv * 1.3) * mat_flip_spread;
        float f = fract(x);
        float sgn = mod(floor(x), 2.0) < 0.5 ? 1.0 : -1.0;
        flip = sgn * (1.0 - 2.0 * smoothstep(1.0 - mat_flip_soft * 0.5 - 0.01, 1.0, f));
    }
    flip *= 1.0 - 2.0 * mat_kick_flip * kick;
    vec3 N = normalize(v * 0.57735 + t * 0.8165 * flip);

    // light: spins round the corner axis
    float la = radians(mat_light_angle) + s * mat_spin * TAU / 8.0 + mat_spin_bass * 5.0 * mat_music_spin + mat_spin_wave * (v.z * 3.0 + atan(v.y, v.x));
    float lh = radians(mat_light_height);
    vec3 L = v * sin(lh) + (up * cos(la) + rt * sin(la)) * cos(lh);
    float lam = clamp(dot(N, L), 0.0, 1.0);
    float shade = mix(1.0 - mat_contrast, 1.0, lam);
    shade = pow(shade, 1.0 + mat_contrast);

    // seams: panel edges (and the half-panel line in tumbling blocks)
    float px = 1.0 / 8.0;                                               // one LED
    float eu = min(min(uv.x, 1.0 - uv.x), min(uv.y, 1.0 - uv.y));
    if (!whole) eu = min(eu, abs(uv.x + uv.y - 1.0) * 0.7071);
    float ew = mat_edge_w * px;
    float seam = 1.0 - smoothstep(ew * 0.6, ew * 0.6 + px * 0.5, eu);

    vec3 col = cubePalette(face, shade, hash1(cv * 4.1 + epoch * 0.0));
    vec3 outC = col;
    if (cyPick(mat_mode, 4.0) == 2) {                                                // wireframe: only the cube edges glow
        float line = 1.0 - smoothstep(px * 0.35 * mat_edge_w + px * 0.3, px * 0.35 * mat_edge_w + px * 0.9, eu);
        outC = mix(col * mat_background * 4.0, cubePalette(face, 1.0, hash1(cv * 4.1)), line);
    } else {
        outC *= 1.0 - mat_edge * seam;
        outC += vec3(1.0) * mat_edge_glow * seam * (0.4 + 0.6 * lam);
    }
    outC *= appear * dim;
    outC *= hitLevel(mat_kick_flash, kick) * (1.0 + mat_bass_pop * bass * 0.8);
    return vec4(max(outC, vec3(mat_background)) * mat_bright, 1.0);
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
    return cubeShade(dir);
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
