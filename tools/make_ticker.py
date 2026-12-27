#!/usr/bin/env python3
"""Ticker: your own text runs round the ball. Generates shaders/ticker/isf/*.fs and ticker_letters.png; change the shader here, not in the .fs files.
Run from the repository root:  python3 tools/make_ticker.py && python3 tools/build.py
(needs numpy, scipy, Pillow, fonttools and brotli)

The frame (audio, Duo, mapping and matrix code) comes from the Text shader.

The text: ISF has no text input, so the 72 characters live in 24 ordinary float controls, mat_txt0 .. mat_txt23, three characters each:
c0 + 128 * c1 + 16384 * c2. That way presets, playlists and the library store the text like any other control. Character numbers: 0 = end,
1 .. 95 = ASCII 32 .. 126, then EXTRA below. The control pages show one text field instead of the 24 sliders (player/web/tip.js, which has
the same list of characters: keep them the same).

The letters: ticker_letters.png, 16 x 8 tiles of 64 x 64. Each colour channel is one font, as distance to the outline (128 = on it, 16 steps
per pixel). Capitals are 36 pixels high, from row 12 to row 48, and start at column 6. The bottom rows of a tile hold the letter's width.
"""
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import duo             # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
HEADER_RE = re.compile(r'/\*(\{[\s\S]*?\})\*/')
EXTRA = 'ÄÖÜäöüß€♥★→←●◆éèêàçñåøÅØÉ°¿¡'       # characters 96 ..
WORDS = 24
DEFAULT_TEXT = 'PIXELBOSS ♥ 40C3'
FONTS = ['web/fonts/jersey-10-latin-400-normal.woff2', 'web/fonts/hack-bold.woff2', 'tools/fonts/archivo-black-latin-400-normal.woff2']


def code(ch):
    return ord(ch) - 31 if 32 <= ord(ch) <= 126 else 96 + EXTRA.index(ch)


def pack(text):
    c = [code(ch) for ch in text] + [0] * (WORDS * 3 - len(text))
    return [float(c[i] + 128 * c[i + 1] + 16384 * c[i + 2]) for i in range(0, WORDS * 3, 3)]


# ---------- the letters ----------
def make_letters(path):
    import io
    import math
    import numpy as np
    from fontTools.ttLib import TTFont
    from PIL import Image, ImageDraw, ImageFont
    from scipy.ndimage import distance_transform_edt
    S, T, CAP = 8, 64, 36                                   # drawn 8 times bigger

    def symbol(ch):
        """The signs that the fonts do not have, as polygons in capital heights (0 .. 1 from the bottom up), and their width."""
        if ch == '♥':
            p = [(16 * math.sin(t) ** 3, 13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)) for t in np.linspace(0, 2 * math.pi, 90)]
            return [(0.56 + x / 32, 0.545 + y / 31) for x, y in p], 1.12
        if ch == '★':
            return [(0.57 + r * math.sin(a), 0.47 + r * math.cos(a)) for k in range(10) for a, r in [(k * math.pi / 5, 0.57 if k % 2 == 0 else 0.25)]], 1.14
        if ch == '●':
            return [(0.47 + 0.37 * math.cos(a), 0.5 + 0.37 * math.sin(a)) for a in np.linspace(0, 2 * math.pi, 60)], 0.94
        if ch == '◆':
            return [(0.05, 0.5), (0.5, 0.95), (0.95, 0.5), (0.5, 0.05)], 1.0
        r = [(0.05, 0.38), (0.55, 0.38), (0.55, 0.12), (1.05, 0.5), (0.55, 0.88), (0.55, 0.62), (0.05, 0.62)]
        return (r, 1.1) if ch == '→' else ([(1.1 - x, y) for x, y in r], 1.1)

    sheet = np.zeros((T * 8, T * 16, 3), np.uint8)
    chars = [chr(i) for i in range(32, 127)] + list(EXTRA)
    for f, src in enumerate(FONTS):
        ft = TTFont(os.path.join(ROOT, src))
        ft.flavor = None
        buf = io.BytesIO()
        ft.save(buf)
        cmap = ft.getBestCmap()
        big = ImageFont.truetype(io.BytesIO(buf.getvalue()), 1000)
        capH = -big.getbbox('H', anchor='ls')[1] / 1000.0
        font = ImageFont.truetype(io.BytesIO(buf.getvalue()), CAP * S / capH)
        for n, ch in enumerate(chars):
            im = Image.new('L', (T * S, T * S), 0)
            if ch in '♥★→←●◆':
                poly, adv = symbol(ch)
                ImageDraw.Draw(im).polygon([((6 + x * CAP) * S, (48 - y * CAP) * S) for x, y in poly], fill=255)
                adv *= CAP
            else:
                if ord(ch) not in cmap:
                    print('missing in', src, ch)
                    continue
                adv = font.getlength(ch) / S
                ImageDraw.Draw(im).text((6 * S, 48 * S), ch, font=font, fill=255, anchor='ls')
                if adv > 53:                                # too wide for the tile: a little narrower
                    k = 53 / adv
                    w = Image.new('L', im.size, 0)
                    a = im.crop((6 * S, 0, T * S, T * S))
                    if font.getlength(ch) > (T - 7) * S:    # drawn over the edge: draw it again with more room
                        a = Image.new('L', (int(adv * S) + S, T * S), 0)
                        ImageDraw.Draw(a).text((0, 48 * S), ch, font=font, fill=255, anchor='ls')
                    w.paste(a.resize((max(int(a.width * k), 1), a.height), Image.LANCZOS), (6 * S, 0))
                    im, adv = w, 53.0
            ink = np.asarray(im) > 127
            d = np.where(ink, distance_transform_edt(ink) - 0.5, 0.5 - distance_transform_edt(~ink)) / S if ink.any() else np.full(ink.shape, -99.0)
            d = d.reshape(T, S, T, S).mean((1, 3))
            tile = np.clip(np.round(128 + d * 16), 0, 255).astype(np.uint8)
            tile[59:] = min(int(round(adv * 4)), 255)
            c = code(ch)
            sheet[c // 16 * T:c // 16 * T + T, c % 16 * T:c % 16 * T + T, f] = tile
    Image.fromarray(sheet).save(path)


# ---------- the shader ----------
KEEP_GROUPS = ('Audio', 'Beat', 'Duo', 'Mapping', 'Matrix')
DESC = ('Your own text runs round the rhombic triacontahedron sphere ({map}). Type up to 72 characters into the text field of Pixelboss or the preview page. '
        'Three fonts: Jersey 10 (the 40C3 font), Hack and Archivo Black. Layouts: one ring, a ticker that reads the same from the front and the back, '
        'a spiral for long texts, three rings, or one word after another on the beat. '
        'In Shared Space the text runs from one sphere to the other. Hosts without a text field (MadMapper) show the text that is set as default in the file.')
MAPS = {'Equirect': 'equirect mapping, north pole = hanging point', 'Atlas': 'LED atlas, 6 x 5 tiles', 'Matrix': 'LED matrix atlas, 30 droidmatrix fixtures'}


def f(name, label, mn, mx, d):
    return {'LABEL': label, 'NAME': name, 'TYPE': 'float', 'MIN': mn, 'MAX': mx, 'DEFAULT': d}


def l(name, label, labels, d=0):
    return {'LABEL': label, 'NAME': name, 'TYPE': 'long', 'VALUES': list(range(len(labels))), 'LABELS': labels, 'DEFAULT': d}


def c(name, label, rgb):
    return {'LABEL': label, 'NAME': name, 'TYPE': 'color', 'DEFAULT': rgb + [1.0]}


INPUTS = [f('mat_txt%d' % i, 'Text Characters %d-%d' % (3 * i + 1, 3 * i + 3), 0.0, 2097151.0, v) for i, v in enumerate(pack(DEFAULT_TEXT))] + [
    l('mat_font', 'Text Font', ['40C3 (Jersey 10)', 'Hack', 'Block'], 0),
    l('mat_layout', 'Text Layout', ['Ring', 'Front & Back', 'Spiral', 'Three Rings', 'Word by Word'], 1),
    f('mat_size', 'Text Size', 5.0, 24.0, 12.0),
    f('mat_bold', 'Text Bold', -1.0, 2.0, 0.0),
    f('mat_tracking', 'Text Letter Spacing', -0.1, 0.6, 0.02),
    f('mat_gap', 'Text Gap', 0.0, 6.0, 1.0),
    l('mat_style', 'Text Style', ['Plain', 'Outline', 'Cut Out'], 0),
    f('mat_soft', 'Text Softness', 0.0, 1.0, 0.2),
    f('mat_front', 'Text Front Side', 0.0, 360.0, 0.0),
    f('mat_scroll', 'Motion Scroll', -16.0, 16.0, 4.0),
    {'LABEL': 'Motion Scroll in Steps', 'NAME': 'mat_steps', 'TYPE': 'bool', 'DEFAULT': False},
    f('mat_word_beats', 'Motion Beats per Word', 0.5, 16.0, 1.0),
    f('mat_tilt', 'Motion Tilt', 0.0, 60.0, 0.0),
    f('mat_wave', 'Motion Wave', 0.0, 1.0, 0.0),
    f('mat_bounce', 'Motion Bounce', 0.0, 1.0, 0.0),
]
SOUND = [f('mat_grow', 'Audio Kick Stretch', 0.0, 1.0, 0.2)]
COLORS = [
    l('mat_palette', 'Color Palette', ['Color A', 'A/B Words', 'A/B Fade', '40C3 Words', 'Rainbow'], 0),
    c('mat_color', 'Color Color A', [0.298, 0.8, 0.122]),
    c('mat_color2', 'Color Color B', [1.0, 0.12, 0.45]),
    f('mat_background', 'Color Background', 0.0, 0.3, 0.0),
    f('mat_bright', 'Master Brightness', 0.0, 2.0, 1.0),
]

GLSL = r'''// ---------- Ticker: generated by tools/make_ticker.py ----------
// Lengths: 1 = the height of a capital letter. gH = that height in LEDs (LED = the LED pitch, about 77 LEDs round the equator).
const float LED = 0.0812;
float gH, gLen, gCount, gWords;                              // size, length of the text, number of characters, number of words

float pack3(int i) {
@PACK@
}
float sheet(float ch, vec2 p) {                              // one pixel of a letter's tile, row 0 = top
    vec2 q = vec2(mod(ch, 16.0), floor(ch / 16.0)) * 64.0 + clamp(p, vec2(0.5), vec2(63.5));
    vec3 t = IMG_NORM_PIXEL(mat_letters, vec2(q.x / 1024.0, 1.0 - q.y / 512.0)).rgb;
    return mat_font == 0 ? t.r : (mat_font == 1 ? t.g : t.b);
}
float advance(float ch) { return sheet(ch, vec2(32.0, 62.0)) * 255.0 / 4.0 / 36.0 + mat_tracking; }
float unpack(float p, int k) { return k == 0 ? mod(p, 128.0) : (k == 1 ? mod(floor(p / 128.0), 128.0) : floor(p / 16384.0)); }

// Goes through the text. x = a place along it: finds the letter there (its number in r, where it starts in g, its count in b, its word in a; r = 0: none).
// Also measures the text, and the word number "want": where it starts and ends (gW0, gW1).
float gW0, gW1;
vec4 readText(float x, float want) {
    vec4 hit = vec4(0.0);
    float at = 0.0, n = 0.0, word = -1.0, inWord = 0.0, go = 1.0;
    gW0 = 0.0; gW1 = 0.0;
    for (int i = 0; i < 24; i++) {
        float p = floor(pack3(i) + 0.5);
        for (int k = 0; k < 3; k++) {
            float ch = unpack(p, k);
            if (ch < 0.5) { go = 0.0; break; }
            float w = advance(ch);
            if (ch > 1.5) {
                if (inWord < 0.5) { word += 1.0; inWord = 1.0; if (abs(word - want) < 0.5) gW0 = at; }
                if (abs(word - want) < 0.5) gW1 = at + w - mat_tracking;
            } else inWord = 0.0;
            if (x >= at && x < at + w) hit = vec4(ch, at, n, max(word, 0.0));
            at += w; n += 1.0;
        }
        if (go < 0.5) break;
    }
    gLen = at; gCount = n; gWords = word + 1.0;
    return hit;
}

vec3 turnRound(vec3 v, vec3 k, float an) { return v * cos(an) + cross(k, v) * sin(an) + k * dot(k, v) * (1.0 - cos(an)); }

vec3 palette40(float k) {                                    // the colours of the 40C3 style guide, deepened for LEDs
    k = mod(k, 7.0);
    if (k < 0.5) return vec3(0.30, 0.80, 0.12);
    if (k < 1.5) return vec3(1.00, 0.36, 0.03);
    if (k < 2.5) return vec3(0.00, 0.68, 0.55);
    if (k < 3.5) return vec3(1.00, 0.12, 0.45);
    if (k < 4.5) return vec3(1.00, 0.62, 0.06);
    if (k < 5.5) return vec3(0.32, 0.36, 1.00);
    return vec3(1.00, 0.22, 0.20);
}
vec3 textColor(vec4 hit, float x, float y) {                 // y: 0 = foot, 1 = top of the capitals
    if (mat_palette == 0) return mat_color.rgb;
    if (mat_palette == 1) return mod(hit.a, 2.0) < 0.5 ? mat_color.rgb : mat_color2.rgb;
    if (mat_palette == 2) return mix(mat_color2.rgb, mat_color.rgb, clamp(y, 0.0, 1.0));
    if (mat_palette == 3) return palette40(hit.a);
    return hsv(x / max(gLen, 1.0), 0.9, 1.0);
}

vec4 textShade(vec3 dir) {
    float beats = mat_duo_host_beat >= 0.0 ? mat_duo_host_beat : TIME * 2.0;           // the player's beat, for words and steps
    float bass = (fftAt(0.02) + fftAt(0.05) + fftAt(0.09)) / 3.0;
    float kick = smoothstep(mat_thresh, mat_thresh + 0.35, bass);
    if (hostBeat()) kick = mat_onset;
    int role = mat_duo_role;
    bool shared = duoShared();
    float late = role > 1 && mat_duo_mode == 2 ? mat_duo_echo * (role == 3 ? 0.5 : 1.0) : 0.0;   // echo: B shows it later
    float way = role == 2 && mat_duo_mode == 1 ? -1.0 : 1.0;                             // mirror: the text runs the other way, but stays readable
    beats -= late;
    float run = mat_steps ? floor(beats) + smoothstep(0.0, 0.3, fract(beats)) : TIME * 2.0 - late;
    float scroll = way * (run * mat_scroll + mat_spin_bass * 14.0 * mat_bass_scroll * clamp(mat_scroll, -1.0, 1.0));   // in LEDs; at Scroll 0 the text stands still

    // the front: where the text stands in the middle. Shared Space: the side from which A is on the left and B on the right
    float fa = radians(shared ? mat_duo_angle : mat_front);
    vec3 fr = vec3(sin(fa), -cos(fa), 0.0), right = vec3(cos(fa), sin(fa), 0.0);
    vec3 d = dir;
    if (mat_tilt > 0.0) d = turnRound(d, fr, radians(mat_tilt) * sin(beats * TAU / 32.0));
    float lon = atan(dot(d, right), dot(d, fr)), lat = asin(clamp(d.z, -1.0, 1.0));         // lon runs to the right, 0 = front
    lat += mat_wave * 0.22 * sin(lon * 3.0 + beats * PI / 4.0);

    bool lines = mat_layout == 2 || mat_layout == 3;
    gH = mat_size * (lines ? 0.6 : 1.0);
    float cap = gH * LED, want = -1.0;                       // height of a capital in radians
    readText(-1.0, -1.0);
    if (gCount < 0.5) return vec4(vec3(mat_background) * mat_bright, 1.0);

    float around = TAU / cap, x, y, fade = 1.0, first = 0.5 * (gLen - mat_tracking);
    float part = role == 2 ? 0.5 : (role == 3 ? 0.25 : 0.0);                               // Shared Space: how far round the text goes on
    if (!shared) part = 0.0;
    scroll /= gH;
    if (mat_layout == 4) {                                   // one word after another, on the front and the back
        float side = abs(lon) > 0.5 * PI ? lon - sign(lon) * PI : lon;
        float step_ = max(mat_word_beats, 0.25), n = floor(beats / step_), age = beats - n * step_;
        if (shared && role < 3) {                            // the words take turns: one on A, the next one on B
            float m = float(role) - 1.0, b = floor((n - m) * 0.5) * 2.0 + m;
            age = beats - b * step_; n = b;
        }
        want = mod(n, max(gWords, 1.0));
        readText(-1.0, want);
        gH = min(mat_size * 1.4, 0.86 * PI / LED / max(gW1 - gW0, 0.2));                    // long words get narrower, so they fit on one side
        float pop = 1.0 + 0.3 * exp(-age * 7.0), tall = min(mat_size * 1.4, gH * 2.0) * pop;
        gH *= pop;
        cap = gH * LED;
        x = side * cos(lat) / cap + 0.5 * (gW0 + gW1);                                     // * cos: upright letters, also when they are tall
        y = lat / (tall * LED);
        fade = step(gW0, x) * step(x, gW1) * (1.0 + 0.6 * exp(-age * 5.0));
    } else {
        float need = gLen + mat_gap, circ = around, u;       // u = length after which the text starts again
        if (mat_layout == 1) {                               // two halves that show the same, so it reads from both sides
            bool back = abs(lon) > 0.5 * PI;
            float side = back ? lon - sign(lon) * PI : lon;
            u = max(need, around * (shared ? 1.0 : 0.5));
            if (shared && back && role < 3) part = 0.5 - part;                                // seen from behind, B is on the left
            x = side / TAU * around;
            fade = smoothstep(0.5 * PI, 0.5 * PI - 0.22, abs(side));
            y = lat / cap;
        } else if (mat_layout == 2) {                        // spiral: every turn is a line below the last one
            float pitch = 1.42 * cap, turn = floor(-lat / pitch - lon / TAU + 0.5) + lon / TAU;
            u = need;
            x = turn * around;
            y = (lat + turn * pitch) / cap;
            fade = smoothstep(1.2, 0.95, abs(turn * pitch));
        } else {
            float ring = 0.0;
            if (mat_layout == 3) {
                ring = clamp(floor(lat / (1.5 * cap) + 0.5), -1.0, 1.0);
                lat -= ring * 1.5 * cap;
                circ *= max(cos(ring * 1.5 * cap), 0.3);
                if (abs(ring) > 0.5) { scroll = -scroll; first += 0.33 * need * ring; }
            }
            x = lon / TAU * circ;
            y = lat / cap;
            if (need <= circ * 1.03) u = circ / max(floor(circ / need + 0.03), 1.0);           // it fits: as often as possible, evenly spread, no seam
            else { u = need; fade = smoothstep(PI, PI - 0.3, abs(lon)); }                       // longer than the ring: it goes in and out at the back
        }
        x = mod(x + part * circ + scroll + first, u);
    }

    y = y / (1.0 + mat_grow * 0.8 * kick) + 0.5;             // 0 = foot, 1 = top of the capitals
    vec4 hit = readText(x, want);
    if (mat_bounce > 0.0) y -= mat_bounce * 0.35 * abs(sin(PI * (beats * 0.5 - hit.b * 0.13)));
    float sd = -8.0;                                         // distance to the outline in pixels of the sheet, inside above 0
    if (hit.r > 1.5 && y > -0.3 && y < 1.33) sd = (sheet(hit.r, vec2(6.0 + (x - hit.g) * 36.0, 48.0 - y * 36.0)) * 255.0 - 128.0) / 16.0;
    sd = sd * gH / 36.0 + 0.35 * mat_bold;                   // now in LEDs
    float w = 0.45 + 1.1 * mat_soft;
    float ink = smoothstep(-w, w, sd);
    if (hit.r < 1.5) ink = 0.0;
    vec3 tc = textColor(hit, x, y), col;
    if (mat_style == 1) col = tc * ink * (1.0 - 0.94 * smoothstep(0.3, 1.0 + 0.5 * w, sd));
    else if (mat_style == 2) {
        float band = smoothstep(0.72 + 0.6 * w / gH, 0.72 - 0.6 * w / gH, abs(y - 0.5));
        col = tc * band * (1.0 - ink);
    } else col = tc * ink;
    col *= fade * hitLevel(mat_kick_flash, kick) * (1.0 + mat_bass_pump * bass * 0.6);
    return vec4(max(col, vec3(mat_background)) * mat_bright, 1.0);
}
'''.replace('@PACK@', '\n'.join('    if (i == %d) return mat_txt%d;' % (i, i) for i in range(WORDS - 1)) + '\n    return mat_txt%d;' % (WORDS - 1))

HELP = '''font: The typeface. 40C3 = the font of the congress.
layout: Ring = once round the ball. Front & Back = a ticker that reads the same from both sides. Spiral = for long texts. Word by Word = one word after another on the beat, best with words of up to 7 letters.
size: Height of the capital letters in LEDs.
bold: Thinner or thicker letters.
tracking: Space between the letters.
gap: Space between the end of the text and its next start. > Layout other than Word by Word
style: Plain letters, only their outline, or cut out of a bright band.
soft: Sharp or soft edges.
front: Turns the front side, where the text stands in the middle.
scroll: How fast the text runs. 0 = it stands still, negative = backwards. > Layout other than Word by Word
steps: The text jumps on with every beat instead of gliding. > Layout other than Word by Word
word_beats: How many beats each word stays. > Layout = Word by Word
tilt: The ring of text rocks from side to side.
wave: The line of text snakes up and down.
bounce: The letters hop one after another.
grow: Every kick stretches the letters upwards.
bass_scroll: The bass pushes the text along. > Scroll other than 0
palette: One colour, a new colour with every word, or a rainbow along the text.
color: The first colour. > Palette = Color A or one of the A/B palettes
color2: The second colour. > Palette = A/B Words or A/B Fade
'''


def make(mapping):
    src = duo.strip(open(os.path.join(ROOT, 'shaders/text/isf/Droid_Text_%s.fs' % mapping), encoding='utf-8').read())      # tools/build.py puts the Duo Modes in again
    m = HEADER_RE.search(src)
    head, body = json.loads(m.group(1)), src[m.end():]
    head['DESCRIPTION'] = DESC.format(map=MAPS[mapping])
    keep = [i for i in head['INPUTS'] if i['LABEL'].split(' ')[0] in KEEP_GROUPS]
    k = max(n for n, i in enumerate(keep) if i['LABEL'].split(' ')[0] in ('Audio', 'Beat')) + 1
    d = [i for i in keep if i['LABEL'].startswith('Duo ')]
    rest = [i for i in keep if i not in d]
    k = max(n for n, i in enumerate(rest) if i['LABEL'].split(' ')[0] in ('Audio', 'Beat')) + 1
    head['INPUTS'] = INPUTS + d + rest[:k] + SOUND + COLORS + rest[k:]
    head['IMPORTED'] = {'mat_letters': {'PATH': 'ticker_letters.png'}}
    a = body.index('// ---------- Droid Text: PAPALAPAP ----------')
    s = body.index('vec4 textShade(vec3 dir) {')
    e = body.index('\n}\n', s) + 3
    body = body[:a] + GLSL + body[e:]
    out = os.path.join(ROOT, 'shaders/ticker/isf/Droid_Ticker_%s.fs' % mapping)
    os.makedirs(os.path.dirname(out), exist_ok=True)
    with open(out, 'w', encoding='utf-8') as fh:
        fh.write('/*' + json.dumps(head, indent=4, ensure_ascii=False) + '*/' + body)


def write_help():
    p = os.path.join(ROOT, 'shaders/help.txt')
    s = open(p, encoding='utf-8').read()
    new = '\n## Ticker\n' + HELP + '\n'
    s, n = re.subn(r'\n## Ticker\n(?:(?!## ).*\n)*', lambda m: new, s, count=1)
    if not n:
        s = s.replace('\n## Truchet\n', new + '## Truchet\n', 1)
    open(p, 'w', encoding='utf-8').write(s)


if __name__ == '__main__':
    for mp in ('Equirect', 'Atlas', 'Matrix'):
        make(mp)
    make_letters(os.path.join(ROOT, 'shaders/ticker/isf/ticker_letters.png'))
    with open(os.path.join(ROOT, 'shaders/ticker/shader.json'), 'w', encoding='utf-8') as fh:
        json.dump({'name': 'Ticker',
                   'summary': 'Your own text runs round the ball: type it in, in the 40C3 font, Hack or Block · ring, front & back, spiral, three rings, or word by word on the beat',
                   'created': '2026-12-27', 'order': 59}, fh, indent=2, ensure_ascii=False)
        fh.write('\n')
    write_help()
    print('ok')
