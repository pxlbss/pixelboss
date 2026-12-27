/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "The answer of the ball to a beam of light that hits it (LED matrix atlas, 30 droidmatrix fixtures). Six reactions: Shockwave (rings run round the ball and meet on the far side), Burn (the spot melts, glows and cools down), Shatter (the panels break into splinters and come back), Prism (the white beam leaves the far side as a spectrum), Shot Through (a hole in front, a burst behind) and Overload (the ball soaks the light up and explodes when the beam goes off). Fires on kicks, on the beat, or together with the real beams: learn the dimmer channel of the moving head on Beam Dimmer A / B. Contains flashing light. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "LABEL": "Hit/Reaction",
            "NAME": "mat_react",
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
                "Shockwave",
                "Burn",
                "Shatter",
                "Prism",
                "Shot Through",
                "Overload",
                "Change"
            ],
            "DEFAULT": 6
        },
        {
            "LABEL": "Hit/Reaction Time",
            "NAME": "mat_time",
            "TYPE": "float",
            "MIN": 0.5,
            "MAX": 6.0,
            "DEFAULT": 2.0
        },
        {
            "LABEL": "Hit/Force",
            "NAME": "mat_size",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Hit/Panel Edges",
            "NAME": "mat_edges",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Hit/Hot Spot",
            "NAME": "mat_contact",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.8
        },
        {
            "LABEL": "Beam/Trigger",
            "NAME": "mat_trigger",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Kicks",
                "Beat",
                "Desk or Pad"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Beam/Every",
            "NAME": "mat_every",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3,
                4
            ],
            "LABELS": [
                "1",
                "2",
                "4",
                "8",
                "16"
            ],
            "DEFAULT": 2
        },
        {
            "LABEL": "Beam/Length",
            "NAME": "mat_hold",
            "TYPE": "float",
            "MIN": 0.1,
            "MAX": 8.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Beam/Dimmer A",
            "NAME": "mat_in_a",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Beam/Dimmer B",
            "NAME": "mat_in_b",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Beam/Two Spheres",
            "NAME": "mat_play",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Both",
                "In Turn",
                "Ricochet"
            ],
            "DEFAULT": 2
        },
        {
            "LABEL": "Beam/From",
            "NAME": "mat_aim",
            "TYPE": "long",
            "VALUES": [
                0,
                1
            ],
            "LABELS": [
                "Set by Hand",
                "Somewhere Else Each Time"
            ],
            "DEFAULT": 1
        },
        {
            "LABEL": "Beam/Angle A",
            "NAME": "mat_angle_a",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 360.0,
            "DEFAULT": 270.0
        },
        {
            "LABEL": "Beam/Height A",
            "NAME": "mat_height_a",
            "TYPE": "float",
            "MIN": -90.0,
            "MAX": 90.0,
            "DEFAULT": 20.0
        },
        {
            "LABEL": "Beam/Angle B",
            "NAME": "mat_angle_b",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 360.0,
            "DEFAULT": 270.0
        },
        {
            "LABEL": "Beam/Height B",
            "NAME": "mat_height_b",
            "TYPE": "float",
            "MIN": -90.0,
            "MAX": 90.0,
            "DEFAULT": 20.0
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
            "LABEL": "Duo/Beam On A (player)",
            "NAME": "mat_duo_host_hit_a",
            "TYPE": "float",
            "MIN": -1.0,
            "MAX": 1000000.0,
            "DEFAULT": -1.0
        },
        {
            "LABEL": "Duo/Beam Off A (player)",
            "NAME": "mat_duo_host_off_a",
            "TYPE": "float",
            "MIN": -1.0,
            "MAX": 1000000.0,
            "DEFAULT": -1.0
        },
        {
            "LABEL": "Duo/Beam Number A (player)",
            "NAME": "mat_duo_host_num_a",
            "TYPE": "float",
            "MIN": -1.0,
            "MAX": 1000000.0,
            "DEFAULT": -1.0
        },
        {
            "LABEL": "Duo/Beam On B (player)",
            "NAME": "mat_duo_host_hit_b",
            "TYPE": "float",
            "MIN": -1.0,
            "MAX": 1000000.0,
            "DEFAULT": -1.0
        },
        {
            "LABEL": "Duo/Beam Off B (player)",
            "NAME": "mat_duo_host_off_b",
            "TYPE": "float",
            "MIN": -1.0,
            "MAX": 1000000.0,
            "DEFAULT": -1.0
        },
        {
            "LABEL": "Duo/Beam Number B (player)",
            "NAME": "mat_duo_host_num_b",
            "TYPE": "float",
            "MIN": -1.0,
            "MAX": 1000000.0,
            "DEFAULT": -1.0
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
            "NAME": "mat_onset_age",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 10.0,
            "DEFAULT": 10.0,
            "LABEL": "Beat/Onset Age"
        },
        {
            "LABEL": "Audio/Kick Flash",
            "NAME": "mat_kick_flash",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.5,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Audio/Hat Sparks",
            "NAME": "mat_hats",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Color/Beam",
            "NAME": "mat_color",
            "TYPE": "color",
            "DEFAULT": [
                1.0,
                0.72,
                0.36,
                1.0
            ]
        },
        {
            "LABEL": "Color/Glow",
            "NAME": "mat_color2",
            "TYPE": "color",
            "DEFAULT": [
                1.0,
                0.07,
                0.005,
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

// ---------- shared by the shaders for two spheres (tools/make_pair.py) ----------
const float GRID = 8.0;           // LEDs along the edge of a panel
const float PANELS = 30.0;        // panels of the body
float gBass, gHigh, gKick;
void listen() {                                                        // gBass, gHigh = levels, gKick = 1 on a kick, then down
    gBass = (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0;
    gHigh = (fftAt(0.60) + fftAt(0.70) + fftAt(0.80)) / 3.0;
    gKick = smoothstep(mat_thresh, mat_thresh + 0.35, gBass);
    if (hostBeat()) gKick = mat_onset;                                 // Pixelboss: the detected kick
}
float beatClock() { return mat_duo_host_beat >= 0.0 ? mat_duo_host_beat : TIME * 2.0; }
float kickClock() { return mat_duo_host_kick >= 0.0 ? mat_duo_host_kick : TIME * 2.0; }   // whole part = kicks so far, rest = beats since the last one
float duoLate() { return (mat_duo_role >= 2 && mat_duo_mode == 2) ? mat_duo_echo * (mat_duo_role == 3 ? 0.5 : 1.0) : 0.0; }   // echo, in beats

// the panel under a direction: its number, its normal and the place on it (0..1 along both edges)
int gPanel;
vec3 gN;
vec2 gUV;
void findPanel(vec3 dir) {
    float best = -2.0;
    gPanel = 0;
    gN = vec3(0.0, 0.0, 1.0);
    for (int i = 0; i < 30; i++) { vec3 ni = faceN(i); float d = dot(dir, ni); if (d > best) { best = d; gPanel = i; gN = ni; } }
    mat3 P = panelM(gPanel);
    vec3 d = dir * dot(P[0], gN) / best - P[0];
    float a11 = dot(P[1], P[1]), a22 = dot(P[2], P[2]), a12 = dot(P[1], P[2]);
    float det = a11 * a22 - a12 * a12;
    gUV = clamp(vec2(dot(d, P[1]) * a22 - dot(d, P[2]) * a12, dot(d, P[2]) * a11 - dot(d, P[1]) * a12) / det, 0.0, 0.9999);
}
// rhombic rings on the panel: near 0 = its middle, near 1 = its border
float ringOf(vec2 uv) { vec2 q = abs(uv - 0.5) * 2.0; return max(q.x, q.y); }
// every panel gets its own place in a queue, 0..1, no two the same
float shuffled(int i, float seed) {
    float m = mod(seed, 4.0), k = m < 0.5 ? 7.0 : (m < 1.5 ? 11.0 : (m < 2.5 ? 13.0 : 17.0));
    return (mod(float(i) * k + floor(hash1(seed) * PANELS), PANELS) + 0.5) / PANELS;
}
vec3 mirrored(vec3 dir) {
    if (mat_duo_role == 2 && mat_duo_mode == 1) { vec3 a = duoAxis(); return dir - 2.0 * dot(dir, a) * a; }
    return dir;
}

// ---------- Droid Beam Hit ----------
float gU, gV, gNr, gHold, gLevel;                                      // beats since the hit, beats since the beam went off (< 0 = still on), number of the hit, its length, dimmer
vec3 gH;                                                               // the place that is hit
vec3 aimed(float angle, float height) { float a = radians(angle), e = radians(height); return vec3(cos(a) * cos(e), sin(a) * cos(e), sin(e)); }

void whichHit() {
    bool pair = duoShared(), isB = mat_duo_role == 2, second = false;
    float me = isB ? 1.0 : 0.0, late = duoLate(), lag = 0.5;           // lag = flight of the ricochet, in beats
    float N = mat_every == 0 ? 1.0 : (mat_every == 1 ? 2.0 : (mat_every == 2 ? 4.0 : (mat_every == 3 ? 8.0 : 16.0)));
    float s = (mat_trigger == 0 ? kickClock() : beatClock()) - late + 0.0005;
    gHold = min(mat_hold, N * 0.8);
    gLevel = 1.0;
    if (mat_trigger == 2) {
        second = pair && isB && mat_play == 2;                         // the real beam hits A, B gets what bounces off
        bool useB = isB && !second;
        gLevel = useB ? mat_in_b : mat_in_a;
        gU = useB ? mat_duo_host_hit_b : mat_duo_host_hit_a;
        gV = useB ? mat_duo_host_off_b : mat_duo_host_off_a;
        gNr = useB ? mat_duo_host_num_b : mat_duo_host_num_a;
        if (gU < 0.0) {                                                // no host: hits on the beat while the dimmer is up
            s = beatClock() - late;
            gNr = floor(s / N);
            gU = gLevel > 0.1 ? s - gNr * N : 1000.0;
            gV = gU - gHold;
        } else {
            gHold = gV < 0.0 ? gU : gU - gV;
            float d = late + (second ? lag : 0.0);
            gU -= d;
            gV = gV < 0.0 ? -1.0 : gV - d;
            if (gU < 0.0) { gU = 1000.0; gV = 1000.0; }
        }
        gLevel = gV < 0.0 ? 0.45 + 0.55 * gLevel : 1.0;
    } else {
        if (pair && mat_play == 1) { s -= me * N; N *= 2.0; }
        gNr = floor(s / N);
        gU = s - gNr * N;
        if (pair && mat_play == 2 && mat_duo_role != 3) {              // A is hit first, next time B
            second = abs(mod(gNr, 2.0) - me) > 0.5;
            if (second) gU -= lag;
            if (gU < 0.0) { gNr -= 1.0; gU += N + lag; second = false; }     // still the hit before
        }
        gV = gU - gHold;
    }
    if (mat_aim == 0) gH = isB ? aimed(mat_angle_b, mat_height_b) : aimed(mat_angle_a, mat_height_a);
    else gH = aimed(270.0 + 137.5 * gNr + 60.0 * me, 32.0 * sin(gNr * 1.7 + me));
    if (second) gH = normalize(duoAxis() * (isB ? -1.0 : 1.0) + vec3(0.0, 0.0, 0.15));
}
// heat to light: dark, glow, beam colour, white
vec3 heat(float t) {
    t = max(t, 0.0);
    vec3 col = mat_color2.rgb * min(t * t * 2.6 + t * 0.12, 1.0);
    col = mix(col, mat_color.rgb, smoothstep(0.5, 1.05, t));
    return mix(col, vec3(1.0), smoothstep(1.0, 1.6, t));
}
float bump(float x, float w) { return exp(-x * x / (w * w)); }
float since(float x) { return x < 0.0 ? 0.0 : 1.0; }
// a wave front: d = how far it has already passed (radians)
float front(float d) { return d < 0.0 ? bump(d, 0.09) : exp(-d * 2.6) * (0.6 + 0.4 * cos(d * 13.0)); }

float shockwave(float al, float edge, float T) {
    float t = 0.0, far = PI - al, thin = 1.0 / sqrt(max(sin(al), 0.16)) * 0.62;      // a ring gets stronger where it gets smaller
    for (int i = 0; i < 4; i++) {                                      // another ring on every beat while the beam is on
        float fi = float(i), u = gU - fi;
        if (u < 0.0 || (i > 0 && fi > gHold)) break;
        float a = (i == 0 ? 1.0 : 0.7) * (0.75 + 0.9 * mat_size), x = u / T;
        t += a * thin * front(PI * x - al) * exp(-x * 0.55) * 1.5;
        t += a * thin * front(PI * x - TAU + al) * exp(-x * 0.9) * 1.6;               // it ran through the far point and comes back
        t += a * bump(far, 0.3 + 0.55 * clamp(x - 1.0, 0.0, 1.0)) * since(x - 0.94) * exp(-max(x - 0.94, 0.0) * T * 2.2) * 1.9;
        t += a * edge * mat_edges * since(PI * x - al) * exp(-max(PI * x - al, 0.0) * 0.8) * 0.75;
    }
    return t + bump(al, 0.35 + 0.5 * mat_size + 0.5 * gU) * exp(-gU * 4.0) * 2.0;
}
float burn(vec3 dir, float al, float edge, float T) {
    float on = min(gU, gHold), v = max(gV, 0.0);
    float R = (0.6 + 2.6 * mat_size) * (1.0 - exp(-1.9 * on / T)) + 0.15;
    vec3 q = dir * 3.1 + vec3(gNr * 3.7, 0.0, -TIME * 0.35);
    float n = vnoise(q) * 0.65 + vnoise(q * 2.3 + vec3(0.0, 0.0, -TIME * 0.6)) * 0.35;
    float t = clamp((R - al) * 1.5, -1.0, 1.05) + (n - 0.5) * 1.3;
    t += 0.35 * bump(al, 0.6) * (gV < 0.0 ? 1.0 : exp(-v * 3.0));
    t -= v / T * (0.75 + 0.7 * n);                                     // cools down, embers last
    float crack = edge * mat_edges * smoothstep(R + 0.9, R - 0.1, al) * (0.95 - 0.42 * v / T);     // the seams glow ahead of the fire, and longer
    return max(max(t, crack), bump(al, 0.7) * exp(-gU * 5.0) * 2.0);
}
float shatter(float edge, float T) {
    float at = acos(clamp(dot(gN, gH), -1.0, 1.0)) / PI, lot = hash1(float(gPanel) * 7.3 + gNr);
    float w = gU - T * (0.42 * at * (1.4 - 0.8 * mat_size) + 0.1 * lot);            // beats since this panel broke
    float gone = smoothstep(T * 2.0 + 2.5, T * 2.0 + 1.0, gU);
    float whole = 0.36 - 0.1 * ringOf(gUV), blow = bump(acos(clamp(dot(gN, gH), -1.0, 1.0)), 0.9) * exp(-gU * 6.0) * 1.8;
    if (w < 0.0) return max(whole * min(gU * 8.0, 1.0), blow);
    float back = gU - T * (1.05 + 0.5 * (1.0 - at) + 0.1 * lot);       // it comes together again, from the far side
    if (back > 0.0) return (max(whole, step(1.0 - back * 4.0 / T, ringOf(gUV)) * exp(-back * 5.0) * 1.1) * smoothstep(0.0, 0.12, back)) * gone;
    vec2 k = floor(gUV * 2.0), p = abs(fract(gUV * 2.0) - 0.5) * 2.0;  // four splinters a panel, each tumbles away on its own
    float id = hash1(float(gPanel) * 4.0 + k.x * 2.0 + k.y + gNr * 31.0), x = w / T * (1.05 + 1.35 * id);
    float turn = abs(cos(w * (4.0 + 7.0 * id) + id * 6.0)), size = (1.05 - x);
    float shard = step(max(p.x / max(turn, 0.25), p.y), size) * (0.35 + 0.95 * turn) * exp(-x * 0.7);
    float flash = exp(-w * 9.0) * 1.7, crack = edge * mat_edges * exp(-w / T * 2.2) * 0.9;
    return max(max(flash, crack), max(shard, blow));
}
vec3 prism(vec3 dir, float al, float T) {
    vec3 d = normalize(mix(dir, gN, 0.45));                            // every panel is a mirror of its own
    float roll = gNr * 1.1 + gU * 0.12;
    vec3 a = normalize(cross(abs(gH.z) > 0.9 ? vec3(1.0, 0.0, 0.0) : vec3(0.0, 0.0, 1.0), gH)), b_ = cross(gH, a);
    vec3 e1 = a * cos(roll) + b_ * sin(roll), e2 = cross(gH, e1);
    float open = 1.0 - exp(-max(gU - 0.12, 0.0) * 5.0), v = max(gV, 0.0), out_ = exp(-v / T * 2.4);
    float wide = (0.5 + 1.1 * mat_size) * open * (1.0 + 0.6 * v / T);
    float x = atan(dot(d, e1), -dot(d, gH)), y = dot(d, e2);
    float q = x / max(wide, 0.02) * 0.5 + 0.5;
    float fan = smoothstep(-0.03, 0.03, q) * smoothstep(1.03, 0.97, q);
    float tall = 0.35 + 0.65 * mat_size;
    fan *= smoothstep(tall + 0.12, tall - 0.12, abs(y)) * out_;
    vec3 col = hsv(clamp(q, 0.0, 1.0) * 0.78, 1.0, 1.0) * fan * (1.0 + 0.4 * exp(-gU * 3.0));
    float run = smoothstep(0.0, 0.25, gU + 0.05 - al * 0.06);          // the white beam runs round to the fan
    float white = bump(dot(dir, e2), 0.13) * (1.0 - fan) * smoothstep(wide * 0.9, wide + 0.25, abs(x)) * run * exp(-v * 5.0);
    return col + vec3(white) + vec3(1.0) * bump(al, 0.6) * exp(-gU * 5.0) * 1.5;
}
float shotThrough(vec3 dir, float al, float edge, float T) {
    vec3 a = normalize(cross(abs(gH.z) > 0.9 ? vec3(1.0, 0.0, 0.0) : vec3(0.0, 0.0, 1.0), gH));
    float az = atan(dot(dir, cross(gH, a)), dot(dir, a)), far = PI - al, u = gU - 0.12, v = max(gV, 0.0);
    float r = 0.3 + 0.35 * mat_size * (1.0 - exp(-gU * 2.0));          // the hole and its glowing rim
    float t = bump(al - r, 0.17) * 1.5 * exp(-v / T * 2.0) + bump(al, 0.8) * exp(-gU * 6.0) * 1.8;
    if (al < r - 0.12) t = gV < 0.0 ? 0.0 : t * 0.3;
    if (u > 0.0) {                                                     // the far side bursts
        float n = 16.0, id = floor((az / TAU + 0.5) * n), lot = hash1(id + gNr * 19.0), side = abs(fract((az / TAU + 0.5) * n) - 0.5) * 2.0;
        float reach = (0.7 + 2.0 * mat_size) * (0.45 + 0.75 * lot) * (1.0 - exp(-u * 2.6 / T * (0.8 + lot))), d = reach - far;
        float jet = d > 0.0 ? exp(-d * 1.1) : bump(d, 0.07);
        t = max(t, jet * smoothstep(1.05, 0.55, side + 0.25 * far) * 1.5 * exp(-v / T * (1.4 + lot)));
        t = max(t, bump(far, 0.42 + 0.2 * mat_size) * 1.9 * exp(-v / T * 2.6));
        t = max(t, exp(-u * 7.0) * 1.1);                               // the whole ball for a blink
    }
    return max(t, edge * mat_edges * 0.75 * exp(-gU / T * 1.3));
}
float overload(float al, float edge, float T) {
    float lot = hash1(float(gPanel) * 3.1 + gNr * 5.0);
    if (gV < 0.0) {                                                    // soaks the light up, starting where it is hit
        float full = 1.0 - exp(-gU / T * 2.4), d = PI * 1.15 * full - al;
        float shake = 0.75 + 0.5 * full * (hash1(lot * 90.0 + floor(TIME * 24.0)) - 0.5);
        float t = smoothstep(-0.15, 0.15, d) * (0.3 + 0.62 * full * full) * shake + bump(d, 0.16) * 0.8;
        return max(t, edge * mat_edges * smoothstep(-0.7, 0.0, d) * (0.55 + 0.5 * full));
    }
    float full = 1.0 - exp(-gHold / T * 2.4), v = gV;                  // the beam is off: everything comes out at once
    float t = exp(-v * 3.6) * 2.1 * (0.4 + 0.6 * full);
    float on = step(hash1(lot * 77.0 + floor(v * 8.0) * 3.0), exp(-v / T * 1.5) * 0.9);     // panels blow like fuses
    t = max(t, on * exp(-v / T * 1.4) * 1.15 * full);
    t += front(PI * v / T * 1.6 - al) * exp(-v / T) * full * (0.5 + 0.7 * mat_size);
    return max(t, edge * mat_edges * 0.9 * exp(-v / T * 1.6) * full);
}

vec4 beamShade(vec3 dir0) {
    listen();
    vec3 dir = mirrored(dir0);
    findPanel(dir);
    whichHit();
    int kind = mat_react;
    if (kind == 6) { float m = mod(gNr, 6.0); kind = m < 0.5 ? 0 : (m < 1.5 ? 4 : (m < 2.5 ? 2 : (m < 3.5 ? 1 : (m < 4.5 ? 3 : 5)))); }
    if (kind == 5 && mat_trigger != 2) {                               // Overload needs time to fill up; it blows on a beat
        float n = mat_every == 0 ? 0.5 : (mat_every == 1 ? 1.0 : 2.0);
        gHold = max(gHold, n);
        gV = gU - gHold;
    }
    float T = max(mat_time, 0.25), al = acos(clamp(dot(dir, gH), -1.0, 1.0));
    float edge = smoothstep(1.0 - 2.0 / GRID, 1.0 - 1.0 / GRID, ringOf(gUV));
    vec3 col = vec3(0.0);
    if (gU < 900.0) {
        float t = 0.0;
        if (kind == 0) t = shockwave(al, edge, T);
        else if (kind == 1) t = burn(dir, al, edge, T);
        else if (kind == 2) t = shatter(edge, T);
        else if (kind == 4) t = shotThrough(dir, al, edge, T);
        else if (kind == 5) t = overload(al, edge, T);
        float kick = hostBeat() ? exp(-mat_onset_age * 5.0) : gKick, on = music();
        float lift = 1.0 + (gV < 0.0 ? 0.5 : 0.2) * mat_kick_flash * kick * on * smoothstep(0.4, 1.2, gU);
        col = kind == 3 ? prism(dir, al, T) * lift : heat(t * lift);
        // sparks: single LEDs, thrown off by the hi-hats while the ball reacts
        vec2 cell = floor(gUV * GRID);
        float lot = hash1(cell.x * 13.0 + cell.y * 101.0 + float(gPanel) * 7.0 + mod(floor(TIME * 20.0), 97.0) * 31.0);
        float spark = step(0.94, lot) * mat_hats * on * smoothstep(0.1, 0.45, gHigh) * exp(-max(gV, 0.0) / T * 2.0);
        spark *= smoothstep(0.03, 0.25, max(col.r, max(col.g, col.b)));                 // only where something glows
        col = max(col, mix(mat_color.rgb, vec3(1.0), 0.5) * spark);
    }
    // the hot spot, as long as the beam is on
    float level = mat_trigger == 2 ? (mat_duo_role == 2 && !(duoShared() && mat_play == 2) ? mat_in_b : mat_in_a) : (gV < 0.0 ? 1.0 : 0.0);
    float hot = mat_contact * level * bump(al, 0.2 + 0.22 * mat_size) * (1.7 + 0.15 * sin(TIME * 41.0));
    if (kind != 4) col = max(col, kind == 3 ? vec3(min(hot, 1.0)) : heat(hot));
    return vec4(max(col * gLevel, vec3(mat_background)) * mat_bright, 1.0);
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
    return beamShade(dir);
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
