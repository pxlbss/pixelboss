/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "Figure: on the rhombic triacontahedron sphere (LED matrix atlas, 30 droidmatrix fixtures). A 3D model inside the ball: a skull, an alien, an astronaut, a torus knot, a spiky star or an elephant. Every LED sends a ray into the ball and shows the surface it meets. The model walks round the ball, twirls and bounces. On a kick the skull drops its jaw, the alien's head swells, the astronaut throws up arms and legs, the knot gets thick and the star shoots out its spikes, and neon outlines run away from it. A new model jumps out on every drop. Three sides of the ball show it, each from its own angle; the skull and the alien have a face on each. In Shared Space the balls show two models that walk as mirror images, and on a drop the one on B leaps to A. More models: tools/make_figure_models.py. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "NAME": "mat_model",
            "LABEL": "Figure/Model",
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
                "Change on Drop",
                "Skull",
                "Alien",
                "Astronaut",
                "Torus Knot",
                "Spiky Star",
                "Elephant"
            ],
            "DEFAULT": 0
        },
        {
            "NAME": "mat_size",
            "LABEL": "Figure/Size",
            "TYPE": "float",
            "MIN": 0.2,
            "MAX": 1.2,
            "DEFAULT": 0.95
        },
        {
            "NAME": "mat_views",
            "LABEL": "Figure/Views",
            "TYPE": "long",
            "VALUES": [
                1,
                2,
                3
            ],
            "LABELS": [
                "One Side",
                "Front & Rear",
                "Three Sides"
            ],
            "DEFAULT": 3
        },
        {
            "NAME": "mat_flat",
            "LABEL": "Figure/True Shape",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.8
        },
        {
            "NAME": "mat_orbit",
            "LABEL": "Figure/Walk Distance",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 0.6,
            "DEFAULT": 0.0
        },
        {
            "NAME": "mat_walk",
            "LABEL": "Figure/Beats Per Lap",
            "TYPE": "float",
            "MIN": 4.0,
            "MAX": 128.0,
            "DEFAULT": 32.0
        },
        {
            "NAME": "mat_turn",
            "LABEL": "Figure/Beats Per Twirl",
            "TYPE": "float",
            "MIN": 2.0,
            "MAX": 64.0,
            "DEFAULT": 16.0
        },
        {
            "NAME": "mat_twirl",
            "LABEL": "Figure/Twirl",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.3
        },
        {
            "NAME": "mat_tumble",
            "LABEL": "Figure/Tumble",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.3
        },
        {
            "NAME": "mat_bounce",
            "LABEL": "Figure/Bounce",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.5,
            "DEFAULT": 0.6
        },
        {
            "NAME": "mat_glow",
            "LABEL": "Look/Eye Glow",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_depth",
            "LABEL": "Look/Depth Shading",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.6
        },
        {
            "NAME": "mat_spec",
            "LABEL": "Look/Shine",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 4.0,
            "DEFAULT": 0.5
        },
        {
            "NAME": "mat_rim",
            "LABEL": "Look/Rim Glow",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.5,
            "DEFAULT": 0.7
        },
        {
            "NAME": "mat_aura",
            "LABEL": "Look/Aura",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 0.7
        },
        {
            "NAME": "mat_spread",
            "LABEL": "Color/Height Spread",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.5,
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
                5,
                6
            ],
            "LABELS": [
                "Journey",
                "Spectrum",
                "Aurora",
                "Ember",
                "Deep Sea",
                "Neon",
                "Opal"
            ],
            "DEFAULT": 0
        },
        {
            "NAME": "mat_hue",
            "LABEL": "Color/Shift",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.0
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
            "NAME": "mat_move",
            "LABEL": "Audio/Kick Move",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_whip",
            "LABEL": "Audio/Kick Whip",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.5,
            "DEFAULT": 0.6
        },
        {
            "NAME": "mat_wave",
            "LABEL": "Audio/Kick Outlines",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.9
        },
        {
            "NAME": "mat_pulse",
            "LABEL": "Audio/Bass Pulse",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 0.3,
            "DEFAULT": 0.08
        },
        {
            "NAME": "mat_build",
            "LABEL": "Audio/Build & Drop",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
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
            "NAME": "mat_snare_age",
            "LABEL": "Beat/Snare Age",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 10.0,
            "DEFAULT": 10.0
        },
        {
            "NAME": "mat_hat_age",
            "LABEL": "Beat/Hat Age",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 10.0,
            "DEFAULT": 10.0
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
            "TARGET": "lubbuf",
            "PERSISTENT": true,
            "FLOAT": true,
            "WIDTH": "32",
            "HEIGHT": "4"
        },
        {}
    ],
    "IMPORTED": {
        "mat_shape": {
            "PATH": "figure_models.png"
        }
    }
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

const float MW = 32.0, MH = 4.0, MY = 0.0;
// ---------- shared by all shaders of tools/make_lubdub.py ----------
// The memory: a persistent target MW x MH; its rows from MY on are kept by memUpdate():
//   row 0, x = 0  ages of the player's kick, snare, hat in the last frame (without a player: slow levels), 1
//          x = 1  seconds since the last kick, kicks so far, seconds since the last snare, snares so far
//          x = 2  seconds since the last hat, hats so far, seconds since the last drop, drops so far
//          x = 3  smoothed bass, mids, treble; 1 = the memory works
//          x = 4  loudness (log): quick, slow, the loudest lately; how big the music is, 0..1
//          x = 5  running phases: all together, bass, mids, treble. They run as fast as the band is loud
//          x = 6  palette before, palette now, seconds since the change; the mood (timbre) 0 dark .. 1 bright
//          x = 7  picture number (steps on drops), seconds since, head of the spectrum history, the kick push
//          x = 8  seconds since the last kick with full bass, the strongest bass lately
//   row 1, x = 0..4 the last kicks, 5..8 the last snares, 9..11 the last hats: age, seed, strength, pitch colour 0..1
//   row 2, 32 bands: quick level, slow average, peak
//   row 3 .. the spectrum history (Kaleidoscope), a ring of HN rows, 32 a second
const float HRATE = 32.0;
vec4 memPx(vec2 p) { return IMG_NORM_PIXEL(lubbuf, (p + 0.5) / vec2(MW, MH)); }
vec4 mem(float x, float row) { return memPx(vec2(x, MY + row)); }
bool hasMem() { return mem(3.0, 0.0).a > 0.5; }

float ang(vec3 a, vec3 c) { return acos(clamp(dot(a, c), -1.0, 1.0)); }
vec3 rotZ(vec3 p, float a) { float c = cos(a), s = sin(a); return vec3(c * p.x - s * p.y, s * p.x + c * p.y, p.z); }
vec3 rotX(vec3 p, float a) { float c = cos(a), s = sin(a); return vec3(p.x, c * p.y - s * p.z, s * p.y + c * p.z); }
vec3 rndDir(float s) {
    float z = h1(s) * 2.0 - 1.0, a = h1(s + 3.7) * TAU;
    return vec3(sqrt(max(1.0 - z * z, 0.0)) * vec2(cos(a), sin(a)), z);
}
void tangents(vec3 n, out vec3 t1, out vec3 t2) {
    t1 = normalize(cross(abs(n.z) < 0.9 ? vec3(0.0, 0.0, 1.0) : vec3(1.0, 0.0, 0.0), n));
    t2 = cross(n, t1);
}
float bell(float x, float w) { return exp(-x * x / (w * w)); }

// ---- keeping the memory (pass 0) ----
float rangeLvl(int k) {                                      // what kick, snare and hat live in
    if (k == 0) return (fftRaw(0.02) + fftRaw(0.05) + fftRaw(0.08)) / 3.0;
    if (k == 1) return (fftRaw(0.29) + fftRaw(0.35) + fftRaw(0.42) + fftRaw(0.48)) / 4.0;
    return (fftRaw(0.76) + fftRaw(0.83) + fftRaw(0.90) + fftRaw(0.96)) / 4.0;
}
bool newHit(int k) {
    vec4 L = mem(0.0, 0.0), K = mem(1.0, 0.0), H = mem(2.0, 0.0);
    if (!hasMem()) return false;
    if (hostBeat()) return k == 0 ? mat_kick_age < L.x - 0.01 : (k == 1 ? mat_snare_age < L.y - 0.01 : mat_hat_age < L.z - 0.01);
    float v = rangeLvl(k);
    if (k == 0) return v - L.x > 0.05 + 0.6 * mat_thresh && K.x > 0.18;
    if (k == 1) return v - L.y > 0.04 + 0.5 * mat_thresh && K.z > 0.18;
    return v - L.z > 0.03 + 0.4 * mat_thresh && H.x > 0.10;
}
// a kick with the full bass under it: the snare rolls and fills of a build-up are not
bool heavyKick() { return newHit(0) && fftRaw(0.016) > 0.72 * max(mem(8.0, 0.0).y, 0.2); }
// a drop: the kick comes back after a breakdown without one, or the music gets much louder at once
bool newDrop() {
    vec4 E = mem(4.0, 0.0);
    if (!hasMem() || mem(2.0, 0.0).z < 8.0) return false;
    return heavyKick() && (mem(8.0, 0.0).x > 3.5 || (E.x - E.y > 1.1 && E.w > 0.45));
}
float loudness() { float s = 0.0; for (int i = 0; i < 16; i++) s += fftRaw((float(i) + 0.5) / 16.0); return s / 16.0; }
float hitColour(int kind) {                                  // where the sound that came with the hit sits, 0 low .. 1 high
    float sw = 0.0, sx = 0.0;
    for (int i = 0; i < 16; i++) {
        float x = (float(i) + 0.5) / 16.0, d = max(fftRaw(x) - mem(floor(x * 32.0), 2.0).y, 0.0);
        sw += d * d; sx += d * d * x;
    }
    float base = kind == 0 ? 0.05 : (kind == 1 ? 0.45 : 0.85);
    return clamp(mix(base, sw > 1e-4 ? sx / sw : base, 0.4), 0.0, 1.0);
}
vec4 memUpdate(float x, float row) {
    float dt = clamp(TIMEDELTA, 0.0, 0.1);
    bool live = hasMem();
    vec4 S = mem(x, row);
    if (row > 2.5) {                                         // the spectrum history: fill the rows the head has passed
        if (x > 31.5) return vec4(0.0);
        float hn = MH - MY - 3.0, h0 = floor(mem(7.0, 0.0).z), h1_ = floor(mem(7.0, 0.0).z + dt * HRATE), back = mod(h1_ - (row - 3.0), hn);
        return back < h1_ - h0 - 0.5 ? vec4(fftRaw((x + 0.5) / 32.0), 0.0, 0.0, 1.0) : S;
    }
    if (row > 1.5) {
        if (x > 31.5) return vec4(0.0);
        float v = fftRaw((x + 0.5) / 32.0);
        return vec4(mix(S.x, v, clamp(dt * (v > S.x ? 40.0 : 9.0), 0.0, 1.0)), mix(S.y, v, clamp(dt / 1.5, 0.0, 1.0)), max(v, S.z * exp(-dt / 12.0)), 1.0);
    }
    if (row > 0.5) {
        if (x > 11.5) return vec4(0.0);
        int k = x < 4.5 ? 0 : (x < 8.5 ? 1 : 2);
        float n0 = k == 0 ? 0.0 : (k == 1 ? 5.0 : 9.0), n = k == 0 ? 5.0 : (k == 1 ? 4.0 : 3.0);
        float c = k == 0 ? mem(1.0, 0.0).y : (k == 1 ? mem(1.0, 0.0).w : mem(2.0, 0.0).y);
        if (newHit(k) && abs(mod(c, n) - (x - n0)) < 0.5)
            return vec4(0.0, mod(c * 7.31 + float(k) * 41.7 + 1.0, 997.0), clamp(0.55 + 0.6 * rangeLvl(k), 0.5, 1.25), hitColour(k));
        return vec4(min(S.x + dt, 60.0), S.yzw);
    }
    vec4 C = mem(1.0, 0.0), D = mem(2.0, 0.0), E = mem(4.0, 0.0);
    if (x < 0.5) {
        if (hostBeat()) return vec4(mat_kick_age, mat_snare_age, mat_hat_age, 1.0);
        vec3 v = vec3(rangeLvl(0), rangeLvl(1), rangeLvl(2));
        vec3 r = vec3(newHit(0) ? 1.0 : 0.0, newHit(1) ? 1.0 : 0.0, newHit(2) ? 1.0 : 0.0);
        vec3 a = vec3(v.x < S.x ? 12.0 : 1.5, v.y < S.y ? 14.0 : 2.0, v.z < S.z ? 20.0 : 3.0);     // floors: fall fast, rise slowly
        return vec4(mix(mix(S.xyz, v, clamp(dt * a, 0.0, 1.0)), v, r), 1.0);
    }
    if (x < 1.5) { bool k = newHit(0), s = newHit(1); return vec4(k ? 0.0 : min(S.x + dt, 60.0), k ? mod(S.y + 1.0, 600.0) : S.y, s ? 0.0 : min(S.z + dt, 60.0), s ? mod(S.w + 1.0, 600.0) : S.w); }
    if (x < 2.5) { bool h = newHit(2), p = newDrop(); return vec4(h ? 0.0 : min(S.x + dt, 60.0), h ? mod(S.y + 1.0, 600.0) : S.y, !live ? 9.0 : (p ? 0.0 : min(S.z + dt, 600.0)), p ? mod(S.w + 1.0, 600.0) : S.w); }
    if (x < 3.5) {
        vec3 v = vec3(rangeLvl(0), rangeLvl(1), rangeLvl(2));
        vec3 a = vec3(v.x > S.x ? 22.0 : 6.0, v.y > S.y ? 22.0 : 6.0, v.z > S.z ? 28.0 : 9.0);
        return vec4(mix(S.xyz, v, clamp(dt * a, 0.0, 1.0)), 1.0);
    }
    if (x < 4.5) {                                           // how big is the music, against the loudest of the last ~1.5 min?
        float l_ = loudness(), lv = 2.0 * log(max(l_, 1e-3));
        if (!live) return vec4(lv, lv, lv + 1.0, 0.3);
        bool on = l_ > 0.03;
        float q = mix(S.x, lv, clamp(dt / 0.4, 0.0, 1.0)), hi = on ? (q > S.z ? q : S.z - (S.z - q) * clamp(dt / 90.0, 0.0, 1.0)) : S.z;
        float t = on ? clamp(1.0 - (hi - q) / 3.0, 0.0, 1.0) : 0.0;
        return vec4(q, newDrop() ? q : mix(S.y, lv, clamp(dt / 6.0, 0.0, 1.0)), hi, mix(S.w, t, clamp(dt / (t > S.w ? 0.3 : 1.5), 0.0, 1.0)));
    }
    if (x < 5.5) {
        vec4 L = mem(3.0, 0.0);
        return mod(S + dt * vec4(0.30 + 1.1 * E.w + 0.5 * L.x + 1.6 * exp(-C.x * 6.0) * step(0.03, L.x), L.xyz), 6283.18531);
    }
    if (x < 6.5) {                                           // the palette moves on with every drop, or on a kick after 40 s
        float sw = 0.0, sx = 0.0;
        for (int i = 0; i < 16; i++) { float q = (float(i) + 0.5) / 16.0, v = fftRaw(q); sw += v; sx += v * q; }
        float m = sw > 0.05 ? clamp((sx / sw - 0.2) / 0.4, 0.0, 1.0) : S.w;
        m = mix(S.w, m, clamp(dt / 3.0, 0.0, 1.0));
        if (!live) return vec4(1.0, 1.0, 60.0, 0.4);
        if (newDrop() || (S.z > 40.0 && newHit(0))) return vec4(S.y, mod(S.y + 1.0, 6.0), 0.0, m);
        return vec4(S.xy, min(S.z + dt, 600.0), m);
    }
    if (x < 7.5) {                                           // the picture number: on drops, or on a kick after 16 s
        bool nx = live && (newDrop() || (S.y > 16.0 && newHit(0)));
        return vec4(nx ? mod(S.x + 1.0, 720.0) : S.x, nx ? 0.0 : min(S.y + dt, 600.0), mod(S.z + dt * HRATE, 32.0 * 3600.0),
                    S.w * exp(-dt / 0.35) + (newHit(0) ? 1.0 : 0.0));
    }
    if (x < 8.5) {
        float v = fftRaw(0.016);                             // the lowest band: only it tells a kick from a snare roll
        return vec4(heavyKick() ? 0.0 : min(S.x + dt, 60.0), max(v, S.y * exp(-dt / 40.0)), 0.0, 1.0);
    }
    return vec4(0.0);
}

// ---- what the picture hears (pass 1) ----
float gBass = 0.0, gMid = 0.0, gTre = 0.0, gE = 0.5, gDrop = 60.0, gKick = 0.0, gMood = 0.4, gPush = 0.0, gLate = 0.0, gMusic = 0.0, gBuild = 0.0;   // gBuild: 0..1 while the kick is away and the music plays on
vec4 gPh = vec4(0.0), gPal = vec4(1.0, 1.0, 60.0, 0.4);
vec2 gPic = vec2(0.0, 60.0);
bool gMem = false;
float beatNow() { return (mat_duo_host_beat >= 0.0 ? mat_duo_host_beat : TIME * 2.0) - duoShift(); }
// hit i of the memory: 0..4 kicks, 5..8 snares, 9..11 hats: age, seed, strength (0 = none), pitch colour
vec4 hit(int i) {
    float x = float(i), m = 1.0;
    if (duoPlay()) {
        if (mat_duo_mode == 5) {                             // Split Frequencies: A gets only the kicks, B the hats, in the kicks' place
            if (mat_duo_role == 1 && x > 4.5) return vec4(0.0);
            if (mat_duo_role == 2) { if (x > 2.5) return vec4(0.0); x += 9.0; }
        } else m = duoHear(mat_duo_role);
    }
    vec4 h;
    if (gMem) h = mem(x, 1.0);
    else {                                                   // no memory: kick on every beat, snare on every second, hats between
        float T = TIME * 2.0, n = floor(T);
        if (x < 4.5) h = vec4((T - n + x) * 0.5, (n - x) * 7.31, 0.9, 0.08);
        else if (x < 8.5) { float s = floor((T - 1.0) / 2.0) - (x - 5.0); h = vec4((T - 1.0 - 2.0 * s) * 0.5, s * 7.31 + 41.7, 0.8, 0.5); }
        else { float s = floor(T - 0.5) - (x - 9.0); h = vec4((T - 0.5 - s) * 0.5, s * 7.31 + 83.4, 0.7, 0.88); }
        h.z *= smoothstep(0.02, 0.2, gBass + gMid + gTre);
    }
    h.x -= gLate;                                            // echo: sphere B gets them later
    if (h.x < 0.0 || h.y <= 0.0) return vec4(0.0);
    h.z *= m;
    return h;
}
void listen() {
    gMem = hasMem();
    gLate = duoShift() * 0.5;
    float hear = 1.0;
    if (gMem) {
        vec4 L = mem(3.0, 0.0), P = mem(7.0, 0.0);
        gBass = L.x; gMid = L.y; gTre = L.z;
        gE = mem(4.0, 0.0).w; gDrop = mem(2.0, 0.0).z; gPh = mem(5.0, 0.0); gPal = mem(6.0, 0.0); gMood = gPal.w;
        gPic = P.xy; gPush = P.w;
    } else {
        gBass = rangeLvl(0); gMid = rangeLvl(1); gTre = rangeLvl(2);
        gPh = vec4(TIME * 0.9, TIME * 0.4, TIME * 0.4, TIME * 0.4);
        float n = floor(TIME / 24.0); gPic = vec2(n, TIME - n * 24.0);
        gPal = vec4(mod(n, 6.0), mod(n + 1.0, 6.0), TIME - n * 24.0, 0.4);
    }
    if (duoPlay()) {
        if (mat_duo_mode == 5) { float q = mat_duo_role == 1 ? gBass : (mat_duo_role == 2 ? gTre : gMid); gBass = q; gMid = q; gTre = q; }
        else { hear = duoHear(mat_duo_role); gBass *= hear; gMid *= hear; gTre *= hear; }
    }
    gKick = 0.0;
    for (int i = 0; i < 5; i++) { vec4 h = hit(i); if (h.z > 0.0) gKick = max(gKick, h.z * exp(-h.x / 0.18)); }
    gMusic = music();
    if (gMem) { float w = mem(8.0, 0.0).x; gBuild = smoothstep(2.0, 14.0, w) * (1.0 - smoothstep(50.0, 59.0, w)) * gMusic; }
}

// ---- colour: rich, loopable palettes. Journey wanders through all of them, one step on every drop ----
vec3 grad4(vec3 a, vec3 b, vec3 c, vec3 d, float t) {
    t = fract(t) * 4.0;
    float k = smoothstep(0.0, 1.0, fract(t));
    return t < 1.0 ? mix(a, b, k) : (t < 2.0 ? mix(b, c, k) : (t < 3.0 ? mix(c, d, k) : mix(d, a, k)));
}
vec3 palN(float n, float t) {
    if (n < 0.5) return hsv(t, 1.0, 1.0);                                                                                                   // Spectrum
    if (n < 1.5) return grad4(vec3(0.0, 1.0, 0.35), vec3(0.0, 0.55, 1.0), vec3(0.55, 0.0, 1.0), vec3(0.0, 0.15, 0.9), t);                   // Aurora
    if (n < 2.5) return grad4(vec3(1.0, 0.03, 0.0), vec3(1.0, 0.42, 0.0), vec3(1.0, 0.0, 0.16), vec3(0.45, 0.0, 0.55), t);                  // Ember
    if (n < 3.5) return grad4(vec3(0.0, 0.08, 1.0), vec3(0.0, 0.75, 0.9), vec3(0.0, 1.0, 0.45), vec3(0.15, 0.0, 0.85), t);                  // Deep Sea
    if (n < 4.5) return grad4(vec3(1.0, 0.0, 0.5), vec3(0.4, 0.0, 1.0), vec3(0.0, 0.8, 1.0), vec3(1.0, 0.3, 0.0), t);                       // Neon
    return grad4(vec3(0.25, 0.75, 1.0), vec3(0.10, 0.15, 1.0), vec3(1.0, 0.35, 0.10), vec3(0.95, 0.10, 0.55), t);                           // Opal
}
vec3 pal(float t) {
    t += mat_hue;
    if (mat_palette > 0) return palN(float(mat_palette) - 1.0, t);
    float k = smoothstep(0.0, 2.5, gPal.z);
    if (k > 0.999) return palN(gPal.y, t);
    vec3 c = mix(palN(gPal.x, t), palN(gPal.y, t), k);       // on the way it stays vivid, not grey
    float hi = max(c.r, max(c.g, c.b)), lo = min(c.r, min(c.g, c.b));
    return (c - 0.8 * lo) * hi / max(hi - 0.8 * lo, 1e-3);
}

// ---------- Figure ----------
// The memory below the usual rows: row 3, x = 0: models shown so far, seconds since the change
const float REACH = 0.5, NAUTO = 5.0;                         // distances in the image go up to REACH; Change on Drop goes through the first NAUTO models
vec4 stateUpdate() {
    vec2 px = floor(gl_FragCoord.xy);
    if (px.y < 2.5) return memUpdate(px.x, px.y);
    if (px.x > 0.5) return vec4(0.0);
    vec4 S = mem(0.0, 3.0);
    if (!hasMem()) return vec4(0.0, 0.0, 0.0, 1.0);
    if (newDrop() || (S.y > 64.0 && heavyKick())) return vec4(mod(S.x + 1.0, 600.0), 0.0, 0.0, 1.0);    // on a drop, or after a minute without one
    return vec4(S.x, min(S.y + clamp(TIMEDELTA, 0.0, 0.1), 600.0), 0.0, 1.0);
}

// the models: 4 x 2 tiles, each 64 slices of 64 x 64. r = at rest, g = what glows, b = on a kick (tools/make_figure_models.py)
vec3 sliceAt(float m, float z, vec2 xy) {
    vec2 c = vec2(mod(z, 8.0), floor(z / 8.0)) * 64.0 + vec2(mod(m, 4.0), floor(m / 4.0)) * 512.0 + clamp(xy, 0.0, 63.0) + 0.5;
    return IMG_NORM_PIXEL(mat_shape, vec2(c.x / 2048.0, 1.0 - c.y / 1024.0)).rgb;
}
vec2 bodyAt(float m, vec3 p, float k) {                      // distance to the surface (below 0 = inside), distance to what glows
    float far = length(p) - 0.97;
    vec3 q = (clamp(p, -0.98, 0.98) * 0.5 + 0.5) * 64.0 - 0.5;
    float z0 = clamp(floor(q.z), 0.0, 63.0);
    vec3 v = mix(sliceAt(m, z0, q.xy), sliceAt(m, min(z0 + 1.0, 63.0), q.xy), clamp(q.z - z0, 0.0, 1.0));
    vec2 d = (0.5 - vec2(mix(v.r, v.b, k), v.g)) * 2.0 * REACH;
    return vec2(max(d.x, far), d.y);
}
mat3 turnZ(float a) { float c = cos(a), s = sin(a); return mat3(c, s, 0.0, -s, c, 0.0, 0.0, 0.0, 1.0); }
mat3 turnX(float a) { float c = cos(a), s = sin(a); return mat3(1.0, 0.0, 0.0, 0.0, c, s, 0.0, -s, c); }
mat3 turnY(float a) { float c = cos(a), s = sin(a); return mat3(c, 0.0, -s, 0.0, 1.0, 0.0, s, 0.0, c); }

vec3 vis(vec3 d) {
    float beats = beatNow(), n = floor(TIME / 32.0), age = TIME - n * 32.0;
    if (gMem) { vec4 S = mem(0.0, 3.0); n = S.x; age = S.y; }
    bool two = duoShared(), second = two && mat_duo_role == 2;
    float m = float(mat_model) - 1.0;
    if (mat_model == 0) m = mod(n + (two ? float(mat_duo_role) - 1.0 : 0.0), NAUTO);     // two balls: what was on B leaps to A on the drop
    else age = 60.0;
    bool face = m < 1.5, spins = m > 2.5 && m < 4.5, floats = m > 1.5 && m < 2.5;

    float whip = 0.0;
    for (int i = 0; i < 5; i++) { vec4 h = hit(i); if (h.z > 0.0) whip += h.z * h.x * exp(-h.x * 5.0) * (mod(floor(h.y / 7.31), 2.0) < 0.5 ? 1.0 : -1.0); }
    float pop = 1.0 - exp(-age * 6.0) * cos(age * 13.0);     // a new model jumps out, too big at first, and spins to rest
    float lap = TAU * beats / mat_walk;
    if (second) lap = 2.0 * radians(mat_duo_angle) + PI - lap;                              // B walks as A's mirror image, so they meet face to face
    vec3 ax = vec3(cos(lap), sin(lap), 0.0);                 // the side of the ball it looks out of
    float third = mat_views > 1 ? TAU / float(mat_views) : 0.0, turned = 0.0;               // each part of the ball looks at it from its own side
    if (mat_views > 1) { turned = third * floor(wrapA(atan(d.y, d.x) - lap) / third + 0.5); ax = vec3(cos(lap + turned), sin(lap + turned), 0.0); }
    float yaw = lap + mat_twirl * TAU * sin(PI * beats / mat_turn) * (face ? 0.22 : (floats ? 0.35 : 0.8)) + mat_whip * whip * (face ? 1.6 : 3.0) + 7.0 * exp(-age * 3.5);
    if (spins) yaw += TAU * beats / (2.0 * mat_turn);
    if (m > 4.5) yaw += PI * 0.5;                            // the elephant shows its flank
    if (face) yaw += turned;                                 // a face looks out of every side
    float loose = mat_tumble * (floats ? 2.2 + 2.0 * gBuild : 1.0);
    float tilt = loose * 0.45 * sin(beats * PI / 8.0) + (spins ? mat_tumble * 0.8 * sin(beats * PI / 11.0) : 0.0), roll = loose * 0.35 * sin(beats * PI / 6.0 + 1.0);
    mat3 R = turnZ(yaw) * turnY(tilt) * turnX(roll);         // model -> world
    float size = mat_size * (1.0 + mat_pulse * gBass) * max(pop, 0.05);
    vec3 at = ax * mat_orbit + vec3(0.0, 0.0, mat_bounce * 0.08 * (floats ? sin(beats * PI / 4.0) : abs(sin(beats * PI)) - 0.5));
    float k = clamp(mat_move * (1.15 * gKick + (m < 0.5 ? 0.45 * gMid : 0.0)), 0.0, 1.0);   // the kick move; the skull also sings with the mids

    // from this LED into the ball: towards the centre (True Shape 0), or straight ahead like a camera on this side (1)
    vec3 rd = normalize(mix(-d, -ax, mat_flat * 0.93)), ro = (d - at) * R / size, rv = rd * R;     // v * R turns the world into the model
    float t = 0.0, near = 9.0;
    bool got = false;
    for (int i = 0; i < 44; i++) {
        float e = bodyAt(m, ro + rv * t, k).x;
        near = min(near, e);
        if (e < 0.012) { got = true; break; }
        t += max(e * 0.8, 0.022);
        if (t * size > 1.9) break;
    }
    float hue = 0.35 * gMood + 0.01 * gPh.x + n * 0.17;
    vec3 col = vec3(0.0);
    if (got) {
        vec3 q = ro + rv * t, h = vec3(0.045, 0.0, 0.0);
        vec3 nq = vec3(bodyAt(m, q + h.xyy, k).x - bodyAt(m, q - h.xyy, k).x, bodyAt(m, q + h.yxy, k).x - bodyAt(m, q - h.yxy, k).x, bodyAt(m, q + h.yyx, k).x - bodyAt(m, q - h.yyx, k).x);
        nq = normalize(nq + 1e-5);
        vec3 nw = R * nq, side = cross(vec3(0.0, 0.0, 1.0), ax);
        float facing = max(dot(nw, -rd), 0.0);
        float open_ = clamp(bodyAt(m, q + nq * 0.16, k).x / 0.16, 0.0, 1.0);                 // hollows stay dark
        float lamp1 = max(dot(nw, normalize(ax * 0.75 + side * 0.7 + vec3(0.0, 0.0, 0.75))), 0.0), lamp2 = max(dot(nw, normalize(ax * 0.15 - side - vec3(0.0, 0.0, 0.25))), 0.0);
        float shade = mix(1.0, open_ * open_, 0.85), depth = clamp(1.0 - mat_depth * 0.55 * max(dot(q, rv) + 0.25, 0.0), 0.15, 1.0);
        float ring = spins ? 0.25 * atan(q.z, q.y) / TAU * 4.0 - 0.12 * beats : 0.0;         // colours run round the knot and the star
        vec3 c1 = pal(hue + mat_spread * q.z * 0.4 + ring), c2 = pal(hue + 0.5 + ring);
        c1 = mix(c1, vec3(1.0, 0.93, 0.85), m < 0.5 ? 0.50 : (floats ? 0.60 : 0.0));           // bone, and a white space suit
        if (m > 0.5 && m < 1.5) c1 = mix(c1, vec3(0.30, 1.0, 0.18), 0.6);                      // little green ones
        col = (c1 * (0.10 + 1.05 * lamp1 * lamp1) + c2 * 0.95 * lamp2) * shade * depth * (0.70 + 0.45 * gE);
        col += vec3(1.0) * mat_spec * pow(max(dot(nw, normalize(normalize(ax * 0.75 + side * 0.7 + vec3(0.0, 0.0, 0.75)) - rd)), 0.0), 22.0) * 0.7;
        col += mat_rim * pal(hue + 0.55) * pow(1.0 - facing, 2.5) * (0.35 + 1.1 * gKick);
        float g = smoothstep(0.03, -0.03, bodyAt(m, q, k).y);                               // eyes, visor, lamps, tips
        vec3 hot = pal(hue + 0.33 + (floats ? 0.35 * nq.z : 0.0) + 0.05 * beats);
        float lit = 0.30 * gMid + 1.0 * gKick + 0.8 * gBuild;
        if (spins) col += mat_glow * g * hot * lit * 1.3 * shade * mix(0.4, 1.0, facing);
        else if (m > 0.5 && !floats) {                       // the alien's eyes are black and glossy, and light up from inside on a kick
            float gloss = pow(max(dot(nw, normalize(ax * 0.8 + side * 0.35 + vec3(0.0, 0.0, 0.6))), 0.0), 14.0);
            col = mix(col, vec3(1.0) * gloss * 0.8 + mat_glow * hot * 1.6 * (gKick + 0.8 * gBuild) * facing, g);
        } else col = mix(col, mat_glow * (hot * 1.6 + 0.4 * gKick) * (0.55 + lit) * mix(0.45, 1.0, facing), g);
    } else {                                                 // round the figure: a glow, and neon outlines that every kick sends out
        float e = max(near, 0.0) * size;
        col += mat_aura * pal(hue + 0.5) * exp(-e / 0.05) * (0.22 + 0.5 * gKick + 0.4 * gBuild);
        float edge = 1.0 - smoothstep(0.26, 0.42, near);
        for (int i = 0; i < 5; i++) {
            vec4 h = hit(i);
            if (h.z <= 0.0 || h.x > 0.8) continue;
            float gap = 1.0;                                 // to the nearest other kick: on a roll the outlines would fill the ball
            for (int j = 0; j < 5; j++) { vec4 o = hit(j); if (j != i && o.z > 0.0) gap = min(gap, abs(o.x - h.x)); }
            h.z *= smoothstep(0.27, 0.35, gap);
            col += mat_wave * h.z * pal(hue + 0.5 + 0.6 * h.x) * bell(e - 0.75 * h.x, 0.055) * exp(-h.x * 2.5) * edge;
        }
    }
    return col;
}

vec4 lubColor(vec3 dir) {
    listen();
    vec3 d = dir;                                            // Shared Space: the true place; Mirror: B is A's mirror image
    if (mat_duo_mode == 1 && mat_duo_role == 2) { vec3 a = duoAxis(); d = dir - 2.0 * dot(dir, a) * a; }
    vec3 col = max(vis(d), 0.0);
    float bt = beatNow(), pulse = exp(-fract(bt * (gBuild > 0.6 ? 2.0 : 1.0)) * 2.5);
    col *= mix(1.0, 0.62 + 0.75 * pulse, clamp(0.8 * gBuild * mat_build, 0.0, 1.0));   // the build-up: the light starts to breathe, then pant
    col *= 1.0 + 1.4 * mat_build * exp(-gDrop * 2.2) * gMusic;                          // the drop
    col *= 1.5 * mat_bright;
    float mx = max(col.r, max(col.g, col.b));                                            // soft limit that keeps the colour: only real white turns white
    return vec4(mix(1.0 - exp(-col), col * (1.0 - exp(-mx)) / max(mx, 1e-4), 0.8), 1.0);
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
    if (PASSINDEX == 0) return stateUpdate();                 // pass 0: the memory
    int pi; vec2 uv;
    atlasLookup(texCoord, pi, uv);
    if (mat_mx_test) { vec2 c_ = vec2(texCoord.x, mat_flipy ? texCoord.y : 1.0 - texCoord.y) * vec2(6.0, 5.0); float kk; matrixToUV(panelFix(c_ - floor(c_), int(floor(c_.y)) * 6 + int(floor(c_.x))), kk); return matrixTest(kk); }
    mat3 P = panelM(pi);
    vec3 dir = normalize(P[0] + P[1] * uv.x + P[2] * uv.y);   // true position of the LED on the body
    gDuoDir = dir; gDuoLit = !mat_debug;                       // duo modes: the place before any Duo turn
    if (mat_debug) return debugPanels(pi, dir);
    float colat = acos(clamp(dir.z, -1.0, 1.0)) / PI;          // 0 = hanging point, 1 = bottom

    return lubColor(dir);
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
