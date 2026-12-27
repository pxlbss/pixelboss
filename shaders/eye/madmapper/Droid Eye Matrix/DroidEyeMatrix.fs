/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "The eye of the 40C3 logo (rhombus, pupil, three lashes) on the sphere (LED matrix atlas, 30 droidmatrix fixtures). Echo: lines in the shape of the eye run from it over the whole ball. Panel Eyes: every panel that lies on its side is an eye, the others stay dark. Crowd: eyes on the pointed corners, all follow one point. Big Eyes: huge eyes going round. Auto Cycle steps through them. The eyes blink and look around, lashes jump with the kick. Duo section for two spheres. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "LABEL": "Layout/Pattern",
            "NAME": "mat_arr",
            "TYPE": "long",
            "VALUES": [
                0,
                4,
                1,
                2,
                3
            ],
            "LABELS": [
                "Echo",
                "Panel Eyes",
                "Crowd",
                "Big Eyes",
                "Auto Cycle"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Layout/Size",
            "NAME": "mat_size",
            "TYPE": "float",
            "MIN": 0.5,
            "MAX": 1.6,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Layout/Gap",
            "NAME": "mat_gap",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.12
        },
        {
            "LABEL": "Layout/Cycle Beats",
            "NAME": "mat_cycle",
            "TYPE": "float",
            "MIN": 4.0,
            "MAX": 64.0,
            "DEFAULT": 16.0
        },
        {
            "LABEL": "Eye/Style",
            "NAME": "mat_style",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Solid",
                "Outline",
                "Knockout"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Eye/Pupil",
            "NAME": "mat_pupil",
            "TYPE": "float",
            "MIN": 0.5,
            "MAX": 1.5,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Eye/Iris Glow",
            "NAME": "mat_iris",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Eye/Echo Lines",
            "NAME": "mat_lines",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Eye/Lashes",
            "NAME": "mat_lashes",
            "TYPE": "bool",
            "DEFAULT": true
        },
        {
            "LABEL": "Eye/Softness",
            "NAME": "mat_soft",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.5,
            "DEFAULT": 0.3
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
            "LABEL": "Motion/Scroll",
            "NAME": "mat_scroll",
            "TYPE": "float",
            "MIN": -4.0,
            "MAX": 4.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Motion/Look Around",
            "NAME": "mat_look",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.7
        },
        {
            "LABEL": "Motion/Blink",
            "NAME": "mat_blink",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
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
            "LABEL": "Audio/Kick Flash",
            "NAME": "mat_kick_flash",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 2.0,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Audio/Kick Lashes",
            "NAME": "mat_kick_lash",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 1.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Audio/Kick Blink",
            "NAME": "mat_kick_blink",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Audio/Bass Pump",
            "NAME": "mat_bass_pump",
            "TYPE": "float",
            "MIN": 0,
            "MAX": 2.5,
            "DEFAULT": 0.4
        },
        {
            "LABEL": "Audio/Bass Scroll",
            "NAME": "mat_bass_scroll",
            "TYPE": "float",
            "MIN": 0,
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
                3
            ],
            "LABELS": [
                "Color A",
                "A / B Alternate",
                "40C3 Colours",
                "Rainbow"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Color/Color A",
            "NAME": "mat_color",
            "TYPE": "color",
            "DEFAULT": [
                0.298,
                0.8,
                0.122,
                1.0
            ]
        },
        {
            "LABEL": "Color/Color B",
            "NAME": "mat_color2",
            "TYPE": "color",
            "DEFAULT": [
                0.922,
                0.365,
                0.616,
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
const int MAXB = 8;


// Droid Player beat detection in use (the player sets mat_host_beat; "Detected Kicks" switches it off)
bool hostBeat() { return mat_host_beat && mat_kicks; }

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


// ---------- Droid Eye: the eye of the 40C3 logo ----------
// Proportions from the logo (half width = 1): rhombus 0.587 high, pupil radius 0.303, three lashes 0.138 wide.
const float PITCH = 0.0812;                                            // LED pitch on the sphere in radians
const float EH = 0.587;

float barDist(vec2 p, vec2 a, vec2 b, float w) {                       // distance to a bar with flat ends
    vec2 d = b - a; float l = length(d); d /= l;
    vec2 q = p - a; float x = dot(q, d), y = abs(q.x * d.y - q.y * d.x);
    return max(y - w, max(-x, x - l));
}
float cover(float d) { float e = PITCH * (0.22 + 0.5 * mat_soft); return 1.0 - smoothstep(-e, e, d); }   // d in radians

// one eye: q = position in radians (x right, y up), hw = half width in radians, open = 0 shut .. 1 open
// look = offset of the pupil, lash = extra length. x = eye, y = pupil
vec2 eyeShape(vec2 q, float hw, float open, vec2 look, float lash) {
    vec2 p = q / hw;
    float hh = EH * max(open, 0.16);
    float body = (abs(p.x) + abs(p.y) / hh - 1.0) * hh / sqrt(1.0 + hh * hh);
    float w = max(0.069, 0.46 * PITCH / hw);                           // lashes never thinner than one LED
    float drop = (EH - hh) * 0.85;                                     // the lashes sink with the lid
    float ln = 1.0 + lash;
    float d = body;
    if (mat_lashes) {
        vec2 r = p + vec2(0.0, drop);
        d = min(d, barDist(r, vec2(0.0, 0.3), vec2(0.0, 0.3 + 0.519 * ln), w));
        vec2 m = vec2(abs(r.x), r.y);
        d = min(d, barDist(m, vec2(0.34, 0.17), vec2(0.34, 0.17) + vec2(0.338) * ln, w));
    }
    float pr = 0.303 * mat_pupil;
    vec2 pc = p - look * vec2(0.3, 0.13) * open;
    float pup = length(pc * vec2(1.0, 1.0 / max(open, 0.05))) - pr;
    pup *= mix(0.2, 1.0, open);
    float P = open < 0.25 ? 0.0 : cover(pup * hw);
    float E;
    if (mat_style == 1) {                                              // outline: a line one LED wide
        float t = 0.55 * PITCH / hw;
        E = cover((abs(d + t) - t) * hw);
        P = max(0.0, open < 0.25 ? 0.0 : cover((length(pc) - pr * 0.75) * hw));
        return vec2(max(E, P), 0.0);
    }
    return vec2(cover(d * hw), P);
}

float eyeLashGap(vec2 q, float hw) {                                   // distance to the lashes, to keep the echo lines off them
    vec2 p = q / hw, m = vec2(abs(p.x), p.y);
    return min(barDist(p, vec2(0.0, 0.3), vec2(0.0, 0.95), 0.1), barDist(m, vec2(0.34, 0.17), vec2(0.78, 0.61), 0.1)) * hw;
}

// the panel's long and short diagonal (unit vectors) and their half lengths; true if the long one is horizontal
bool panelAxes(int i, out vec3 lg, out vec3 sh, out vec2 h) {
    mat3 P = panelM(i);
    vec3 a = P[1] + P[2], b = P[1] - P[2];
    if (length(a) < length(b)) { vec3 t = a; a = b; b = t; }
    h = 0.5 * vec2(length(a), length(b));
    sh = normalize(b);
    if (sh.z < 0.0) sh = -sh;                                          // up
    lg = cross(sh, faceN(i));
    return abs(lg.z) < 0.1;
}

// position of dir seen from the eye centre c, with "up" towards u (equal distances from the centre)
vec2 eyeLocal(vec3 dir, vec3 c, vec3 u) {
    vec3 up = u - c * dot(u, c);
    float l = length(up);
    up = l < 0.01 ? normalize(cross(c, vec3(0.0, 1.0, 0.0))) : up / l;
    vec3 rt = cross(up, c);
    vec2 v = vec2(dot(dir, rt), dot(dir, up));
    float s = length(v), an = atan(s, dot(dir, c));
    return s < 1e-5 ? vec2(0.0) : v / s * an;
}
vec3 axisFrame(vec3 a) { vec3 r = abs(a.z) < 0.9 ? vec3(0.0, 0.0, 1.0) : vec3(1.0, 0.0, 0.0); return normalize(cross(r, a)); }

float gKick, gBass;                                                    // set once per LED
// every eye blinks in its own time; a kick can shut them all
float openOf(float id, float s) {
    float n = floor(s / 4.0 + hash1(id * 3.7) ), ph = fract(s / 4.0 + hash1(id * 3.7)) * 4.0;      // one chance per bar
    float at = 0.5 + 2.5 * hash1(id * 7.3 + n * 1.9);
    float shut = hash1(id * 5.1 + n * 2.3) < 0.15 + 0.75 * mat_blink ? 1.0 - smoothstep(0.1, 0.34, abs(ph - at)) : 0.0;
    if (mat_blink <= 0.0) shut = 0.0;
    return 1.0 - max(shut, gKick * mat_kick_blink);
}
vec2 lookOf(float id, float s) {                                       // jumps to a new spot, rests, jumps again
    float t = s / 2.0 + hash1(id * 1.3) * 0.6, n = floor(t), m = smoothstep(0.0, 0.18, fract(t));
    vec2 a = vec2(hash1(id * 9.1 + n), hash1(id * 4.7 + n * 1.7)), b = vec2(hash1(id * 9.1 + n + 1.0), hash1(id * 4.7 + (n + 1.0) * 1.7));
    return (mix(a, b, m) * 2.0 - 1.0) * mat_look;
}
float lashOf() { return gKick * mat_kick_lash * 0.55 + gBass * mat_bass_pump * 0.25; }

vec3 eyeColor(float id) {
    if (mat_palette == 1) return mod(id, 2.0) < 0.5 ? mat_color.rgb : mat_color2.rgb;
    if (mat_palette == 2) {                                            // the style guide's colours, deeper for LEDs
        float k = mod(id, 8.0);
        if (k < 0.5) return vec3(0.30, 0.80, 0.12);                    // green
        if (k < 1.5) return vec3(1.00, 0.36, 0.03);                    // orange
        if (k < 2.5) return vec3(0.00, 0.68, 0.55);                    // teal
        if (k < 3.5) return vec3(1.00, 0.12, 0.45);                    // pink
        if (k < 4.5) return vec3(1.00, 0.62, 0.06);                    // yellow
        if (k < 5.5) return vec3(0.32, 0.36, 1.00);                    // lilac
        if (k < 6.5) return vec3(1.00, 0.22, 0.20);                    // coral
        return vec3(0.62, 0.22, 0.90);                                 // violet
    }
    if (mat_palette == 3) return hsv(id * 0.381966, 0.9, 1.0);
    return mat_color.rgb;
}

// adds an eye to res (x = eye, y = pupil, z = id of the brightest eye)
void addEye(inout vec3 res, vec3 dir, vec3 c, vec3 u, float hw, float id, float s) {
    vec2 q = eyeLocal(dir, c, u);
    if (length(q) > hw * 1.6) return;
    vec2 e = eyeShape(q, hw, openOf(id, s), lookOf(id, s), lashOf());
    if (e.x > res.x) res = vec3(e, id);
}
// a line of eyes round the axis a at latitude lat0
void rowOf(inout vec3 res, vec3 dir, vec3 a, float lat0, float hw, float scroll, float seed, float s) {
    vec3 e1 = axisFrame(a), e2 = cross(a, e1);
    float n = max(2.0, floor(TAU * cos(lat0) / (2.0 * hw * (1.0 + mat_gap)) + 0.5));
    if (mod(n, 2.0) > 0.5 && mat_palette == 1) n += 1.0;               // A and B alternate without a break
    float lon = atan(dot(dir, e2), dot(dir, e1)) / TAU * n - scroll;
    float i0 = floor(lon + 0.5);
    for (int k = -1; k <= 1; k++) {
        float i = i0 + float(k), an = (i + scroll) / n * TAU;
        vec3 c = cos(lat0) * (cos(an) * e1 + sin(an) * e2) + sin(lat0) * a;
        addEye(res, dir, c, a, hw, mod(i, n) + seed, s);
    }
}

vec4 eyeShade(vec3 dir) {
    float s = TIME * mat_speed * 2.0;                                  // in beats
    gBass = (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0;
    gKick = smoothstep(mat_thresh, mat_thresh + 0.35, gBass);
    if (hostBeat()) gKick = mat_onset;                                 // Pixelboss: the detected kick
    float dsign = 1.0, extra = 0.0;
    if (mat_duo_role > 0) {
        if (mat_duo_mode == 0 && mat_duo_role == 2) extra = 0.5;                             // shared: B continues the line
        else if (mat_duo_mode == 1 && mat_duo_role == 2) dsign = -1.0;                       // mirror: B runs the other way
        else if (mat_duo_mode == 2 && mat_duo_role >= 2) s -= mat_duo_echo * (mat_duo_role == 3 ? 0.5 : 1.0);
    }
    float scroll = (s * mat_scroll * 0.125 + mat_spin_bass * 0.9 * mat_bass_scroll) * dsign + extra;    // in eyes
    int arr = mat_arr;
    if (arr == 3) { arr = int(mod(floor(s / max(mat_cycle, 1.0)), 4.0)); if (arr == 3) arr = 4; }   // auto cycle
    vec3 Z = vec3(0.0, 0.0, 1.0), res = vec3(0.0);

    if (arr == 0) {                                                    // echo: lines in the shape of the eye run outwards
        float an = scroll * 0.2;
        vec3 c = vec3(sin(an), -cos(an), 0.0);
        float id = 0.0;
        if (dot(dir, c) < 0.0) { c = -c; id = 1.0; }                   // one eye on each side, the lines meet half way
        vec2 q = eyeLocal(dir, c, Z);
        float hw = 0.62 * mat_size;
        vec2 e = eyeShape(q, hw, openOf(id, s), lookOf(id, s), lashOf());
        float n = (abs(q.x) + abs(q.y) / 0.72) / hw;
        float ph = (n - 1.0) * hw / (PITCH * 6.0) - s * 0.5 - gKick * mat_kick_lash * 0.4;
        float ln = abs(fract(ph) - 0.5) * PITCH * 6.0 * 0.584;
        float far = smoothstep(1.12, 1.25, n);
        if (mat_lashes) far *= smoothstep(0.0, PITCH, eyeLashGap(q, hw));
        float ring = cover(ln - PITCH * 0.75) * mat_lines * far * mix(0.9, 0.5, smoothstep(1.0, 3.2, n));
        float line = -floor(ph);                                       // a line keeps its number, and so its colour, on its way
        float lineId = mat_palette == 2 ? 1.0 + mod(line, 7.0) : 1.0 + line;   // 40C3: green eye, lines in the other seven colours
        res = vec3(max(e.x, ring), e.y, ring > e.x ? lineId : 0.0);
    } else if (arr == 1) {                                             // crowd: 12 eyes on the spikes, all follow one point
        float t = s * 0.22;
        vec3 goal = normalize(vec3(cos(t), sin(t), 0.6 * sin(t * 1.7)));
        for (int i = 0; i < 12; i++) {
            vec3 c = spike(i);
            vec2 q = eyeLocal(dir, c, Z);
            float hw = 0.52 * mat_size, id = float(i);
            if (length(q) > hw * 1.6) continue;
            vec2 g = eyeLocal(goal, c, Z);
            vec2 lk = g / max(length(g), 0.8) * mat_look * 1.4;
            vec2 e = eyeShape(q, hw, openOf(id, s), lk, lashOf());
            if (e.x > res.x) res = vec3(e, id);
        }
    } else if (arr == 4) {                                             // panel eyes: every panel lying on its side is an eye
        int f = 0; float best = -2.0;
        for (int i = 0; i < 30; i++) { float d = dot(dir, faceN(i)); if (d > best) { best = d; f = i; } }
        for (int i = 0; i < 30; i++) {
            vec3 n = faceN(i);
            float dn = dot(dir, n);
            if (dn < 0.35) continue;
            vec3 lg, sh; vec2 h;
            if (!panelAxes(i, lg, sh, h)) continue;                    // long diagonal not horizontal
            vec3 q = dir / dn;                                         // on the flat panel
            vec2 p = vec2(dot(q, lg), dot(q, sh) * EH * h.x / h.y);    // the logo's rhombus fits the panel exactly
            float hw = h.x * mat_size, id = float(i);
            if (length(p) > hw * 1.6) continue;
            vec2 e = eyeShape(p, hw, openOf(id, s), lookOf(id, s), lashOf());
            if (i != f) e.y = 0.0;
            if (e.x > res.x) res = vec3(e, id);
        }
    } else {                                                           // three big eyes round the ball
        rowOf(res, dir, Z, -0.08, 0.93 * mat_size, scroll * 0.4, 0.0, s);
    }

    vec3 ec = eyeColor(res.z), c;
    vec3 pc = mat_color2.rgb * mat_iris * (0.6 + 0.4 * gKick);
    if (mat_style == 2) c = ec * (1.0 - res.x * (1.0 - res.y));  // knockout: dark eyes, lit ground and pupil
    else c = ec * res.x * (1.0 - res.y) + pc * res.y * res.x;
    c *= hitLevel(mat_kick_flash, gKick) * (1.0 + mat_bass_pump * gBass * 0.5);
    return vec4(max(c, vec3(mat_background)) * mat_bright, 1.0);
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
    return eyeShade(dir);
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
