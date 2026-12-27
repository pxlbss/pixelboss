"""Small web server for the control page (standard library only)."""
import json
import os
import re
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qs


def make_server(engine, port, web_dir):
    class Handler(BaseHTTPRequestHandler):
        protocol_version = 'HTTP/1.1'          # keep-alive: phone taps arrive without a new connection each time

        def log_message(self, *a):
            pass

        def _send(self, code, body, ctype='application/json', cache=False):
            if isinstance(body, (dict, list)):
                body = json.dumps(body).encode()
            elif isinstance(body, str):
                body = body.encode()
            self.send_response(code)
            self.send_header('Content-Type', ctype)
            self.send_header('Content-Length', str(len(body)))
            self.send_header('Cache-Control', 'max-age=86400' if cache else 'no-store')
            self.end_headers()
            self.wfile.write(body)

        def do_GET(self):
            path = self.path.split('?')[0]
            q = parse_qs(self.path.split('?', 1)[1]) if '?' in self.path else {}
            try:
                if path in ('/', '/index.html'):
                    with open(os.path.join(web_dir, 'index.html'), 'rb') as f:
                        self._send(200, f.read(), 'text/html; charset=utf-8')
                elif path == '/api/info':
                    self._send(200, engine.info())
                elif path == '/api/configs':                 # saved setups and automatic backups
                    self._send(200, engine.configs.list())
                elif path == '/api/config_file':             # one of them (or the current setup) as a file
                    ident = (q.get('id') or [''])[0]
                    self._send(200, engine.configs.read(ident) if ident else engine.configs.capture('Current'))
                elif path == '/api/status':
                    self._send(200, engine.status())
                elif path in ('/snake', '/snake.html', '/play'):
                    with open(os.path.join(web_dir, 'snake.html'), 'rb') as f:
                        self._send(200, f.read(), 'text/html; charset=utf-8')
                elif path in ('/view', '/view.html'):        # the ball alone, for a second screen
                    with open(os.path.join(web_dir, 'view.html'), 'rb') as f:
                        self._send(200, f.read(), 'text/html; charset=utf-8')
                elif path in ('/cheatsheet', '/cheatsheet.html'):    # what the MIDI controller does now, to print
                    with open(os.path.join(web_dir, 'cheatsheet.html'), 'rb') as f:
                        self._send(200, f.read(), 'text/html; charset=utf-8')
                elif path == '/ball.js':
                    with open(os.path.join(web_dir, 'ball.js'), 'rb') as f:
                        self._send(200, f.read(), 'text/javascript; charset=utf-8')
                elif path == '/api/peek':                    # pictures for the card of a control
                    self._send(200, engine.peek_bytes((q.get('name') or [''])[0]), 'application/octet-stream')
                elif path in ('/tip.js', '/help.json', '/tags.js', '/tags.json'):   # the card of a control, the tags of the shaders
                    with open(os.path.join(web_dir, path[1:]), 'rb') as f:
                        self._send(200, f.read(), 'text/javascript; charset=utf-8' if path.endswith('.js') else 'application/json')
                elif path == '/library.js':
                    with open(os.path.join(web_dir, 'library.js'), 'rb') as f:
                        self._send(200, f.read(), 'text/javascript; charset=utf-8')
                elif path in ('/theme.js', '/theme.css'):     # the page's look (40C3 / Classic)
                    with open(os.path.join(web_dir, path[1:]), 'rb') as f:
                        self._send(200, f.read(), 'text/css; charset=utf-8' if path.endswith('.css') else 'text/javascript; charset=utf-8')
                elif path.startswith('/fonts/') and re.fullmatch(r'/fonts/[a-z0-9-]+\.woff2', path):
                    with open(os.path.join(web_dir, 'fonts', path[7:]), 'rb') as f:
                        self._send(200, f.read(), 'font/woff2', cache=True)
                elif path == '/thumbs.json' or re.fullmatch(r'/thumbs-[a-z0-9]+\.jpg', path):   # pictures of the shaders
                    f = os.path.join(web_dir, path[1:])
                    if not os.path.exists(f):
                        self._send(404, {'error': 'not found'})
                    else:
                        with open(f, 'rb') as fh:
                            self._send(200, fh.read(), 'image/jpeg' if path.endswith('.jpg') else 'application/json')
                elif path == '/qr.js':
                    with open(os.path.join(web_dir, 'qr.js'), 'rb') as f:
                        self._send(200, f.read(), 'text/javascript; charset=utf-8')
                elif path == '/api/snake':
                    q = parse_qs(self.path.split('?', 1)[1]) if '?' in self.path else {}
                    self._send(200, engine.snake_status((q.get('token') or [None])[0]))
                elif path == '/api/frame':
                    self._send(200, engine.frame_bytes(), 'application/octet-stream')
                elif path == '/api/library':                 # the library in the website's format, for the editors
                    self._send(200, engine.library_info())
                elif path == '/api/song_peaks':              # waveform + onset envelope of a song in songs/
                    key = (q.get('key') or [''])[0]
                    if not engine.songs.has(key):
                        self._send(404, {'error': 'song not here'})
                    else:
                        self._send(200, engine.songs.peaks(key))
                elif path == '/api/track':                   # a private track from the website, to decode here
                    try:
                        ctype, data = engine.track_bytes((q.get('file') or [''])[0])
                        self._send(200, data, ctype)
                    except Exception as e:
                        self._send(502, {'error': str(getattr(e, 'reason', None) or e)})
                else:
                    self._send(404, {'error': 'not found'})
            except (BrokenPipeError, ConnectionResetError):
                pass
            except Exception as e:
                try:
                    self._send(500, {'error': str(e)})
                except Exception:
                    pass

        def do_POST(self):
            try:
                n = int(self.headers.get('Content-Length', 0))
                if self.path.split('?')[0] == '/api/song_upload':   # a song as 16-bit WAV, decoded by the page
                    q = parse_qs(self.path.split('?', 1)[1]) if '?' in self.path else {}
                    key = (q.get('key') or [''])[0]
                    secs = engine.songs.save_upload(key, (q.get('title') or [''])[0], self.rfile, n)
                    engine.song_uploaded(key)
                    self._send(200, {'ok': True, 'seconds': secs})
                    return
                cmd = json.loads(self.rfile.read(n) or b'{}')
                if self.path.split('?')[0] == '/api/snake':   # phones playing snake
                    self._send(200, engine.snake_command(cmd))
                    return
                if self.path.split('?')[0] == '/api/configs':  # save, load, import, delete a setup
                    do, cf = cmd.get('do'), engine.configs
                    if do == 'save':
                        res = cf.save(cmd.get('name'), cmd.get('note', ''), bool(cmd.get('overwrite')))
                    elif do == 'load':
                        res = cf.load(cmd.get('id'))
                    elif do == 'import':
                        res = cf.add(cmd.get('file'), cmd.get('name'))
                    elif do == 'delete':
                        res = cf.delete(cmd.get('id'))
                    else:
                        raise ValueError('unknown command %s' % do)
                    self._send(200, dict(res or {}, ok=True))
                    return
                if cmd.get('cmd') == 'quit':          # a newer start of the player takes over
                    self._send(200, {'ok': True})
                    threading.Thread(target=srv.shutdown, daemon=True).start()
                    return
                res = engine.command(cmd)
                self._send(200, dict(res or {}, ok=True))
            except (BrokenPipeError, ConnectionResetError):
                pass
            except Exception as e:
                self.close_connection = True           # a failed upload may leave part of the body unread
                self._send(400, {'ok': False, 'error': str(e)})

    srv = ThreadingHTTPServer(('0.0.0.0', port), Handler)
    srv.daemon_threads = True
    return srv
