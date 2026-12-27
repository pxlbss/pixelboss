"""GPU renderer: evaluates a material once per LED.

The render target is 64 x 30 pixels: x = LED k (data order), y = panel
(atlas order A1..D7). Each fragment looks up the tile coordinate that
LED has in the Matrix layout, so the unmodified Matrix materials paint
exactly the LED they would paint in MadMapper.
"""
import numpy as np

from .geometry import NP, NK, tile_coords
from .isf import FORCED

VERT = """#version 330
in vec2 in_pos;
void main() { gl_Position = vec4(in_pos, 0.0, 1.0); }
"""


def create_context():
    import moderngl
    errors = []
    attempts = [dict(require=330)]
    import sys
    if sys.platform.startswith('linux'):
        attempts.append(dict(require=330, backend='egl'))
    for kw in attempts:
        try:
            return moderngl.create_standalone_context(**kw)
        except Exception as e:
            errors.append(str(e))
    raise RuntimeError('No OpenGL 3.3 context: ' + ' | '.join(errors))


def read_png(path):
    """Minimal PNG reader (8-bit grey / grey+alpha / RGB / RGBA, not interlaced) -> float32 array (h, w, c) in 0..1."""
    import struct
    import zlib
    data = open(path, 'rb').read()
    if data[:8] != b'\x89PNG\r\n\x1a\n':
        raise ValueError('not a PNG: ' + path)
    i, idat, w = 8, b'', None
    while i < len(data):
        n, typ = struct.unpack('>I', data[i:i + 4])[0], data[i + 4:i + 8]
        if typ == b'IHDR':
            w, h, depth, ctype, _, _, inter = struct.unpack('>IIBBBBB', data[i + 8:i + 21])
            if depth != 8 or inter or ctype not in (0, 2, 4, 6):
                raise ValueError('PNG must be 8-bit, not interlaced, not palette: ' + path)
            ch = {0: 1, 2: 3, 4: 2, 6: 4}[ctype]
        elif typ == b'IDAT':
            idat += data[i + 8:i + 8 + n]
        i += 12 + n
    raw = np.frombuffer(zlib.decompress(idat), 'u1').reshape(h, w * ch + 1)
    out = np.zeros((h, w * ch), 'i4')
    prev = np.zeros(w * ch, 'i4')
    for y in range(h):                                      # undo the per-row filters
        f, row = raw[y, 0], raw[y, 1:].astype('i4')
        if f == 1:
            row = row.copy()
            for x in range(ch, len(row)):
                row[x] = (row[x] + row[x - ch]) & 255
        elif f == 2:
            row = (row + prev) & 255
        elif f == 3:
            row = row.copy()
            for x in range(len(row)):
                row[x] = (row[x] + ((row[x - ch] if x >= ch else 0) + prev[x]) // 2) & 255
        elif f == 4:
            row = row.copy()
            for x in range(len(row)):
                a = row[x - ch] if x >= ch else 0
                b, c = prev[x], (prev[x - ch] if x >= ch else 0)
                p = a + b - c
                pa, pb, pc = abs(p - a), abs(p - b), abs(p - c)
                row[x] = (row[x] + (a if pa <= pb and pa <= pc else b if pb <= pc else c)) & 255
        out[y] = row
        prev = row
    return (out.reshape(h, w, ch) / 255.0).astype('f4')


# sub-LED sample positions (in LED spacings) for antialiasing: rotated grids, evenly spread
AA_OFFSETS = {
    2: [(-0.25, -0.25), (0.25, 0.25)],
    4: [(-0.375, -0.125), (0.125, -0.375), (0.375, 0.125), (-0.125, 0.375)],
    8: [((i + 0.5) / 8 - 0.5, (j + 0.5) / 8 - 0.5) for i, j in enumerate((3, 7, 0, 5, 1, 6, 2, 4))],
}

HIST_ROWS = 64
STATE_UNIT = 9                   # texture unit of the persistent pass target (0 fft, 1 LED coords, 2 history, 3.. images)
HIST_SECONDS = 2.0
HIST_LONG_ROWS = 256              # the same rows, 8 s of them, for an audioFFT input named mat_hist_long
HIST_LONG_UNIT = 10
NOTES_UNIT = 11                   # the 12 notes (audio.Notes.tex), for an audioFFT input named mat_notes

class Renderer:
    def __init__(self, ctx=None):
        self.ctx = ctx or create_context()
        self.beat = {}                   # beat uniforms, see set_beat
        self.ear = None                  # function(role, values): beat uniforms of one sphere in the Duo Modes, see duo.py
        self.images = {}                 # imported images: path -> (mtime, texture)
        self.aa = 1                      # samples per LED (1 = off)
        self.aa_motion = False           # spread the samples over the frame time too (motion blur)
        ctx = self.ctx
        self.gpu = '%s / %s' % (ctx.info.get('GL_RENDERER', '?'), ctx.info.get('GL_VERSION', '?'))
        quad = np.array([-1, -1, 1, -1, -1, 1, 1, 1], dtype='f4')
        self.vbo = ctx.buffer(quad.tobytes())
        tc = tile_coords().astype('f4')                    # (30, 64, 2)
        self.ledtc = ctx.texture((NK, NP), 2, tc.tobytes(), dtype='f4')
        import moderngl
        self.ledtc.filter = (moderngl.NEAREST, moderngl.NEAREST)
        self.fft = ctx.texture((32, 1), 1, np.zeros(32, 'f4').tobytes(), dtype='f4')
        self.fft.repeat_x = self.fft.repeat_y = False
        # the last 2 s of the spectrum, newest row first, for shaders with an audioFFT input named
        # mat_hist (in MadMapper that input simply gets the current spectrum)
        self.hist_rows = np.zeros((HIST_LONG_ROWS, 32), 'f4')
        self.hist_t = 0.0
        self.hist = ctx.texture((32, HIST_ROWS), 1, self.hist_rows[:HIST_ROWS].tobytes(), dtype='f4')
        self.hist.repeat_x = self.hist.repeat_y = False
        self.hist_long = ctx.texture((32, HIST_LONG_ROWS), 1, self.hist_rows.tobytes(), dtype='f4')
        self.hist_long.repeat_x = self.hist_long.repeat_y = False
        self.notes = ctx.texture((12, 8), 1, np.zeros((8, 12), 'f4').tobytes(), dtype='f4')
        self.notes.filter = (moderngl.NEAREST, moderngl.NEAREST)
        self.notes.repeat_x = self.notes.repeat_y = False
        # Game of Life cells (one texel per LED: x = LED number, y = panel), for an image input named mat_life
        self.life = ctx.texture((NK, NP), 4, np.zeros((NP, NK, 4), 'f4').tobytes(), dtype='f4')
        self.life.filter = (moderngl.NEAREST, moderngl.NEAREST)
        self.fbos = []
        self.programs = {}                                 # material name -> (prog, vao)
        self.states = {}                                   # material name -> [tex, tex, fbo, fbo, current, last frame]
        self.compile_errors = {}

    def _fbo(self, slot):
        while len(self.fbos) <= slot:
            tex = self.ctx.texture((NK, NP), 4, dtype='f4')
            self.fbos.append(self.ctx.framebuffer(color_attachments=[tex]))
        return self.fbos[slot]

    def compile(self, mat):
        try:
            prog = self.ctx.program(vertex_shader=VERT, fragment_shader=mat.glsl())
        except Exception as e:
            self.compile_errors[mat.name] = str(e)
            return False
        vao = self.ctx.vertex_array(prog, [(self.vbo, '2f', 'in_pos')])
        self.programs[mat.name] = (prog, vao)
        self.compile_errors.pop(mat.name, None)
        return True

    def _state_pass(self, mat, prog, vao, frame):
        """ISF pass 0 into a persistent float target (ping-pong), once per frame; leaves it bound at STATE_UNIT."""
        name, w, h = mat.state
        st = self.states.get(mat.name)
        if st is None or st[0].size != (w, h):
            import moderngl
            texs = []
            for _ in range(2):
                tx = self.ctx.texture((w, h), 4, np.zeros(w * h * 4, 'f4').tobytes(), dtype='f4')
                tx.filter = (moderngl.NEAREST, moderngl.NEAREST)
                tx.repeat_x = tx.repeat_y = False
                texs.append(tx)
            st = [texs[0], texs[1], self.ctx.framebuffer(color_attachments=[texs[0]]), self.ctx.framebuffer(color_attachments=[texs[1]]), 0, -1]
            self.states[mat.name] = st
        if name in prog:
            prog[name].value = STATE_UNIT
        if st[5] != frame:                                 # crossfades and two spheres render the same frame twice
            cur = st[4]
            st[3 - cur].use()
            self.ctx.viewport = (0, 0, w, h)
            st[cur].use(location=STATE_UNIT)
            if 'PASSINDEX' in prog:
                prog['PASSINDEX'].value = 0
            if 'RENDERSIZE' in prog:
                prog['RENDERSIZE'].value = (float(w), float(h))
            vao.render(mode=self.ctx.TRIANGLE_STRIP)
            st[4] = 1 - cur
            st[5] = frame
            if 'PASSINDEX' in prog:
                prog['PASSINDEX'].value = 1
            if 'RENDERSIZE' in prog:
                prog['RENDERSIZE'].value = (48.0, 40.0)
        st[st[4]].use(location=STATE_UNIT)

    def image(self, path):
        """Texture for an image a shader imports (loaded once, reloaded when the file changes)."""
        import os
        mt = os.path.getmtime(path)
        cached = self.images.get(path)
        if cached and cached[0] == mt:
            return cached[1]
        img = read_png(path)[::-1]                          # GL: first row at the bottom, so IMG_NORM_PIXEL(y=1) = top
        h, w, ch = img.shape
        tex = self.ctx.texture((w, h), ch, np.ascontiguousarray(img).tobytes(), dtype='f4')
        tex.repeat_x = tex.repeat_y = False
        if cached:
            cached[1].release()
        self.images[path] = (mt, tex)
        return tex

    def set_life(self, cells):
        self.life.write(np.ascontiguousarray(cells, dtype='f4').tobytes())

    def set_fft(self, bins):
        self.fft.write(np.asarray(bins, dtype='f4').tobytes())

    def push_history(self, bins, dt):
        self.hist_t += dt * HIST_ROWS / HIST_SECONDS
        n = min(int(self.hist_t), HIST_ROWS)
        if n:
            self.hist_t -= n
            self.hist_rows = np.roll(self.hist_rows, n, axis=0)
            self.hist_rows[:n] = np.asarray(bins, 'f4')
            self.hist.write(self.hist_rows[:HIST_ROWS].tobytes())
            self.hist_long.write(self.hist_rows.tobytes())

    def set_instruments(self, inst):
        """Kick / snare / hat hits (pulse, seconds since the hit, activity, hits so far) for shaders that declare them."""
        for name, i in zip(('kick', 'snare', 'hat'), inst):
            self.beat['mat_' + name] = float(i.pulse)
            self.beat['mat_' + name + '_age'] = float(i.age)
            self.beat['mat_' + name + '_act'] = float(i.act)

    def set_notes(self, tex):
        self.notes.write(np.ascontiguousarray(tex, dtype='f4').tobytes())

    def set_beat(self, onset, ages, onset_count, beat, level, water=0.0, spin=(0.0, 0.0, 0.0)):
        """Beat values for shaders that declare them (see isf.BEAT)."""
        self.beat.update({'mat_host_beat': True, 'mat_onset': float(onset), 'mat_onset_age': float(ages[0]),
                     'mat_onset_age2': float(ages[1]), 'mat_onset_age3': float(ages[2]), 'mat_onset_age4': float(ages[3]),
                     'mat_onset_count': float(onset_count % 1000),
                     'mat_beat': float(beat), 'mat_level': float(level), 'mat_water': float(water),
                     'mat_spin_bass': float(spin[0]), 'mat_spin_mid': float(spin[1]), 'mat_spin_high': float(spin[2])})

    def render(self, mat, values, t, dt, frame, role=0, slot=0):
        """Returns float RGB array (30, 64, 3) in 0..1. With antialiasing on, the average of several
        samples spread over each LED's patch of the ball (and, with motion blur, over the frame time)."""
        if mat.name not in self.programs:
            return np.zeros((NP, NK, 3), 'f4')
        offs = AA_OFFSETS.get(self.aa)
        if not offs or 'mat_mx_aa_x' not in self.programs[mat.name][0]:
            return self._render1(mat, values, t, dt, frame, role, slot)
        acc = np.zeros((NP, NK, 3), 'f4')
        n = len(offs)
        for k, (ox, oy) in enumerate(offs):
            v = dict(values, mat_mx_aa_x=ox, mat_mx_aa_y=oy)
            tk = t - dt * (k + 0.5) / n if self.aa_motion else t
            acc += self._render1(mat, v, tk, dt, frame, role, slot)
        return acc / n

    def _render1(self, mat, values, t, dt, frame, role=0, slot=0):
        prog, vao = self.programs[mat.name]
        fbo = self._fbo(slot)
        fbo.use()
        self.ctx.viewport = (0, 0, NK, NP)
        u = dict(values)
        u.update(FORCED)
        u.update(self.beat)
        if mat.has_duo:
            u['mat_duo_role'] = role
            if self.ear and not mat.state:           # a shader with a memory shares it: it sorts the hits itself
                u.update(self.ear(role, values))
        u.update(TIME=t, TIMEDELTA=dt, FRAMEINDEX=frame, RENDERSIZE=(48.0, 40.0), PASSINDEX=1 if mat.state else 0)
        for name, v in u.items():
            if name not in prog:
                continue
            try:
                if isinstance(v, (list, tuple)):
                    prog[name].value = tuple(float(x) for x in v)
                elif isinstance(v, bool):
                    prog[name].value = v
                else:
                    prog[name].value = v
            except Exception:
                pass                                    # type mismatch on an unused uniform
        self.ledtc.use(location=1)
        if 'u_ledtc' in prog:
            prog['u_ledtc'].value = 1
        self.fft.use(location=0)
        self.hist.use(location=2)
        self.hist_long.use(location=HIST_LONG_UNIT)
        self.notes.use(location=NOTES_UNIT)
        for d in mat.inputs:
            if d['type'] in ('audioFFT', 'audio') and d['name'] in prog:
                unit = {'mat_hist': 2, 'mat_hist_long': HIST_LONG_UNIT, 'mat_notes': NOTES_UNIT}.get(d['name'], 0)
                prog[d['name']].value = unit
        if 'mat_life' in prog:
            self.life.use(location=8)
            prog['mat_life'].value = 8
        for k, (name, path) in enumerate(mat.imported.items()):
            if name in prog:
                try:
                    self.image(path).use(location=3 + k)
                    prog[name].value = 3 + k
                except Exception:
                    pass                                    # missing / unreadable image: the shader sees black
        if mat.state:
            self._state_pass(mat, prog, vao, frame)
            fbo.use()
            self.ctx.viewport = (0, 0, NK, NP)
        vao.render(mode=self.ctx.TRIANGLE_STRIP)
        data = np.frombuffer(fbo.read(components=4, dtype='f4'), dtype='f4').reshape(NP, NK, 4)
        return np.clip(np.nan_to_num(data[..., :3]), 0.0, 1.0)
