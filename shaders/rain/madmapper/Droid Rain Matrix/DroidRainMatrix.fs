/*{
    "RESOURCE_TYPE": "Material For MadMapper",
    "DESCRIPTION": "Rain: on the rhombic triacontahedron sphere (LED matrix atlas, 30 droidmatrix fixtures). A thunderstorm. Every drop is real: it lands, clings, swells, breaks loose, winds its way down the ball, swallows the drops it meets, leaves a wet trail and falls into the pool at the bottom, where rings spread. The louder the music the harder it rains. Kicks shake the drops loose and make the pool slosh, snares splash, hi-hats are spray, the bass rumbles in the cloud round the hanging point, and lightning strikes on big kicks. In a breakdown the rain stops in mid-air, trembles and creeps upwards, until the drop slams it all down. In Shared Space both balls stand in one storm: lightning leaps from one to the other, and when the water rises here it falls there. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use \"Test LED 1-8-64\" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.",
    "CREDIT": "Jonathan Bachrach & David Bizer aka Polydisco",
    "ISFVSN": "2",
    "CATEGORIES": [
        "Generator",
        "Audio Reactive"
    ],
    "INPUTS": [
        {
            "NAME": "mat_rainfall",
            "LABEL": "Rain/Amount",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_size",
            "LABEL": "Rain/Drop Size",
            "TYPE": "float",
            "MIN": 0.5,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_fall",
            "LABEL": "Rain/Fall Speed",
            "TYPE": "float",
            "MIN": 0.2,
            "MAX": 3.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_meander",
            "LABEL": "Rain/Meander",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_wind",
            "LABEL": "Rain/Wind",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.5,
            "DEFAULT": 0.3
        },
        {
            "NAME": "mat_dry",
            "LABEL": "Rain/Trail Time",
            "TYPE": "float",
            "MIN": 0.1,
            "MAX": 5.0,
            "DEFAULT": 1.1
        },
        {
            "NAME": "mat_shine",
            "LABEL": "Rain/Drop Shine",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.9
        },
        {
            "NAME": "mat_puddle",
            "LABEL": "Pool/Depth",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_rings",
            "LABEL": "Pool/Rings",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_cloud",
            "LABEL": "Storm/Cloud",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.8
        },
        {
            "NAME": "mat_thunder",
            "LABEL": "Storm/Lightning",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_spread",
            "LABEL": "Color/Spread",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 0.45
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
            "NAME": "mat_shake",
            "LABEL": "Audio/Kick Shake",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.3,
            "DEFAULT": 1.0
        },
        {
            "NAME": "mat_splash",
            "LABEL": "Audio/Snare Splash",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.9
        },
        {
            "NAME": "mat_spray",
            "LABEL": "Audio/Hat Spray",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 2.0,
            "DEFAULT": 0.8
        },
        {
            "NAME": "mat_freeze",
            "LABEL": "Audio/Breakdown Freeze",
            "TYPE": "float",
            "MIN": 0.0,
            "MAX": 1.0,
            "DEFAULT": 1.0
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
            "WIDTH": "192",
            "HEIGHT": "103"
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

const float MW = 192.0, MH = 103.0, MY = 96.0; const float ON = 96.0;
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

// ---- the sphere in the memory: a square octahedral map of ON x ON per ball (tile 0 = A or a single sphere, 1 = B) and layer ----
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
vec4 cellAt(vec2 i, vec2 tile) {                             // one pixel; over the border the map folds onto itself
    if (i.x < 0.0) i = vec2(-1.0 - i.x, ON - 1.0 - i.y);
    else if (i.x > ON - 1.0) i = vec2(2.0 * ON - 1.0 - i.x, ON - 1.0 - i.y);
    if (i.y < 0.0) i = vec2(ON - 1.0 - i.x, -1.0 - i.y);
    else if (i.y > ON - 1.0) i = vec2(ON - 1.0 - i.x, 2.0 * ON - 1.0 - i.y);
    return memPx(i + tile * ON);
}
vec4 fieldAt(vec3 d, vec2 tile) {                            // bilinear
    vec2 p = octPos(d), i = floor(p + 1e-4), f = clamp(p - i, 0.0, 1.0);
    return mix(mix(cellAt(i, tile), cellAt(i + vec2(1, 0), tile), f.x), mix(cellAt(i + vec2(0, 1), tile), cellAt(i + vec2(1, 1), tile), f.x), f.y);
}
vec4 cubicW(float t) {
    return vec4(((-0.5 * t + 1.0) * t - 0.5) * t, (1.5 * t - 2.5) * t * t + 1.0, ((-1.5 * t + 2.0) * t + 0.5) * t, (0.5 * t - 0.5) * t * t);
}
vec4 cubicRow(vec2 i, vec4 w, vec2 tile) {
    return cellAt(i + vec2(-1, 0), tile) * w.x + cellAt(i, tile) * w.y + cellAt(i + vec2(1, 0), tile) * w.z + cellAt(i + vec2(2, 0), tile) * w.w;
}
vec4 fieldSharp(vec3 d, vec2 tile) {                         // bicubic, limited to its neighbours: carries fine threads without blurring them
    vec2 p = octPos(d), i = floor(p + 1e-4), f = clamp(p - i, 0.0, 1.0);
    vec4 wx = cubicW(f.x), wy = cubicW(f.y);
    vec4 s = cubicRow(i + vec2(0, -1), wx, tile) * wy.x + cubicRow(i, wx, tile) * wy.y + cubicRow(i + vec2(0, 1), wx, tile) * wy.z + cubicRow(i + vec2(0, 2), wx, tile) * wy.w;
    vec4 a = cellAt(i, tile), b = cellAt(i + vec2(1, 0), tile), c = cellAt(i + vec2(0, 1), tile), e = cellAt(i + vec2(1, 1), tile);
    return clamp(s, min(min(a, b), min(c, e)), max(max(a, b), max(c, e)));
}
// is this hit (or, without a delay, this drop) new in this frame? Its age starts at 0 in the memory
bool fresh(float age, float tile, float dt) { return age >= 0.0 && age < (mat_duo_mode == 2 && tile > 0.5 && mat_duo_role > 0 ? dt : 0.001); }
bool twoMaps() { return mat_duo_role > 0 && mat_duo_mode != 1 && mat_duo_mode != 3; }      // B needs its own map only sometimes
float myTile() { return mat_duo_role == 2 && twoMaps() ? 1.0 : 0.0; }
bool twoShared() { return mat_duo_role > 0 && mat_duo_mode == 0; }
// a hit as ball "tile" gets it, in the state pass: age before and after this frame, seed, strength
vec4 hitFor(int i, float tile) {
    vec4 h = mem(float(i), 1.0);
    float late = mat_duo_mode == 2 && tile > 0.5 ? mat_duo_echo * 0.5 : 0.0, m = 1.0;
    if (h.y <= 0.0) return vec4(0.0);
    if (mat_duo_role > 0 && mat_duo_mode > 3) {
        if (mat_duo_mode == 5) m = tile < 0.5 ? (i < 5 ? 1.0 : 0.0) : (i > 8 ? 1.3 : 0.0);
        else m = duoHear(tile < 0.5 ? 1 : 2);
        h.y += tile * 31.7;
    } else if (twoShared()) {                                // shared space: the hits go back and forth between the balls
        bool mine = (mod(floor(h.y / 7.31), 2.0) < 0.5) == (tile < 0.5);
        m = mine ? 1.15 : 0.6;
        h.y += tile * 31.7;
    }
    return vec4(h.x - late, h.y, h.z * m, h.w);
}

// ---------- Rain ----------
// The memory below the usual rows, for ball t (0 = A or a single one, 1 = B):
//   row 3 + 2t  x = 0..47: the drops: place (unit vector), mass (0 = gone)
//               x = 48: the pool: how far up it reaches (radians from the bottom), its slosh and the speed of that, gravity
//   row 4 + 2t  x = 0..47: speed (0 = it clings), colour, its own random number, seconds since it landed on the ball / in the pool
// and the map of the sphere: r = how wet, g = colour of the water
const float ND = 48.0;
vec4 dropA(float i, float t) { return mem(i, 3.0 + 2.0 * t); }
vec4 dropB(float i, float t) { return mem(i, 4.0 + 2.0 * t); }
vec3 downAt(vec3 p) { vec3 v = p * p.z - vec3(0.0, 0.0, 1.0); float l = length(v); return l > 0.02 ? v / l : vec3(1.0, 0.0, 0.0); }
// the kick stays away and the music plays on: a breakdown, 0..1
float hush() {
    float w = mem(8.0, 0.0).x;
    return smoothstep(2.4, 4.5, w) * (1.0 - smoothstep(50.0, 59.0, w)) * step(0.5, mem(1.0, 0.0).y) * step(0.03, loudness());
}
float poolLine(vec3 d, vec4 W, float t) {                    // how far up the water stands on this side of the ball: it leans and has waves
    float a = atan(d.y, d.x);
    float lean = duoShared() ? dot(d, duoAxis()) : cos(a - 0.21 * gPh.x);
    return W.x + 0.55 * W.y * lean * min(W.x * 2.0, 1.0) + 0.045 * W.x * (sin(3.0 * a + 1.7 * t) + sin(5.0 * a - 2.3 * t));
}
vec4 poolUpdate(float tile, float dt) {
    vec4 W = dropA(ND, tile), E = mem(4.0, 0.0), D = mem(2.0, 0.0);
    float hu = hush() * mat_freeze, side = tile * 2.0 - 1.0;
    float want = mat_puddle * (0.42 + 0.50 * E.w) * mix(1.0, 0.55, hu);
    if (twoShared()) want *= 1.0 + 0.45 * side * sin(gPh.x * 0.35);                      // one body of water: when it rises here it falls there
    float level = mix(W.x, want, clamp(dt * 0.7, 0.0, 1.0)), y = W.y, v = W.z;
    for (int i = 0; i < 5; i++) {
        vec4 h = hitFor(i, tile);
        if (h.z > 0.05 && fresh(h.x, tile, dt)) v += 1.9 * h.z * (mod(floor(h.y / 7.31), 2.0) < 0.5 ? 1.0 : -1.0);          // kicks push it to and fro
    }
    v += (-26.0 * y - 2.2 * v) * dt;
    y += v * dt;
    float g = mix(1.0, -0.07, hu) + (D.w > 0.5 ? 1.3 * exp(-D.z * 1.1) : 0.0);          // a breakdown stops the rain in the air, the drop slams it down
    return vec4(clamp(level, 0.0, 2.0), clamp(y, -1.0, 1.0), clamp(v, -9.0, 9.0), g);
}
vec4 dropUpdate(float i, float row) {
    float t = floor(row / 2.0), dt = clamp(TIMEDELTA, 0.0, 0.05);
    bool first = mod(row, 2.0) < 0.5;
    if (i > ND + 0.5 || (t > 0.5 && !twoMaps())) return vec4(0.0);
    gPh = mem(5.0, 0.0);
    if (i > ND - 0.5) return first ? poolUpdate(t, dt) : vec4(0.0);
    vec4 A = dropA(i, t), B = dropB(i, t), E = mem(4.0, 0.0), W = dropA(ND, t);
    vec3 p = A.xyz;
    float m = A.w, s = B.x, hue = B.y, sd = B.z, age = min(B.w + dt, 60.0);
    float tick = mod(TIME * 61.7, 977.0), r = h1(i * 1.71 + tick + 37.0 * t), hu = hush() * mat_freeze;
    float kick = 0.0;
    for (int k = 0; k < 5; k++) { vec4 h = hitFor(k, t); if (h.z > 0.05 && fresh(h.x, t, dt)) kick = max(kick, h.z); }
    if (!hasMem()) return vec4(0.0);
    if (m <= 0.0) {                                          // a free place: sooner or later a new drop comes down here
        float hear = mat_duo_role > 0 && mat_duo_mode > 3 ? (mat_duo_mode == 5 ? 1.0 : duoHear(t < 0.5 ? 1 : 2)) : 1.0;
        float rate = mat_rainfall * (0.14 + 2.6 * E.w * E.w * hear + 1.0 * hu);
        if (age < 0.6 || r > 1.0 - exp(-rate * dt) + 0.30 * kick * mat_rainfall) return first ? vec4(p, 0.0) : vec4(0.0, hue, sd, age);
        float a = TAU * h1(r * 91.0 + i), z = sqrt(1.0 - 0.97 * h1(r * 57.0 + 2.0 * i)), q = h1(r * 33.0 + 5.0 * i);
        p = vec3(sqrt(1.0 - z * z) * vec2(cos(a), sin(a)), z);                           // it comes from straight above
        m = 0.16 + 0.60 * q * q; s = 0.0; sd = h1(r * 17.0 + 3.0 * i); hue = sd; age = 0.0;
        return first ? vec4(p, m) : vec4(s, hue, sd, age);
    }
    float hold = 0.5 + 2.6 * sd;                             // how long it clings, if no kick shakes it loose
    if (s == 0.0 && (m > 0.62 || age > hold || (kick > 0.0 && age > 0.05 && r < 0.75 * mat_shake))) s = 0.2;
    vec3 dn = downAt(p), sideways = cross(p, dn);
    float slope = max(sqrt(max(1.0 - p.z * p.z, 0.0)), 0.28);
    if (s != 0.0) {
        float grip = vnoise(p * 4.3 + sd * 19.0);            // it sticks here and slips there
        float vt = mat_fall * (0.40 + 2.6 * m) * (0.25 + 1.35 * smoothstep(0.25, 0.7, grip)) * slope * W.w;
        s = mix(s, vt, 1.0 - exp(-dt * (abs(W.w) < 0.6 ? 5.0 : 3.2)));
        if (abs(s) < 1e-4) s = 1e-4;
        s += 1.3 * kick * mat_shake * mat_fall * max(W.w, 0.0) * slope;      // every kick gives the running drops a shove
        float wind = mat_wind * (0.7 * sin(0.23 * gPh.x) + 0.5 * sin(0.61 * gPh.x + 2.0));
        float bend = mat_meander * 2.6 * (vnoise(p * 3.4 + vec3(sd * 7.0, 3.0, sd * 13.0)) - 0.5) + wind;
        p = normalize(p + (dn * cos(bend) + sideways * sin(bend)) * s * dt);
        float wet = fieldAt(p, vec2(t, 0.0)).r;
        m += abs(s) * dt * (0.10 * wet - 0.13);              // it leaves water behind, and drinks what others left
    }
    m += dt * (0.10 * hu + (s == 0.0 ? 0.06 * E.w : 0.0));
    float rad = 0.055 + 0.055 * m;
    for (int j = 0; j < 48; j++) {                           // two that touch become one
        float fj = float(j);
        if (abs(fj - i) < 0.5) continue;
        vec4 O = dropA(fj, t);
        if (O.w <= 0.0 || length(O.xyz - A.xyz) > rad + 0.05 * O.w) continue;
        if (O.w > A.w || (O.w == A.w && fj < i)) return first ? vec4(p, 0.0) : vec4(0.0, hue, sd, 10.0);
        m += 0.5 * O.w;
        if (s == 0.0) s = 0.2;
    }
    float up = acos(clamp(-p.z, -1.0, 1.0));
    if (up < W.x * 0.9) return first ? vec4(p, 0.0) : vec4(0.0, hue, sd, 0.0);           // into the pool: rings start here
    if (m < 0.05) return first ? vec4(p, 0.0) : vec4(0.0, hue, sd, 10.0);
    return first ? vec4(p, min(m, 1.3)) : vec4(s, hue, sd, age);
}
vec4 stateUpdate() {
    vec2 px = floor(gl_FragCoord.xy);
    if (px.y > MY + 2.5) return dropUpdate(px.x, px.y - MY - 3.0);
    if (px.y > MY - 0.5) return memUpdate(px.x, px.y - MY);
    vec2 tl = floor(px / ON);
    if (tl.x > 1.5 || tl.y > 0.5 || (tl.x > 0.5 && !twoMaps()) || !hasMem()) return vec4(0.0);
    float dt = clamp(TIMEDELTA, 0.0, 0.05);
    vec3 n = octDir(px - tl * ON);
    float g = clamp(dropA(ND, tl.x).w, -0.2, 1.5);
    vec4 C = memPx(px), Q = fieldSharp(normalize(n - downAt(n) * dt * g * (0.05 + 0.55 * C.r)), tl);        // the film creeps down too, the more the wetter
    float wet = Q.r * exp(-dt / max(mat_dry, 0.05)), hue = Q.g;
    for (int i = 0; i < 48; i++) {
        vec4 A = dropA(float(i), tl.x);
        if (A.w <= 0.0 || dot(A.xyz, n) < 0.93) continue;
        vec4 B = dropB(float(i), tl.x);
        if (B.x == 0.0) continue;
        float w = bell(length(n - A.xyz), (0.045 + 0.05 * sqrt(A.w)) * mat_size), v = min(0.40 + 0.6 * A.w, 1.0) * w;
        if (v > wet) { hue = mix(hue, B.y, clamp(2.0 * w, 0.0, 1.0)); wet = v; }
    }
    return vec4(clamp(wet, 0.0, 1.0), hue, 0.0, 1.0);
}

// ---- lightning: a jagged way down from the cloud, with branches ----
float jag(float x, float s) { float i = floor(x), k = fract(x); return mix(h1(i * 3.1 + s), h1(i * 3.1 + 3.1 + s), k) - 0.5; }
float boltAt(vec3 d, float s, float lon0, float reach) {
    float th = ang(d, vec3(0.0, 0.0, 1.0)), a = atan(d.y, d.x), sn = max(sin(th), 0.12), li = 0.0;
    for (int b = 0; b < 4; b++) {
        float fb = float(b), from_ = b == 0 ? 0.0 : 0.35 + 0.5 * h1(s + 7.0 * fb), to = b == 0 ? reach : min(from_ + 0.45 + 0.7 * h1(s + 5.0 * fb), reach);
        if (th < from_ || th > to + 0.1) continue;
        float zig = 0.62 * jag(th * 3.4, s) + 0.26 * jag(th * 9.0, s + 50.0), root = 0.62 * jag(from_ * 3.4, s) + 0.26 * jag(from_ * 9.0, s + 50.0);
        float off = b == 0 ? zig : root + (h1(s + fb) < 0.5 ? -1.0 : 1.0) * (th - from_) * (0.7 + 0.5 * h1(s + 3.0 * fb)) + 0.5 * jag(th * 7.0, s + 9.0 * fb) - 0.5 * jag(from_ * 7.0, s + 9.0 * fb);
        float x = abs(wrapA(a - lon0 - off * smoothstep(0.0, 0.4, th))) * sn, k = b == 0 ? 1.0 : 0.6 * (1.0 - (th - from_) / max(to - from_, 0.1) * 0.7);
        li += k * (bell(x, 0.060) * 1.7 + 0.14 * exp(-x * 9.0)) * (1.0 - smoothstep(to - 0.05, to + 0.1, th));
    }
    return li;
}

vec3 vis(vec3 d) {
    float tile = myTile(), t = gPh.x, th = ang(d, vec3(0.0, 0.0, 1.0)), up = PI - th;
    vec3 col = vec3(0.0), white = vec3(0.85, 0.93, 1.0);
    vec4 W = gMem ? dropA(ND, tile) : vec4(0.4, 0.0, 0.0, 1.0);
    float line = poolLine(d, W, t), under = smoothstep(-0.05, 0.05, line - up), dry = 1.0 - under;
    float base = 0.30 * gMood + 0.012 * t;

    // the thunder: on every fourth big kick, and always when the music drops
    float flash = 0.0, bolt = 0.0;
    vec3 near = duoAxis() * (mat_duo_role == 2 ? -1.0 : 1.0);
    bool pair = duoShared() && mat_duo_role < 3;
    for (int i = 0; i < 5; i++) {
        vec4 h = hit(i);
        if (h.z <= 0.0 || h.x > 0.75) continue;
        float n = mod(floor(h.y / 7.31), 4.0);
        bool big = gDrop < 0.8 && abs(h.x - gDrop) < 0.06;
        if (!(big || (n < 0.5 && gE > 0.45 && gBuild < 0.02)) || mat_thunder <= 0.0) continue;
        float e = (exp(-h.x * 13.0) + 0.75 * exp(-sq((h.x - 0.17) / 0.045)) + 0.30 * exp(-h.x * 5.0)) * h.z * (big ? 1.5 : 1.0);
        float lon = pair ? atan(near.y, near.x) : TAU * h1(h.y + 1.0);
        flash += e;
        bolt += e * boltAt(d, h.y, lon, pair ? 1.65 : PI - W.x);
        if (!pair) bolt += e * boltAt(d, h.y + 11.0, lon + 2.4, 1.2 + 0.9 * h1(h.y));
        else bolt += e * (bell(ang(d, near), 0.13) * 1.6 + 0.12 * bell(ang(d, near), 0.4));      // it leaps over to the other ball
    }
    flash = min(flash, 1.3) * mat_thunder; bolt = min(bolt, 2.5) * mat_thunder;

    // the cloud round the hanging point rumbles with the bass
    float cl = vnoise(d * 3.1 + vec3(0.13, 0.09, 0.05) * t) * 0.65 + vnoise(d * 6.5 - vec3(0.1, 0.17, 0.0) * t) * 0.35;
    float cloud = smoothstep(1.15, 0.1, th + 0.9 * (cl - 0.5)) * smoothstep(0.22, 0.75, cl + 0.12);
    col += cloud * mat_cloud * (pal(base + 0.55 + 0.25 * cl) * (0.10 + 0.75 * gBass * gBass + 0.35 * gBuild) + white * flash * 0.30);

    // wet trails: light that runs down in them
    if (gMem) {
        vec4 F = fieldAt(d, vec2(tile, 0.0));
        float run = 0.55 + 0.9 * pow(vnoise(vec3(d.xy * 5.0, th * 4.0 - 1.6 * t)), 2.0);
        vec3 c = pal(base + mat_spread * (F.g - 0.5));
        float wet = pow(F.r, 1.25);
        col += dry * wet * (c * run * (0.85 + 0.6 * gE) + white * flash * 0.35);
        for (int i = 0; i < 48; i++) {
            vec4 A = dropA(float(i), tile);
            vec4 B = dropB(float(i), tile);
            if (A.w > 0.0) {
                if (dot(A.xyz, d) < 0.72) continue;
                vec3 o = d - A.xyz, dn = downAt(A.xyz);
                float y = dot(o, dn), x = length(o - dn * y), r0 = (0.058 + 0.062 * sqrt(A.w)) * mat_size, sp = abs(B.x);
                float len = y * sign(B.x + 1e-6) < 0.0 ? 1.0 + 1.1 * min(sp, 2.5) : 1.0;             // stretched behind, round in front
                float shiver = B.x == 0.0 || W.w < 0.3 ? 1.0 + 0.16 * sin(17.0 * TIME + 40.0 * B.z) * (0.4 + gMid) : 1.0;
                float q = sq(x / (r0 * shiver)) + sq(y / (r0 * len)), body = exp(-q), core = exp(-q * 4.5);
                vec3 dc = pal(base + mat_spread * (B.y - 0.5));
                col += dry * (dc * body * (0.65 + 0.8 * min(sp, 1.5) + 0.5 * gKick + 0.8 * (1.0 - clamp(W.w, 0.0, 1.0))) + white * core * mat_shine * (0.35 + 0.35 * sp + 1.6 * flash));
                if (B.w < 0.35) {                                                                 // where it hits the ball: a small crown
                    float u = (length(o) - 1.0 * B.w) / 0.06;
                    col += dry * (0.6 * dc + 0.25 * white) * exp(-u * u) * exp(-B.w * 9.0) * (0.5 + gE);
                }
            } else if (B.w < 1.6 && under > 0.0) {                                              // rings in the pool where one fell in
                float e = length(d - A.xyz), u = (e - 0.75 * B.w) / 0.075;
                col += under * (pal(base + 0.5) + 0.5 * white) * exp(-u * u) * exp(-B.w * 2.6) * 0.75 * mat_rings;
                col += under * white * bell(e, 0.10) * exp(-B.w * 12.0) * 0.8 * mat_rings;
            }
        }
    } else {                                                 // no memory (some hosts): simple streams
        float a = atan(d.y, d.x) / TAU * 18.0, ci = floor(a), x = fract(a) - 0.5 - 0.25 * sin(th * 5.0 + ci * 1.7);
        float y = fract(th * 0.45 - TIME * (0.22 + 0.25 * h1(ci)) + h1(ci + 9.0));
        col += dry * pal(base + mat_spread * (h1(ci + 4.0) - 0.5)) * bell(x, 0.24) * (exp(-(1.0 - y) * 5.0) + bell(y - 0.97, 0.04)) * (0.4 + gBass);
    }

    // snares: a splash with a crown of droplets. Hats: glints of spray
    for (int i = 5; i < 9; i++) {
        vec4 h = hit(i);
        if (h.z <= 0.0 || h.x > 0.7) continue;
        vec3 s = rndDir(h.y); s = normalize(vec3(s.xy, 0.75 * abs(s.z)));
        vec3 u, v; tangents(s, u, v);
        float e = ang(d, s), a = atan(dot(d, v), dot(d, u)), R = 0.75 * (1.0 - exp(-h.x * 4.5));
        float beads = 0.35 + 0.65 * pow(0.5 + 0.5 * cos(a * 9.0 + h.y), 2.0);
        float k = mat_splash * h.z * exp(-h.x * 5.0);
        col += dry * k * (pal(base + 0.4) * 1.9 + white * 0.25) * (bell(e - R, 0.07) * mix(1.0, beads, smoothstep(0.05, 0.25, h.x)) + 1.3 * bell(e, 0.13) * exp(-h.x * 16.0));
    }
    for (int i = 9; i < 12; i++) {
        vec4 h = hit(i);
        if (h.z <= 0.0 || h.x > 0.5) continue;
        vec3 c = floor(d * 8.0), o = fract(d * 8.0) - 0.5;
        float on = step(0.90, hash3(c + mod(h.y, 97.0)));
        col += dry * mat_spray * on * exp(-dot(o, o) * 7.0) * h.z * exp(-h.x * 9.0) * (white * 0.35 + pal(base + 0.5) * 1.3);
    }

    // the pool: deep colour, a net of light on it, a bright edge
    if (line > 0.01) {
        float deep = clamp((line - up) / max(line, 0.05), 0.0, 1.0);
        vec3 q = d * 4.2 + vec3(0.12, -0.1, 0.0) * t + 0.35 * sin(d.yxz * 6.0 + 0.9 * t);
        float net = 1.0 - abs(2.0 * vnoise(q) - 1.0), net2 = 1.0 - abs(2.0 * vnoise(q * 1.6 + 5.0 - 0.2 * t) - 1.0);
        float caustic = pow(net * net2, 3.0);
        col += under * (pal(base + 0.5 + 0.12 * deep) * (0.10 + 0.14 * gBass + 1.7 * caustic * (0.45 + 0.6 * gE)) + white * flash * (0.10 + 0.5 * caustic));
        col += (pal(base + 0.45) * 0.7 + white * 0.25) * bell(up - line, 0.055) * smoothstep(0.02, 0.12, line) * (0.45 + 0.7 * gKick);
    }
    return col + (white * 0.75 + pal(base + 0.6) * 0.5) * bolt * 1.6 + pal(base + 0.55) * flash * 0.012;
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
