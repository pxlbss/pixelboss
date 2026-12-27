/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "Gooey strands that hang from the hanging point like honey dripping from the ceiling, grow up from the bottom like seaweed under water, or both: shader for the rhombic triacontahedron sphere (LED matrix atlas, 30 droidmatrix fixtures). Works in 3D on the sphere, so there is no seam and no pole distortion. Soft metaball strands with a drop at each tip melt into each other and sway in a liquid: a wave runs from the anchored base to the free tip. Liquid Viscosity goes from water (quick, wavy) to honey (slow, smooth, long stretchy necks), Liquid Wobble sets how much it all wobbles. With Drip Rate the drops stretch, snap off and fall (in Rising they float up) while the strand springs back. The bass swells the goo, kicks push it. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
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
            "NAME": "mat_swell",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.25,
            "DEFAULT": 0.5,
            "LABEL": "Audio/Bass Swell"
        },
        {
            "NAME": "mat_push",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.25,
            "DEFAULT": 0.6,
            "LABEL": "Audio/Kick Push"
        },
        {
            "NAME": "mat_pump",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.15,
            "LABEL": "Audio/Pump"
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
            "LABEL": "Goo/Direction",
            "NAME": "mat_mode",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Hanging (drips from the top)",
                "Rising (grows from the bottom)",
                "Both"
            ],
            "DEFAULT": 0
        },
        {
            "NAME": "mat_count",
            "TYPE": "float",
            "MIN": 3.0,
            "MAX": 24.0,
            "DEFAULT": 8.0,
            "LABEL": "Goo/Strands"
        },
        {
            "NAME": "mat_length",
            "TYPE": "float",
            "MIN": 0.15,
            "MAX": 1.0,
            "DEFAULT": 0.55,
            "LABEL": "Goo/Length"
        },
        {
            "NAME": "mat_thick",
            "TYPE": "float",
            "MIN": 0.3,
            "MAX": 2.0,
            "DEFAULT": 1.0,
            "LABEL": "Goo/Thickness"
        },
        {
            "NAME": "mat_bulb",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0,
            "LABEL": "Goo/Drop Size"
        },
        {
            "NAME": "mat_neck",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.5,
            "LABEL": "Goo/Neck"
        },
        {
            "NAME": "mat_pool",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.35,
            "LABEL": "Goo/Pool"
        },
        {
            "NAME": "mat_drip",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.3,
            "LABEL": "Goo/Drip Rate"
        },
        {
            "NAME": "mat_soft",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.3,
            "LABEL": "Goo/Edge Softness"
        },
        {
            "NAME": "mat_wobble",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0,
            "LABEL": "Liquid/Wobble"
        },
        {
            "NAME": "mat_visc",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.5,
            "LABEL": "Liquid/Viscosity"
        },
        {
            "NAME": "mat_current",
            "TYPE": "float",
            "MIN": -1.0,
            "MAX": 1.0,
            "DEFAULT": 0.2,
            "LABEL": "Liquid/Current"
        },
        {
            "NAME": "mat_turb",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.35,
            "LABEL": "Liquid/Turbulence"
        },
        {
            "NAME": "mat_speed",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 1.0,
            "LABEL": "Motion/Speed"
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
                5
            ],
            "LABELS": [
                "Honey",
                "Slime",
                "Kelp",
                "Lava",
                "Jelly",
                "Custom (Hue)"
            ],
            "DEFAULT": 0
        },
        {
            "NAME": "mat_hue",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.08,
            "LABEL": "Color/Hue"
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
            "NAME": "mat_water",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.3,
            "LABEL": "Color/Water"
        },
        {
            "NAME": "mat_gloss",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.6,
            "LABEL": "Light/Gloss"
        },
        {
            "NAME": "mat_glow",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.6,
            "LABEL": "Light/Inner Glow"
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

// ---------- helpers ----------
vec3 hsv(float h, float s, float v) {
    vec3 p = abs(fract(vec3(h) + vec3(0.0, 2.0 / 3.0, 1.0 / 3.0)) * 6.0 - 3.0);
    return v * mix(vec3(1.0), clamp(p - 1.0, 0.0, 1.0), s);
}
float h1(float n) { return fract(sin(n * 12.9898 + 4.1) * 43758.5453); }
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
float sq(float x) { return x * x; }
float wrapA(float a) { return a - TAU * floor((a + PI) / TAU); }   // angle into -PI .. PI

// ---------- the goo ----------
// Strands hang from the hanging point (Hanging), grow up from the bottom (Rising) or both.
// Each strand is a soft metaball tube with a drop at its tip; neighbouring strands melt together.
// The liquid around them sways the strands like seaweed in a current: a wave runs from the
// anchored base to the free tip. Viscosity sets how fast, how wavy and how stretchy that is.
float gT, gFreq, gK, gAmp, gStretch, gNeck, gThick, gBulb, gRate, gWob, gCur;

// sideways offset (arc length) of a strand at s (0 = base, 1 = tip)
float sway(float s, float fj, float ph) {
    float env = s * s * (1.6 - 0.6 * s);                         // anchored at the base, free at the tip
    float w = gT * gFreq;
    float a = sin(w + ph - gK * s) + 0.45 * sin(1.73 * w + 2.1 * ph - 1.9 * gK * s);
    float n = vnoise(vec3(fj * 3.7, s * 1.6 - w * 0.35, w * 0.21)) * 2.0 - 1.0;   // turbulence
    return gAmp * env * (0.7 * a + 1.6 * mat_turb * n);
}

float gooField(vec3 d) {
    float cT = acos(clamp(d.z, -1.0, 1.0));                      // angle from the hanging point
    float sc = max(sin(cT), 1e-3);
    float th = atan(d.y, d.x);
    float F = 0.0;
    int mode = int(mat_mode);
    float n = floor(mat_count + 0.5);
    float cnt = mode == 2 ? ceil(n * 0.5) : n;
    float maxL = (mode == 2 ? 0.46 : 0.86) * PI;

    // pools: the goo the strands hang from
    for (int k = 0; k < 2; k++) {
        float sg = k == 0 ? 1.0 : -1.0;
        if ((mode == 0 && k == 1) || (mode == 1 && k == 0)) continue;
        float c = sg > 0.0 ? cT : PI - cT;
        float wob = vnoise(vec3(cos(th) * 1.8 + float(k) * 7.0, sin(th) * 1.8, gT * gFreq * 0.3));
        float pr = mat_pool * 0.55 * (0.75 + 0.5 * wob);
        F += exp(-sq(c / max(pr, 1e-3))) * step(0.001, mat_pool);
    }

    for (int j = 0; j < 24; j++) {
        if (float(j) >= n) break;
        float fj = float(j);
        float sg = (mode == 1 || (mode == 2 && mod(fj, 2.0) > 0.5)) ? -1.0 : 1.0;
        float idx = mode == 2 ? floor(fj * 0.5) : fj;
        float hr = h1(fj + 0.37), hr2 = h1(fj * 1.7 + 5.1), hr3 = h1(fj * 2.3 + 9.4);
        float base = (idx + 0.35 * hr + (sg < 0.0 ? 0.5 : 0.0)) / cnt * TAU;
        float ph = hr * TAU;
        float c = sg > 0.0 ? cT : PI - cT;                       // depth from this strand's pole
        float L0 = maxL * mat_length * (0.6 + 0.4 * hr2);

        // drip cycle: stretch, thin neck, snap, the drop falls (rises in Rising), the strand springs back
        float L = L0, neckF = 0.0, bulbF = 1.0, dropC = -1.0, dropV = 0.0;
        if (gRate > 0.0) {
            float p = fract(gT * gRate * (0.7 + 0.6 * hr3) + hr);
            float Ls = L0 * (1.0 + gStretch);
            if (p < 0.85) {
                float g = p / 0.85;
                L = L0 * (1.0 + gStretch * pow(g, 1.6));
                neckF = smoothstep(0.35, 1.0, g);
            } else {
                float q = (p - 0.85) / 0.15;
                L = mix(L0, Ls, exp(-7.0 * q)) + L0 * 0.14 * gWob * exp(-3.5 * q) * sin(q * 22.0 * (1.15 - mat_visc));
                bulbF = 0.3 + 0.7 * smoothstep(0.0, 0.8, q);
                dropC = Ls + (PI + 0.3 - Ls) * q * q * 1.6;          // accelerating fall
                dropV = q;
            }
        } else {
            L = L0 * (1.0 + 0.12 * gStretch * gWob * sin(gT * gFreq * 0.5 + ph));   // breathing
        }
        L = max(L, 0.05);
        float cur = gCur * sg;                                   // the current pushes everything one way round

        // the stem
        float s = c / L;
        if (s < 1.05) {
            float sc1 = clamp(s, 0.0, 1.0);
            float lat = sway(sc1, fj, ph) + cur * sc1 * L;
            float dx = wrapA(th - base) * sc - lat;
            float w = gThick * 0.11 * (1.0 + 0.7 * (1.0 - sc1) * (1.0 - sc1));      // wider, gooey base
            w *= 1.0 - gNeck * (0.4 + 0.6 * neckF) * smoothstep(0.45, 0.88, sc1) * (1.0 - smoothstep(0.9, 1.0, sc1));
            F += exp(-sq(dx / max(w, 0.004))) * (1.0 - smoothstep(0.92, 1.05, s));
        }

        // the drop at the tip: a teardrop that hangs in the direction of gravity
        float latT = sway(1.0, fj, ph) + cur * L;
        float aT = base + latT / max(sin(L), 0.05);
        float jig = 1.0 + 0.18 * gWob * sin(gT * gFreq * 2.3 + ph * 3.0);
        float rb = gBulb * 0.16 * sqrt(gThick) * jig * bulbF;
        float dc = c - L;
        float dxt = wrapA(th - aT) * sc;
        float el = dc < 0.0 ? 1.7 : 1.0 / jig;                 // pulled out towards the neck
        F += 1.1 * exp(-(sq(dc / (rb * el)) + sq(dxt / max(rb * jig, 1e-3))));

        // the drop that broke off
        if (dropC > 0.0) {
            float ad = base + latT / max(sin(min(dropC, PI - 0.05)), 0.05) + cur * 0.3 * dropV;
            float rd = gBulb * 0.14 * sqrt(gThick) * (1.0 - 0.3 * dropV);
            float ddc = c - dropC, ddx = wrapA(th - ad) * sc;
            float stretch = 1.0 + 1.2 * dropV * (1.0 - 0.6 * mat_visc);   // a fast drop stretches into a tail
            float elD = ddc < 0.0 ? stretch * 1.6 : 1.0;
            F += 1.1 * exp(-(sq(ddc / (rd * elD)) + sq(ddx / max(rd, 1e-3)))) * (1.0 - smoothstep(PI - 0.35, PI, dropC));
        }
    }
    return F;
}

void gooPalette(out vec3 edgeC, out vec3 coreC, out vec3 hiC, out vec3 waterC) {
    int p = int(mat_palette);
    if (p == 0)      { edgeC = vec3(0.55, 0.20, 0.00); coreC = vec3(1.00, 0.62, 0.08); hiC = vec3(1.00, 0.95, 0.75); waterC = vec3(0.12, 0.05, 0.00); }   // honey
    else if (p == 1) { edgeC = vec3(0.08, 0.42, 0.00); coreC = vec3(0.55, 1.00, 0.10); hiC = vec3(0.90, 1.00, 0.70); waterC = vec3(0.00, 0.08, 0.04); }   // slime
    else if (p == 2) { edgeC = vec3(0.04, 0.30, 0.10); coreC = vec3(0.45, 0.78, 0.15); hiC = vec3(0.70, 1.00, 0.90); waterC = vec3(0.00, 0.10, 0.20); }   // kelp
    else if (p == 3) { edgeC = vec3(0.50, 0.02, 0.00); coreC = vec3(1.00, 0.45, 0.02); hiC = vec3(1.00, 0.90, 0.50); waterC = vec3(0.10, 0.00, 0.03); }   // lava
    else if (p == 4) { edgeC = vec3(0.35, 0.00, 0.60); coreC = vec3(1.00, 0.25, 0.80); hiC = vec3(0.80, 0.90, 1.00); waterC = vec3(0.00, 0.02, 0.14); }   // jelly
    else {                                                                                                                                                 // custom
        edgeC = hsv(mat_hue, 1.0, 0.5); coreC = hsv(mat_hue + 0.05, 0.85, 1.0); hiC = hsv(mat_hue + 0.1, 0.3, 1.0); waterC = hsv(mat_hue + 0.5, 1.0, 0.12);
    }
    edgeC = mix(vec3(dot(edgeC, vec3(0.33))), edgeC, mat_sat);
    coreC = mix(vec3(dot(coreC, vec3(0.33))), coreC, mat_sat);
    waterC = mix(vec3(dot(waterC, vec3(0.33))), waterC, mat_sat);
}

vec4 gooColor(vec3 dir) {
    vec3 d = duoDir(dir);
    gT = (TIME - 0.5 * duoShift() / max(mat_speed, 0.01)) * mat_speed;
    float t = TIME - 0.5 * duoShift();
    bool hb = hostBeat();
    float bass = (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0;
    float bassK = smoothstep(mat_thresh, mat_thresh + 0.35, bass);
    float onset = hb ? mat_onset : bassK * exp(-fract(t * 2.0) * 6.0);
    float high = (fftAt(0.55) + fftAt(0.70) + fftAt(0.85)) / 3.0;

    // the liquid: 0 = water (quick, wavy, loose), 1 = honey (slow, smooth, stretchy)
    float v = mat_visc;
    gWob = mat_wobble * (1.0 + mat_push * onset);
    gFreq = mix(1.6, 0.22, v);
    gK = mix(3.0, 1.0, v);
    gAmp = gWob * mix(0.30, 0.12, v);
    gStretch = mix(0.25, 0.9, v);
    gNeck = mat_neck * mix(0.55, 1.0, v);
    gThick = mat_thick * (1.0 + 0.6 * mat_swell * smoothstep(0.05, 0.8, bass));
    gBulb = mat_bulb * (1.0 + 0.5 * mat_swell * bass + 0.25 * mat_push * onset);
    gRate = mat_drip * mix(0.22, 0.06, v);
    gCur = mat_current * 0.35;

    float F = gooField(d);
    float e = 0.045;
    vec3 t1 = normalize(cross(abs(d.z) < 0.9 ? vec3(0.0, 0.0, 1.0) : vec3(1.0, 0.0, 0.0), d));
    vec3 t2 = cross(d, t1);
    float Fa = gooField(normalize(d + e * t1));
    float Fb = gooField(normalize(d + e * t2));
    float hS = 0.1;                                              // how domed the goo looks
    vec3 nrm = normalize(d - hS * (min(Fa, 2.0) - min(F, 2.0)) / e * t1 - hS * (min(Fb, 2.0) - min(F, 2.0)) / e * t2);

    vec3 edgeC, coreC, hiC, waterC;
    gooPalette(edgeC, coreC, hiC, waterC);

    float edge = mix(0.03, 0.35, mat_soft);
    float cover = smoothstep(0.5 - edge, 0.5 + edge, F);
    float thick = smoothstep(0.45, 1.4, F);

    float lt = gT * 0.15;
    vec3 L1 = normalize(vec3(cos(lt), sin(lt), 0.7));
    float diff = 0.45 + 0.55 * max(0.0, dot(nrm, L1));
    float spec = pow(max(0.0, dot(nrm, normalize(L1 + d))), mix(6.0, 60.0, mat_gloss)) * mat_gloss * (1.0 + 1.5 * high);
    float rim = pow(clamp(1.0 - dot(nrm, d), 0.0, 1.0), 0.7);

    vec3 goo = mix(edgeC * 1.3, coreC, thick) * diff;
    goo += mat_glow * coreC * thick * 0.6;                       // light shining through the thick parts
    goo += spec * hiC * 1.3;
    goo += rim * edgeC * 0.6;

    // the liquid around: slow caustics drifting with the current, a soft halo round the goo
    vec3 q = d * 2.2 + vec3(gT * 0.12 * gCur * 3.0, 0.0, gT * 0.05);
    float ca = 1.0 - abs(vnoise(q) * 2.0 - 1.0);
    float ca2 = 1.0 - abs(vnoise(q * 1.9 + vec3(4.0, gT * 0.07, 1.0)) * 2.0 - 1.0);
    vec3 bg = waterC * mat_water * (0.6 + 2.5 * pow(ca * ca2, 4.0));
    bg += edgeC * smoothstep(0.08, 0.5, F) * (1.0 - cover) * 0.35;

    vec3 col = mix(bg, goo, cover);
    float env = hb ? mat_onset : bassK;
    col *= mix(1.0, 0.55 + 0.7 * env, mat_pump);
    col += mat_base * coreC;
    col = 1.0 - exp(-col * 1.4 * mat_bright);                   // soft limit
    return vec4(col, 1.0);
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

    return gooColor(dir);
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
