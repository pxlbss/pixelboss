"""Playlists and shows from the Library tab of droid.polydisco.com.

The website keeps presets, playlists and shows (timelines) in one shared library. The player reads it
(read-only, no password needed) and turns every playlist and show into a "sequence": a list of looks,
each with its own length in beats. Exported files from the website (droid-playlist-*.json,
droid-show-*.json) can be imported the same way, so it also works without internet.

A sequence:
    {'id', 'name', 'kind': 'playlist' | 'show', 'source': 'library' | 'file', 'bpm',
     'fade_beats' (playlists) or 'fade_s' (shows),
     'items': [{'name', 'shader', 'values', 'beats'}]}
"""
import hashlib
import json
import time
import urllib.request

LIBRARY_URL = 'https://droid.polydisco.com/library/'


def _num(x, lo, hi, default):
    try:
        x = float(x)
    except (TypeError, ValueError):
        return default
    if x != x:                                   # NaN
        return default
    return max(lo, min(hi, x))


def _look(p):
    """Website preset ({fam, vals} in the library, {shader, values} in exports) -> (shader, values)."""
    shader = p.get('shader') or p.get('fam')
    values = p.get('values', p.get('vals'))
    if not isinstance(shader, str) or not shader:
        return None
    return shader, values if isinstance(values, dict) else {}


def _item(name, look, beats):
    return {'name': str(name)[:60], 'shader': look[0], 'values': look[1], 'beats': beats}


def _playlist(pl, preset_of, source, sid):
    items = []
    for it in pl.get('items') or []:
        if not isinstance(it, dict):
            continue
        p = preset_of(it.get('preset'))
        look = _look(p) if p else None
        if look:
            items.append(_item(p.get('name', look[0]), look, _num(it.get('beats'), 1, 4096, 32)))
    return {'id': sid, 'name': str(pl.get('name') or 'Playlist')[:60], 'kind': 'playlist', 'source': source,
            'by': str(pl.get('by') or '')[:20], 'bpm': _num(pl.get('bpm'), 40, 240, 124),
            'fade_beats': _num(pl.get('fade', pl.get('fade_beats')), 0, 16, 2), 'items': items}


def _show(name, by, bpm, fade, dur_beats, cues, source, sid):
    """cues: [(start_beat, preset_name, look)] in any order. Each block runs until the next one starts,
    the last one until the end of the song."""
    cues = sorted((c for c in cues if c[2]), key=lambda c: c[0])
    items = []
    for k, (start, pname, look) in enumerate(cues):
        end = cues[k + 1][0] if k + 1 < len(cues) else max(dur_beats, start + 1)
        if end - start >= 0.25:
            items.append(_item(pname, look, end - start))
    return {'id': sid, 'name': str(name or 'Show')[:60], 'kind': 'show', 'source': source, 'by': str(by or '')[:20],
            'bpm': bpm, 'fade_s': fade, 'lead_beats': cues[0][0] if cues else 0.0, 'items': items}


def from_library(lib):
    """The website's library JSON -> (presets, sequences)."""
    presets = [p for p in lib.get('presets') or [] if isinstance(p, dict) and isinstance(p.get('id'), str)]
    by_id = {p['id']: p for p in presets}
    seqs = []
    for pl in lib.get('playlists') or []:
        if isinstance(pl, dict) and isinstance(pl.get('id'), str):
            seqs.append(_playlist(pl, by_id.get, 'library', 'lib-pl-' + pl['id']))
    for sh in lib.get('shows') or []:
        if not (isinstance(sh, dict) and isinstance(sh.get('id'), str)):
            continue
        bpm = _num(sh.get('bpm'), 40, 240, 124)
        offset = _num(sh.get('offset'), -10, 600, 0)
        dur_beats = (_num(sh.get('dur'), 5, 7200, 240) - offset) * bpm / 60.0
        cues = []
        for b in sh.get('blocks') or []:
            p = by_id.get(b.get('preset')) if isinstance(b, dict) else None
            if p:
                cues.append((_num(b.get('start'), -1e6, 1e6, 0), p.get('name', ''), _look(p)))
        seqs.append(_show(sh.get('name'), sh.get('by'), bpm, _num(sh.get('fade'), 0, 10, 1), dur_beats,
                          cues, 'library', 'lib-sh-' + sh['id']))
    out = [{'id': p['id'], 'name': str(p.get('name', ''))[:60], 'by': str(p.get('by') or '')[:20],
            'shader': _look(p)[0], 'values': _look(p)[1]} for p in presets if _look(p)]
    return out, seqs


def from_file(data):
    """An exported droid-playlist / droid-show file -> sequence. Raises ValueError if it is neither."""
    if not isinstance(data, dict):
        raise ValueError('not a Droid playlist or show file')
    sid = 'file-' + hashlib.sha1(json.dumps(data, sort_keys=True).encode()).hexdigest()[:12]
    fmt = data.get('format')
    if fmt == 'droid-playlist':
        presets = data.get('presets') if isinstance(data.get('presets'), dict) else {}
        def preset_of(name):
            p = presets.get(name)
            return dict(p, name=name) if isinstance(p, dict) else None
        seq = _playlist(data, preset_of, 'file', sid)
    elif fmt == 'droid-show':
        bpm = _num(data.get('bpm'), 40, 240, 124)
        first = _num(data.get('first_beat'), -10, 600, 0)
        dur_beats = (_num(data.get('duration'), 1, 7200, 240) - first) * bpm / 60.0
        cues = [(_num(c.get('beat'), -1e6, 1e6, 0), c.get('preset', ''), _look(c))
                for c in data.get('cues') or [] if isinstance(c, dict)]
        seq = _show(data.get('name'), '', bpm, _num(data.get('fade'), 0, 10, 1), dur_beats, cues, 'file', sid)
    else:
        raise ValueError('not a Droid playlist or show file')
    if not seq['items']:
        raise ValueError('"%s" has no entries the player can use' % seq['name'])
    return seq


def fetch(url=LIBRARY_URL, timeout=10):
    """Download the library. Returns the parsed JSON or raises with a readable message."""
    req = urllib.request.Request(url + ('&' if '?' in url else '?') + 't=%d' % int(time.time()),
                                 headers={'User-Agent': 'DroidPlayer', 'Accept': 'application/json'})
    with urllib.request.urlopen(req, timeout=timeout) as r:
        body = r.read()
        if r.status != 200:
            raise ValueError('the server answered %d' % r.status)
    try:
        data = json.loads(body)
    except ValueError:
        raise ValueError('the server did not send the library (maybe a bot check page)')
    if not isinstance(data, dict) or 'presets' not in data:
        raise ValueError('unexpected answer from the server')
    return data
