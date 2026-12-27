"""Audio input, the 32-band spectrum the materials read as mat_fft, and beat detection.

Spectrum: 2048-point FFT with a Blackman window, 32 mel bands from 40 Hz
to 12 kHz (triangular filters, spaced the way we hear pitch), automatic
gain (the band levels follow the recent loudness, so quiet rooms and loud
clubs both use the full range; the Gain slider is a trim on top), then
^1.6 * 1.2 and fast attack / slow release as before.

Beat: spectral flux (how much the bands rose since the last frame) against
an adaptive threshold gives onsets; the autocorrelation of the flux over
the last 8 s gives the tempo, folded into 80-160 BPM.
"""
import math
import random
import threading
import numpy as np

NB = 32
NFFT = 2048
FMIN, FMAX = 40.0, 12000.0
RANGE_DB = 30.0        # dynamic range shown, below the tracked loudness
FLOOR_DB = -65.0       # the tracked loudness never drops below this, so silence stays dark
DECAY_DB = 1.5         # how fast the tracked loudness falls (dB per second)
ENV_HZ = 100           # onset envelope sample rate for the tempo estimate
ENV_SECONDS = 8.0
VOTES = 20             # the tempo is the one most of the last 20 estimates (10 s) agree on


def mel_bank(sr, nfft=NFFT, nb=NB, fmin=FMIN, fmax=FMAX):
    """(nb, nfft/2+1) triangular mel filters, each normalised to sum 1."""
    mel = lambda f: 2595.0 * np.log10(1.0 + f / 700.0)
    inv = lambda m: 700.0 * (10.0 ** (m / 2595.0) - 1.0)
    edges = inv(np.linspace(mel(fmin), mel(min(fmax, sr / 2.0)), nb + 2))
    freqs = np.arange(nfft // 2 + 1) * sr / nfft
    w = np.zeros((nb, len(freqs)), 'f4')
    for i in range(nb):
        lo, c, hi = edges[i:i + 3]
        w[i] = np.clip(np.minimum((freqs - lo) / (c - lo), (hi - freqs) / (hi - c)), 0, None)
        if w[i].sum() == 0:                      # narrower than one FFT bin: take the nearest bin
            w[i, np.argmin(abs(freqs - c))] = 1.0
    return w / w.sum(axis=1, keepdims=True)


def list_devices():
    try:
        import sounddevice as sd
        out = []
        for i, d in enumerate(sd.query_devices()):
            if d.get('max_input_channels', 0) > 0:
                out.append({'index': i, 'name': d['name'], 'channels': d['max_input_channels']})
        return out, None
    except Exception as e:
        return [], str(e)


class Instrument:
    """Hits of one instrument from the flux of its own mel bands (kick: low, snare/clap: mid, hats: high)."""

    def __init__(self, lo, hi, gap, k):
        self.lo, self.hi, self.gap, self.k = lo, hi, gap, k   # bands, shortest time between hits, threshold in std devs
        self.mean = self.var = 0.0
        self.pulse = 0.0             # 1 on a hit, then decays
        self.age = 10.0              # seconds since the last hit
        self.count = 0
        self.act = 0.0               # how much the instrument is playing lately (0 .. 1, fades over ~4 s)

    def update(self, cur, prev, dt, block=None):
        flux = float(np.maximum(cur[self.lo:self.hi] - prev[self.lo:self.hi], 0).sum()) / (self.hi - self.lo)
        a = min(1.0, dt / 1.5)
        d = flux - self.mean
        self.mean += a * d
        self.var += a * (d * d - self.var)
        self.age = min(self.age + dt, 10.0)
        self.pulse *= math.exp(-dt / 0.15)
        self.act *= math.exp(-dt / 4.0)
        masked = block is not None and block.age < 0.03          # a clap also splashes into the hat band
        if flux > self.mean + self.k * math.sqrt(self.var) and flux > 0.04 and self.age > self.gap and not masked:
            self.pulse, self.age = 1.0, 0.0
            self.count += 1
            self.act += (1.0 - self.act) * 0.3


class Notes:
    """The lubdub badge's note wheel analysis (its ChromaAnalyser, notesFrame and notesUpdate): the
    12 pitch classes (C = 0) in three octave bands, 55-262, 262-1047 and 1047-4186 Hz, from an
    8192-point FFT (6 Hz bins at 48 kHz). Per note a level that rises in 30 ms and falls in 0.35 s,
    gated by how tonal the band is (a few notes standing out) and its loudness; a flare when a note
    comes in; and the song's key, built up over ~8 s. tex(): (8, 12) float rows: 0-2 the levels
    (low, mid, high octave band), 3-5 the flares, 6 the key (strongest note 1), 7 is 2 while the analysis runs."""
    N = 8192
    THR, DECAY = 0.35, 0.35

    def __init__(self):
        self.sr = None
        self.tgt = np.zeros((3, 12))
        self.v = np.zeros((3, 12))
        self.fl = np.zeros((3, 12))
        self.key = np.zeros(12)
        self.live = False

    def _setup(self, sr):
        self.sr = sr
        f = np.arange(self.N // 2 + 1) * sr / self.N
        self.M = np.zeros((36, len(f)), 'f4')
        for k in np.nonzero((f >= 55.0) & (f < 4186.0))[0]:
            m = 69.0 + 12.0 * math.log2(f[k] / 440.0)          # MIDI note number
            n = int(round(m))
            w = 1.0 - 2.0 * abs(m - n)                          # bins near a note's centre count most
            if w > 0.05:
                o = 0 if f[k] < 262.0 else (1 if f[k] < 1047.0 else 2)
                self.M[o * 12 + n % 12, k] = w * w
        self.win = np.hanning(self.N).astype('f4')

    def frame(self, buf, sr, dt, levels):
        """A new analysis from the last N samples; levels = bass, mids, treble 0..1."""
        self.live = True
        if sr != self.sr:
            self._setup(sr)
        x = (buf - buf.mean()) * self.win
        chroma = (self.M @ (np.abs(np.fft.rfft(x)) ** 2)).reshape(3, 12)
        a = min(1.0, dt / 8.0)
        for o in range(3):
            mx, sm = chroma[o].max(), chroma[o].sum()
            if mx <= 0:
                t = np.zeros(12)
            else:
                tonal = min(1.0, max(0.0, (mx / (sm / 12.0) - 3.2) / 4.0))   # noise: the strongest of 12 is ~3x their mean
                t = np.maximum(0.0, (chroma[o] / mx - self.THR) / (1 - self.THR)) ** 1.5 * tonal * (0.25 + 0.75 * levels[o])
            self.fl[o][t - self.tgt[o] > 0.3] = 1.0          # a new note
            self.tgt[o] = t
            self.key += (t - self.key) * a

    def update(self, dt):
        up = self.tgt > self.v
        self.v += (self.tgt - self.v) * np.where(up, min(1.0, dt / 0.03), min(1.0, dt / self.DECAY))
        self.fl *= math.exp(-dt / 0.25)

    def clear(self):
        self.tgt[:] = 0
        self.live = False

    def tex(self):
        return np.vstack([self.v, self.fl, self.key / max(self.key.max(), 1e-6), np.full(12, 2.0 if self.live else 0.0)]).astype('f4')   # the last row = 2: the analysis runs


class Audio:
    def __init__(self):
        self.source = 'sim'          # 'sim', 'input', 'off'
        self.device = None
        self.gain = 1.0              # trim on top of the automatic gain (1 = none)
        self.status = 'Simulated beat (124 BPM)'
        self.error = ''
        self.stream = None
        self.sr = 48000
        self.ring = np.zeros(max(NFFT * 2, Notes.N), 'f4')
        self.wpos = 0
        self.lock = threading.Lock()
        self.win = np.blackman(NFFT).astype('f4')
        self.smooth_pow = None
        self.bank = None
        self.peak_band = np.full(NB, FLOOR_DB, 'f4')
        self.peak_all = FLOOR_DB
        self.fft = np.zeros(NB, 'f4')
        self.sm = np.zeros(NB, 'f4')
        self.sim_t = 0.0
        self.listen = False          # play the simulated beat through the speakers
        self.out = None              # output stream while listening
        self.out_n = 0               # samples played: the simulation's clock while listening
        self.out_sr = 48000
        self.out_lat = 0.0
        self.level = 0.0
        self.water = 0.0             # slow loudness: fills in ~3 s of loud music, drains in ~8 s
        self.spin = np.zeros(3)      # running phases of bass / mid / treble: they advance as fast as the band is loud
        # beat detection
        self.inst = [Instrument(0, 3, 0.12, 1.6),     # kick: 40-300 Hz
                     Instrument(8, 17, 0.1, 1.8),     # snare / clap: ~0.9-2.8 kHz
                     Instrument(23, 32, 0.06, 1.5)]   # hats: ~5-12 kHz
        self.prev = np.zeros(NB, 'f4')
        self.flux_mean = 0.0
        self.flux_var = 0.0
        self.since_onset = 1.0
        self.ages = [10.0] * 4       # seconds since each of the last 4 onsets, newest first
        self.onset = 0.0             # 1 at an onset, then decays: for flashes
        self.onset_count = 0         # goes up by one per onset (the engine watches it)
        self.env = np.zeros(int(ENV_HZ * ENV_SECONDS), 'f4')
        self.env_acc = 0.0
        self.tempo_t = 0.0
        self.bpm_est = None          # the accepted tempo
        self.bpm_raw = None          # the latest estimate (can jump to 2/3, 4/5 ... for a moment)
        self.recent = []             # the last VOTES raw estimates
        self.bpm_conf = 0.0
        self.song = None             # song.Player: while a timeline's song plays, the shaders hear the song
        self.bank_sr = None
        self.notes = Notes()         # the 12 notes in three octave bands (Note Wheel)

    # ---------- input ----------
    def _callback(self, indata, frames, t, status):
        x = indata.mean(axis=1) if indata.ndim > 1 else indata
        n = len(x)
        with self.lock:
            end = self.wpos + n
            if end <= len(self.ring):
                self.ring[self.wpos:end] = x
            else:
                k = len(self.ring) - self.wpos
                self.ring[self.wpos:] = x[:k]
                self.ring[:n - k] = x[k:]
            self.wpos = end % len(self.ring)

    def stop(self):
        if self.stream is not None:
            try:
                self.stream.stop()
                self.stream.close()
            except Exception:
                pass
            self.stream = None

    # ---------- hearing the simulated beat ----------
    def set_listen(self, on):
        """Play the simulated beat (kick, hats, pad) on the default output, in time with what the shaders get."""
        self.listen = bool(on)
        self._stop_out()
        if self.listen and self.source == 'sim':
            try:
                import sounddevice as sd
                self.out_sr = int(sd.query_devices(None, 'output')['default_samplerate'])
                self.out_n = int(self.sim_t * self.out_sr)        # carry on from where the simulation is
                self.out = sd.OutputStream(samplerate=self.out_sr, channels=1, dtype='float32',
                                           blocksize=512, callback=self._play)
                self.out.start()
                self.out_lat = float(self.out.latency)
            except Exception as e:
                self.error = 'Audio output failed: %s' % e
                self.out = None

    def _stop_out(self):
        if self.out is not None:
            try:
                self.out.stop()
                self.out.close()
            except Exception:
                pass
            self.out = None

    def _play(self, outdata, frames, t, status):
        ts = (self.out_n + np.arange(frames)) / self.out_sr
        self.out_n += frames
        beat = 60 / 124
        n = np.floor(ts / beat)
        tk = ts - n * beat                                         # seconds since the kick
        soft = np.where(n % 16 == 15, 0.3, 1.0)
        kick = np.sin(2 * np.pi * (45 * tk + 100 / 30 * (1 - np.exp(-30 * tk)))) * np.exp(-tk * 9) * soft
        th = (ts + beat / 2) % beat                                 # seconds since the hat (off-beats)
        noise = np.random.uniform(-1, 1, frames)
        hat = np.diff(noise, prepend=noise[0]) * np.exp(-th * 60) * 0.25
        pad = (0.35 + 0.25 * np.sin(ts * 0.7) + 0.15 * np.sin(ts * 1.9)) * \
            (np.sin(2 * np.pi * 220 * ts) + np.sin(2 * np.pi * 261.6 * ts) + np.sin(2 * np.pi * 329.6 * ts)) * 0.03
        outdata[:, 0] = np.clip((kick * 0.7 + hat + pad) * 0.6, -1, 1)

    def set_source(self, source, device=None):
        self.stop()
        self._stop_out()
        self.error = ''
        self.source = source
        self.device = device
        if source == 'sim':
            self.status = 'Simulated beat (124 BPM)'
        elif source == 'off':
            self.status = 'Audio off'
        elif source == 'input':
            try:
                import sounddevice as sd
                info = sd.query_devices(device, 'input')
                self.sr = int(info['default_samplerate'])
                ch = min(2, int(info['max_input_channels']))
                self.stream = sd.InputStream(device=device, channels=ch, samplerate=self.sr,
                                             blocksize=512, dtype='float32', callback=self._callback)
                self.stream.start()
                self.status = 'Input: %s' % info['name']
            except Exception as e:
                self.error = 'Audio input failed: %s' % e
                self.status = 'Simulated beat (input failed)'
                self.source = 'sim'
        self.smooth_pow = None
        self.bank = None
        self.bank_sr = None
        self.peak_band[:] = FLOOR_DB
        self.peak_all = FLOOR_DB
        self.env[:] = 0
        self.bpm_est, self.bpm_raw, self.recent, self.bpm_conf = None, None, [], 0.0
        if self.listen and source == 'sim':
            self.set_listen(True)

    # ---------- spectrum ----------
    def _sim(self, dt):
        if self.out is not None:                                    # listening: follow the sound card, so what
            self.sim_t = self.out_n / self.out_sr - self.out_lat    # the ball shows is what you hear right now
        else:
            self.sim_t += dt
        t = self.sim_t
        beat = 60 / 124
        ph = (t % beat) / beat
        bar = math.floor(t / beat)
        kick = math.exp(-ph * 7) * (0.3 if bar % 16 == 15 else 1)
        hat = math.exp(-((ph + 0.5) % 1) * 18) * 0.8
        pad = 0.35 + 0.25 * math.sin(t * 0.7) + 0.15 * math.sin(t * 1.9)
        x = np.arange(NB) / (NB - 1)
        r = np.array([random.random() for _ in range(NB)])
        r2 = np.array([random.random() for _ in range(NB)])
        self.fft[:] = (kick * np.exp(-x / 0.07) * 1.1 + pad * np.exp(-((x - 0.3) / 0.14) ** 2) * (0.7 + 0.3 * r)
                       + hat * np.exp(-((x - 0.72) / 0.18) ** 2) + 0.05 * r2)

    def _live(self, dt):
        with self.lock:
            buf = np.concatenate([self.ring[self.wpos:], self.ring[:self.wpos]])
        self._analyse(buf[-NFFT:], self.sr, dt)
        self.notes.frame(buf[-Notes.N:], self.sr, dt, self.bands())

    def _analyse(self, buf, sr, dt):
        if self.bank is None or self.bank_sr != sr:
            self.bank, self.bank_sr = mel_bank(sr), sr
        pw = (np.abs(np.fft.rfft(buf * self.win)) / NFFT) ** 2
        if self.smooth_pow is None:
            self.smooth_pow = pw
        self.smooth_pow = 0.5 * self.smooth_pow + 0.5 * pw
        db = 10 * np.log10(np.maximum(self.bank @ self.smooth_pow, 1e-20))
        # automatic gain: the tracked loudness jumps up at once and falls slowly; each band is
        # measured against a mix of the overall and its own loudness, so treble stays visible
        fall = DECAY_DB * dt
        self.peak_band = np.maximum(db, self.peak_band - fall)
        self.peak_all = max(float(db.max()), self.peak_all - fall)
        ref = np.maximum(0.6 * self.peak_all + 0.4 * self.peak_band, FLOOR_DB)
        trim = 10 * math.log10(max(self.gain, 1e-3))
        v = np.clip((db - ref + trim + RANGE_DB) / RANGE_DB, 0, 1)
        self.fft[:] = (v ** 1.6) * 1.2

    def _beat(self, dt):
        """Onsets from spectral flux, tempo from its autocorrelation."""
        flux = float(np.maximum(self.fft - self.prev, 0).sum())
        kick, snare, hat = self.inst
        kick.update(self.fft, self.prev, dt)
        snare.update(self.fft, self.prev, dt)
        hat.update(self.fft, self.prev, dt, block=snare)
        self.prev[:] = self.fft
        a = min(1.0, dt / 1.0)                                  # about 1 s of history
        d = flux - self.flux_mean
        self.flux_mean += a * d
        self.flux_var += a * (d * d - self.flux_var)
        self.since_onset += dt
        self.ages = [min(a + dt, 10.0) for a in self.ages]
        self.onset *= math.exp(-dt / 0.2)
        if flux > self.flux_mean + 1.5 * math.sqrt(self.flux_var) and flux > 0.3 and self.since_onset > 0.1:
            self.onset, self.since_onset = 1.0, 0.0
            self.ages = [0.0] + self.ages[:3]
            self.onset_count += 1
        # onset envelope on a fixed 100 Hz grid, whatever the frame rate
        self.env_acc += dt * ENV_HZ
        n = min(int(self.env_acc), len(self.env))
        if n:
            self.env_acc -= n
            self.env = np.roll(self.env, -n)
            self.env[-n:] = max(0.0, flux - self.flux_mean)
        self.tempo_t += dt
        if self.tempo_t >= 0.5:
            self.tempo_t = 0.0
            self._tempo()

    def _tempo(self):
        e = self.env - self.env.mean()
        e0 = float((e * e).sum())
        if e0 <= 1e-9:
            self.bpm_est, self.bpm_conf = None, 0.0
            return
        lo, hi = int(ENV_HZ * 60 / 180), int(ENV_HZ * 60 / 60) + 1     # 60..180 BPM
        lags = np.arange(lo, hi + 2)
        ac = np.array([(e[l:] * e[:-l]).sum() for l in lags]) / e0
        bpm = 60.0 * ENV_HZ / lags
        score = ac * np.exp(-0.5 * (np.log2(bpm / 120.0) / 1.0) ** 2)   # mild preference for ~120
        k = int(np.argmax(score[1:-1])) + 1
        y0, y1, y2 = ac[k - 1], ac[k], ac[k + 1]                          # parabolic refinement
        den = y0 - 2 * y1 + y2
        off = 0.5 * (y0 - y2) / den if abs(den) > 1e-9 else 0.0
        lag = lags[k] + max(-0.5, min(0.5, off))                         # stay between the neighbours
        est = 60.0 * ENV_HZ / lag
        if not (40.0 <= est <= 400.0):
            return
        while est < 80:
            est *= 2
        while est > 160:
            est /= 2
        est, self.bpm_conf = round(est, 1), float(max(0.0, y1))
        self.bpm_raw = est
        # vote: the estimate with the most others within 3 % wins; it needs at least 4 of them
        # (2 s), and brief jumps to 2/3 or 4/5 of the tempo are outvoted
        self.recent = (self.recent + [est])[-VOTES:]
        r = np.array(self.recent)
        votes = (abs(r[:, None] / r[None, :] - 1) < 0.03).sum(axis=1)
        k = int(np.argmax(votes))
        if votes[k] >= 4:
            near = r[abs(r / r[k] - 1) < 0.03]
            self.bpm_est = round(float(np.median(near)), 1)

    def update(self, dt):
        song = self.song
        if song is not None and song.playing:
            buf = song.window(Notes.N)
            self._analyse(buf[-NFFT:], song.sr, dt)
            self.notes.frame(buf, song.sr, dt, self.bands())
        elif self.source == 'sim':
            self._sim(dt)
            self.notes.clear()
        elif self.source == 'input' and self.stream is not None:
            self._live(dt)
        else:
            self.fft[:] = 0
            self.notes.clear()
        self.notes.update(dt)
        self._beat(dt)
        up = self.fft > self.sm
        self.sm += (self.fft - self.sm) * np.where(up, 0.6, 0.12)
        self.level = float(self.sm.mean())
        target = min(1.0, self.level / 0.6)
        self.water += (target - self.water) * min(1.0, dt / (3.0 if target > self.water else 8.0))
        s = np.minimum(self.sm, 1.0)
        self.spin = (self.spin + dt * np.array([s[0:4].mean(), s[8:16].mean(), s[20:30].mean()])) % 1000.0
        return np.minimum(self.sm, 1.0)

    def bands(self):
        s = self.sm
        return [float(min(1, s[0:3].mean())), float(min(1, s[5:13].mean())), float(min(1, s[17:28].mean()))]
