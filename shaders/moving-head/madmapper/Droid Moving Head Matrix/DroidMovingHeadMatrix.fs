/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "Turns the rhombic triacontahedron sphere into a moving head (LED matrix atlas, 30 droidmatrix fixtures). A lens pans and tilts over the surface with gobo wheel, colour wheel, prism, iris, focus, shutter and dimmer; movement FX Circle, Figure 8, sweeps, Ballyhoo, Snap, Spin; up to 4 heads with fan. Lens types Spot, Wash Rings, Beam. Duo section for two spheres. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "LABEL": "Movement/FX",
            "NAME": "mat_fx",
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
                "Home",
                "Circle",
                "Figure 8",
                "Pan Sweep",
                "Tilt Sweep",
                "Ballyhoo",
                "Snap",
                "Spin"
            ],
            "DEFAULT": 2
        },
        {
            "LABEL": "Movement/FX Beats",
            "NAME": "mat_fx_beats",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 32.0,
            "DEFAULT": 8.0
        },
        {
            "LABEL": "Movement/Pan Size",
            "NAME": "mat_fx_pan",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 180.0,
            "DEFAULT": 70.0
        },
        {
            "LABEL": "Movement/Tilt Size",
            "NAME": "mat_fx_tilt",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 80.0,
            "DEFAULT": 35.0
        },
        {
            "LABEL": "Movement/Pan",
            "NAME": "mat_pan",
            "TYPE": "float",
            "MIN": -180.0,
            "MAX": 180.0,
            "DEFAULT": -90.0
        },
        {
            "LABEL": "Movement/Tilt",
            "NAME": "mat_tilt",
            "TYPE": "float",
            "MIN": -70.0,
            "MAX": 70.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Movement/Snap Time",
            "NAME": "mat_snap_time",
            "TYPE": "float",
            "MIN": 0.05,
            "MAX": 1.0,
            "DEFAULT": 0.3
        },
        {
            "LABEL": "Heads/Count",
            "NAME": "mat_heads",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 4.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Heads/Fan",
            "NAME": "mat_fan",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 120.0,
            "DEFAULT": 90.0
        },
        {
            "LABEL": "Heads/FX Phase",
            "NAME": "mat_fx_phase",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 360.0,
            "DEFAULT": 90.0
        },
        {
            "LABEL": "Lens/Type",
            "NAME": "mat_lens",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Spot",
                "Wash Rings",
                "Beam"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Lens/Iris",
            "NAME": "mat_iris",
            "TYPE": "float",
            "MIN": 8.0,
            "MAX": 70.0,
            "DEFAULT": 38.0
        },
        {
            "LABEL": "Lens/Focus",
            "NAME": "mat_focus",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.1
        },
        {
            "LABEL": "Lens/Hotspot",
            "NAME": "mat_hotspot",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Lens/Halo",
            "NAME": "mat_halo",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.35
        },
        {
            "LABEL": "Lens/Halo Size",
            "NAME": "mat_halo_size",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.4
        },
        {
            "LABEL": "Lens/Ring Chase",
            "NAME": "mat_ring_chase",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Gobo/Gobo",
            "NAME": "mat_gobo",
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
                "Open",
                "Dots",
                "Star",
                "Breakup",
                "Bars",
                "Ring",
                "Flower"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Gobo/Rotation",
            "NAME": "mat_gobo_rot",
            "TYPE": "float",
            "MIN": -4.0,
            "MAX": 4.0,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Gobo/Prism",
            "NAME": "mat_prism",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Off",
                "3 Facet",
                "5 Facet"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Gobo/Prism Rotation",
            "NAME": "mat_prism_rot",
            "TYPE": "float",
            "MIN": -4.0,
            "MAX": 4.0,
            "DEFAULT": 0.5
        },
        {
            "LABEL": "Gobo/Prism Spread",
            "NAME": "mat_prism_spread",
            "TYPE": "float",
            "MIN": 0.3,
            "MAX": 1.5,
            "DEFAULT": 0.8
        },
        {
            "LABEL": "Color/Wheel",
            "NAME": "mat_color",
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
                "White",
                "Red",
                "Orange",
                "Yellow",
                "Green",
                "Cyan",
                "Blue",
                "Magenta",
                "UV",
                "Custom"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Color/Scroll per Beat",
            "NAME": "mat_color_scroll",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Color/Spread Heads",
            "NAME": "mat_color_spread",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 1.0
        },
        {
            "LABEL": "Color/CTO",
            "NAME": "mat_cto",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Color/Custom",
            "NAME": "mat_custom",
            "TYPE": "color",
            "DEFAULT": [
                1.0,
                0.3,
                0.8,
                1.0
            ]
        },
        {
            "LABEL": "Shutter/Mode",
            "NAME": "mat_shutter",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3,
                4
            ],
            "LABELS": [
                "Open",
                "Strobe",
                "Pulse",
                "Random",
                "Kick"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Shutter/Rate per Beat",
            "NAME": "mat_strobe_rate",
            "TYPE": "float",
            "MIN": 0.25,
            "MAX": 8.0,
            "DEFAULT": 2.0
        },
        {
            "LABEL": "Shutter/Dimmer",
            "NAME": "mat_dimmer",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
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
            "LABEL": "Audio/Bass Dimmer",
            "NAME": "mat_bass_dim",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.3
        },
        {
            "LABEL": "Audio/Bass Zoom",
            "NAME": "mat_bass_zoom",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.6
        },
        {
            "LABEL": "Audio/Kick Punch",
            "NAME": "mat_kick_punch",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.5,
            "DEFAULT": 0.6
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


// ---------- Droid Moving Head ----------
// The sphere becomes a moving head. Its lens is a light spot that pans and tilts over the surface
// (pan = round the hanging axis, tilt = up/down), with the parts a real fixture has:
// gobo wheel with rotation, colour wheel with scroll, 3- or 5-facet prism, iris, focus, shutter/strobe, dimmer,
// and movement FX like a lighting console: circle, figure 8, sweeps, ballyhoo, snap, spin. Up to 4 heads with fan.

vec3 panTilt(float pan, float tilt) {                                   // degrees -> direction (tilt 0 = equator, +90 = hanging point)
    float p = radians(pan), t = radians(clamp(tilt, -89.0, 89.0));
    return vec3(cos(t) * cos(p), cos(t) * sin(p), sin(t));
}
float easeSnap(float x) { return smoothstep(0.0, 1.0, clamp(x, 0.0, 1.0)); }
// where head i points at time s (beats)
vec3 headDir(int i, float s, float count) {
    float fi = float(i);
    float ph = s / max(mat_fx_beats, 0.25) * TAU + fi * radians(mat_fx_phase);
    float fanP = (fi - (count - 1.0) * 0.5) * mat_fan;                 // fan: spread the heads in pan
    float pan = mat_pan + fanP, tilt = mat_tilt;
    float A = mat_fx_pan, B = mat_fx_tilt;
    int fx = mat_fx;
    if (fx == 1) { pan += A * cos(ph); tilt += B * sin(ph); }                                   // circle
    else if (fx == 2) { pan += A * sin(ph); tilt += B * sin(2.0 * ph); }                        // figure 8
    else if (fx == 3) { pan += A * sin(ph); }                                                    // pan sweep
    else if (fx == 4) { tilt += B * sin(ph); }                                                   // tilt sweep
    else if (fx == 5) {                                                                          // ballyhoo: smooth random throws
        float t = s / max(mat_fx_beats, 0.25) * 2.0 + fi * 13.7;
        pan += A * 2.0 * (vnoise(vec3(t, fi * 3.1, 0.5)) - 0.5) * 2.0;
        tilt += B * 2.0 * (vnoise(vec3(t * 1.3, fi * 5.7, 2.5)) - 0.5) * 2.0;
    } else if (fx == 6) {                                                                        // snap: jump to a new spot every step
        float st = s / max(mat_fx_beats * 0.25, 0.25) + fi * 0.5;
        float e = floor(st), f = easeSnap(fract(st) / max(mat_snap_time, 0.02));
        float p0 = (hash1(e * 3.7 + fi * 11.0) - 0.5) * 2.0, p1 = (hash1((e + 1.0) * 3.7 + fi * 11.0) - 0.5) * 2.0;
        float t0 = (hash1(e * 5.3 + fi * 7.0) - 0.5) * 2.0, t1 = (hash1((e + 1.0) * 5.3 + fi * 7.0) - 0.5) * 2.0;
        pan += A * 1.5 * mix(p0, p1, f); tilt += B * 1.2 * mix(t0, t1, f);
    } else if (fx == 7) { pan += degrees(ph); tilt += B * 0.3 * sin(ph * 2.0); }                 // spin: full 360 pan
    return panTilt(pan, tilt);
}
vec3 colorWheel(float slot) {
    int k = int(mod(floor(slot + 0.5), 9.0));
    if (k == 0) return vec3(1.0);                          // open white
    if (k == 1) return vec3(1.0, 0.04, 0.02);              // red
    if (k == 2) return vec3(1.0, 0.38, 0.0);               // orange
    if (k == 3) return vec3(1.0, 0.85, 0.05);              // yellow
    if (k == 4) return vec3(0.1, 1.0, 0.2);                // green
    if (k == 5) return vec3(0.0, 0.85, 1.0);               // cyan
    if (k == 6) return vec3(0.05, 0.15, 1.0);              // deep blue
    if (k == 7) return vec3(1.0, 0.05, 0.75);              // magenta
    return vec3(0.45, 0.0, 1.0);                           // UV / congo
}
// gobo wheel, q in lens radii (|q| = 1 at the iris edge)
float gobo(vec2 q, int g) {
    float r = length(q), a = atan(q.y, q.x);
    if (g == 1) {                                                          // dots: ring of 6 + centre
        float d = length(q);
        float ring = length(vec2(r - 0.62, (fract(a / TAU * 6.0 + 0.5) - 0.5) * r * TAU / 6.0));
        return max(1.0 - smoothstep(0.17, 0.25, ring), 1.0 - smoothstep(0.17, 0.25, d));
    }
    if (g == 2) return 1.0 - smoothstep(-0.06, 0.06, r - (0.55 + 0.4 * pow(abs(cos(a * 2.5)), 3.0)));   // star
    if (g == 3) return smoothstep(0.45, 0.6, vnoise(vec3(q * 2.6, 3.3)));                                   // breakup
    if (g == 4) return step(0.5, fract(q.x * 2.2 + 0.25));                                                 // bars
    if (g == 5) return 1.0 - smoothstep(0.08, 0.16, abs(r - 0.7));                                          // ring
    if (g == 6) return step(0.0, cos(a * 3.0)) * (1.0 - smoothstep(0.85, 0.95, r)) + (1.0 - smoothstep(0.18, 0.26, r)); // flower: 3 blades + hub
    return 1.0;                                                                                              // open
}
float shutter(float s, float kick) {
    float rate = max(mat_strobe_rate, 0.25);
    if (mat_shutter == 1) return step(fract(s * rate), 0.25);                                  // strobe
    if (mat_shutter == 2) return pow(1.0 - fract(s * rate), 2.0);                              // pulse: hit and decay
    if (mat_shutter == 3) return step(0.6, hash1(floor(s * rate * 2.0) * 1.7));                // random strobe
    if (mat_shutter == 4) return kick;                                                         // kick strobe
    return 1.0;
}

vec4 headShade(vec3 dir) {
    float s = TIME * mat_speed * 2.0;                                                 // in beats
    float bass = (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0;
    float kick = smoothstep(mat_thresh, mat_thresh + 0.35, bass);
    if (hostBeat()) kick = mat_onset;              // Droid Player: the detected kick
    float panSign = 1.0;
    if (mat_duo_role == 2) {
        if (mat_duo_mode == 0) s += mat_fx_beats * 0.5;                 // shared: B is half a cycle on, the heads trade places
        else if (mat_duo_mode == 1) panSign = -1.0;                     // mirror
        else if (mat_duo_mode == 2) s -= mat_duo_echo;                  // echo
    }
    vec3 d = vec3(dir.x, dir.y * panSign, dir.z);

    float count = floor(mat_heads + 0.5);
    float R = radians(mat_iris) * (1.0 + mat_bass_zoom * (0.4 * bass + 0.55 * kick * music()));   // lens radius
    vec3 col = vec3(0.0);
    for (int i = 0; i < 4; i++) {
        if (float(i) >= count) break;
        vec3 h = headDir(i, s, count);
        vec3 e1 = normalize(cross(vec3(0.0, 0.0, 1.0), h) + vec3(1e-4, 0.0, 0.0));
        vec3 e2 = cross(h, e1);
        float ch = dot(d, h);
        // colour: wheel slot, scrolling on the beat, spread over heads
        float slot = float(mat_color) + (mat_color_scroll > 0.0 ? floor(s * mat_color_scroll) : 0.0) + float(i) * mat_color_spread;
        vec3 c = mat_color == 9 ? mat_custom.rgb : colorWheel(slot);
        c = mix(c, c * vec3(1.0, 0.75, 0.45), mat_cto);
        // halo: the soft light around the lens
        float ang = acos(clamp(ch, -1.0, 1.0));
        float halo = exp(-pow(ang / (R * (1.2 + 2.0 * mat_halo_size)), 2.0)) * mat_halo;
        float lens = 0.0;
        if (ch > 0.1) {
            vec2 q = vec2(dot(d, e1), dot(d, e2)) / ch / R;              // flat lens coordinates, 1 = iris edge
            float rot = s * mat_gobo_rot * 0.25 * TAU;
            int nf = mat_prism == 0 ? 1 : (mat_prism == 1 ? 3 : 5);
            float pr = s * mat_prism_rot * 0.25 * TAU;
            float soft = 0.04 + 0.5 * mat_focus;
            for (int k = 0; k < 5; k++) {
                if (k >= nf) break;
                vec2 o = vec2(0.0);
                if (nf > 1) { float a = pr + float(k) / float(nf) * TAU; o = vec2(cos(a), sin(a)) * mat_prism_spread; }
                vec2 qq = (q - o) / (nf > 1 ? 0.7 : 1.0);
                float rr = length(qq);
                float aperture = 1.0 - smoothstep(1.0 - soft, 1.0 + soft, rr);
                if (aperture <= 0.0) continue;
                vec2 qr = vec2(cos(rot) * qq.x - sin(rot) * qq.y, sin(rot) * qq.x + cos(rot) * qq.y);
                float gv = gobo(qr, mat_gobo);
                if (mat_focus > 0.0) gv = mix(gv, 0.6, mat_focus * 0.6);   // out of focus: the gobo softens
                float hot = 1.0 + mat_hotspot * exp(-rr * rr * 4.0);      // brighter centre, like a real beam
                if (mat_lens == 1) {                                       // wash: concentric pixel rings that chase in colour
                    float ring = floor(rr * 3.0);
                    vec3 rc = colorWheel(slot + ring + floor(s * 2.0 * mat_ring_chase));
                    col = max(col, rc * aperture * hot * (0.55 + 0.45 * step(0.5, fract(rr * 3.0 + 0.2))));
                    continue;
                }
                lens = max(lens, aperture * gv * hot);
            }
        }
        if (mat_lens == 2) { lens = (1.0 - smoothstep(0.0, R * 0.45, ang)) * 1.6; halo *= 1.6; } // beam: tight and intense
        col = max(col, c * (lens + halo));
    }
    float dim = mat_dimmer * shutter(s, kick) * mix(1.0, 1.0 - mat_bass_dim + mat_bass_dim * bass * 1.4, music()) * hitLevel(mat_kick_punch, kick);
    vec3 outc = col * dim + vec3(mat_background) * vec3(0.25, 0.2, 0.4);
    return vec4(outc * mat_bright, 1.0);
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
    return headShade(dir);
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
