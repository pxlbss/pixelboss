"""Per-shader fixes for bodies other than the sphere (see tools/bodies.py).

A fix is (text in the sphere's shader, replacement). It is applied to the ISF source after
the geometry tables are swapped and before the generic rules run. If the text is no longer
in the source the build stops, so a change to a shader cannot silently drop its fix.
"""

# shaders that are not generated for a body, with the reason (shown in the body's README)
SKIP = {
    'rd12': {
        'draw-sample': 'Pixelboss Draw works on a quarter of an 8 × 8 panel',
    },
}

# shaders that are generated but left out of the browser preview (they need Pixelboss)
WEB_SKIP = {'rd12': {'life'}}

# summaries that name the sphere's geometry
SUMMARY = {'rd12': {}}

_COMMON = {'rd12': []}

# rd12: 12 panels of 10 x 10, 6 corners where 4 panels meet (spikes), 8 where 3 meet, 4 zones of 6 panels
_RD12 = {
    'pulse': [
        ("""float wiringRank(int pi) {
    float p = float(pi);
    if (pi < 8)  return 15.0 + p;
    if (pi < 16) return p - 8.0;
    if (pi < 23) return 8.0 + (p - 16.0);
    return p;
}""", """float wiringRank(int pi) {   // data order: chains D, B, C, A (universes 0, 2, 4, 6), each top, middle, bottom
    float lev = floor(float(pi) / 4.0), ch = float(pi) - lev * 4.0;        // panel = level * 4 + chain (A B C D)
    float cr = ch < 0.5 ? 3.0 : (ch < 1.5 ? 1.0 : (ch < 2.5 ? 2.0 : 0.0));
    return cr * 3.0 + lev;
}"""),
        ('float row = floor(uv.y * 8.0), col = floor(uv.x * 8.0);', 'float row = floor(uv.y * 10.0), col = floor(uv.x * 10.0);'),
        ('float k = row * 8.0 + (mod(row, 2.0) > 0.5 ? 7.0 - col : col);       // LED number on the panel (D1..D64 - 1)',
         'float k = row * 10.0 + (mod(row, 2.0) > 0.5 ? 9.0 - col : col);      // LED number on the panel (0..99)'),
        ('float g = wiringRank(pi) * 64.0 + k;                                 // index in the whole data chain (0..1919)',
         'float g = wiringRank(pi) * 100.0 + k;                                // index in the whole data chain (0..1199)'),
        ('float head = mod(s * 16.0 * mat_rate + float(j) * 1920.0 / cnt, 1920.0);', 'float head = mod(s * 16.0 * mat_rate + float(j) * 1200.0 / cnt, 1200.0);'),
        ('m = max(m, tailFade(mod(head - g, 1920.0), len));', 'm = max(m, tailFade(mod(head - g, 1200.0), len));'),
        ('vec3 sp = spike(int(mod(floor(hash1(bt) * 12.0), 12.0)));', 'vec3 sp = spike(int(mod(floor(hash1(bt) * 6.0), 6.0)));'),
        ('// Vertex Seq: the 5 panels around each spike light up in sequence', '// Vertex Seq: the 4 panels around each spike light up in sequence'),
        ("""        for (int i = 0; i < 12; i++) {
            float order = i == 0 ? 0.0 : (i == 1 ? 11.0 : (i < 7 ? float(i) - 1.0 : float(i) - 1.0));
            float age = mod(st - order, 12.0);
            if (age < cnt && dot(n, spike(i)) > 0.84) m = max(m, 1.0 - mat_tail * age / max(cnt, 1.0));""",
         """        for (int i = 0; i < 6; i++) {
            float order = i == 0 ? 0.0 : (i == 1 ? 5.0 : float(i) - 1.0);
            float age = mod(st - order, 6.0);
            if (age < cnt && dot(n, spike(i)) > 0.6) m = max(m, 1.0 - mat_tail * age / max(cnt, 1.0));"""),
        ('// Zone Fill: a belt of 10 panels fills step by step', '// Zone Fill: a belt of 6 panels fills step by step'),
        ('int z = int(mod(floor(st / 10.0), 6.0));', 'int z = int(mod(floor(st / 6.0), 4.0));'),
        ("""        float idx = floor(fract(atan(dot(n, c2), dot(n, c1)) / TAU + 0.5) * 10.0 + 0.5);
        idx = mod(idx, 10.0);
        float fillTo = mod(st, 10.0);
        float inner = min(floor(max(abs(uv.x - 0.5), abs(uv.y - 0.5)) * 8.0), 3.0) < 3.0 ? 1.0 : 0.6;""",
         """        float idx = floor(fract(atan(dot(n, c2), dot(n, c1)) / TAU + 0.5) * 6.0 + 0.5);
        idx = mod(idx, 6.0);
        float fillTo = mod(st, 6.0);
        float inner = min(floor(max(abs(uv.x - 0.5), abs(uv.y - 0.5)) * 10.0), 4.0) < 4.0 ? 1.0 : 0.6;"""),
        ('// Binary: Gray-code counter across the 30 panels (data order)', '// Binary: Gray-code counter across the 12 panels (data order)'),
        ('float inner = max(abs(uv.x - 0.5), abs(uv.y - 0.5)) < 0.375 ? 1.0 : 0.0;   // innere 6x6 LEDs, Rand bleibt dunkel',
         'float inner = max(abs(uv.x - 0.5), abs(uv.y - 0.5)) < 0.4 ? 1.0 : 0.0;     // inner 8 x 8 LEDs, the border stays dark'),
    ],
    'cubes': [
        ('// 20 corners of the body have three panels meeting at an obtuse angle.', '// 8 corners of the body have three panels meeting at an obtuse angle.'),
        ('int cset = int(mod(hash1(epoch * 3.17 + 0.5) * 5.0, 5.0));', 'int cset = int(mod(hash1(epoch * 3.17 + 0.5) * 2.0, 2.0));'),
        ('float rot = floor(hash1(epoch * 7.31 + 1.7) * 8.0);', 'float rot = floor(hash1(epoch * 7.31 + 1.7) * 4.0);'),
        ('float r = mod(m + rot, 8.0);', 'float r = mod(m + rot, 4.0);'),
        ('float px = 1.0 / 8.0;                                               // one LED', 'float px = 1.0 / 10.0;                                              // one LED'),
    ],
    'truchet': [
        ('panel corners use the 32 corner numbers', 'panel corners use the 14 corner numbers'),
    ],
    'lines': [
        ('float row = floor(uv.y * 8.0), col = floor(uv.x * 8.0);', 'float row = floor(uv.y * 10.0), col = floor(uv.x * 10.0);'),
        ('float spacing = max(1.0, floor(8.0 / cnt + 0.5));\n        float rows', 'float spacing = max(1.0, floor(10.0 / cnt + 0.5));\n        float rows'),
        ("""        float ring = min(floor(r * 4.0), 3.0);            // 0 = inner 2x2 LEDs, 3 = outer border
        float spacing = clamp(floor(4.0 / cnt + 0.5), 2.0, 4.0);""",
         """        float ring = min(floor(r * 5.0), 4.0);            // 0 = inner 2x2 LEDs, 4 = outer border
        float spacing = clamp(floor(5.0 / cnt + 0.5), 2.0, 5.0);"""),
        ("""        float ring = min(floor(r * 4.0), 3.0);
        float rings = max(1.0, floor(w / LEDU * 2.0 + 0.5));
        float edge = ring >= 4.0 - rings ? 1.0 : 0.0;""",
         """        float ring = min(floor(r * 5.0), 4.0);
        float rings = max(1.0, floor(w / LEDU * 2.0 + 0.5));
        float edge = ring >= 5.0 - rings ? 1.0 : 0.0;"""),
        ('// Stars: five-ray stars rotate around the 12 spikes', '// Stars: four-ray stars rotate around the 6 spikes'),
        ('float ph = atan(dot(dir, b2), dot(dir, b1)) - s * TAU / 20.0;', 'float ph = atan(dot(dir, b2), dot(dir, b1)) - s * TAU / 16.0;'),
        ('float seg = TAU / (5.0 * max(1.0, floor(cnt / 2.0 + 0.5)));', 'float seg = TAU / (4.0 * max(1.0, floor(cnt / 2.0 + 0.5)));'),
        ('return line_(abs(off) * ang, w) * step(ang, 0.5);', 'return line_(abs(off) * ang, w) * step(ang, 0.75);'),
        ('float cell = max(1.0, floor(8.0 / cnt + 0.5));\n    vec2 c = floor(uv * 8.0 / cell);', 'float cell = max(1.0, floor(10.0 / cnt + 0.5));\n    vec2 c = floor(uv * 10.0 / cell);'),
    ],
    'geometry': [
        ('// 2) Zone belts: 6 rings of 10 panels', '// 2) Zone belts: 4 rings of 6 panels'),
        ('hsv(mat_hue + mat_spread * float(j) / 6.0, mat_sat, lvl * (0.35 + 0.9 * runner));', 'hsv(mat_hue + mat_spread * float(j) / 4.0, mat_sat, lvl * (0.35 + 0.9 * runner));'),
    ],
    'flip-strobe': [
        ('return (floor((1.0 - gN.z) * 2.0 + 0.5) + ring) / 5.0;   // Rows', 'return (floor((1.0 - gN.z) * 1.2 + 0.4) + ring) / 3.0;   // Rows'),
        ('return ((h < 0.3 ? 0.0 : (h < 0.7 ? 1.0 : 2.0)) + ring) / 3.0;', 'return ((h < 0.3 ? 0.0 : 1.0) + ring) / 2.0;'),
    ],
    'swap': [
        ('x = mod(floor((1.0 - gN.z) * 2.0 + 0.5), 2.0);', 'x = mod(floor((1.0 - gN.z) * 1.2 + 0.4), 2.0);'),
        ('atan(gN.y, gN.x) / TAU * 10.0 + 20.25', 'atan(gN.y, gN.x) / TAU * 8.0 + 16.5'),
    ],
    'kaleidoscope': [
        ('return vec3(dot(vec3(-0.4032460, -0.7488852, 0.5258931), d), dot(vec3(-0.8802715, 0.4744698, 0.0006798), d), dot(vec3(-0.2500295, -0.4626546, -0.8505504), d));',
         'return vec3(0.70710678 * (d.x + d.z), d.y, 0.70710678 * (d.z - d.x));'),
        ('float kBodySym() { return 5.0; }', 'float kBodySym() { return 4.0; }'),
        ("48 (octahedron)", "48 (the body's panels)"), ("120 (the ball's panels)", '120 (icosahedron)'),
    ],
    'beat-ripples': [
        ('spike(int(h1(h.y) * 11.99))', 'spike(int(h1(h.y) * 5.99))'),
    ],
    'reaction': [
        ('vec3 seed = spike(int(mod(ep * 5.0, 12.0)));', 'vec3 seed = spike(int(mod(ep * 5.0, 6.0)));'),
    ],
    'vines': [
        ('vec3 e1 = spike(int(mod(floor(hash1(hs + 0.3) * 12.0) + fj * 5.0, 12.0)));', 'vec3 e1 = spike(int(mod(floor(hash1(hs + 0.3) * 6.0) + fj * 5.0, 6.0)));'),
    ],
    'weave': [
        ('''    for (int i = 0; i < 12; i++) {
        float dirSign = mod(float(i), 2.0) < 0.5 ? 1.0 : -1.0;
        vec3 c = spike(i);''', '''    for (int i = 0; i < 6; i++) {
        float dirSign = mod(float(i), 2.0) < 0.5 ? 1.0 : -1.0;
        vec3 c = spike(i);'''),
    ],
    'text': [
        ('a = zoneAxis(int(mod(floor(s / max(mat_cycle * 0.5, 1.0)), 6.0)));', 'a = zoneAxis(int(mod(floor(s / max(mat_cycle * 0.5, 1.0)), 4.0)));'),
    ],
}
_FIX = {'rd12': _RD12}


def fixes(body, slug, mapping):
    out = list(_COMMON.get(body, []))
    for key in (slug, f'{slug}:{mapping}'):
        out += _FIX.get(body, {}).get(key, [])
    return out
