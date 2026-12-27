#!/usr/bin/env python3
"""Build MadMapper materials and per-shader READMEs from the ISF sources.

Source of truth: shaders/<slug>/isf/*.fs (plain ISF, labels with spaces, with main()).
Generated:
  shaders/<slug>/madmapper/Droid <Name> <Mapping>/Droid<Name><Mapping>.fs + thumbnail.jpg
  shaders/<slug>/README.md
  shaders/README.md (index)
  web/index.html: the SHADERS list of the preview page
  player/shaders/Droid_<Name>.fs: the Matrix versions for Pixelboss
  player/web/help.json, web/help.json: the sentences from shaders/help.txt; web/tip.js, web/theme.js: copies of player/web/
  player/web/tags.json, web/tags.json: the tags from shaders/tags.txt; web/tags.js: copy of player/web/

Before that it puts the shared Duo Modes (tools/duo.py) into the ISF sources; running it again changes nothing.

Run from the repository root:  python3 tools/build.py
Thumbnails need Pillow (pip install pillow); without it they are skipped.
"""
import json
import os
import re
import shutil
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bodies          # noqa: E402
import body_fixes      # noqa: E402
import duo             # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SHADERS = os.path.join(ROOT, 'shaders')
MAPPINGS = ['Equirect', 'Atlas', 'Matrix']
MAP_INFO = {
    'Equirect': 'Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping.',
    'Atlas': 'LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures.',
    'Matrix': '30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss.',
}
SIG = 'vec4 materialColorForPixel(vec2 texCoord) {'
SWAP_INPUT = {'LABEL': 'Matrix Swap Grid X/Y', 'NAME': 'mat_mx_swap', 'TYPE': 'bool', 'DEFAULT': True}
SWAP_LINE = '\n    if (mat_mx_swap) texCoord = vec2(1.0 - texCoord.y, 1.0 - texCoord.x);   // input shows the grid transposed'
HEADER_RE = re.compile(r'/\*(\{[\s\S]*?\})\*/')


def sort_key(meta):
    """Shader list order: newest first. shader.json has 'created' (YYYY-MM-DD) and 'order'
    (running number in creation order, ties on the same day). A new shader gets today's date
    and the next free order number."""
    return (meta.get('created', '9999-12-31'), meta.get('order', 9999))


def parse(src):
    m = HEADER_RE.search(src)
    if not m:
        raise ValueError('no ISF header')
    return json.loads(m.group(1)), src[m.end():]


def to_material(src, mapping, mx=None):
    """ISF -> MadMapper material: RESOURCE_TYPE, 'Group/Control' labels, no main()."""
    head, body = parse(src)
    ins = head['INPUTS']
    if mapping == 'Matrix' and not any(i['NAME'] == 'mat_mx_swap' for i in ins):
        names = [i['NAME'] for i in ins]
        k = names.index('mat_mx_test') if 'mat_mx_test' in names else len(ins)
        ins.insert(k, dict(SWAP_INPUT, DEFAULT=mx.get('mat_mx_swap', True) if mx else True))
        if SIG not in body:
            raise ValueError('matrix shader without ' + SIG)
        body = body.replace(SIG, SIG + SWAP_LINE, 1)
    for i in ins:
        i['LABEL'] = i['LABEL'].replace(' ', '/', 1)
        if mx and mapping == 'Matrix' and i['NAME'] in mx:
            i['DEFAULT'] = mx[i['NAME']]
    out = {'RESOURCE_TYPE': 'Material For MadMapper'}
    out.update(head)
    if 'void main()' in body:
        body = body[:body.index('void main()')].rstrip() + '\n'
    return '/*' + json.dumps(out, indent=4, ensure_ascii=False) + '*/' + body


def thumbnail(path, name, mapping, title='DROID', grid=8):
    try:
        from PIL import Image, ImageDraw, ImageFont
    except ImportError:
        return False
    im = Image.new('RGB', (400, 300), (10, 12, 19))
    dr = ImageDraw.Draw(im)
    st = 144 // grid
    for r in range(grid):
        for c in range(grid):
            v = 60 + int(150 * ((r + c) % 3 == 0))
            dr.rectangle([230 + c * st, 70 + r * st, 230 + c * st + st - 4, 70 + r * st + st - 4], fill=(v // 2, v // 2, v))

    def font(size):
        for f in ['/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', '/System/Library/Fonts/Supplemental/Arial Bold.ttf', 'C:/Windows/Fonts/arialbd.ttf']:
            if os.path.exists(f):
                return ImageFont.truetype(f, size)
        return ImageFont.load_default()
    dr.text((24, 110), title, font=font(22), fill=(147, 164, 255))
    dr.text((24, 140), name, font=font(30 if len(name) < 9 else 22), fill=(230, 232, 241))
    dr.text((24, 180), mapping, font=font(20), fill=(255, 184, 107))
    im.save(path, quality=85)
    return True


def fmt_num(v):
    return ('%g' % v) if isinstance(v, (int, float)) and not isinstance(v, bool) else str(v)


def controls_md(head):
    groups = {}
    for i in head['INPUTS']:
        g, _, rest = i['LABEL'].partition(' ')
        groups.setdefault(g, []).append((rest or g, i))
    lines = []
    for g, items in groups.items():
        lines += [f'### {g}', '', '| Control | Type | Range / options | Default |', '|---|---|---|---|']
        for label, i in items:
            t = i['TYPE']
            if t == 'long':
                labels = i.get('LABELS', [str(v) for v in i['VALUES']])
                rng = ', '.join(labels)
                dflt = labels[i['VALUES'].index(i.get('DEFAULT', i['VALUES'][0]))] if i.get('DEFAULT', 0) in i['VALUES'] else ''
            elif t in ('float', 'int'):
                rng = f"{fmt_num(i.get('MIN', ''))} – {fmt_num(i.get('MAX', ''))}"
                dflt = fmt_num(i.get('DEFAULT', ''))
            elif t == 'bool':
                rng, dflt = 'on / off', 'on' if i.get('DEFAULT') else 'off'
            elif t == 'color':
                rng = 'RGBA'
                dflt = '#' + ''.join('%02x' % round(c * 255) for c in i.get('DEFAULT', [1, 1, 1])[:3])
            elif t == 'audioFFT':
                rng, dflt = f"{i.get('MAX', 32)} bands", 'audio input'
            else:
                rng, dflt = '', ''
            lines.append(f'| {label} | {t} | {rng} | {dflt} |')
        lines.append('')
    return '\n'.join(lines)


def build_one(slug):
    d = os.path.join(SHADERS, slug)
    meta = json.load(open(os.path.join(d, 'shader.json'), encoding='utf-8'))
    name = meta['name']
    compact = name.replace(' ', '')
    isf_dir = os.path.join(d, 'isf')
    mm_dir = os.path.join(d, 'madmapper')
    shutil.rmtree(mm_dir, ignore_errors=True)
    found, head_for_doc = [], None
    for mapping in MAPPINGS:
        p = os.path.join(isf_dir, f'Droid_{compact}_{mapping}.fs')
        if not os.path.exists(p):
            continue
        old = open(p, encoding='utf-8').read()
        src = duo.apply(old, f'{slug} {mapping}')
        if src != old:
            open(p, 'w', encoding='utf-8').write(src)
        head, _ = parse(src)
        if mapping == 'Matrix' or head_for_doc is None:
            head_for_doc = head
        folder = os.path.join(mm_dir, f'Droid {name} {mapping}')
        os.makedirs(folder)
        open(os.path.join(folder, f'Droid{compact}{mapping}.fs'), 'w', encoding='utf-8').write(to_material(src, mapping))
        for imp in head.get('IMPORTED', {}).values():               # images the shader brings along
            shutil.copyfile(os.path.join(isf_dir, imp['PATH']), os.path.join(folder, imp['PATH']))
        thumbnail(os.path.join(folder, 'thumbnail.jpg'), name, mapping)
        found.append(mapping)
    if not found:
        raise SystemExit(f'{slug}: no ISF files found')
    desc = head_for_doc.get('DESCRIPTION', '')
    desc = re.sub(r'\s*\((?:equirect|LED atlas|LED matrix atlas)[^)]*\)', '', desc)
    rows = '\n'.join(f'| {m} | `isf/Droid_{compact}_{m}.fs` | `madmapper/Droid {name} {m}/` | {MAP_INFO[m]} |' for m in found)
    readme = f"""# {name}

{meta['summary']}

{desc}

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
{rows}

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid {name} <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid {name} Matrix/Droid{compact}Matrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **{name}**.

## Controls

Controls as in the {'Matrix' if 'Matrix' in found else found[0]} version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

{controls_md(head_for_doc)}"""
    open(os.path.join(d, 'README.md'), 'w', encoding='utf-8').write(readme.rstrip() + '\n')
    return name, meta['summary'], found


def build_body(cfg, slugs):
    """Generate the shaders of another body (see tools/bodies.py) from the sphere's ISF sources."""
    geo = bodies.rd12_geometry(cfg)
    bid, prefix, title = cfg['id'], cfg['prefix'], cfg['title']
    out = os.path.join(ROOT, 'bodies', bid)
    shutil.rmtree(os.path.join(out, 'isf'), ignore_errors=True)
    shutil.rmtree(os.path.join(out, 'madmapper'), ignore_errors=True)
    os.makedirs(os.path.join(out, 'isf'))
    json.dump(geo, open(os.path.join(out, 'geometry.json'), 'w'), indent=1)
    metas = []
    for slug in slugs:
        meta = json.load(open(os.path.join(SHADERS, slug, 'shader.json'), encoding='utf-8'))
        metas.append((sort_key(meta), slug, meta))
    entries, rows, player_files = [], [], {}
    for _, slug, meta in sorted(metas, reverse=True):
        if slug in body_fixes.SKIP.get(bid, {}):
            continue
        name = meta['name']; compact = name.replace(' ', '')
        summary = body_fixes.SUMMARY.get(bid, {}).get(slug, meta['summary'])
        found = []
        for mapping in cfg.get('mappings', ['Equirect', 'Matrix']):
            p = os.path.join(SHADERS, slug, 'isf', f'Droid_{compact}_{mapping}.fs')
            if not os.path.exists(p):
                continue
            src = bodies.port(open(p, encoding='utf-8').read(), slug, mapping, geo, cfg, body_fixes.fixes(bid, slug, mapping))
            open(os.path.join(out, 'isf', f'{prefix}_{compact}_{mapping}.fs'), 'w', encoding='utf-8').write(src)
            folder = os.path.join(out, 'madmapper', f'{title} {name} {mapping}')
            os.makedirs(folder)
            open(os.path.join(folder, f'{prefix}{compact}{mapping}.fs'), 'w', encoding='utf-8').write(to_material(src, mapping, cfg.get('madmapper')))
            for imp in parse(src)[0].get('IMPORTED', {}).values():
                shutil.copyfile(os.path.join(SHADERS, slug, 'isf', imp['PATH']), os.path.join(out, 'isf', imp['PATH']))
                shutil.copyfile(os.path.join(SHADERS, slug, 'isf', imp['PATH']), os.path.join(folder, imp['PATH']))
            thumbnail(os.path.join(folder, 'thumbnail.jpg'), name, mapping, title.upper(), cfg['grid'])
            if slug not in body_fixes.WEB_SKIP.get(bid, ()):
                entries.append({'fam': name, 'map': mapping.lower(), 'name': f'{name} · {mapping}', 'info': summary, 'src': src})
            if mapping == 'Matrix':
                player_files[f'Droid_{compact}.fs'] = (src, [imp['PATH'] for imp in parse(src)[0].get('IMPORTED', {}).values()], slug)
            found.append(mapping)
        if found:
            rows.append(f'| {name} | {summary} | {", ".join(found)} |')
    N = cfg['grid']; tx, ty = cfg['tiles']; NP = len(geo['frames'])
    skipped = ', '.join(f"{json.load(open(os.path.join(SHADERS, s, 'shader.json'), encoding='utf-8'))['name']} ({why})"
                        for s, why in body_fixes.SKIP.get(bid, {}).items())
    readme = f"""# {title}: {cfg['name'].lower()} with {NP} panels of {N} × {N} LEDs

Everything in this folder is generated by `tools/build.py` from the sphere's shaders in `shaders/<name>/isf/`. Do not edit it here: change the shader source, the body in `tools/bodies.py` or the per-shader fixes in `tools/body_fixes.py`, then run the build again.

| | |
|---|---|
| Body | Rhombic dodecahedron, {NP} rhombic panels, {NP * N * N} LEDs |
| Corners | 6 where 4 panels meet (pointed) and 8 where 3 panels meet |
| Hangs from | a corner where {'4' if cfg['hang'] == 'four' else '3'} panels meet (`hang` in `tools/bodies.py`) |
| Matrix canvas | {tx} × {ty} tiles of {N} × {N}, tile 1 top left, row by row. Smallest canvas {tx * N} × {ty * N} px |
| Panels | 4 chains A–D of 3 panels: 1 = top, 2 = middle, 3 = bottom. Seen from outside the chains follow each other to the right as D, C, B, A (from the MadMapper project). How each panel is turned is not checked yet (`orient` in `tools/bodies.py`) |

## Files

- `isf/{prefix}_<Name>_<Mapping>.fs`: ISF shaders (Matrix and Equirect)
- `madmapper/{title} <Name> <Mapping>/`: MadMapper materials. Copy a folder into `~/Documents/MadMapper/Materials` and click Refresh next to "Local"
- `geometry.json`: panel frames, normals, corners and zone axes (inradius = 1)
- Pixelboss has its own copies: `player/data/geometry_{bid}.json`, `player/patch_{bid}.csv`, `player/shaders_{bid}/`
- `patch.csv`: Art-Net start of every panel, taken from the MadMapper project "BiesenDroid" (universes counted from 0, 170 LEDs per universe)

## MadMapper

The materials expect one {N} × {N} fixture per tile, upright, in tile order: row 1 = A1 B1 C1 D1 (top panels), row 2 = A2 B2 C2 D2 (middle), row 3 = A3 B3 C3 D3 (bottom). The Matrix switches of the materials are preset for the fixture of the "BiesenDroid" project (pixel 1 top right, columns in a serpentine): Flip X, Transpose and Snake on, Swap Grid X/Y off. This has not been checked on the object yet.

To check a setup, switch on **Matrix › Test LED 1-{N}-{N * N}**: on every panel LED 1 is white, LEDs 2–{N} grey and LED {N * N} red. **Mapping › Show Panels** colours each panel and lights the hanging corner white.

## Shaders

| Shader | What it does | Mappings |
|---|---|---|
{chr(10).join(rows)}

Not ported: {skipped}.
"""
    open(os.path.join(out, 'README.md'), 'w', encoding='utf-8').write(readme)
    lines = ['panel,universe,channel,leds']
    per = 170 * 3                                              # whole LEDs per universe
    for chain, uni in cfg.get('chains', []):
        for lvl in range(3):
            ch = lvl * N * N * 3
            lines.append(f'{chain}{lvl + 1},{uni + ch // per},{ch % per + 1},{N * N}')
    open(os.path.join(out, 'patch.csv'), 'w').write('\n'.join(lines) + '\n')
    web = os.path.join(ROOT, 'web', 'bodies')
    os.makedirs(web, exist_ok=True)
    data = bodies.led_data(geo)
    open(os.path.join(web, f'{bid}.js'), 'w', encoding='utf-8').write(
        '// generated by tools/build.py: LED data and shaders of the ' + cfg['name'].lower() + '\n'
        'window.DROID_BODY_' + bid.upper() + ' = ' + json.dumps({'data': data, 'shaders': entries}, ensure_ascii=False) + ';\n')
    print(f'bodies/{bid}:', len(entries), 'shader entries')

    # ---- Pixelboss: geometry, patch and the Matrix shaders of this body
    pl = os.path.join(ROOT, 'player')
    if os.path.isdir(pl):
        json.dump(geo, open(os.path.join(pl, 'data', f'geometry_{bid}.json'), 'w'), indent=1)
        rows_p = ['Panel,Adresse']
        for chain, uni in cfg.get('chains', []):
            for lvl in range(3):
                a = lvl * N * N * 3; b = a + N * N * 3 - 1
                ua, ca, ub, cb = uni + a // per, a % per + 1, uni + b // per, b % per + 1
                rows_p.append(f'{chain}_{lvl + 1},' + (f'{ua}|{ca}-{cb}' if ua == ub else f'{ua}-{ca} to {ub}-{cb}'))
        open(os.path.join(pl, f'patch_{bid}.csv'), 'w').write('\n'.join(rows_p) + '\n')
        dest = os.path.join(pl, f'shaders_{bid}')
        shutil.rmtree(dest, ignore_errors=True)
        os.makedirs(dest)
        for fname, (src, imps, slug) in player_files.items():
            open(os.path.join(dest, fname), 'w', encoding='utf-8').write(src)
            for imp in imps:
                shutil.copyfile(os.path.join(SHADERS, slug, 'isf', imp), os.path.join(dest, imp))
        print(f'player/shaders_{bid}:', len(player_files), 'shaders')


def sync_web(slugs):
    """Rewrite the SHADERS list inside web/index.html from the ISF sources."""
    page = os.path.join(ROOT, 'web', 'index.html')
    if not os.path.exists(page):
        return
    metas = []
    for slug in slugs:
        meta = json.load(open(os.path.join(SHADERS, slug, 'shader.json'), encoding='utf-8'))
        metas.append((sort_key(meta), slug, meta))
    entries = []
    for _, slug, meta in sorted(metas, reverse=True):
        compact = meta['name'].replace(' ', '')
        for m in MAPPINGS:
            p = os.path.join(SHADERS, slug, 'isf', f'Droid_{compact}_{m}.fs')
            if os.path.exists(p):
                entries.append({'fam': meta['name'], 'map': m.lower(), 'name': f"{meta['name']} · {m}",
                                'info': meta['summary'], 'src': open(p, encoding='utf-8').read()})
    html = open(page, encoding='utf-8').read()
    lines = html.split('\n')
    k = [i for i, l in enumerate(lines) if l.startswith('const SHADERS = ')]
    if len(k) != 1:
        raise SystemExit('web/index.html: SHADERS line not found exactly once')
    lines[k[0]] = 'const SHADERS = ' + json.dumps(entries, ensure_ascii=False) + ';'
    open(page, 'w', encoding='utf-8').write('\n'.join(lines))
    print('web/index.html:', len(entries), 'shader entries')
    images = os.path.join(ROOT, 'web', 'images')                # images the shaders bring along (Figure, Ticker)
    shutil.rmtree(images, ignore_errors=True)
    for _, slug, _ in metas:
        d = os.path.join(SHADERS, slug, 'isf')
        for f in sorted(os.listdir(d)):
            if f.endswith('.png'):
                os.makedirs(images, exist_ok=True)
                shutil.copyfile(os.path.join(d, f), os.path.join(images, f))


def sync_draw():
    """The Duo Modes for the shaders that Pixelboss Draw writes in the browser."""
    line = 'const DUO = ' + json.dumps({'modes': duo.MODES, 'controls': duo.CONTROLS, 'ear': duo.BEGIN + duo.ear() + duo.END,
                                        'light': duo.BEGIN + duo.LIGHT + duo.END, 'mark': duo.MARK}, ensure_ascii=False) + ';'
    for page in ('index.html', os.path.join('draw', 'index.html')):
        p = os.path.join(ROOT, 'web', page)
        html, n = re.subn(r'(?m)^const DUO = .*$', lambda m: line, open(p, encoding='utf-8').read())
        if n != 1:
            raise SystemExit(f'web/{page}: DUO line not found exactly once')
        open(p, 'w', encoding='utf-8').write(html)


def sync_player(slugs):
    """Copy every Matrix ISF source into player/shaders/ as Droid_<Name>.fs (the player's format)."""
    dest = os.path.join(ROOT, 'player', 'shaders')
    if not os.path.isdir(dest):
        return
    wanted = set()
    for slug in slugs:
        meta = json.load(open(os.path.join(SHADERS, slug, 'shader.json'), encoding='utf-8'))
        compact = meta['name'].replace(' ', '')
        src = os.path.join(SHADERS, slug, 'isf', f'Droid_{compact}_Matrix.fs')
        if os.path.exists(src):
            name = f'Droid_{compact}.fs'
            wanted.add(name)
            shutil.copyfile(src, os.path.join(dest, name))
            for imp in parse(open(src, encoding='utf-8').read())[0].get('IMPORTED', {}).values():
                shutil.copyfile(os.path.join(SHADERS, slug, 'isf', imp['PATH']), os.path.join(dest, imp['PATH']))
    for f in os.listdir(dest):
        if f.endswith('.fs') and f not in wanted:
            os.remove(os.path.join(dest, f))
    print('player/shaders:', len(wanted), 'shaders')


def build_help(slugs):
    """shaders/help.txt -> help.json {shader: {input: [sentence, needs] or null (hide it)}} for both control pages."""
    secs, sec = {}, None
    for line in open(os.path.join(SHADERS, 'help.txt'), encoding='utf-8'):
        line = line.rstrip()
        if line.startswith('## '):
            sec = secs.setdefault(line[3:].strip(), {})
        elif line and not line.startswith('#'):
            k, _, v = line.partition(':')
            text, _, need = v.strip().partition(' > ')
            sec['mat_' + k.strip()] = None if v.strip() == '-' else [text.strip(), need.strip()]
    out, names = {}, set()
    for slug in slugs:
        name = json.load(open(os.path.join(SHADERS, slug, 'shader.json'), encoding='utf-8'))['name']
        names.add(name)
        d = os.path.join(SHADERS, slug, 'isf')
        f = next(p for p in (os.path.join(d, f"Droid_{name.replace(' ', '')}_{m}.fs") for m in ('Matrix', 'Equirect', 'Atlas')) if os.path.exists(p))
        ins = [i['NAME'] for i in parse(open(f, encoding='utf-8').read())[0]['INPUTS'] if i['TYPE'] not in ('audioFFT', 'image') and not i['NAME'].startswith('mat_txt') and '(player)' not in i['LABEL'] and not i['LABEL'].startswith('Beat ')]
        own = secs.get(name, {})
        out[name] = {n: own[n] if n in own else secs['*'][n] for n in ins if n in own or n in secs['*']}
        for n in ins:
            if n not in out[name] and n not in ('mat_mx_swap', 'mat_water'):       # set by the pages themselves
                print(f'help.txt: no text for {name} {n}')
        for n in own:
            if n not in ins:
                print(f'help.txt: {name} has no input {n}')
    for n in set(secs) - names - {'*'}:
        print('help.txt: unknown shader', n)
    for page in ('player/web', 'web'):
        json.dump(out, open(os.path.join(ROOT, page, 'help.json'), 'w', encoding='utf-8'), ensure_ascii=False, separators=(',', ':'), sort_keys=True)
    shutil.copyfile(os.path.join(ROOT, 'player', 'web', 'tip.js'), os.path.join(ROOT, 'web', 'tip.js'))
    shutil.copyfile(os.path.join(ROOT, 'player', 'web', 'theme.js'), os.path.join(ROOT, 'web', 'theme.js'))


def build_tags(slugs):
    """shaders/tags.txt -> tags.json {tags: [[tag, meaning]], shaders: {shader: [tags]}, newest: [shaders]} for both control pages."""
    tags, own = [], {}
    for line in open(os.path.join(SHADERS, 'tags.txt'), encoding='utf-8'):
        line = line.strip()
        if not line or line.startswith('#'):
            continue
        k, _, v = line.partition(':')
        if k.startswith('@'):
            tags.append([k[1:].strip(), v.strip()])
        else:
            own[k.strip()] = [t.strip() for t in v.split(',') if t.strip()]
    known = [t for t, _ in tags]
    metas = [json.load(open(os.path.join(SHADERS, s, 'shader.json'), encoding='utf-8')) for s in slugs]
    newest = [m['name'] for m in sorted(metas, key=sort_key, reverse=True)]
    for n in newest:
        if not own.get(n):
            print('tags.txt: no tags for', n)
    for n, ts in own.items():
        if n not in newest:
            print('tags.txt: unknown shader', n)
        for t in ts:
            if t not in known:
                print(f'tags.txt: {n} has the unknown tag {t}')
    out = {'tags': tags, 'shaders': {n: [t for t in known if t in own.get(n, [])] for n in sorted(newest)}, 'newest': newest}
    for page in ('player/web', 'web'):
        with open(os.path.join(ROOT, page, 'tags.json'), 'w', encoding='utf-8') as fh:
            json.dump(out, fh, ensure_ascii=False, separators=(',', ':'))
    shutil.copyfile(os.path.join(ROOT, 'player', 'web', 'tags.js'), os.path.join(ROOT, 'web', 'tags.js'))


def main():
    slugs = sorted(s for s in os.listdir(SHADERS) if os.path.isfile(os.path.join(SHADERS, s, 'shader.json')))
    if len(sys.argv) > 1:
        slugs = [s for s in slugs if s in sys.argv[1:]]
    index = ['# Shaders', '', 'Every shader exists in three mappings: Equirect, Atlas and Matrix. Each folder has its own README with all controls.', '',
             '| Shader | What it does | Mappings |', '|---|---|---|']
    for slug in slugs:
        name, summary, found = build_one(slug)
        index.append(f'| [{name}]({slug}/README.md) | {summary} | {", ".join(found)} |')
        print('built', slug, found)
    if len(sys.argv) == 1:
        open(os.path.join(SHADERS, 'README.md'), 'w', encoding='utf-8').write('\n'.join(index) + '\n')
        sync_web(slugs)
        sync_draw()
        sync_player(slugs)
        build_help(slugs)
        build_tags(slugs)
        build_body(bodies.RD12, slugs)


if __name__ == '__main__':
    main()
