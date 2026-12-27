/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "Blob truchet that wraps the rhombic dodecahedron (12 panels of 10 × 10) (LED matrix atlas, 12 matrix fixtures of 10 × 10). Every panel is cut into a grid of small rhombi; round dots sit on the grid corners and melt into pills and chains over a slow two-colour ground, seamless across all panel edges. Styles Blob, Classic, Outline; morph, swirl and beat pops; bass swell, kick invert. Duo section for two spheres. Use \"Test LED 1-10-100\" to check the matrix order: LED 1 white, LED 2-10 grey, LED 100 red. Auto Cycle steps through 3 styles x 3 grid sizes. One step every \"Cycle Beats\" (1 beat = 0.5 s).",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "LABEL": "Truchet/Style",
            "NAME": "mat_style",
            "TYPE": "long",
            "VALUES": [
                0,
                1,
                2
            ],
            "LABELS": [
                "Blob",
                "Classic",
                "Outline"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Truchet/Auto Cycle",
            "NAME": "mat_cycle",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Truchet/Cycle Beats",
            "NAME": "mat_cycle_beats",
            "TYPE": "float",
            "DEFAULT": 16.0,
            "MIN": 2.0,
            "MAX": 64.0
        },
        {
            "LABEL": "Truchet/Grid",
            "NAME": "mat_grid",
            "TYPE": "long",
            "VALUES": [
                1,
                2,
                3,
                4
            ],
            "LABELS": [
                "1 per Panel",
                "2 x 2",
                "3 x 3",
                "4 x 4"
            ],
            "DEFAULT": 2
        },
        {
            "LABEL": "Truchet/Dot Size",
            "NAME": "mat_size",
            "TYPE": "float",
            "MIN": 0.3,
            "MAX": 1.6,
            "DEFAULT": 1.15
        },
        {
            "LABEL": "Truchet/Density",
            "NAME": "mat_density",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.75
        },
        {
            "LABEL": "Truchet/Region Scale",
            "NAME": "mat_region",
            "TYPE": "float",
            "MIN": 0.4,
            "MAX": 3.0,
            "DEFAULT": 1.3
        },
        {
            "LABEL": "Truchet/Balance",
            "NAME": "mat_balance",
            "TYPE": "float",
            "MIN": -1.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Truchet/Softness",
            "NAME": "mat_soft",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.1
        },
        {
            "LABEL": "Truchet/Edge",
            "NAME": "mat_edge",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.3
        },
        {
            "LABEL": "Truchet/Edge Width",
            "NAME": "mat_edge_width",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.3
        },
        {
            "LABEL": "Truchet/Outline Fill",
            "NAME": "mat_fill",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.2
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
            "LABEL": "Motion/Morph",
            "NAME": "mat_morph",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.7
        },
        {
            "LABEL": "Motion/Swirl",
            "NAME": "mat_swirl",
            "TYPE": "float",
            "MIN": -2.0,
            "MAX": 2.0,
            "DEFAULT": 0.4
        },
        {
            "LABEL": "Motion/Pop",
            "NAME": "mat_pop",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.0
        },
        {
            "LABEL": "Motion/Pop Beats",
            "NAME": "mat_pop_beats",
            "TYPE": "float",
            "MIN": 1.0,
            "MAX": 16.0,
            "DEFAULT": 4.0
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
            "NAME": "mat_onset_age",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 10.0,
            "DEFAULT": 10.0,
            "LABEL": "Beat/Onset Age"
        },
        {
            "LABEL": "Audio/Bass Swell",
            "NAME": "mat_bass_swell",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.7
        },
        {
            "LABEL": "Audio/Kick Invert",
            "NAME": "mat_kick_invert",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.8
        },
        {
            "LABEL": "Audio/Kick Flash",
            "NAME": "mat_kick_flash",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.35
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
                "Tiles",
                "Ice",
                "Acid",
                "Sunset",
                "Mono",
                "Custom A/B"
            ],
            "DEFAULT": 0
        },
        {
            "LABEL": "Color/Color A",
            "NAME": "mat_color",
            "TYPE": "color",
            "DEFAULT": [
                1.0,
                0.42,
                0.04,
                1.0
            ]
        },
        {
            "LABEL": "Color/Color B",
            "NAME": "mat_color2",
            "TYPE": "color",
            "DEFAULT": [
                0.86,
                0.08,
                0.72,
                1.0
            ]
        },
        {
            "LABEL": "Color/Level B",
            "NAME": "mat_level_b",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.2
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
            "DEFAULT": true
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
            "DEFAULT": true
        },
        {
            "LABEL": "Matrix/Snake",
            "NAME": "mat_mx_snake",
            "TYPE": "bool",
            "DEFAULT": true
        },
        {
            "LABEL": "Matrix/Swap Grid X/Y",
            "NAME": "mat_mx_swap",
            "TYPE": "bool",
            "DEFAULT": false
        },
        {
            "LABEL": "Matrix/Test LED 1-10-100",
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
mat3 panelM(int i) {   // columns: start corner S, run direction e1, next column e2 (inradius = 1)
    if (i == 0) return mat3(-0.7071, -0.7071, 0.7071, 0.7071, 0.7071, 0.7071, -0.7071, 0.7071, -0.7071);
    if (i == 1) return mat3(-0.7071, 0.7071, 0.7071, 0.7071, -0.7071, 0.7071, 0.7071, 0.7071, -0.7071);
    if (i == 2) return mat3(0.7071, 0.7071, 0.7071, -0.7071, -0.7071, 0.7071, 0.7071, -0.7071, -0.7071);
    if (i == 3) return mat3(0.7071, -0.7071, 0.7071, -0.7071, 0.7071, 0.7071, -0.7071, -0.7071, -0.7071);
    if (i == 4) return mat3(-0.7071, 0.7071, 0.7071, 0.7071, 0.7071, -0.7071, -0.7071, -0.7071, -0.7071);
    if (i == 5) return mat3(0.7071, 0.7071, 0.7071, 0.7071, -0.7071, -0.7071, -0.7071, 0.7071, -0.7071);
    if (i == 6) return mat3(0.7071, -0.7071, 0.7071, -0.7071, -0.7071, -0.7071, 0.7071, 0.7071, -0.7071);
    if (i == 7) return mat3(-0.7071, -0.7071, 0.7071, -0.7071, 0.7071, -0.7071, 0.7071, -0.7071, -0.7071);
    if (i == 8) return mat3(-0.7071, -0.7071, -0.7071, -0.7071, 0.7071, 0.7071, 0.7071, 0.7071, -0.7071);
    if (i == 9) return mat3(-0.7071, 0.7071, -0.7071, 0.7071, 0.7071, 0.7071, 0.7071, -0.7071, -0.7071);
    if (i == 10) return mat3(0.7071, 0.7071, -0.7071, 0.7071, -0.7071, 0.7071, -0.7071, -0.7071, -0.7071);
    return mat3(0.7071, -0.7071, -0.7071, -0.7071, -0.7071, 0.7071, -0.7071, 0.7071, -0.7071);
}
vec3 faceN(int i) {
    if (i == 0) return vec3(-0.7071, 0.0000, 0.7071);
    if (i == 1) return vec3(0.0000, 0.7071, 0.7071);
    if (i == 2) return vec3(0.7071, 0.0000, 0.7071);
    if (i == 3) return vec3(0.0000, -0.7071, 0.7071);
    if (i == 4) return vec3(-0.7071, 0.7071, 0.0000);
    if (i == 5) return vec3(0.7071, 0.7071, 0.0000);
    if (i == 6) return vec3(0.7071, -0.7071, 0.0000);
    if (i == 7) return vec3(-0.7071, -0.7071, 0.0000);
    if (i == 8) return vec3(-0.7071, 0.0000, -0.7071);
    if (i == 9) return vec3(0.0000, 0.7071, -0.7071);
    if (i == 10) return vec3(0.7071, 0.0000, -0.7071);
    return vec3(0.0000, -0.7071, -0.7071);
}
vec3 spike(int i) {   // the 6 corners where 4 panels meet
    if (i == 0) return vec3(0.0000, 0.0000, 1.0000);
    if (i == 1) return vec3(0.0000, 0.0000, -1.0000);
    if (i == 2) return vec3(0.0000, -1.0000, 0.0000);
    if (i == 3) return vec3(1.0000, 0.0000, 0.0000);
    if (i == 4) return vec3(0.0000, 1.0000, 0.0000);
    return vec3(-1.0000, 0.0000, 0.0000);
}
vec3 zoneAxis(int j) {   // the 4 zone axes
    if (j == 0) return vec3(0.5774, -0.5774, 0.5774);
    if (j == 1) return vec3(0.5774, 0.5774, 0.5774);
    if (j == 2) return vec3(-0.5774, 0.5774, 0.5774);
    return vec3(-0.5774, -0.5774, 0.5774);
}
vec3 triAxis(int i) {   // the 8 corners where 3 panels meet
    if (i == 0) return vec3(0.5774, -0.5774, 0.5774);
    if (i == 1) return vec3(0.5774, 0.5774, 0.5774);
    if (i == 2) return vec3(-0.5774, 0.5774, 0.5774);
    if (i == 3) return vec3(-0.5774, -0.5774, 0.5774);
    if (i == 4) return vec3(0.5774, -0.5774, -0.5774);
    if (i == 5) return vec3(0.5774, 0.5774, -0.5774);
    if (i == 6) return vec3(-0.5774, 0.5774, -0.5774);
    return vec3(-0.5774, -0.5774, -0.5774);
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


// ---------- Blob Truchet ----------
// The 30 rhombus panels are cut into an N x N grid of small rhombi. Every grid corner can carry a
// round dot of colour A or B (a metaball). Same-coloured neighbours melt into pills and chains,
// and a slow, large-scale region field decides which colour is the ground. Corners on a panel
// edge are shared by both panels and get identical values, so the pattern runs seamlessly around
// the whole sphere, like the hexagon tiles of a blob truchet puzzle.
const float RK = 0.82;            // reach of one dot in grid units; below 0.89 so only the cell's own corners count

vec4 panelCorners(int i) {   // global corner numbers of panel i: (0,0) (1,0) (0,1) (1,1)
    if (i == 0) return vec4(0.0000, 1.0000, 2.0000, 3.0000);
    if (i == 1) return vec4(3.0000, 1.0000, 4.0000, 5.0000);
    if (i == 2) return vec4(5.0000, 1.0000, 6.0000, 7.0000);
    if (i == 3) return vec4(7.0000, 1.0000, 8.0000, 0.0000);
    if (i == 4) return vec4(3.0000, 4.0000, 2.0000, 9.0000);
    if (i == 5) return vec4(5.0000, 6.0000, 4.0000, 10.0000);
    if (i == 6) return vec4(7.0000, 8.0000, 6.0000, 11.0000);
    if (i == 7) return vec4(0.0000, 2.0000, 8.0000, 12.0000);
    if (i == 8) return vec4(12.0000, 2.0000, 13.0000, 9.0000);
    if (i == 9) return vec4(9.0000, 4.0000, 13.0000, 10.0000);
    if (i == 10) return vec4(10.0000, 6.0000, 13.0000, 11.0000);
    return vec4(11.0000, 8.0000, 13.0000, 12.0000);
}

// one number per grid corner that is the same in every panel touching it:
// panel corners use the 14 corner numbers, edge points their edge plus the step along it, the rest are private
float vertexId(int pi, vec4 cid, float a, float b, float N) {
    bool ea = a < 0.5 || a > N - 0.5, eb = b < 0.5 || b > N - 0.5;
    if (ea && eb) return b < 0.5 ? (a < 0.5 ? cid.x : cid.y) : (a < 0.5 ? cid.z : cid.w);
    if (ea || eb) {
        float c1, c2, t;
        if (eb) { c1 = b < 0.5 ? cid.x : cid.z; c2 = b < 0.5 ? cid.y : cid.w; t = a; }
        else    { c1 = a < 0.5 ? cid.x : cid.y; c2 = a < 0.5 ? cid.z : cid.w; t = b; }
        if (c1 > c2) { float x = c1; c1 = c2; c2 = x; t = N - t; }
        return 40.0 + c1 * 32.0 + c2 + t * 1024.0;
    }
    return 6000.0 + float(pi) * 30.0 + a * 5.0 + b;
}
float hid(float id, float k) { return fract(sin(id * 0.0731 + k * 1.917) * 43758.5453); }
float kern(float d) { float x = clamp(1.0 - d * d / (RK * RK), 0.0, 1.0); return x * x * x; }
vec3 rotZ(vec3 p, float a) { float c = cos(a), s_ = sin(a); return vec3(c * p.x - s_ * p.y, s_ * p.x + c * p.y, p.z); }

int findPanel(vec3 d) {
    int best = 0; float bd = -2.0;
    for (int i = 0; i < 12; i++) { float x = dot(d, faceN(i)); if (x > bd) { bd = x; best = i; } }
    return best;
}
// position of a direction inside its panel (0..1 along both rhombus edges)
vec2 panelUV(vec3 d, mat3 P) {
    vec3 n = cross(P[1], P[2]);
    vec3 q = d * (dot(P[0], n) / dot(d, n)) - P[0];
    float a11 = dot(P[1], P[1]), a12 = dot(P[1], P[2]), a22 = dot(P[2], P[2]);
    float b1 = dot(q, P[1]), b2 = dot(q, P[2]), det = a11 * a22 - a12 * a12;
    return vec2((b1 * a22 - b2 * a12) / det, (a11 * b2 - a12 * b1) / det);
}
// large-scale ground: > 0 = colour A, < 0 = colour B
float region(vec3 p, float s) {
    vec3 q = rotZ(p, s * mat_swirl * 0.05) * mat_region;
    float t = s * mat_morph * 0.04;
    float n = vnoise(q * 1.3 + vec3(5.2, 1.3, t)) * 0.65 + vnoise(q * 2.7 + vec3(1.7, 9.2, -t * 1.4)) * 0.35;
    return (n - 0.5) * 5.0 + mat_balance;
}
void palette(out vec3 a, out vec3 b) {
    if (mat_palette == 0)      { a = vec3(1.0, 0.42, 0.04); b = vec3(0.86, 0.08, 0.72); }   // tiles: orange / magenta
    else if (mat_palette == 1) { a = vec3(0.1, 0.85, 1.0);  b = vec3(0.06, 0.12, 0.65); }   // ice
    else if (mat_palette == 2) { a = vec3(0.55, 1.0, 0.0);  b = vec3(0.45, 0.0, 0.9); }    // acid
    else if (mat_palette == 3) { a = vec3(1.0, 0.72, 0.08); b = vec3(1.0, 0.04, 0.16); }   // sunset
    else if (mat_palette == 4) { a = vec3(1.0);             b = vec3(0.0); }               // mono
    else                       { a = mat_color.rgb;         b = mat_color2.rgb; }
}

vec4 truchetShade(vec3 dir) {
    float s = TIME * mat_speed * 2.0;                                                 // in beats
    float bass = (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0;
    float kick = smoothstep(mat_thresh, mat_thresh + 0.35, bass);
    if (hostBeat()) kick = mat_onset;              // Droid Player: the detected kick
    vec3 W = duoPoint(dir, s);                                          // world point (shared space, mirror, echo)
    vec3 local = duoShared() ? dir : W;                                 // the grid always sits on this sphere's panels
    vec3 off = W - local;

    int pi = findPanel(local);
    mat3 P = panelM(pi);
    vec2 uv = panelUV(local, P);
    float fN = float((mat_cycle ? 1 + int(mod(floor(cyStep() / 3.0), 3.0)) : mat_grid));
    vec2 g = uv * fN;
    vec2 cell = clamp(floor(g), vec2(0.0), vec2(fN - 1.0));
    vec2 f = g - cell;
    float cs = dot(P[1], P[2]) / (length(P[1]) * length(P[2]));          // rhombus angle
    vec4 cid = panelCorners(pi);

    float ground = clamp(region(W, s) * 6.0, -1.0, 1.0);
    float sumD = 0.0, sumC = 0.0, sumK = 0.0;
    for (int k = 0; k < 4; k++) {
        vec2 c = vec2(mod(float(k), 2.0), floor(float(k) * 0.5));
        vec2 dl = f - c;
        float kk = kern(sqrt(max(dl.x * dl.x + dl.y * dl.y + 2.0 * dl.x * dl.y * cs, 0.0)));
        vec3 vq = normalize(P[0] + P[1] * ((cell.x + c.x) / fN) + P[2] * ((cell.y + c.y) / fN)) + off;
        float vid = vertexId(pi, cid, cell.x + c.x, cell.y + c.y, fN) + (duoShared() && mat_duo_role == 2 ? 50000.0 : 0.0);
        // blob: dot in the opposite colour of the ground below it
        float cv = -clamp(region(vq, s) * 8.0, -1.0, 1.0);
        float pres = smoothstep(0.92 - mat_density, 1.08 - mat_density, hid(vid, 1.0));
        float size = mat_size * mix(0.7, 1.4, hid(vid, 2.0));
        float m = 0.5 + 0.5 * sin(s * 0.3 * (0.6 + 0.8 * hid(vid, 3.0)) + TAU * hid(vid, 4.0));
        size *= mix(1.0, mix(0.3, 1.25, m), clamp(mat_morph, 0.0, 1.0));
        if (mat_pop > 0.0) size *= 1.0 + 0.9 * mat_pop * exp(-6.0 * fract(s / mat_pop_beats + hid(vid, 5.0)));
        size *= 1.0 + 0.9 * mat_bass_swell * bass;
        sumD += cv * 2.0 * pres * size * kk;
        // classic: every corner is A or B, flipping slowly
        float cc = clamp(sin(s * mat_morph * 0.2 * (0.5 + hid(vid, 11.0)) + TAU * hid(vid, 12.0)) * 4.0, -1.0, 1.0);
        sumC += cc * kk; sumK += kk;
    }
    float F;
    if (cyPick(mat_style, 3.0) == 1) {
        float bump = 16.0 * f.x * (1.0 - f.x) * f.y * (1.0 - f.y);        // tie-break inside the cell, 0 on its edges
        F = sumC / max(sumK, 1e-4) + (hid(float(pi) * 30.0 + cell.x * 5.0 + cell.y, 7.0) - 0.5) * 0.7 * bump + mat_balance * 0.4;
    } else {
        F = ground + sumD;
    }

    vec3 ca, cb; palette(ca, cb);
    cb *= mat_level_b;
    float w = 0.02 + 0.3 * mat_soft;
    float t = smoothstep(-w, w, F);
    // the kick swaps the two colours: a ring runs down from the hanging point (from the clock-less kick: everywhere)
    float inv = kick;
    if (hostBeat()) { float ra = (acos(clamp(dir.z, -1.0, 1.0)) - PI * mat_onset_age / 0.5) / 0.42; inv = exp(-ra * ra); }
    t = mix(t, 1.0 - t, mat_kick_invert * inv);
    float ew = 0.03 + 0.2 * mat_edge_width;
    float edge = exp(-(F * F) / (ew * ew));
    vec3 c = mix(cb, ca, t);
    if (cyPick(mat_style, 3.0) == 2) c = mix(cb, ca, t) * edge * 1.3 + mix(cb, ca, t) * mat_fill * 0.25;   // outline
    else c *= 1.0 - mat_edge * edge;                                    // dark seam between the colours
    c *= hitLevel(mat_kick_flash, kick);
    return vec4(c * mat_bright, 1.0);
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
    float mc = min(floor(local.x * 10.0), 9.0), mr = min(floor(local.y * 10.0), 9.0);
    if (mat_mx_flipx) mc = 9.0 - mc;
    if (mat_mx_flipy) mr = 9.0 - mr;
    if (mat_mx_transpose) { float t_ = mc; mc = mr; mr = t_; }
    k = mr * 10.0 + ((mat_mx_snake && mod(mr, 2.0) > 0.5) ? 9.0 - mc : mc);
    float r = floor(k / 10.0), c = mod(k, 10.0);
    float cc = mod(r, 2.0) > 0.5 ? 9.0 - c : c;              // panels are wired column by column in a serpentine
    return vec2((cc + 0.5 + mat_mx_aa_x) / 10.0, (r + 0.5 + mat_mx_aa_y) / 10.0);   // + sub-LED offset (player antialiasing)
}
vec4 matrixTest(float k) {
    if (k < 0.5) return vec4(1.0);                              // LED 1: white
    if (k < 9.5) return vec4(vec3(0.3), 1.0);                   // LED 2-10: grey (first column)
    if (k > 98.5) return vec4(1.0, 0.0, 0.0, 1.0);              // LED 100: red
    return vec4(0.0, 0.0, 0.0, 1.0);
}
vec4 duoPicture(vec2 texCoord) {
    vec2 c = vec2(texCoord.x, mat_flipy ? texCoord.y : 1.0 - texCoord.y) * vec2(4.0, 3.0);
    vec2 cell = clamp(floor(c), vec2(0.0), vec2(3.0, 2.0));
    float k_;
    vec2 uv = matrixToUV(panelFix(c - cell, int(cell.y) * 4 + int(cell.x)), k_);
    if (mat_mx_test) return matrixTest(k_);
    int pi = int(cell.y) * 4 + int(cell.x);
    mat3 P = panelM(pi);
    vec3 dir = normalize(P[0] + P[1] * uv.x + P[2] * uv.y);
    gDuoDir = dir; gDuoLit = !mat_debug;                       // duo modes: the place before any Duo turn
    if (mat_debug) return vec4(dir.z > 0.93 ? vec3(1.0) : vec3(0.15 + 0.6 * fract(float(pi) * 0.618)), 1.0);
    return truchetShade(dir);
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
