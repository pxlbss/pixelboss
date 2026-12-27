/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "Oil in a dark liquid on the rhombic triacontahedron sphere (LED matrix, 30 droidmatrix fixtures). A real fluid simulation, not noise: the vorticity equation (2D Navier-Stokes) is solved on the surface of the ball, without seam or pole, and the oil is carried along, stretched into threads and pulls itself together again. Viscosity goes from thin like petrol to thick like honey. The beat makes the turbulence: every kick shoots jets into the liquid that roll up into vortices, the bass stirs it, the hi-hats ruffle it. The simulation lives in a persistent state pass (ISF PASSES); hosts without persistent buffers show a simpler oil pattern without real flow. Duo section for two spheres.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "NAME": "mat_visc",
            "LABEL": "Fluid/Viscosity",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.35
        },
        {
            "NAME": "mat_speed",
            "LABEL": "Fluid/Speed",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_stir",
            "LABEL": "Fluid/Stir",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_jet",
            "LABEL": "Fluid/Jet Size",
            "TYPE": "float",
            "MIN": 0.1,
            "MAX": 0.7,
            "DEFAULT": 0.32
        },
        {
            "NAME": "mat_amount",
            "LABEL": "Oil/Amount",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.42
        },
        {
            "NAME": "mat_scale",
            "LABEL": "Oil/Blob Size",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.5
        },
        {
            "NAME": "mat_tension",
            "LABEL": "Oil/Tension",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.5
        },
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
            "NAME": "mat_host_beat",
            "TYPE": "bool",
            "DEFAULT": false,
            "LABEL": "Beat/From Player"
        },
        {
            "NAME": "mat_kick_age",
            "LABEL": "Beat/Kick Age",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 10.0,
            "DEFAULT": 10.0
        },
        {
            "NAME": "mat_turb",
            "LABEL": "Audio/Kick Turbulence",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_bass_stir",
            "LABEL": "Audio/Bass Stir",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_hats",
            "LABEL": "Audio/Hat Ripples",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.6
        },
        {
            "NAME": "mat_kick_light",
            "LABEL": "Audio/Kick Light",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.8
        },
        {
            "NAME": "mat_gloss",
            "LABEL": "Look/Gloss",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.8
        },
        {
            "NAME": "mat_rim",
            "LABEL": "Look/Edge Light",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.6
        },
        {
            "NAME": "mat_deep",
            "LABEL": "Look/Liquid Light",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.35
        },
        {
            "NAME": "mat_palette",
            "LABEL": "Color/Palette",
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
                "Amber",
                "Petrol",
                "Oil Film",
                "Ink",
                "Magma",
                "Tint A/B"
            ],
            "DEFAULT": 0
        },
        {
            "NAME": "mat_hue",
            "LABEL": "Color/Hue",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "NAME": "mat_tint",
            "LABEL": "Color/Tint A",
            "TYPE": "color",
            "DEFAULT": [
                1.0,
                0.55,
                0.08,
                1.0
            ]
        },
        {
            "NAME": "mat_tint2",
            "LABEL": "Color/Tint B",
            "TYPE": "color",
            "DEFAULT": [
                0.0,
                0.12,
                0.35,
                1.0
            ]
        },
        {
            "NAME": "mat_bright",
            "LABEL": "Master/Brightness",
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
    ],
    "PASSES": [
        {
            "TARGET": "oilbuf",
            "PERSISTENT": true,
            "FLOAT": true,
            "WIDTH": "256",
            "HEIGHT": "129"
        },
        {}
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
    if (PASSINDEX == 0) return fftRaw(x);                    // the shared memory hears everything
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

// ---------- the oil ----------
// Smooth 3D value noise with a random gradient, about -1 .. 1
vec3 nGrad(vec3 i) {
    vec3 q = vec3(dot(i, vec3(127.1, 311.7, 74.7)), dot(i, vec3(269.5, 183.3, 246.1)), dot(i, vec3(113.5, 271.9, 124.6)));
    return normalize(fract(sin(q) * 43758.5453) * 2.0 - 1.0 + 1e-4);
}
float gnoise(vec3 x) {
    vec3 i = floor(x);
    vec3 f = fract(x);
    vec3 u = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
    float n000 = dot(nGrad(i + vec3(0, 0, 0)), f - vec3(0, 0, 0));
    float n100 = dot(nGrad(i + vec3(1, 0, 0)), f - vec3(1, 0, 0));
    float n010 = dot(nGrad(i + vec3(0, 1, 0)), f - vec3(0, 1, 0));
    float n110 = dot(nGrad(i + vec3(1, 1, 0)), f - vec3(1, 1, 0));
    float n001 = dot(nGrad(i + vec3(0, 0, 1)), f - vec3(0, 0, 1));
    float n101 = dot(nGrad(i + vec3(1, 0, 1)), f - vec3(1, 0, 1));
    float n011 = dot(nGrad(i + vec3(0, 1, 1)), f - vec3(0, 1, 1));
    float n111 = dot(nGrad(i + vec3(1, 1, 1)), f - vec3(1, 1, 1));
    return 1.6 * mix(mix(mix(n000, n100, u.x), mix(n010, n110, u.x), u.y),
                     mix(mix(n001, n101, u.x), mix(n011, n111, u.x), u.y), u.z);
}

// ---- State (pass 0 writes it, persistent, 256 x 129 float pixels) ----
// Two square maps of the whole sphere side by side (octahedral projection): left sphere A or a single sphere, right sphere B.
//   r = vorticity, g = stream function (the flow runs along its contour lines), b = oil (-1 liquid .. 1 oil), a = light carried by the flow
// Top row, x = 0: r level floor, g kick age of the player in the last frame, b seconds since the last kick, a number of kicks (0 .. 599)
//          x = 1: r smoothed bass, g smoothed highs, a = 1 (the state works);  x = 8, 9: r how much oil there is on A / B
//          x = 2..7: the last six kicks: r age in s, g random seed, b strength, a = 1
const float ON = 128.0;
const float STEP = 0.036;                                    // distance of the neighbours used for slopes (radians)
vec4 oilPx(vec2 p) { return IMG_NORM_PIXEL(oilbuf, (p + 0.5) / vec2(256.0, 129.0)); }
vec4 ctl(float x) { return oilPx(vec2(x, ON)); }
bool hasState() { return ctl(1.0).a > 0.5; }

vec2 octPos(vec3 d) {                                        // direction -> pixel position in the map
    vec2 p = d.xy / (abs(d.x) + abs(d.y) + abs(d.z));
    if (d.z < 0.0) p = (1.0 - abs(p.yx)) * vec2(p.x < 0.0 ? -1.0 : 1.0, p.y < 0.0 ? -1.0 : 1.0);
    return (p * 0.5 + 0.5) * ON - 0.5;
}
vec3 octDir(vec2 px) {
    vec2 p = (px + 0.5) / ON * 2.0 - 1.0;
    float z = 1.0 - abs(p.x) - abs(p.y);
    if (z < 0.0) p = (1.0 - abs(p.yx)) * vec2(p.x < 0.0 ? -1.0 : 1.0, p.y < 0.0 ? -1.0 : 1.0);
    return normalize(vec3(p, z));
}
vec4 cellAt(vec2 i, float tile) {                            // one pixel; over the border the map folds onto itself, so there is no seam
    if (i.x < 0.0) i = vec2(-1.0 - i.x, ON - 1.0 - i.y);
    else if (i.x > ON - 1.0) i = vec2(2.0 * ON - 1.0 - i.x, ON - 1.0 - i.y);
    if (i.y < 0.0) i = vec2(ON - 1.0 - i.x, -1.0 - i.y);
    else if (i.y > ON - 1.0) i = vec2(ON - 1.0 - i.x, 2.0 * ON - 1.0 - i.y);
    return oilPx(vec2(i.x + tile * ON, i.y));
}
vec4 fieldAt(vec3 d, float tile) {                           // bilinear
    vec2 p = octPos(d), i = floor(p + 1e-4), f = clamp(p - i, 0.0, 1.0);
    return mix(mix(cellAt(i, tile), cellAt(i + vec2(1, 0), tile), f.x),
               mix(cellAt(i + vec2(0, 1), tile), cellAt(i + vec2(1, 1), tile), f.x), f.y);
}
vec4 cubicW(float t) {
    return vec4(((-0.5 * t + 1.0) * t - 0.5) * t, (1.5 * t - 2.5) * t * t + 1.0, ((-1.5 * t + 2.0) * t + 0.5) * t, (0.5 * t - 0.5) * t * t);
}
vec4 cubicRow(vec2 i, vec4 w, float tile) {
    return cellAt(i + vec2(-1, 0), tile) * w.x + cellAt(i, tile) * w.y + cellAt(i + vec2(1, 0), tile) * w.z + cellAt(i + vec2(2, 0), tile) * w.w;
}
vec4 fieldSharp(vec3 d, float tile) {                        // bicubic, limited to its neighbours: carries fine threads without blurring them
    vec2 p = octPos(d), i = floor(p + 1e-4), f = clamp(p - i, 0.0, 1.0);
    vec4 wx = cubicW(f.x), wy = cubicW(f.y);
    vec4 s = cubicRow(i + vec2(0, -1), wx, tile) * wy.x + cubicRow(i, wx, tile) * wy.y + cubicRow(i + vec2(0, 1), wx, tile) * wy.z + cubicRow(i + vec2(0, 2), wx, tile) * wy.w;
    vec4 a = cellAt(i, tile), b = cellAt(i + vec2(1, 0), tile), c = cellAt(i + vec2(0, 1), tile), e = cellAt(i + vec2(1, 1), tile);
    return clamp(s, min(min(a, b), min(c, e)), max(max(a, b), max(c, e)));
}
void tangents(vec3 n, out vec3 t1, out vec3 t2) {
    t1 = normalize(cross(abs(n.z) < 0.9 ? vec3(0.0, 0.0, 1.0) : vec3(1.0, 0.0, 0.0), n));
    t2 = cross(n, t1);
}
vec3 rndDir(float s) {
    float z = h1(s) * 2.0 - 1.0, a = h1(s + 3.7) * TAU;
    return vec3(sqrt(max(1.0 - z * z, 0.0)) * vec2(cos(a), sin(a)), z);
}

float bassNow() { return (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0; }
float highNow() { return (fftAt(0.78) + fftAt(0.86) + fftAt(0.94)) / 3.0; }

// where the oil gathers: a slow noise. World point, so in shared space both spheres dip into the same liquid
float oilSource(vec3 p, float t) {
    float k = mix(3.4, 1.1, mat_scale);
    float n = gnoise(p * k + vec3(0.13, -0.09, 0.05) * t) + 0.45 * gnoise(p * k * 2.1 + vec3(4.1, 7.3, 1.9) - vec3(0.07, 0.11, -0.12) * t);
    return clamp(n * 1.8 + (mat_amount - 0.5) * 2.6, -1.0, 1.0);
}

// kicks: from the player's beat detection, otherwise a jump of the bass level
bool newKick() {
    vec4 K = ctl(0.0);
    if (!hasState()) return false;
    if (hostBeat()) return mat_kick_age < K.g - 0.01;
    float L = bassNow();
    return L - K.r > 0.05 + 0.6 * mat_thresh && K.b > 0.16;
}
float oilMean(float tile) {                                  // average over 48 points spread evenly over the sphere
    float m = 0.0;
    for (int i = 0; i < 48; i++) {
        float z = 1.0 - (float(i) + 0.5) / 24.0, a = float(i) * 2.399963;
        m += fieldAt(vec3(sqrt(1.0 - z * z) * vec2(cos(a), sin(a)), z), tile).b;
    }
    return m / 48.0;
}
vec4 controlUpdate(float x) {
    float dt = clamp(TIMEDELTA, 0.0, 0.1);
    vec4 K = ctl(0.0);
    bool kick = newKick();
    if (x < 0.5) {
        float L = bassNow();
        float fl = kick ? L : mix(K.r, L, clamp(dt * (L < K.r ? 12.0 : 1.5), 0.0, 1.0));    // floor: falls fast, rises slowly
        return vec4(fl, mat_kick_age, kick ? 0.0 : min(K.b + dt, 30.0), kick ? mod(K.a + 1.0, 600.0) : K.a);
    }
    if (x < 1.5) {
        vec4 S = ctl(1.0);
        float b = bassNow(), h = highNow();
        return vec4(mix(S.r, b, clamp(dt * (b > S.r ? 18.0 : 5.0), 0.0, 1.0)), mix(S.g, h, clamp(dt * (h > S.g ? 30.0 : 9.0), 0.0, 1.0)), 0.0, 1.0);
    }
    if (x > 9.5) return vec4(0.0);
    if (x > 7.5) return vec4(mix(ctl(x).r, oilMean(x - 8.0), 0.2), 0.0, 0.0, 1.0);
    vec4 E = ctl(x);
    if (kick && abs(mod(K.a, 6.0) - (x - 2.0)) < 0.5) return vec4(0.0, K.a * 7.31 + 1.0, hostBeat() ? 1.0 : clamp(0.5 + bassNow(), 0.5, 1.2), 1.0);
    return E.a < 0.5 ? vec4(0.0) : vec4(min(E.r + dt, 30.0), E.gba);
}

vec4 fluidUpdate(vec2 px) {
    float tile = px.x < ON ? 0.0 : 1.0;
    if (tile > 0.5 && (mat_duo_role == 0 || mat_duo_mode == 1 || mat_duo_mode == 3)) return vec4(0.0);   // sphere B needs its own liquid only sometimes
    vec3 n = octDir(vec2(px.x - tile * ON, px.y));
    float dtr = clamp(TIMEDELTA, 0.0, 0.05), dt = dtr * mat_speed;
    bool shared = mat_duo_role > 0 && mat_duo_mode == 0;
    float side = tile * 2.0 - 1.0;
    vec3 wp = shared ? n + duoAxis() * mat_duo_dist * 0.5 * side : n;
    float visc = mat_visc * mat_visc;

    vec3 t1, t2;
    tangents(n, t1, t2);
    vec4 C = cellAt(vec2(px.x - tile * ON, px.y), tile);
    if (dtr <= 0.0) return C;
    vec4 E = fieldAt(normalize(n + STEP * t1), tile), W = fieldAt(normalize(n - STEP * t1), tile);
    vec4 N = fieldAt(normalize(n + STEP * t2), tile), S = fieldAt(normalize(n - STEP * t2), tile);

    // flow = the stream function's slope turned by 90 degrees: it can never pile up or thin out
    vec3 vel = (t2 * (E.g - W.g) - t1 * (N.g - S.g)) / (2.0 * STEP);
    vel *= min(1.0, 4.0 / max(length(vel), 1e-4));
    vec3 b = normalize(n - vel * dt);                                                       // where this bit of liquid was one frame ago
    vec4 Q = fieldSharp(b, tile);
    vec4 lap = (fieldAt(normalize(b + 0.03 * t1), tile) + fieldAt(normalize(b - 0.03 * t1), tile)
              + fieldAt(normalize(b + 0.03 * t2), tile) + fieldAt(normalize(b - 0.03 * t2), tile) - 4.0 * Q);      // and how its neighbours differed

    float w = Q.r, psi = C.g, oil = Q.b, glow = Q.a;

    // viscosity: neighbours drag each other along, and the whole flow slows down
    float nu = mix(0.0004, 0.009, visc), drag = mix(0.12, 3.2, visc);
    w += min(nu * dt / 0.0009, 0.2) * lap.r;
    // the stream function follows the vorticity (one relaxation step per frame, started from the last frame)
    psi = mix(psi, (E.g + W.g + N.g + S.g - STEP * STEP * w) / (4.0 + 1.5 * STEP * STEP), 0.9);

    // slow stirring that never stops, stronger with the bass
    vec4 A = ctl(1.0);
    float bass = smoothstep(0.08, 0.9, A.r);
    // Duo Modes 4 to 6: each sphere has its own liquid and gets its own share of the music
    float hear = duoPlay() ? duoHear(tile < 0.5 ? 1 : 2) : 1.0;
    bool split = duoPlay() && mat_duo_mode == 5;                                            // A: bass and kicks, B: hi-hats
    float lows = split ? (tile < 0.5 ? 1.2 : 0.1) : hear, highs = split ? (tile < 0.5 ? 0.0 : 4.0) : hear;
    float st = mat_stir * 3.0 * (1.0 - 0.4 * visc) + lows * mat_bass_stir * 3.2 * bass * (1.0 - 0.4 * visc);
    float push = dt * st * 0.09 * gnoise(wp * 1.7 + vec3(0.21, 0.17, -0.19) * TIME * mat_speed + 9.0);
    psi += push;
    w -= push * 25.0;
    // hi-hats: small ripples
    push = dt * highs * mat_hats * smoothstep(0.05, 0.7, A.g) * 0.5 * gnoise(n * 6.0 + floor(TIME * 8.0) * 1.37);
    psi += push;
    w -= push * 400.0;

    // kicks: jets that roll up into pairs of vortices, and a burst of small eddies around them
    float dly = (mat_duo_mode == 2 && tile > 0.5) ? mat_duo_echo * 0.5 : 0.0;                 // echo: sphere B gets the kicks later
    for (int i = 0; i < 6; i++) {
        vec4 K = ctl(2.0 + float(i));
        float a0 = max(K.r - dly, 0.0), a1 = max(K.r + dtr - dly, 0.0);
        if (K.a < 0.5 || a1 <= 0.0 || a0 > 0.6) continue;
        float hit = K.b * (exp(-a0 * 14.0) - exp(-a1 * 14.0));                              // share of the push that falls into this frame
        float seed = K.g;
        if (duoPlay()) { hit *= lows; seed += tile * 31.7; }
        if (shared) {                                                                       // the kicks go back and forth between the spheres
            bool mine = (mod(floor(seed / 7.31 + 0.01), 2.0) < 0.5) == (tile < 0.5);
            hit *= mine ? 1.15 : 0.35;
            seed += tile * 31.7;
        }
        float near = 0.0;
        for (int j = 0; j < 4; j++) {
            float s = seed + float(j) * 13.7;
            vec3 c = rndDir(s);
            if (j == 0 && shared) c = normalize(-duoAxis() * side + 0.5 * rndDir(s));       // the first jet starts where the spheres face each other
            float r = mat_jet * (0.7 + 0.6 * h1(s + 1.1)) * mix(0.85, 1.35, visc);
            vec3 q = n - c;
            float d2 = dot(q, q);
            float g = exp(-d2 / (2.0 * r * r));
            vec3 across = normalize(cross(c, rndDir(s + 5.3)) + 1e-4);
            float x = dot(q, across);
            float amp = mat_turb * 2.3 * hit * mix(1.5, 0.9, visc);
            psi += amp * x * g;
            w += amp * x * g * (d2 / (r * r) - 4.0) / (r * r);
            near = max(near, exp(-d2 / (4.0 * r * r)));
        }
        w += mat_turb * hit * near * 16.0 * (1.0 - 0.8 * visc) * gnoise(n * 4.5 + seed);
        glow += mat_kick_light * hit * near * 1.3;
    }
    // shared space: the sides that face each other are one pool, seen from both spheres. Oil, light and swirls pass through
    if (shared) {
        vec3 ax = duoAxis();
        float door = smoothstep(0.62, 0.95, dot(n, -ax * side));
        if (door > 0.0) {
            vec4 O = fieldAt(n - 2.0 * dot(n, ax) * ax, 1.0 - tile);
            float g = 0.5 * door * (1.0 - exp(-dtr * 9.0));
            oil = mix(oil, O.b, g);
            glow = mix(glow, O.a, g);
            w = mix(w, -O.r, g);                                                             // mirrored: swirls turn the other way
            psi = mix(psi, -O.g, g);
        }
    }
    float slow = exp(-drag * dt);
    w = clamp(w * slow, -80.0, 80.0);
    psi = clamp(psi * slow, -8.0, 8.0);

    // oil and liquid do not mix: Tension pulls threads back into drops with a clean edge; slowly new oil wells up
    float pull = mix(0.3, 4.5, mat_tension) * mix(0.7, 1.5, mat_visc);           // thick oil holds together, thin oil tears into threads
    float more = clamp(1.6 * ((mat_amount * 2.0 - 1.0) * 0.85 - ctl(8.0 + tile).r), -0.9, 0.9);    // keeps the amount of oil where Oil Amount wants it
    oil += dt * (pull * oil + (pull + 0.8) * more) * (1.0 - oil * oil) + min(dt * (1.2 + 1.3 * pull), 0.2) * lap.b;
    oil += (oilSource(wp, TIME * mat_speed) - oil) * (1.0 - exp(-dt * mix(0.4, 0.9, mat_tension)));
    glow = clamp(glow * exp(-dtr * 2.6), 0.0, 2.0);
    vec4 R = vec4(w, psi, clamp(oil, -1.3, 1.3), glow);
    return dot(abs(R), vec4(1.0)) < 200.0 ? R : vec4(0.0);                                   // a broken number must not stay in the memory
}
vec4 stateUpdate() {
    vec2 px = floor(gl_FragCoord.xy);
    return px.y > ON - 0.5 ? controlUpdate(px.x) : fluidUpdate(px);
}

void oilPalette(float k, float film, out vec3 oilC, out vec3 hotC, out vec3 deepC) {     // k: 0 edge .. 1 middle of the oil
    float h = mat_hue;
    if (mat_palette == 0) { oilC = hsv(mix(0.035, 0.095, k) + h, 0.96, mix(0.45, 1.0, k)); hotC = hsv(0.115 + h, 0.62, 1.0); deepC = hsv(0.99 + h, 0.95, 0.10); }            // Amber
    else if (mat_palette == 1) { oilC = hsv(mix(0.60, 0.47, k) + h, 0.92, mix(0.5, 0.9, k)); hotC = hsv(0.13 + h, 0.6, 1.0); deepC = hsv(0.76 + h, 0.95, 0.16); }           // Petrol
    else if (mat_palette == 2) { oilC = hsv(fract(film + h), 0.8, 0.9); hotC = vec3(1.0, 0.95, 0.85); deepC = hsv(0.70 + h, 0.9, 0.07); }                                   // Oil Film
    else if (mat_palette == 3) { oilC = h > 0.001 ? hsv(h, 0.75, mix(0.6, 1.0, k)) : vec3(0.92, 0.95, 1.0) * mix(0.55, 0.9, k); hotC = vec3(1.0); deepC = vec3(0.0); }      // Ink
    else if (mat_palette == 4) { oilC = hsv(mix(0.94, 0.02, k) + h, 0.98, mix(0.4, 1.0, k)); hotC = hsv(0.09 + h, 0.7, 1.0); deepC = hsv(0.80 + h, 0.95, 0.12); }           // Magma
    else { oilC = mat_tint.rgb * mix(0.5, 1.0, k); hotC = mix(mat_tint.rgb, vec3(1.0), 0.6); deepC = mat_tint2.rgb; }                                                       // Tint A/B
}

vec4 oilColor(vec3 dir) {
    vec3 d = dir;
    float tile = 0.0;
    if (mat_duo_role == 2) {
        if (mat_duo_mode == 1) { vec3 a = duoAxis(); d = dir - 2.0 * dot(dir, a) * a; }       // mirror
        else if (mat_duo_mode != 3) tile = 1.0;
    }
    vec3 t1, t2;
    tangents(d, t1, t2);
    float e = 0.05;
    vec4 F, e1, e2, e3, e4;
    vec2 g;                                                                                  // slope of the oil's surface
    if (hasState()) {
        F = fieldAt(d, tile);
        e1 = fieldAt(normalize(d + e * t1), tile); e2 = fieldAt(normalize(d - e * t1), tile);
        e3 = fieldAt(normalize(d + e * t2), tile); e4 = fieldAt(normalize(d - e * t2), tile);
        g = vec2(e1.b - e2.b, e3.b - e4.b);
        if (mat_duo_role == 3 && duoShared()) {                                              // body in the middle: the side to A shows A's near side, the side to B shows B's
            vec3 ax = duoAxis();
            float x = dot(dir, ax), k = smoothstep(-0.3, 0.3, x);
            vec3 m = dir - 2.0 * x * ax;
            F = mix(fieldAt(m, 0.0), fieldAt(m, 1.0), k);
            tangents(m, t1, t2);
            e1 = mix(fieldAt(normalize(m + e * t1), 0.0), fieldAt(normalize(m + e * t1), 1.0), k); e2 = mix(fieldAt(normalize(m - e * t1), 0.0), fieldAt(normalize(m - e * t1), 1.0), k);
            e3 = mix(fieldAt(normalize(m + e * t2), 0.0), fieldAt(normalize(m + e * t2), 1.0), k); e4 = mix(fieldAt(normalize(m - e * t2), 0.0), fieldAt(normalize(m - e * t2), 1.0), k);
            g = vec2(e1.b - e2.b, e3.b - e4.b);
            t1 -= 2.0 * dot(t1, ax) * ax; t2 -= 2.0 * dot(t2, ax) * ax;
        }
        F = 0.4 * F + 0.15 * (e1 + e2 + e3 + e4);                                            // one LED sees a small patch, so fine threads do not flicker
    } else {                                                                                 // no memory (some hosts): bent noise, pushed by the bass
        vec3 p = (duoShared() ? duoCenter(mat_duo_role) : vec3(0.0)) + d;
        float t = TIME * mat_speed, bass = smoothstep(0.08, 0.9, bassNow());
        vec3 bend = (0.45 + 0.35 * bass * mat_turb) * vec3(gnoise(p * 1.9 + 0.2 * t), gnoise(p * 1.9 + 5.0 - 0.17 * t), gnoise(p * 1.9 + 11.0 + 0.13 * t));
        float o = oilSource(p + bend, t);
        F = vec4(0.0, bend.x * 0.5, o, 0.5 * mat_kick_light * bass);
        g = vec2(oilSource(p + bend + e * t1, t) - oilSource(p + bend - e * t1, t), oilSource(p + bend + e * t2, t) - oilSource(p + bend - e * t2, t));
    }
    float in_ = smoothstep(-0.30, 0.35, F.b);                                                // 1 = oil
    float k = smoothstep(-0.1, 1.05, F.b);
    float edge = clamp(length(g) * 0.9, 0.0, 1.0);

    // the drops bulge: a light from above glints on their upper edge
    vec3 nrm = normalize(d - (t1 * g.x + t2 * g.y) * 0.9);
    vec3 L = normalize(vec3(0.35, -0.25, 0.9));
    vec3 V = d;
    float glint = pow(max(dot(nrm, normalize(L + V)), 0.0), 14.0) * smoothstep(0.1, 0.6, edge) * (0.2 + 0.8 * in_);

    vec3 oilC, hotC, deepC;
    oilPalette(k, 0.55 * F.b + 0.35 * F.g + 0.25 * d.z + 0.02 * TIME, oilC, hotC, deepC);
    float shade = 0.62 + 0.38 * dot(nrm, L);                                                 // round body
    vec3 col = deepC * mat_deep * 2.0 * (1.0 - in_) + oilC * in_ * shade;
    col += oilC * mat_rim * 0.8 * edge * in_;
    col += hotC * mat_gloss * glint * 1.3;
    float hot = F.a;                                                                         // light of the kicks, carried along by the flow
    col += mix(oilC, hotC, 0.7 * clamp(hot, 0.0, 1.0) * in_) * hot * (0.22 + 0.78 * in_);
    col = 1.0 - exp(-col * 1.7 * mat_bright);                                                // soft limit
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
    if (PASSINDEX == 0) return stateUpdate();                 // pass 0: one step of the fluid simulation
    int pi; vec2 uv;
    atlasLookup(texCoord, pi, uv);
    if (mat_mx_test) { vec2 c_ = vec2(texCoord.x, mat_flipy ? texCoord.y : 1.0 - texCoord.y) * vec2(6.0, 5.0); float kk; matrixToUV(panelFix(c_ - floor(c_), int(floor(c_.y)) * 6 + int(floor(c_.x))), kk); return matrixTest(kk); }
    mat3 P = panelM(pi);
    vec3 dir = normalize(P[0] + P[1] * uv.x + P[2] * uv.y);   // true position of the LED on the body
    gDuoDir = dir; gDuoLit = !mat_debug;                       // duo modes: the place before any Duo turn
    if (mat_debug) return debugPanels(pi, dir);
    float colat = acos(clamp(dir.z, -1.0, 1.0)) / PI;          // 0 = hanging point, 1 = bottom

    return oilColor(dir);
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
