/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "PAPALAPAP in pixel letters running round the rhombic triacontahedron sphere in a seamless loop (LED matrix atlas, 30 droidmatrix fixtures). Seamless loop (…PAPALAPAPALAPA…) or word with separator. Arrangements Equator, Tilted Ring, Twin Rings, Stack, Over the Top, Gyro, Zone Belts, Tumble, Spiral, Auto Cycle; band and knockout styles, wave, bounce, letter pop. Duo section for two spheres. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "LABEL": "Layout/Arrangement",
            "NAME": "mat_arr",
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
                "Equator",
                "Tilted Ring",
                "Twin Rings",
                "Stack",
                "Over the Top",
                "Gyro",
                "Zone Belts",
                "Tumble",
                "Spiral",
                "Auto Cycle"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Layout/Size",
            "NAME": "mat_size",
            "TYPE": "float",
            "MIN": 0.8,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Layout/Tilt",
            "NAME": "mat_tilt",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 90.0,
            "DEFAULT": 25.0
        },
        {
            "LABEL": "Layout/Spacing",
            "NAME": "mat_spacing",
            "TYPE": "float",
            "MIN": 25.0,
            "MAX": 70.0,
            "DEFAULT": 38.0
        },
        {
            "LABEL": "Layout/Spiral Turns",
            "NAME": "mat_turns",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Layout/Repeats (0 = auto)",
            "NAME": "mat_repeats",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.0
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
            "LABEL": "Letters/Bold",
            "NAME": "mat_bold",
            "TYPE": "bool",
            "DEFAULT": true
        },
        {
            "LABEL": "Letters/Tracking",
            "NAME": "mat_tracking",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Letters/Loop",
            "NAME": "mat_sep",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3
            ],
            "LABELS": [
                "Seamless",
                "Word + Space",
                "Word + Dot",
                "Word + Diamond"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Letters/Gap",
            "NAME": "mat_gap",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 20.0,
            "DEFAULT": 2.0
        },
        {
            "LABEL": "Letters/Softness",
            "NAME": "mat_soft",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.3
        },
        {
            "LABEL": "Letters/Style",
            "NAME": "mat_style",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Plain",
                "Band",
                "Knockout"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Letters/Band Padding",
            "NAME": "mat_band_pad",
            "TYPE": "float",
            "MIN": 0.0,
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
            "LABEL": "Motion/Scroll",
            "NAME": "mat_scroll",
            "TYPE": "float",
            "MIN": -4.0,
            "MAX": 4.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Motion/Precess",
            "NAME": "mat_precess",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Motion/Wave",
            "NAME": "mat_wave",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Motion/Bounce",
            "NAME": "mat_bounce",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Motion/Letter Pop",
            "NAME": "mat_pop",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Motion/Pop Rate",
            "NAME": "mat_pop_rate",
            "TYPE": "float",
            "MIN": 0.25,
            "MAX": 4.0,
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
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Audio/Bass Pump",
            "NAME": "mat_bass_pump",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.3
        },
        {
            "LABEL": "Audio/Bass Scroll",
            "NAME": "mat_bass_scroll",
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
                "Color A",
                "Rainbow Letters",
                "A/B Wave",
                "P A L Colours",
                "Fire"
            ],
            "DEFAULT": 1
        },
        {
            "LABEL": "Color/Color A",
            "NAME": "mat_color",
            "TYPE": "color",
            "DEFAULT": [
                1.0,
                0.25,
                0.6,
                1.0
            ]
        },
        {
            "LABEL": "Color/Color B",
            "NAME": "mat_color2",
            "TYPE": "color",
            "DEFAULT": [
                0.15,
                0.6,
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


// ---------- Droid Text: PAPALAPAP ----------
// Pixel lettering (5 x 7) that runs in bands round the sphere and loops seamlessly.
// One letter pixel = "Size" x the LED pitch (4.65 degrees, about 77 LEDs round the equator).
float glyphRow(int ch, int r) {   // 5 bits per row, left column = 16
    if (ch == 0) {
        if (r == 0) return 30.0;
        if (r == 1) return 17.0;
        if (r == 2) return 17.0;
        if (r == 3) return 30.0;
        if (r == 4) return 16.0;
        if (r == 5) return 16.0;
        return 16.0;
    }
    if (ch == 1) {
        if (r == 0) return 14.0;
        if (r == 1) return 17.0;
        if (r == 2) return 17.0;
        if (r == 3) return 31.0;
        if (r == 4) return 17.0;
        if (r == 5) return 17.0;
        return 17.0;
    }
    if (ch == 2) {
        if (r == 0) return 16.0;
        if (r == 1) return 16.0;
        if (r == 2) return 16.0;
        if (r == 3) return 16.0;
        if (r == 4) return 16.0;
        if (r == 5) return 16.0;
        return 31.0;
    }
    if (ch == 3) {
        if (r == 0) return 0.0;
        if (r == 1) return 0.0;
        if (r == 2) return 0.0;
        if (r == 3) return 12.0;
        if (r == 4) return 12.0;
        if (r == 5) return 0.0;
        return 0.0;
    }
    if (ch == 4) {
        if (r == 0) return 0.0;
        if (r == 1) return 4.0;
        if (r == 2) return 14.0;
        if (r == 3) return 31.0;
        if (r == 4) return 14.0;
        if (r == 5) return 4.0;
        return 0.0;
    }
    return 0.0;
}
int wordChar(int i) {   // P A P A L A P A P
    if (i == 0) return 0;
    if (i == 1) return 1;
    if (i == 2) return 0;
    if (i == 3) return 1;
    if (i == 4) return 2;
    if (i == 5) return 1;
    if (i == 6) return 0;
    if (i == 7) return 1;
    if (i == 8) return 0;
    return -1;
}
const float PITCH = 0.0812;                                            // LED pitch on the sphere in radians

float letterCount() { return mat_sep == 0 ? 6.0 : 9.0; }
float bit5(float row, float c) { return mod(floor(row / pow(2.0, 4.0 - c)), 2.0); }

// one band: text along the great/small circle round axis a, at latitude lat0 (radians)
// returns x = brightness, y = letter index (for colour), z = inside band (for band styles)
vec3 band(vec3 d, vec3 a, vec3 e1, float lat0, float scroll, float dirSign, float s) {
    vec3 e2 = cross(a, e1);
    float lat = asin(clamp(dot(d, a), -1.0, 1.0));
    float lon = atan(dot(d, e2), dot(d, e1));
    float cell = PITCH * mat_size;
    float bold = mat_bold ? 1.0 : 0.0;
    float cw = 5.0 + bold + mat_tracking;                              // columns per letter incl. spacing
    // Seamless: the loop unit is PAPALA, so the end of one PAPALAPAP is the start of the next (…PAPALAPAPALAPAPALA…)
    float nL = mat_sep == 0 ? 6.0 : 9.0;
    float sepCols = mat_sep == 0 ? 0.0 : (mat_sep == 1 ? mat_tracking : (mat_sep == 2 ? 4.0 : 6.0 + mat_tracking));
    float wordCols = nL * cw + sepCols + (mat_sep == 0 ? 0.0 : mat_gap);
    // how many words fit round this circle; stretch a little so the loop closes exactly
    float circCols = TAU * max(cos(lat0), 0.2) / cell;
    float reps = mat_repeats > 0.5 ? mat_repeats : max(1.0, floor(circCols / wordCols + 0.35));
    float x = (lon / TAU) * reps * wordCols * dirSign + scroll;       // in letter columns
    // wave: the baseline swings up and down along the text
    float wv = mat_wave * 2.0 * sin(x / wordCols * TAU * 2.0 + s * 0.8);
    float y = (lat - lat0) / cell + 3.5 - wv;   // 0..7 rows, row 0 at the bottom
    float xw = mod(x, wordCols);
    float li = floor(xw / cw);                                         // letter number 0..8, 9 = separator
    float cx = xw - li * cw, ry = y;
    // bounce: letters hop one after another on the beat
    float hop = 0.0;
    if (mat_bounce > 0.0) {
        float bp = fract(s * 0.5 - li / nL);
        hop = mat_bounce * 2.5 * max(0.0, sin(bp * TAU));
    }
    ry -= hop;
    float inBand = 1.0 - smoothstep(3.5 + mat_band_pad, 4.0 + mat_band_pad, abs(y - 3.5));
    float row = floor(7.0 - ry);                                       // glyph row from the top
    float col = floor(cx);
    if (row < 0.0 || row > 6.0) return vec3(0.0, li, inBand);
    float on = 0.0;
    int ch = -1;
    if (li < nL) ch = wordChar(int(li));
    else if (mat_sep == 2) { ch = 3; cx = xw - 9.0 * cw - 0.5 * (sepCols - 5.0); col = floor(cx); }
    else if (mat_sep == 3) { ch = 4; cx = xw - 9.0 * cw - 0.5 * (sepCols - 5.0); col = floor(cx); }
    if (ch >= 0 && col >= 0.0 && col < 5.0 + bold) {
        float rv = glyphRow(ch, int(row));
        on = (col < 5.0 ? bit5(rv, col) : 0.0);
        if (bold > 0.5 && col >= 1.0) on = max(on, bit5(rv, col - 1.0));
    }
    // soft pixels: round the cells a little so the text is not jagged between LED rows
    vec2 fc = vec2(fract(cx), fract(7.0 - ry)) - 0.5;
    float pix = 1.0 - smoothstep(0.5 - mat_soft * 0.45, 0.55 + mat_soft * 0.25, max(abs(fc.x), abs(fc.y)) * (1.0 - mat_soft * 0.3) + length(fc) * mat_soft * 0.3);
    return vec3(on * mix(1.0, pix, mat_soft), li, inBand);
}

vec3 axisFrame(vec3 a) { vec3 r = abs(a.z) < 0.9 ? vec3(0.0, 0.0, 1.0) : vec3(1.0, 0.0, 0.0); return normalize(cross(r, a)); }
vec3 rotAxis(vec3 v, vec3 k, float an) { return v * cos(an) + cross(k, v) * sin(an) + k * dot(k, v) * (1.0 - cos(an)); }

vec3 textColor(float li, float s, vec3 d) {
    if (mat_palette == 0) return mat_color.rgb;
    if (mat_palette == 1) return hsv(li / letterCount() + s * 0.02, 0.85, 1.0);                         // rainbow letters
    if (mat_palette == 2) return mix(mat_color.rgb, mat_color2.rgb, 0.5 + 0.5 * sin(li / letterCount() * TAU + s * 0.5)); // A/B wave
    if (mat_palette == 3) {                                                                   // P A L in three colours
        int ch = li < letterCount() ? wordChar(int(li)) : 3;
        return ch == 0 ? mat_color.rgb : (ch == 1 ? mat_color2.rgb : vec3(1.0));
    }
    float h = 0.5 + 0.5 * sin(d.z * 3.0 - s * 1.5);                                          // fire
    return mix(vec3(1.0, 0.15, 0.0), vec3(1.0, 0.85, 0.3), h);
}

vec4 textShade(vec3 dir) {
    float s = TIME * mat_speed * 2.0;                                                 // in beats
    float bass = (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0;
    float kick = smoothstep(mat_thresh, mat_thresh + 0.35, bass);
    if (hostBeat()) kick = mat_onset;              // Droid Player: the detected kick
    float dsign = 1.0, extra = 0.0;
    if (mat_duo_role > 0) {
        if (mat_duo_mode == 0 && mat_duo_role == 2) extra = 0.5;                            // shared: B continues the line
        else if (mat_duo_mode == 1 && mat_duo_role == 2) dsign = -1.0;                       // mirror: B scrolls the other way
        else if (mat_duo_mode == 2 && mat_duo_role == 2) s -= mat_duo_echo;
    }
    float scroll = (s * mat_scroll * 2.0 + mat_spin_bass * 14.0 * mat_bass_scroll) * dsign;                                // columns per beat
    float tilt = radians(mat_tilt);
    int arr = mat_arr;
    if (arr == 9) arr = int(mod(floor(s / max(mat_cycle, 1.0)), 9.0));                       // auto cycle

    vec3 res = vec3(0.0); float bandAcc = 0.0; float liBest = 0.0;
    float shift = extra * 60.0;
    for (int k = 0; k < 3; k++) {
        vec3 a = vec3(0.0, 0.0, 1.0); float lat0 = 0.0; float sc = scroll + shift;
        if (arr == 0) { if (k > 0) break; }                                                 // equator
        else if (arr == 1) {                                                                // tilted ring, slowly precessing
            if (k > 0) break;
            a = normalize(vec3(sin(tilt) * cos(s * 0.05 * mat_precess), sin(tilt) * sin(s * 0.05 * mat_precess), cos(tilt)));
        } else if (arr == 2) {                                                              // twin rings, opposite ways
            if (k > 1) break;
            lat0 = (k == 0 ? 1.0 : -1.0) * radians(mat_spacing);
            if (k == 1) sc = -scroll + shift + 17.0;
        } else if (arr == 3) {                                                              // stack: three lines, a wall of text
            lat0 = float(k - 1) * radians(mat_spacing);
            sc = scroll + shift + float(k) * 23.0;
        } else if (arr == 4) {                                                              // over the top: vertical loop
            if (k > 0) break;
            a = normalize(vec3(cos(s * 0.03 * mat_precess), sin(s * 0.03 * mat_precess), 0.0));
        } else if (arr == 5) {                                                              // gyro: three rings on three axes
            a = k == 0 ? vec3(0.0, 0.0, 1.0) : (k == 1 ? vec3(1.0, 0.0, 0.0) : vec3(0.0, 1.0, 0.0));
            a = rotAxis(a, normalize(vec3(1.0, 1.0, 1.0)), s * 0.04 * mat_precess);
            sc = scroll * (k == 1 ? -1.0 : 1.0) + shift + float(k) * 11.0;
        } else if (arr == 6) {                                                              // zone belts of the body
            if (k > 0) break;
            a = zoneAxis(int(mod(floor(s / max(mat_cycle * 0.5, 1.0)), 6.0)));
        } else if (arr == 7) {                                                              // tumble
            if (k > 0) break;
            float t1 = s * 0.07 * mat_precess;
            a = normalize(vec3(sin(t1) * cos(t1 * 0.61), sin(t1 * 0.83), cos(t1) * cos(t1 * 0.61) + 0.3));
        } else {                                                                            // spiral: helix, handled below
            if (k > 0) break;
        }
        vec3 b;
        if (arr == 8) {
            // helix round the vertical axis: latitude climbs with longitude; draw the nearest turn
            float turns = max(mat_turns, 1.0);
            float lon = atan(dir.y, dir.x);
            float pitchLat = radians(mat_spacing) * 1.0;                                    // latitude climb per turn
            float lat = asin(clamp(dir.z, -1.0, 1.0));
            float u = (lat / pitchLat) - lon / TAU;                                          // turn number (continuous)
            float n = floor(u + 0.5);
            float latC = (n + lon / TAU) * pitchLat;
            if (abs(n) > turns) { b = vec3(0.0); }
            else {
                vec3 dl = vec3(cos(lat - latC) * cos(lon), cos(lat - latC) * sin(lon), sin(lat - latC));
                b = band(dl, vec3(0.0, 0.0, 1.0), vec3(1.0, 0.0, 0.0), 0.0, sc, 1.0, s);
            }
        } else {
            b = band(dir, a, axisFrame(a), lat0, sc, 1.0, s);
        }
        if (b.x > res.x) { res.x = b.x; liBest = b.y; }
        bandAcc = max(bandAcc, b.z);
    }

    vec3 tc = textColor(liBest, s, dir);
    float lum = res.x;
    if (mat_pop > 0.0) {                                                                // letter pop: one letter after another lights up
        float cur = mod(floor(s * mat_pop_rate), letterCount());
        lum *= mix(1.0, liBest == cur ? 1.6 : 0.35, mat_pop);
    }
    vec3 c;
    if (mat_style == 1) c = mix(mat_color2.rgb * 0.35 * bandAcc, tc, lum);                // band behind the text
    else if (mat_style == 2) c = tc * bandAcc * (1.0 - lum);                               // knockout: text cut out of the band
    else c = tc * lum;
    c *= hitLevel(mat_kick_flash, kick) * (1.0 + mat_bass_pump * bass * 0.6);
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
    return textShade(dir);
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
