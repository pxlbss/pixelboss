#!/usr/bin/env python3
"""Pixelboss: runs the shaders on Pixelbob, the LED sphere, without MadMapper.

    python DroidPlayer.py              start, open the control page
    python DroidPlayer.py --headless   start without opening a browser (installation PC)
    python DroidPlayer.py --port 8090  different web port
    python DroidPlayer.py --body rd12  drive the dodecahedron (12 panels of 10 x 10) instead of the sphere
"""
import argparse
import os
import socket
import sys
import threading
import time
import webbrowser

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)


def local_ips():
    ips = set()
    try:
        s = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
        s.connect(('10.255.255.255', 1))
        ips.add(s.getsockname()[0])
        s.close()
    except OSError:
        pass
    try:
        for info in socket.getaddrinfo(socket.gethostname(), None, socket.AF_INET):
            ips.add(info[4][0])
    except OSError:
        pass
    return sorted(ip for ip in ips if not ip.startswith('127.'))


def stop_running_players(port):
    """If Pixelboss is already running (e.g. started twice), ask it to quit,
    so only one instance renders and sends to the sphere."""
    import json
    import urllib.request
    found = []
    for p in range(port, port + 20):
        try:
            with urllib.request.urlopen('http://127.0.0.1:%d/api/status' % p, timeout=0.4) as r:
                if 'current' in json.loads(r.read() or b'{}'):
                    found.append(p)
        except Exception:
            continue
    for p in found:
        print('Pixelboss is already running on port %d, stopping it ...' % p, flush=True)
        try:
            req = urllib.request.Request('http://127.0.0.1:%d/api' % p, data=b'{"cmd": "quit"}', method='POST')
            urllib.request.urlopen(req, timeout=2).read()
        except Exception:
            pass
    still = []
    for p in found:
        for _ in range(50):                        # wait until it has let go of the port
            s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
            s.settimeout(0.3)
            try:
                s.connect(('127.0.0.1', p))       # still answering -> not gone yet
                time.sleep(0.1)
            except OSError:
                break
            finally:
                s.close()
        else:
            still.append(p)
    if found:
        time.sleep(0.5)                            # let it save its state and close the output
    return still


def main():
    ap = argparse.ArgumentParser(description='Pixelboss')
    ap.add_argument('--port', type=int, default=None, help='web control port (default from config.json, 8080)')
    ap.add_argument('--headless', action='store_true', help='do not open a browser')
    ap.add_argument('--body', choices=['droid', 'rd12'], default=None,
                    help='body to drive: droid = sphere, rd12 = dodecahedron (default from config.json)')
    args = ap.parse_args()
    if args.body:
        os.environ['DROID_BODY'] = args.body                # read by droid/geometry.py when it is first imported

    try:
        import numpy  # noqa: F401
        import moderngl  # noqa: F401
    except ImportError as e:
        print('Missing package: %s\nRun the launcher (start_mac.command / start_windows.bat) '
              'or: pip install -r requirements.txt' % e)
        sys.exit(1)

    from droid import geometry
    from droid.engine import Engine
    from droid.server import make_server

    port = args.port
    if not port:
        try:
            import json
            with open(os.path.join(HERE, 'config%s.json' % geometry.SUFFIX), encoding='utf-8') as f:
                port = int(json.load(f).get('web_port', 8080))
        except Exception:
            port = 8080
    still = stop_running_players(port)
    if still:
        print('\nAn older Pixelboss is still running (port %s) and could not be stopped.\n'
              'Close its Terminal / command window (or press Ctrl+C there), then start again.\n'
              'Two players at once make the LEDs stutter.' % ', '.join(map(str, still)))
        sys.exit(1)

    eng = Engine(HERE)
    stop = threading.Event()
    th = threading.Thread(target=eng.run, args=(stop,), daemon=True, name='render')
    th.start()
    for _ in range(300):                           # wait until shaders are compiled
        if eng.running or not th.is_alive():
            break
        time.sleep(0.05)
    if not th.is_alive():
        print('The render loop could not start (see the error above).')
        sys.exit(1)

    srv = None
    for p in [port] + list(range(port + 1, port + 20)):     # port busy (other app)? take the next free one
        try:
            srv = make_server(eng, p, os.path.join(HERE, 'web'))
            if p != port:
                print('Port %d is in use by another program, using %d instead.' % (port, p))
            port = p
            break
        except OSError:
            continue
    if srv is None:
        print('No free web port between %d and %d. Start with --port 9000.' % (port, port + 19))
        stop.set()
        sys.exit(1)

    eng.urls = ['http://%s:%d' % (ip, port) for ip in local_ips()]
    print('\nPixelboss is running. Body: %s.' % geometry.SPEC['label'])
    print('  Control page on this computer:  http://localhost:%d' % port)
    for ip in local_ips():
        print('  From phone / tablet (same Wi-Fi): http://%s:%d' % (ip, port))
        print('  Snake controller for phones:      http://%s:%d/snake' % (ip, port))
    print('  Stop with Ctrl+C.\n', flush=True)
    if not args.headless:
        threading.Timer(1.0, lambda: webbrowser.open('http://localhost:%d' % port)).start()
    try:
        srv.serve_forever()
    except KeyboardInterrupt:
        pass
    finally:
        stop.set()
        th.join(timeout=3)
        srv.server_close()
        print('Stopped.')


if __name__ == '__main__':
    main()
