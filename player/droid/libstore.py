"""The player's own copy of the website library, editable offline.

library.json (next to DroidPlayer.py, shared by all bodies) holds presets, playlists and shows in the
website's format, plus a queue of changes made in the player that the website does not have yet.
Every change is saved here at once. When the player is online and unlocked with the library password,
the queue is uploaded to droid.polydisco.com and the library is downloaded again, so the player and the
website end up with the same library.

Items made in the player get a local id ("loc..."); the website gives them a real id on upload, and every
playlist and show that points at them is updated.
"""
import copy
import json
import os
import secrets
import threading
import time
import urllib.error
import urllib.request

KINDS = ('presets', 'playlists', 'shows')
LIBRARY_URL = 'https://droid.polydisco.com/library/'
TRACKS_URL = 'https://droid.polydisco.com/tracks/'


def is_local(i):
    return isinstance(i, str) and i.startswith('loc')


class Locked(Exception):
    pass


class LibStore:
    def __init__(self, path, url=LIBRARY_URL):
        self.path = path
        self.url = url
        self.tracks_url = url.rsplit('library/', 1)[0] + 'tracks/' if url.endswith('library/') else TRACKS_URL
        self.lock = threading.RLock()
        self.rev = 0                         # goes up with every change: the control page reloads then
        self.data = {k: [] for k in KINDS}
        self.data.update(queue=[], synced=None, tracks=[])
        self.loaded = False
        try:
            with open(path, encoding='utf-8') as f:
                d = json.load(f)
            for k in KINDS:
                if isinstance(d.get(k), list):
                    self.data[k] = [i for i in d[k] if isinstance(i, dict) and isinstance(i.get('id'), str)]
            for k in ('queue', 'tracks'):
                if isinstance(d.get(k), list):
                    self.data[k] = d[k]
            self.data['synced'] = d.get('synced')
            self.loaded = True
        except (OSError, ValueError):
            pass

    # ---------- local ----------
    def save(self):
        with self.lock:
            tmp = self.path + '.tmp'
            with open(tmp, 'w', encoding='utf-8') as f:
                json.dump(self.data, f, indent=1, ensure_ascii=False)
            os.replace(tmp, self.path)
            self.rev += 1

    def snapshot(self):
        with self.lock:
            return {k: copy.deepcopy(self.data[k]) for k in KINDS}

    def find(self, kind, iid):
        for i in self.data[kind]:
            if i['id'] == iid:
                return i
        return None

    def pending(self):
        return len(self.data['queue'])

    def put(self, kind, item, by=''):
        """Save an item (new without id, or replacing the one with that id). Returns the stored item."""
        if kind not in KINDS or not isinstance(item, dict):
            raise ValueError('bad library item')
        item = {k: v for k, v in item.items() if not k.startswith('_')}
        name = str(item.get('name') or '').strip()[:60]
        if not name:
            raise ValueError('give it a name first')
        item['name'] = name
        item['by'] = str(item.get('by') or by or '').strip()[:20]
        now = int(time.time() * 1000)
        with self.lock:
            old = self.find(kind, item.get('id')) if isinstance(item.get('id'), str) else None
            if old is None:
                item['id'] = 'loc' + secrets.token_hex(5)
                item['created'] = now
                self.data[kind].append(item)
            else:
                item['created'] = old.get('created', now)
                self.data[kind][self.data[kind].index(old)] = item
            item['at'] = now
            q = self.data['queue']
            if not any(o['op'] == 'put' and o['kind'] == kind and o['id'] == item['id'] for o in q):
                q.append({'op': 'put', 'kind': kind, 'id': item['id']})
            self.save()
            return copy.deepcopy(item)

    def delete(self, kind, iid):
        with self.lock:
            self.data[kind] = [i for i in self.data[kind] if i['id'] != iid]
            q = [o for o in self.data['queue'] if not (o['kind'] == kind and o['id'] == iid)]
            if not is_local(iid):
                q.append({'op': 'delete', 'kind': kind, 'id': iid})
            self.data['queue'] = q
            self.save()

    def _remap(self, old, new):
        """A preset (or playlist / show) got its real id from the website."""
        for pl in self.data['playlists']:
            for it in pl.get('items') or []:
                if isinstance(it, dict) and it.get('preset') == old:
                    it['preset'] = new
        for sh in self.data['shows']:
            for b in sh.get('blocks') or []:
                if isinstance(b, dict) and b.get('preset') == old:
                    b['preset'] = new
        for o in self.data['queue']:
            if o['id'] == old:
                o['id'] = new

    # ---------- website ----------
    def _request(self, key, body=None, timeout=15):
        url = self.url + ('' if body else '?t=%d' % int(time.time()))
        headers = {'User-Agent': 'DroidPlayer', 'Accept': 'application/json'}
        if key:
            headers['Cookie'] = 'droid_tracks=' + key
        data = None
        if body is not None:
            headers.update({'Content-Type': 'application/json', 'X-Droid': '1'})
            data = json.dumps(body).encode()
        req = urllib.request.Request(url, data=data, headers=headers, method='POST' if body else 'GET')
        try:
            with urllib.request.urlopen(req, timeout=timeout) as r:
                raw = r.read()
        except urllib.error.HTTPError as e:
            try:
                err = json.loads(e.read()).get('error')
            except Exception:
                err = None
            if e.code == 403 or err == 'locked':
                raise Locked()
            raise ValueError('the website answered %d%s' % (e.code, ' (%s)' % err if err else ''))
        try:
            j = json.loads(raw)
        except ValueError:
            raise ValueError('the website did not send the library (maybe a bot check page)')
        if not isinstance(j, dict):
            raise ValueError('unexpected answer from the website')
        return j

    def push(self, key):
        """Upload the queued changes. Presets first, so playlists and shows point at real ids.
        Returns the number of changes uploaded. Raises Locked if the password is not (or no longer) right."""
        if not key:
            return 0
        done = 0
        order = {('put', 'presets'): 0, ('put', 'playlists'): 1, ('put', 'shows'): 2,
                 ('delete', 'shows'): 3, ('delete', 'playlists'): 4, ('delete', 'presets'): 5}
        while True:
            with self.lock:
                q = sorted(self.data['queue'], key=lambda o: order.get((o['op'], o['kind']), 9))
                if not q:
                    return done
                op = q[0]
                item = self.find(op['kind'], op['id']) if op['op'] == 'put' else None
                if op['op'] == 'put' and item is None:                 # deleted meanwhile
                    self.data['queue'].remove(op)
                    continue
                if item is not None:
                    item = copy.deepcopy(item)
                    sent_at = item.get('at')
                    if is_local(item['id']):
                        del item['id']
            if op['op'] == 'put':
                j = self._request(key, {'op': 'put', 'kind': op['kind'], 'item': item})
                srv = j.get('item')
                if not isinstance(srv, dict) or not isinstance(srv.get('id'), str):
                    raise ValueError('unexpected answer from the website')
                with self.lock:
                    cur = self.find(op['kind'], op['id'])
                    if op in self.data['queue']:
                        self.data['queue'].remove(op)
                    if cur is not None:
                        if cur.get('at') == sent_at:                   # unchanged while uploading
                            self.data[op['kind']][self.data[op['kind']].index(cur)] = srv
                        else:                                          # edited meanwhile: upload again
                            cur['id'] = srv['id']
                            self.data['queue'].append({'op': 'put', 'kind': op['kind'], 'id': srv['id']})
                    if srv['id'] != op['id']:
                        self._remap(op['id'], srv['id'])
                    self.save()
            else:
                self._request(key, {'op': 'delete', 'kind': op['kind'], 'id': op['id']})
                with self.lock:
                    if op in self.data['queue']:
                        self.data['queue'].remove(op)
                    self.save()
            done += 1

    def pull(self, key):
        """Download the library and merge: the website's items, except where the player has changes
        that are not uploaded yet. Returns whether the key may write."""
        j = self._request(key)
        with self.lock:
            q = self.data['queue']
            put_ids = {(o['kind'], o['id']) for o in q if o['op'] == 'put'}
            del_ids = {(o['kind'], o['id']) for o in q if o['op'] == 'delete'}
            for k in KINDS:
                srv = [i for i in (j.get(k) or []) if isinstance(i, dict) and isinstance(i.get('id'), str)]
                local = {i['id']: i for i in self.data[k]}
                out = []
                for i in srv:
                    if (k, i['id']) in del_ids:
                        continue
                    out.append(local[i['id']] if (k, i['id']) in put_ids and i['id'] in local else i)
                seen = {i['id'] for i in out}
                out += [i for i in self.data[k] if i['id'] not in seen and (k, i['id']) in put_ids]
                self.data[k] = out
            self.data['synced'] = time.time()
            self.save()
        return bool(j.get('write'))

    def fetch_tracks(self, key):
        """The website's private tracks (needs the password): [{file, title, artist}]."""
        req = urllib.request.Request(self.tracks_url + '?f=list.json&t=%d' % int(time.time()),
                                     headers={'User-Agent': 'DroidPlayer', 'Cookie': 'droid_tracks=' + key})
        try:
            with urllib.request.urlopen(req, timeout=15) as r:
                lst = json.loads(r.read())
        except urllib.error.HTTPError as e:
            if e.code == 403:
                raise Locked()
            raise
        lst = [t for t in lst if isinstance(t, dict) and isinstance(t.get('file'), str)] if isinstance(lst, list) else []
        with self.lock:
            self.data['tracks'] = [{'file': t['file'], 'title': str(t.get('title') or t['file'])[:120],
                                    'artist': str(t.get('artist') or '')[:120]} for t in lst]
            self.save()
        return self.data['tracks']

    def download_track(self, key, file, limit=200 * 1024 * 1024):
        """Fetch one private track (mp3 / m4a) for the control page to decode. Returns its content type."""
        from urllib.parse import quote
        req = urllib.request.Request(self.tracks_url + '?f=' + quote(file),
                                     headers={'User-Agent': 'DroidPlayer', 'Cookie': 'droid_tracks=' + key})
        with urllib.request.urlopen(req, timeout=30) as r:
            data = r.read(limit + 1)
            if len(data) > limit:
                raise ValueError('track too large')
            return r.headers.get('Content-Type', 'audio/mpeg'), data
