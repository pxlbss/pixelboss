/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "The audio-reactive LED strip (Scott Lawson) wrapped round the ball: shader for the rhombic triacontahedron sphere (LED matrix atlas, 30 droidmatrix fixtures). Works in 3D on the sphere, so there is no seam and no pole distortion. The strip's centre becomes an origin on the ball (the top, both poles, a spot that jumps on the kick or wanders), the distance along the strip the distance across the ball. Spectrum: the bands as rings from the origin, red = what stands out, green = what changes, blue = the smoothed level. Scroll: the colour of the music (red bass, green mids, blue treble) born at the origin, flowing outwards. Energy: three caps grow with bass, mids and treble. Spectrogram: the other dimension too, round = pitch, out = time, a sonogram wrapped round the ball. Phonograph: a record groove locked to the beat, one turn per bar, so a repeating rhythm stands as spokes. Drum: a spectrogram on a turning drum, height = pitch, round = time, colour = loudness. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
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
            "NAME": "mat_hist",
            "LABEL": "Audio/History",
            "TYPE": "audioFFT",
            "MAX": 32
        },
        {
            "NAME": "mat_hist_long",
            "LABEL": "Audio/History 8 s",
            "TYPE": "audioFFT",
            "MAX": 32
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
            "NAME": "mat_onset_count",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1000.0,
            "DEFAULT": 0.0,
            "LABEL": "Beat/Onset Count"
        },
        {
            "NAME": "mat_beat",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.0,
            "LABEL": "Beat/Position"
        },
        {
            "NAME": "mat_bpm",
            "TYPE": "float",
            "MIN": 40.0,
            "MAX": 240.0,
            "DEFAULT": 120.0,
            "LABEL": "Beat/BPM"
        },
        {
            "NAME": "mat_spin_mid",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1000.0,
            "DEFAULT": 0.0,
            "LABEL": "Beat/Spin Mid"
        },
        {
            "NAME": "mat_mode",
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
                "Spectrum",
                "Scroll",
                "Energy",
                "Spectrogram",
                "Phonograph",
                "Drum"
            ],
            "DEFAULT": 3,
            "LABEL": "Strip/Mode"
        },
        {
            "NAME": "mat_origin",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2,
                3,
                4
            ],
            "LABELS": [
                "Top (hanging point)",
                "Top and bottom",
                "Bottom",
                "Jumps on the kick",
                "Wanders"
            ],
            "DEFAULT": 0,
            "LABEL": "Strip/Origin"
        },
        {
            "NAME": "mat_length",
            "TYPE": "float",
            "MIN": 0.3,
            "MAX": 2.0,
            "DEFAULT": 1.5,
            "LABEL": "Strip/Scroll Seconds"
        },
        {
            "NAME": "mat_fade",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.5,
            "LABEL": "Strip/Scroll Fade"
        },
        {
            "NAME": "mat_punch",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 0.95,
            "DEFAULT": 0.75,
            "LABEL": "Strip/Scroll Punch"
        },
        {
            "NAME": "mat_reach",
            "TYPE": "float",
            "MIN": 0.2,
            "MAX": 1.5,
            "DEFAULT": 0.9,
            "LABEL": "Strip/Energy Reach"
        },
        {
            "NAME": "mat_blur",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 0.45,
            "DEFAULT": 0.08,
            "LABEL": "Strip/Softness"
        },
        {
            "NAME": "mat_wander",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.15,
            "LABEL": "Strip/Wander Speed"
        },
        {
            "NAME": "mat_twist",
            "TYPE": "float",
            "MIN": -2.0,
            "MAX": 2.0,
            "DEFAULT": 0.3,
            "LABEL": "Strip/Twist"
        },
        {
            "NAME": "mat_swirl",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.3,
            "LABEL": "Strip/Swirl With Mids"
        },
        {
            "NAME": "mat_sg_sec",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 8.0,
            "DEFAULT": 4.0,
            "LABEL": "Spectrogram/Seconds"
        },
        {
            "NAME": "mat_sg_color",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Rainbow by pitch",
                "Heat",
                "Bass, mids, treble"
            ],
            "DEFAULT": 0,
            "LABEL": "Spectrogram// Phonograph Colors"
        },
        {
            "NAME": "mat_bars",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 4.0,
            "DEFAULT": 4.0,
            "LABEL": "Phonograph/Bars"
        },
        {
            "NAME": "mat_groove",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.5,
            "LABEL": "Phonograph/Grooves"
        },
        {
            "NAME": "mat_hand",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.5,
            "LABEL": "Phonograph/Now Hand"
        },
        {
            "NAME": "mat_drum_sec",
            "TYPE": "float",
            "MIN": 2.0,
            "MAX": 8.0,
            "DEFAULT": 8.0,
            "LABEL": "Drum/Seconds"
        },
        {
            "NAME": "mat_drum_move",
            "TYPE": "long",
            "VALUES": [
                0,
                1
            ],
            "LABELS": [
                "Pen goes round",
                "Paper scrolls past the pen"
            ],
            "DEFAULT": 0,
            "LABEL": "Drum/Motion"
        },
        {
            "NAME": "mat_drum_color",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Heat",
                "Rainbow by pitch",
                "Ice"
            ],
            "DEFAULT": 0,
            "LABEL": "Drum/Colors"
        },
        {
            "NAME": "mat_drum_bg",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 0.9,
            "DEFAULT": 0.6,
            "LABEL": "Drum/Background"
        },
        {
            "NAME": "mat_drum_pen",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.4,
            "LABEL": "Drum/Pen Line"
        },
        {
            "NAME": "mat_rot",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0,
            "LABEL": "Color/Rotate"
        },
        {
            "NAME": "mat_sat",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 1.0,
            "LABEL": "Color/Saturation"
        },
        {
            "NAME": "mat_contrast",
            "TYPE": "float",
            "MIN": 0.5,
            "MAX": 3.0,
            "DEFAULT": 1.0,
            "LABEL": "Color/Contrast"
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
            "MAX": 0.3,
            "DEFAULT": 0.0,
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
                3,
                4,
                5,
                6
            ],
            "LABELS": [
                "Unison",
                "Call & Response",
                "Split Frequencies",
                "Handover"
            ],
            "DEFAULT": 3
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
// spectrum history: x = band (0 bass .. 1 treble), age 0 = now .. 1 = 2 s ago (MadMapper: always now)
float histAt(float x, float age) {
    return clamp(IMG_NORM_PIXEL(mat_hist, vec2(clamp(x, 0.0, 1.0), clamp(age, 0.0, 1.0) * 0.98 + 0.01)).r * mat_gain, 0.0, 1.5);
}
// the loudest band in a third of the spectrum, some time ago (as the paper's Scroll: max, squared)
float thirdAt(float lo, float hi, float age) {
    float m = 0.0;
    for (int k = 0; k < 6; k++) m = max(m, histAt(mix(lo, hi, (float(k) + 0.5) / 6.0), age));
    return m;
}
float thirdMean(float lo, float hi) {
    float s = 0.0;
    for (int k = 0; k < 6; k++) s += fftAt(mix(lo, hi, (float(k) + 0.5) / 6.0));
    return s / 6.0;
}
float thirdMeanAt(float lo, float hi, float age) {
    float s = 0.0;
    for (int k = 0; k < 6; k++) s += histAt(mix(lo, hi, (float(k) + 0.5) / 6.0), age);
    return s / 6.0;
}
// the paper's gain normalisation: one gain for all colours, the peak of the last 2 s
vec3 peakMax() {
    vec3 p = vec3(0.0);
    for (int k = 0; k < 8; k++) {
        float a = (float(k) + 0.5) / 8.0;
        p = max(p, vec3(thirdAt(0.0, 0.33, a), thirdAt(0.33, 0.66, a), thirdAt(0.66, 1.0, a)));
    }
    return vec3(max(max(max(p.r, p.g), p.b), 0.15));
}
vec3 peakMean() {
    vec3 p = vec3(0.0);
    for (int k = 0; k < 8; k++) {
        float a = (float(k) + 0.5) / 8.0;
        p = max(p, vec3(thirdMeanAt(0.0, 0.33, a), thirdMeanAt(0.33, 0.66, a), thirdMeanAt(0.66, 1.0, a)));
    }
    return vec3(max(max(max(p.r, p.g), p.b), 0.12));
}
// the 8 s history: x = band, sec = seconds ago (MadMapper: always now)
float histLong(float x, float sec) {
    return clamp(IMG_NORM_PIXEL(mat_hist_long, vec2(clamp(x, 0.0, 1.0), clamp(sec / 8.0, 0.0, 1.0) * 0.996 + 0.002)).r * mat_gain, 0.0, 1.5);
}
vec3 thirdsLong(float sec) {
    vec3 m = vec3(0.0);
    for (int k = 0; k < 6; k++) {
        float q = (float(k) + 0.5) / 6.0;
        m = max(m, vec3(histLong(q * 0.33, sec), histLong(0.33 + q * 0.33, sec), histLong(0.66 + q * 0.34, sec)));
    }
    return m;
}
vec3 dirFromHash(float n) {                                     // a random direction
    float h1 = fract(sin(n * 12.9898 + 4.1) * 43758.5453), h2 = fract(sin(n * 78.233 + 1.7) * 24634.6345);
    float z = h1 * 2.0 - 1.0, a = h2 * TAU, r = sqrt(max(0.0, 1.0 - z * z));
    return vec3(r * cos(a), r * sin(a), z);
}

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


    // ---- the strip's centre becomes an origin on the ball; s = 0 there .. 1 at the far end ----
    float t = TIME;
    bool hb = hostBeat();
    float s;
    vec3 o = vec3(0.0, 0.0, 1.0);
    if (mat_origin == 0) s = acos(clamp(dir.z, -1.0, 1.0)) / PI;
    else if (mat_origin == 1) { s = acos(clamp(abs(dir.z), 0.0, 1.0)) / (0.5 * PI); o = vec3(0.0, 0.0, dir.z >= 0.0 ? 1.0 : -1.0); }   // mirrored at the equator
    else if (mat_origin == 2) { s = acos(clamp(-dir.z, -1.0, 1.0)) / PI; o = vec3(0.0, 0.0, -1.0); }
    else {
        if (mat_origin == 3) {                                    // a new spot on every kick (MadMapper: every 2 beats)
            float cnt = hb ? mat_onset_count : floor(t * 1.0);
            float age = hb ? mat_onset_age : fract(t * 1.0);
            o = normalize(mix(dirFromHash(cnt - 1.0), dirFromHash(cnt), smoothstep(0.0, 0.15, age)));
        } else {                                                   // wanders slowly over the ball
            float w = t * mat_wander;
            o = normalize(vec3(sin(w * 1.3) * cos(w * 0.7), cos(w * 1.1), sin(w * 0.9 + 1.0)));
        }
        s = acos(clamp(dot(dir, o), -1.0, 1.0)) / PI;
    }
    // the other dimension: the angle around the origin, 0..1 (Twist turns older rings further,
    // Swirl turns everything with the mids)
    vec3 ref = abs(o.z) < 0.9 ? vec3(0.0, 0.0, 1.0) : vec3(1.0, 0.0, 0.0);
    vec3 e1 = normalize(ref - o * dot(ref, o)), e2 = cross(o, e1);
    float spinM = mat_host_beat ? mat_spin_mid : t * 0.2;
    float phi = fract(atan(dot(dir, e2), dot(dir, e1)) / TAU + 0.5 + mat_twist * s + mat_swirl * spinM * 0.3);

    vec3 rgb;
    if (mat_mode == 0) {
        // Spectrum: the bands from the origin outwards (bass at the origin). As in the paper:
        // red = the spectrum minus its long average (what stands out), green = how fast it changes,
        // blue = the smoothed spectrum
        float x = 0.02 + 0.9 * s;
        float now = fftAt(x);
        float avg = 0.0, slow = 0.0, pk = 0.15;
        for (int k = 0; k < 8; k++) {
            float hk = histAt(x, (float(k) + 0.5) / 8.0);
            avg += hk; pk = max(pk, hk);
            slow += histAt(x, (float(k) + 0.5) / 32.0);          // the last 0.25 s
        }
        avg /= 8.0; slow /= 8.0;
        pk = max(pk, now);
        float r = clamp((now - avg) / pk * 4.0, 0.0, 1.0);
        float g = clamp(abs(now - histAt(x, 0.03)) / pk * 3.0, 0.0, 1.0);
        float b = clamp(slow / pk, 0.0, 1.0) * 0.5;
        rgb = vec3(r, g, b);
    } else if (mat_mode == 1) {
        // Scroll: the newest colour is born at the origin and travels outwards, fading
        // (red = loudest bass band, green = mids, blue = treble, each squared)
        float age = s * mat_length / 2.0;                         // history age (1 = 2 s)
        rgb = vec3(0.0);
        float wsum = 0.0;
        vec3 pkm = peakMax();
        vec3 bg = vec3(0.0);                                      // each colour's background level (2 s average)
        for (int k = 0; k < 8; k++) {
            float a = (float(k) + 0.5) / 8.0;
            bg += vec3(thirdAt(0.0, 0.33, a), thirdAt(0.33, 0.66, a), thirdAt(0.66, 1.0, a));
        }
        bg *= mat_punch / 8.0;
        for (int k = -1; k <= 1; k++) {                           // a little blur along the strip
            float a = clamp(age + float(k) * mat_blur * 0.1, 0.0, 1.0);
            float w = (k == 0) ? 1.0 : 0.5 * step(0.001, mat_blur);
            vec3 c = vec3(thirdAt(0.0, 0.33, a), thirdAt(0.33, 0.66, a), thirdAt(0.66, 1.0, a));
            c = clamp((c - bg) / max(pkm - bg, vec3(0.05)), 0.0, 1.0);    // what rises above the background
            rgb += w * c * sqrt(c); wsum += w;
        }
        rgb /= wsum;
        rgb *= 1.6 * exp(-age * 2.0 * mat_fade);                        // older = dimmer (the paper's 0.98 per frame)
    } else if (mat_mode == 3) {
        // Spectrogram: around = pitch (bass at the front, treble at the back, mirrored), out = time
        float x = 1.0 - abs(phi * 2.0 - 1.0);
        float sec = s * mat_sg_sec;
        float v = histLong(x, sec);
        float avg = 0.0, pk = 0.15;
        for (int k = 0; k < 8; k++) {
            float hk = histLong(x, (float(k) + 0.5) / 8.0 * mat_sg_sec);
            avg += hk; pk = max(pk, hk);
        }
        avg *= mat_punch / 8.0;
        v = clamp((v - avg) / max(pk - avg, 0.05), 0.0, 1.0);    // each pitch against its own background
        v *= exp(-s * mat_fade);
        if (mat_sg_color == 0) {
            vec3 hc = hsv(mat_rot + x * 0.83, mat_sat, 1.0);
            rgb = hc * v * sqrt(v) * 1.4;
        } else if (mat_sg_color == 1) {
            rgb = vec3(clamp(v * 3.0, 0.0, 1.0), clamp(v * 3.0 - 1.0, 0.0, 1.0), clamp(v * 3.0 - 2.0, 0.0, 1.0));   // black, red, yellow, white
        } else {
            vec3 third = vec3(1.0 - step(0.33, x), step(0.33, x) - step(0.66, x), step(0.66, x));
            rgb = third * v * sqrt(v) * 1.4;
        }
    } else if (mat_mode == 4) {
        // Phonograph: one turn per bar, each older bar one groove further out; the same moment of
        // the bar always at the same angle, so a repeating rhythm stands as spokes
        float bpm = mat_host_beat ? mat_bpm : 120.0;
        float p = (mat_host_beat ? mat_beat : mod(t * 2.0, 4.0)) / 4.0;     // where the bar is now, 0..1
        float N = mat_bars;
        float d0 = fract(p - phi);                                 // bars since the hand passed this angle
        float k = floor(s * N - d0 + 0.5);
        float bars = d0 + k;                                       // bars ago at this LED
        float sec = bars * 240.0 / bpm;
        float dg = s * N - bars;                                   // -0.5 .. 0.5 across the groove
        if (k < 0.0 || sec > 8.0) rgb = vec3(0.0);
        else {
            vec3 pkm = vec3(0.45);                                 // the player's auto gain keeps loud near 1
            for (int j = 0; j < 16; j++) pkm = max(pkm, thirdsLong((float(j) + 0.5) * 0.5));
            float pk = max(max(pkm.r, pkm.g), pkm.b);
            // background: the level around this moment (one beat either side), so slow swells
            // vanish and only the hits stand as spokes
            float beatSec = 60.0 / bpm;
            float bgk = mix(mat_punch, 1.0, 0.6) / 4.0;            // stronger than Scroll: only the hits make spokes
            if (mat_sg_color == 2) {
                // bass red, mids green, treble blue
                vec3 bg = vec3(0.0);
                for (int j = 0; j < 4; j++) bg += thirdsLong(sec + (float(j) - 1.5) / 1.5 * beatSec);
                bg *= bgk;
                vec3 c = clamp((thirdsLong(sec) - bg) / max(vec3(pk) - bg, vec3(0.05)), 0.0, 1.0);
                rgb = c * sqrt(c);
            } else {
                // 12 bands, each against its own background: the hue is the pitch of the hit,
                // the brightness how far the strongest band rises
                float hs = 0.0, ws = 0.0, vm = 0.0;
                for (int i = 0; i < 12; i++) {
                    float xi = (float(i) + 0.5) / 12.0;
                    float bi = 0.0;
                    for (int j = 0; j < 4; j++) bi += histLong(xi, sec + (float(j) - 1.5) / 1.5 * beatSec);
                    bi *= bgk;
                    float vi = clamp((histLong(xi, sec) - bi) / max(pk - bi, 0.05), 0.0, 1.0);
                    hs += vi * vi * xi; ws += vi * vi; vm = max(vm, vi);
                }
                float h = hs / max(ws, 1e-4);
                if (mat_sg_color == 0) rgb = hsv(mat_rot + h * 0.83, mat_sat, 1.0) * vm * sqrt(vm);
                else rgb = vec3(clamp(vm * 3.0, 0.0, 1.0), clamp(vm * 3.0 - 1.0, 0.0, 1.0), clamp(vm * 3.0 - 2.0, 0.0, 1.0));
            }
            rgb *= 1.5 * exp(-bars / N * mat_fade);
            rgb *= 1.0 - mat_groove * smoothstep(0.3, 0.5, abs(dg));            // dark lines between the grooves
            rgb *= 1.0 - smoothstep(7.0, 8.0, sec);
            rgb += mat_hand * vec3(exp(-bars * N * 30.0));           // the hand: where the music is now
        }
    } else if (mat_mode == 5) {
        // Drum: a spectrogram on a turning drum. Height = pitch (bass at the bottom), round = time,
        // colour = loudness. The pen writes "now" on one meridian; older sound lies behind it.
        float x = clamp(asin(clamp(dir.z, -1.0, 1.0)) / PI + 0.5, 0.0, 1.0);
        x = clamp((x - 0.06) / 0.88, 0.0, 1.0);                    // the polar caps hold the first / last band
        float lon = fract(atan(dir.y, dir.x) / TAU + 0.5);
        float pen = mat_drum_move == 0 ? fract(t / mat_drum_sec) : 0.0;
        float back = fract(pen - lon);                             // 0 at the pen .. 1 = a full turn ago
        float sec = back * mat_drum_sec;
        float v = histLong(x, sec);
        float avg = 0.0;
        for (int k = 0; k < 8; k++) avg += histLong(x, (float(k) + 0.5) / 8.0 * mat_drum_sec);
        avg *= mat_drum_bg / 8.0;
        float pk = 0.45;                                           // the player's auto gain keeps loud near 1
        for (int k = 0; k < 8; k++) pk = max(pk, histLong(x, (float(k) + 0.5) * 0.25));
        v = clamp((v - avg) / max(pk - avg, 0.05), 0.0, 1.0);
        v *= 1.0 - smoothstep(0.9, 1.0, back);                     // the oldest fades before the pen writes over it
        if (mat_drum_color == 0) rgb = vec3(clamp(v * 3.0, 0.0, 1.0), clamp(v * 3.0 - 1.0, 0.0, 1.0), clamp(v * 3.0 - 2.0, 0.0, 1.0));
        else if (mat_drum_color == 1) rgb = hsv(mat_rot + x * 0.83, mat_sat, 1.0) * v;
        else rgb = vec3(clamp(v * 3.0 - 2.0, 0.0, 1.0), clamp(v * 3.0 - 1.0, 0.0, 1.0), clamp(v * 3.0, 0.0, 1.0));
        float dp = min(back, 1.0 - back) * 60.0;                   // the pen line
        rgb += mat_drum_pen * vec3(0.6, 0.7, 1.0) * exp(-dp * dp);
    } else {
        // Energy: three caps grow from the origin, as large as bass, mids and treble are loud
        vec3 e = vec3(thirdMean(0.0, 0.33), thirdMean(0.33, 0.66), thirdMean(0.66, 1.0));
        e = clamp(e / peakMean(), 0.0, 1.0) * mat_reach;
        float bl = max(mat_blur, 0.01);
        rgb = vec3(1.0 - smoothstep(e.r - bl, e.r + bl, s),
                   1.0 - smoothstep(e.g - bl, e.g + bl, s),
                   1.0 - smoothstep(e.b - bl, e.b + bl, s));
        rgb *= 0.35 + 0.65 * e / max(mat_reach, 0.01);            // louder = brighter too
    }

    // colours: the paper's pure red / green / blue, or rotated to other hues
    rgb = pow(clamp(rgb, 0.0, 1.0), vec3(mat_contrast));
    vec3 col = rgb.r * hsv(mat_rot, mat_sat, 1.0) + rgb.g * hsv(mat_rot + 1.0 / 3.0, mat_sat, 1.0)
             + rgb.b * hsv(mat_rot + 2.0 / 3.0, mat_sat, 1.0);
    col += mat_base * hsv(mat_rot, mat_sat, 1.0);
    col = 1.0 - exp(-col * 1.5 * mat_bright);                       // soft limit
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
