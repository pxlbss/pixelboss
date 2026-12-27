"""Loads MadMapper / ISF materials and turns them into plain GLSL 330.

The shader bodies stay untouched. The host only has to supply what
MadMapper normally supplies: the INPUT uniforms, TIME, the audioFFT
texture, IMG_NORM_PIXEL() and isf_FragNormCoord.
"""
import json
import os
import re

# Inputs the player sets itself; they are not shown as controls.
# Beat inputs (mat_host_beat, mat_onset, ...) are filled from the audio analysis every frame;
# in MadMapper they stay at their defaults, so a shader falls back to its own timing there.
BEAT = ('mat_host_beat', 'mat_onset', 'mat_onset_age', 'mat_onset_age2', 'mat_onset_age3', 'mat_onset_age4',
        'mat_onset_count', 'mat_beat', 'mat_level', 'mat_water', 'mat_spin_bass', 'mat_spin_mid', 'mat_spin_high',
        'mat_kick', 'mat_kick_age', 'mat_kick_act', 'mat_snare', 'mat_snare_age', 'mat_snare_act',
        'mat_hat', 'mat_hat_age', 'mat_hat_act', 'mat_bpm',
        'mat_duo_host_beat', 'mat_duo_host_kick',
        *('mat_duo_host_%s_%s' % (n, s) for s in 'ab' for n in ('hit', 'off', 'num')))
HIDDEN = {*BEAT, 'mat_fft', 'mat_flipy', 'mat_duo_role',
          'mat_mx_flipx', 'mat_mx_flipy', 'mat_mx_transpose', 'mat_mx_snake', 'mat_mx_test',
          'mat_mx_swap', 'mat_swap', 'mat_mx_aa_x', 'mat_mx_aa_y', 'mat_life'}
# Values forced for the per-LED render (see geometry.tile_coords).
FORCED = {'mat_flipy': False, 'mat_mx_flipx': False, 'mat_mx_flipy': False,
          'mat_mx_transpose': False, 'mat_mx_snake': False, 'mat_mx_test': False,
          'mat_mx_swap': False, 'mat_swap': False}

GLSL_TYPE = {'float': 'float', 'bool': 'bool', 'long': 'int', 'int': 'int',
             'color': 'vec4', 'point2D': 'vec2', 'audioFFT': 'sampler2D', 'audio': 'sampler2D',
             'image': 'sampler2D'}

PRELUDE = """#version 330
uniform float TIME;
uniform float TIMEDELTA;
uniform int FRAMEINDEX;
uniform int PASSINDEX;
uniform vec2 RENDERSIZE;
uniform sampler2D u_ledtc;
out vec4 isf_out;
vec2 isf_FragNormCoord;
#define gl_FragColor isf_out
#define IMG_NORM_PIXEL(t, c) texture(t, c)
#define IMG_PIXEL(t, c) texelFetch(t, ivec2(c), 0)
#define IMG_THIS_NORM_PIXEL(t) texture(t, isf_FragNormCoord)
#define IMG_SIZE(t) vec2(textureSize(t, 0))
#define texture2D texture
"""

POSTLUDE = """
void main() {
    isf_FragNormCoord = texelFetch(u_ledtc, ivec2(gl_FragCoord.xy), 0).xy;
    isf_main();
}
"""
# with a persistent state pass: pass 0 draws into the small state target, pass 1 is the LED image
POSTLUDE_STATE = """
void main() {
    if (PASSINDEX == 0) isf_FragNormCoord = gl_FragCoord.xy / RENDERSIZE;
    else isf_FragNormCoord = texelFetch(u_ledtc, ivec2(gl_FragCoord.xy), 0).xy;
    isf_main();
}
"""


def group_of(label):
    parts = label.split(' ', 1)
    return (parts[0], parts[1]) if len(parts) == 2 else ('Main', label)


class Material:
    def __init__(self, path):
        self.path = path
        base = os.path.splitext(os.path.basename(path))[0]
        self.name = re.sub(r'^Droid_', '', base)
        self.name = re.sub(r'(?<=[a-z])(?=[A-Z])', ' ', self.name)    # MovingHead -> Moving Head
        src = open(path, encoding='utf-8').read()
        m = re.match(r'\s*/\*(.*?)\*/', src, re.S)
        if not m:
            raise ValueError('no ISF header')
        self.header = json.loads(m.group(1))
        self.body = src[m.end():]
        self.description = self.header.get('DESCRIPTION', '')
        self.inputs = []
        for inp in self.header.get('INPUTS', []):
            t = inp['TYPE']
            d = dict(name=inp['NAME'], type=t, label=inp.get('LABEL', inp['NAME']))
            d['group'], d['short'] = group_of(d['label'])
            if t == 'float':
                d['min'], d['max'] = float(inp.get('MIN', 0.0)), float(inp.get('MAX', 1.0))
                d['default'] = float(inp.get('DEFAULT', d['min']))
            elif t == 'bool':
                d['default'] = bool(inp.get('DEFAULT', False))
            elif t in ('long', 'int'):
                d['values'] = inp.get('VALUES') or list(range(int(inp.get('MIN', 0)), int(inp.get('MAX', 1)) + 1))
                d['labels'] = inp.get('LABELS') or [str(v) for v in d['values']]
                d['default'] = int(inp.get('DEFAULT', d['values'][0]))
            elif t == 'color':
                d['default'] = list(inp.get('DEFAULT', [1, 1, 1, 1]))
            elif t == 'point2D':
                d['default'] = list(inp.get('DEFAULT', [0, 0]))
            d['hidden'] = d['name'] in HIDDEN or d['name'].startswith('mat_txt') or t in ('audioFFT', 'audio', 'image')
            self.inputs.append(d)
        self.by_name = {d['name']: d for d in self.inputs}
        # ISF multipass: one persistent target (name, width, height) drawn in pass 0, read by pass 1
        self.state = None
        for ps in self.header.get('PASSES', []) or []:
            if ps.get('TARGET') and ps.get('PERSISTENT'):
                self.state = (ps['TARGET'], max(1, int(float(ps.get('WIDTH', 1)))), max(1, int(float(ps.get('HEIGHT', 1)))))
                break
        # images the shader brings along (ISF "IMPORTED"), path relative to the shader file
        self.imported = {k: os.path.join(os.path.dirname(path), v['PATH'])
                         for k, v in self.header.get('IMPORTED', {}).items() if isinstance(v, dict) and 'PATH' in v}
        self.has_duo = 'mat_duo_role' in self.by_name

    def defaults(self):
        return {d['name']: d['default'] for d in self.inputs if 'default' in d}

    def clean(self, name, value):
        """Coerce a value coming from the UI to the input's type and range."""
        d = self.by_name.get(name)
        if d is None:
            raise KeyError(name)
        t = d['type']
        if t == 'float':
            return min(d['max'], max(d['min'], float(value)))
        if t == 'bool':
            return bool(value)
        if t in ('long', 'int'):
            v = int(value)
            return v if v in d['values'] else d['default']
        if t in ('color', 'point2D'):
            return [float(x) for x in value]
        return value

    def glsl(self):
        decl = []
        for d in self.inputs:
            gt = GLSL_TYPE.get(d['type'])
            if gt is None:
                raise ValueError('unsupported input type %s' % d['type'])
            decl.append('uniform %s %s;' % (gt, d['name']))
        for name in self.imported:
            decl.append('uniform sampler2D %s;' % name)
        body = re.sub(r'\bvoid\s+main\s*\(\s*(void)?\s*\)', 'void isf_main()', self.body, count=1)
        if self.state:
            decl.append('uniform sampler2D %s;' % self.state[0])
        return PRELUDE + '\n'.join(decl) + '\n#line 1\n' + body + (POSTLUDE_STATE if self.state else POSTLUDE)


def load_folder(folder):
    mats, errors = [], []
    for fn in sorted(os.listdir(folder)):
        if fn.lower().endswith('.fs'):
            try:
                mats.append(Material(os.path.join(folder, fn)))
            except Exception as e:                     # bad file: skip it, keep the rest
                errors.append('%s: %s' % (fn, e))
    return mats, errors
