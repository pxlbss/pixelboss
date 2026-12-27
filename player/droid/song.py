"""Songs for timelines (shows): the player plays them itself.

The control page decodes the audio file (mp3, m4a, wav ...) in the browser and uploads it as a 16-bit
WAV into songs/. The player then plays it on this computer's default audio output. The song is the
clock of the show (the blocks change exactly on the song's beats), and while it plays its samples are
also what the shaders hear, so no microphone or line-in is needed.

A song is named by its key: "f:<file>" for a track from the website's private tracks, "l:<file name>"
for an audio file loaded on a device. The key is what a show's "track" points at.
"""
import json
import os
import re
import threading
import wave

import numpy as np

PEAKS_HZ = 100                       # waveform and onset envelope: values per second


def key_of(track):
    """A show's track ({file, title, artist} or {local}) -> song key, or None."""
    if not isinstance(track, dict):
        return None
    if isinstance(track.get('file'), str) and track['file']:
        return 'f:' + track['file']
    if isinstance(track.get('local'), str) and track['local']:
        return 'l:' + track['local']
    return None


def file_of(key):
    """Song key -> file name in songs/ (no path parts, no odd characters)."""
    safe = re.sub(r'[^A-Za-z0-9 ._()+-]+', '_', key.replace(':', '_', 1)).strip(' .')[:120]
    return (safe or 'song') + '.wav'


class Songs:
    """The songs/ folder: which songs are here, their waveforms, and new uploads."""

    def __init__(self, folder):
        self.folder = folder
        self.lock = threading.Lock()
        self.peaks_cache = {}
        self.index_path = os.path.join(folder, 'songs.json')

    def _index(self):
        try:
            with open(self.index_path, encoding='utf-8') as f:
                d = json.load(f)
            return d if isinstance(d, dict) else {}
        except (OSError, ValueError):
            return {}

    def path(self, key):
        return os.path.join(self.folder, file_of(key))

    def has(self, key):
        return bool(key) and os.path.isfile(self.path(key))

    def list(self):
        """[{key, title, seconds}] of the songs on this computer."""
        idx = self._index()
        out = []
        for key, meta in sorted(idx.items(), key=lambda kv: str(kv[1].get('title', kv[0])).lower()):
            if self.has(key):
                out.append({'key': key, 'title': meta.get('title') or key[2:], 'seconds': meta.get('seconds', 0)})
        return out

    def save_upload(self, key, title, stream, length):
        """Store an uploaded WAV (read from stream, length bytes). Returns its duration in seconds."""
        if not (isinstance(key, str) and key[:2] in ('f:', 'l:') and len(key) > 2):
            raise ValueError('bad song key')
        if length <= 44 or length > 600 * 1024 * 1024:
            raise ValueError('the audio file is empty or too long')
        os.makedirs(self.folder, exist_ok=True)
        dst = self.path(key)
        tmp = dst + '.part'
        left = length
        with open(tmp, 'wb') as f:
            while left > 0:
                chunk = stream.read(min(1 << 20, left))
                if not chunk:
                    break
                f.write(chunk)
                left -= len(chunk)
        if left:
            os.remove(tmp)
            raise ValueError('the upload was cut off')
        try:
            with wave.open(tmp, 'rb') as w:
                if w.getsampwidth() != 2 or w.getnchannels() not in (1, 2):
                    raise ValueError('expected 16-bit WAV')
                seconds = w.getnframes() / float(w.getframerate())
        except (wave.Error, EOFError) as e:
            os.remove(tmp)
            raise ValueError('not a WAV file (%s)' % e)
        os.replace(tmp, dst)
        with self.lock:
            idx = self._index()
            idx[key] = {'title': str(title or key[2:])[:120], 'seconds': round(seconds, 2)}
            with open(self.index_path + '.tmp', 'w', encoding='utf-8') as f:
                json.dump(idx, f, indent=1)
            os.replace(self.index_path + '.tmp', self.index_path)
            self.peaks_cache.pop(key, None)
        return seconds

    def peaks(self, key):
        """Waveform (max per 1/100 s) and onset envelope (for tempo detection) of a song."""
        with self.lock:
            if key in self.peaks_cache:
                return self.peaks_cache[key]
        pcm, sr = read_wav(self.path(key))
        mono = pcm.astype(np.float32).mean(axis=1) / 32768.0
        hop = max(1, int(round(sr / PEAKS_HZ)))
        n = len(mono) // hop
        frames = mono[:n * hop].reshape(n, hop)
        peaks = np.abs(frames).max(axis=1)
        lvl = np.log1p(100.0 * np.sqrt((frames * frames).mean(axis=1)))
        env = np.maximum(np.diff(lvl, prepend=lvl[:1]), 0.0)
        out = {'key': key, 'hz': PEAKS_HZ, 'seconds': len(mono) / float(sr),
               'peaks': np.round(peaks, 3).tolist(), 'env': np.round(env, 4).tolist()}
        with self.lock:
            self.peaks_cache = {key: out}             # one at a time is enough (they are large)
        return out


def read_wav(path):
    """16-bit WAV -> (int16 array (frames, 2), sample rate). Kept as int16: half the memory of floats."""
    with wave.open(path, 'rb') as w:
        ch, sr, n = w.getnchannels(), w.getframerate(), w.getnframes()
        raw = w.readframes(n)
    a = np.frombuffer(raw, '<i2')
    a = a[:len(a) // ch * ch].reshape(-1, ch)
    if ch == 1:
        a = np.repeat(a, 2, axis=1)
    return a, sr


class Player:
    """Plays one song on the default output. Its position is the show clock."""

    def __init__(self):
        self.key = None
        self.pcm = None              # int16 (frames, 2)
        self.sr = 44100
        self.pos = 0                 # next frame the sound card gets
        self.playing = False
        self.ended = False
        self.volume = 1.0
        self.lat = 0                 # output latency in frames
        self.out = None
        self.error = ''
        self.loading = None          # key being loaded in the background
        self.lock = threading.Lock()

    @property
    def seconds(self):
        return len(self.pcm) / float(self.sr) if self.pcm is not None else 0.0

    def load(self, key, path):
        """Load a song (in the caller's thread; it takes a moment for long songs)."""
        self.loading = key
        try:
            pcm, sr = read_wav(path)
        except Exception as e:
            with self.lock:
                if self.loading == key:
                    self.loading = None
                    self.error = 'Song could not be loaded: %s' % e
            return False
        with self.lock:
            if self.loading != key:                  # another song was asked for meanwhile
                return False
            self._close()
            self.key, self.pcm, self.sr = key, pcm, sr
            self.pos, self.playing, self.ended, self.error, self.loading = 0, False, False, '', None
        return True

    def unload(self):
        with self.lock:
            self._close()
            self.key, self.pcm, self.loading, self.playing = None, None, None, False

    def _close(self):
        if self.out is not None:
            try:
                self.out.stop()
                self.out.close()
            except Exception:
                pass
            self.out = None
        self.playing = False

    def _callback(self, outdata, frames, t, status):
        pcm = self.pcm
        if pcm is None or not self.playing:
            outdata.fill(0)
            return
        a = self.pos
        chunk = pcm[a:a + frames]
        n = len(chunk)
        outdata[:n] = chunk * (self.volume / 32768.0)
        if n < frames:
            outdata[n:] = 0
            self.ended = True
            self.playing = False
        self.pos = a + n

    def play(self):
        with self.lock:
            if self.pcm is None:
                return False
            if self.pos >= len(self.pcm) - 1:
                self.pos = 0
            self.ended = False
            if self.out is None:
                try:
                    import sounddevice as sd
                except Exception as e:
                    self.error = 'Audio output failed: %s' % e
                    return False
                for attempt in (0, 1):
                    try:
                        self.out = sd.OutputStream(samplerate=self.sr, channels=2, dtype='float32',
                                                   blocksize=512, callback=self._callback)
                        self.out.start()
                        self.lat = int(float(self.out.latency) * self.sr)
                        break
                    except Exception as e:
                        self.out = None
                        dev_sr = 0
                        try:
                            dev_sr = int(sd.query_devices(None, 'output')['default_samplerate'])
                        except Exception:
                            pass
                        if attempt or not dev_sr or dev_sr == self.sr:
                            self.error = 'Audio output failed: %s' % e
                            return False
                        self._resample(dev_sr)           # the sound card wants another rate
            self.error = ''
            self.playing = True
            return True

    def _resample(self, sr):
        """Linear resampling to the sound card's rate (keeps the position in seconds)."""
        n = len(self.pcm)
        m = int(round(n * sr / float(self.sr)))
        x = np.linspace(0, n - 1, m)
        self.pcm = np.stack([np.interp(x, np.arange(n), self.pcm[:, c]) for c in (0, 1)], axis=1).astype('<i2')
        self.pos = int(self.pos * sr / float(self.sr))
        self.sr = sr

    def pause(self):
        with self.lock:
            self.playing = False

    def seek(self, seconds):
        with self.lock:
            if self.pcm is not None:
                self.pos = int(max(0.0, min(self.seconds, seconds)) * self.sr)
                self.ended = False

    def position(self):
        """Seconds of the song that are being heard right now."""
        if self.pcm is None:
            return 0.0
        p = self.pos - (self.lat if self.playing else 0)
        return max(0.0, p / float(self.sr))

    def window(self, n):
        """The last n samples (mono) that are being heard: what the shaders analyse."""
        pcm = self.pcm
        if pcm is None:
            return np.zeros(n, 'f4')
        end = int(self.position() * self.sr)
        a = max(0, end - n)
        x = pcm[a:end].astype(np.float32).mean(axis=1) * (self.volume / 32768.0)
        if len(x) < n:
            x = np.concatenate([np.zeros(n - len(x), 'f4'), x])
        return x.astype('f4')
