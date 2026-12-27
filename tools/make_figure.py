#!/usr/bin/env python3
"""Figure: a 3D model inside the ball. Generates shaders/figure/isf/*.fs; change the shader here, not in the .fs files.
Run from the repository root:  python3 tools/make_figure.py && python3 tools/build.py
The models come from tools/make_figure_models.py.

It shares its frame with tools/make_lubdub.py: the memory of hits, loudness and drops, and the palettes.
"""
import make_lubdub as L
from make_lubdub import f, l

GLSL = r'''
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
'''

FIGURE = dict(
    name='Figure', hist=1, look=L.PLAIN, without=('mat_chunk', 'mat_dot'), imported={'mat_shape': 'figure_models.png'},
    desc='A 3D model inside the ball: a skull, an alien, an astronaut, a torus knot, a spiky star or an elephant. Every LED sends a ray into the ball and shows the '
         'surface it meets. The model walks round the ball, twirls and bounces. On a kick the skull drops its jaw, the alien\'s head swells, the astronaut throws '
         'up arms and legs, the knot gets thick and the star shoots out its spikes, and neon outlines run away from it. A new model jumps out on every drop. Three '
         'sides of the ball show it, each from its own angle; the skull and the alien have a face on each. In Shared Space the balls show two models that walk as mirror images, and on a drop the one on B leaps to A. '
         'More models: tools/make_figure_models.py.',
    inputs=[l('mat_model', 'Figure Model', ['Change on Drop', 'Skull', 'Alien', 'Astronaut', 'Torus Knot', 'Spiky Star', 'Elephant'], 0),
            f('mat_size', 'Figure Size', 0.2, 1.2, 0.95), l('mat_views', 'Figure Views', ['One Side', 'Front & Rear', 'Three Sides'], 3, [1, 2, 3]), f('mat_flat', 'Figure True Shape', 0.0, 1.0, 0.8),
            f('mat_orbit', 'Figure Walk Distance', 0.0, 0.6, 0.0), f('mat_walk', 'Figure Beats Per Lap', 4.0, 128.0, 32.0),
            f('mat_turn', 'Figure Beats Per Twirl', 2.0, 64.0, 16.0), f('mat_twirl', 'Figure Twirl', 0.0, 1.0, 0.3), f('mat_tumble', 'Figure Tumble', 0.0, 1.0, 0.3),
            f('mat_bounce', 'Figure Bounce', 0.0, 2.5, 0.6),
            f('mat_glow', 'Look Eye Glow', 0.0, 2.0, 1.0), f('mat_depth', 'Look Depth Shading', 0.0, 3.0, 0.6), f('mat_spec', 'Look Shine', 0.0, 4.0, 0.5),
            f('mat_rim', 'Look Rim Glow', 0.0, 2.5, 0.7), f('mat_aura', 'Look Aura', 0.0, 3.0, 0.7), f('mat_spread', 'Color Height Spread', 0.0, 2.5, 0.35),
            f('mat_move', 'Audio Kick Move', 0.0, 2.0, 1.0), f('mat_whip', 'Audio Kick Whip', 0.0, 1.5, 0.6), f('mat_wave', 'Audio Kick Outlines', 0.0, 2.0, 0.9),
            f('mat_pulse', 'Audio Bass Pulse', 0.0, 0.3, 0.08)])

HELP = '''model: Which model you see. Change on Drop goes through all but the elephant, one step whenever the music drops.
size: How big the figure is.
views: How many sides of the ball show the figure, each from its own angle. Three Sides = wherever you stand you see one. Front & Rear = larger gaps, but a true view from behind. The skull and the alien have a face on every side.
flat: Right = proportions as in a picture, left = wrapped round the ball.
orbit: How far from the centre the figure walks. > True Shape to the left
walk: Beats for one lap round the ball. Small = fast.
turn: Beats for one twirl. Small = fast.
twirl: How far the figure turns while twirling.
tumble: How much it tips over. The astronaut tumbles the most.
bounce: How high it bounces on the beat.
glow: Light in the eyes, the visor and the tips of the spikes.
depth: Parts further away get darker.
spec: Shiny highlights on the figure.
rim: Glowing outline.
aura: Coloured glow round the figure.
spread: Different colours from its feet to its head.
move: The move on every kick: the jaw drops, the spikes shoot out, the arms fly up.
whip: Every kick spins the figure round, once this way and once that way.
wave: Neon outlines that run away from the figure on every kick.
pulse: The figure swells with the bass.
'''

if __name__ == '__main__':
    L.publish('figure', dict(FIGURE, glsl=GLSL), 'Skull, alien, astronaut, torus knot or spiky star inside the ball, seen from all sides · jaw, arms and spikes move on the kicks · '
              'a new model on every drop', HELP)
