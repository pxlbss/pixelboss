"""DMX in: a lighting desk drives the player over the network, as Art-Net or sACN (E1.31).

A desk with DMX cables needs an Art-Net / sACN node in between. Every universe that arrives is
kept; when channels change, the engine is told once per packet (universe, old frame, new frame).
What a channel does is learned in the control page, like MIDI. No dependencies.

Art-Net: UDP port 6454, every universe that is sent to this computer or broadcast.
sACN:    UDP port 5568, unicast for any universe, multicast for the universe set in Setup.
"""
import socket
import struct
import threading

import numpy as np

ARTNET_PORT, SACN_PORT = 6454, 5568


def parse_artnet(pkt):
    """ArtDmx -> (universe, data bytes) or None."""
    if len(pkt) < 19 or pkt[:8] != b'Art-Net\x00' or pkt[8] != 0x00 or pkt[9] != 0x50:
        return None
    uni = pkt[14] | (pkt[15] << 8)
    n = (pkt[16] << 8) | pkt[17]
    return uni & 0x7FFF, pkt[18:18 + min(n, 512)]


def parse_sacn(pkt):
    """E1.31 data packet -> (universe, data bytes) or None."""
    if len(pkt) < 126 or pkt[4:16] != b'ASC-E1.17\x00\x00\x00' or pkt[18:22] != b'\x00\x00\x00\x04':
        return None
    if pkt[40:44] != b'\x00\x00\x00\x02' or pkt[117] != 0x02 or pkt[125] != 0x00:   # DMP set property, start code 0
        return None
    uni = (pkt[113] << 8) | pkt[114]
    n = ((pkt[123] << 8) | pkt[124]) - 1
    return uni, pkt[126:126 + max(0, min(n, 512))]


class DmxIn:
    def __init__(self, on_frame, own_ports=lambda: ()):
        self.on_frame = on_frame             # on_frame(protocol, universe, old (512,) uint8, new (512,) uint8)
        self.own_ports = own_ports           # UDP ports this player sends from: its own output is not an input
        self.frames = {}                     # (protocol, universe) -> last frame
        self.status = {'artnet': '', 'sacn': ''}
        self._socks = {}
        self._threads = {}
        self._stop = threading.Event()
        self.cfg = {}

    def universes(self):
        return sorted('%s %d' % ('Art-Net' if p == 'artnet' else 'sACN', u) for p, u in self.frames)

    def configure(self, cfg):
        """cfg: {'artnet': bool, 'sacn': bool, 'sacn_universe': int}. Opens and closes the listeners to match."""
        cfg = {'artnet': bool(cfg.get('artnet')), 'sacn': bool(cfg.get('sacn')), 'sacn_universe': int(cfg.get('sacn_universe', 1) or 1)}
        if cfg == self.cfg:
            return
        self.cfg = cfg
        self._close('artnet') if not cfg['artnet'] else self._open('artnet', ARTNET_PORT)
        self._close('sacn')                                   # the multicast group may have changed
        if cfg['sacn']:
            self._open('sacn', SACN_PORT, cfg['sacn_universe'])

    def _open(self, proto, port, universe=None):
        if proto in self._socks:
            return
        try:
            s = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
            s.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
            if hasattr(socket, 'SO_REUSEPORT'):                # macOS / Linux: share the port with other lighting software
                try:
                    s.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEPORT, 1)
                except OSError:
                    pass
            s.bind(('', port))
            s.settimeout(0.5)
            note = 'listening on UDP port %d' % port
            if universe is not None:
                try:
                    grp = '239.255.%d.%d' % ((universe >> 8) & 0xFF, universe & 0xFF)
                    s.setsockopt(socket.IPPROTO_IP, socket.IP_ADD_MEMBERSHIP, struct.pack('4s4s', socket.inet_aton(grp), socket.inet_aton('0.0.0.0')))
                    note += ', multicast universe %d' % universe
                except OSError as e:
                    note += ' (unicast only: multicast for universe %d failed: %s)' % (universe, e)
        except OSError as e:
            self.status[proto] = 'could not listen on UDP port %d: %s' % (port, e)
            return
        self._socks[proto] = s
        self.status[proto] = note
        t = threading.Thread(target=self._run, args=(proto, s), daemon=True, name='dmx-' + proto)
        self._threads[proto] = t
        t.start()

    def _close(self, proto):
        s = self._socks.pop(proto, None)
        if s is not None:
            try:
                s.close()
            except OSError:
                pass
        self.status[proto] = ''
        for k in [k for k in self.frames if k[0] == proto]:
            self.frames.pop(k, None)

    def _run(self, proto, s):
        parse = parse_artnet if proto == 'artnet' else parse_sacn
        while not self._stop.is_set() and self._socks.get(proto) is s:
            try:
                pkt, addr = s.recvfrom(1024)
            except socket.timeout:
                continue
            except OSError:
                break
            if addr[1] in self.own_ports():
                continue
            try:
                r = parse(pkt)
                if r is None:
                    continue
                uni, data = r
                new = np.zeros(512, np.uint8)
                new[:len(data)] = np.frombuffer(data, np.uint8)
                key = (proto, uni)
                old = self.frames.get(key)
                self.frames[key] = new
                if old is not None and not np.array_equal(old, new):   # the first frame only sets the starting point
                    self.on_frame(proto, uni, old, new)
            except Exception as e:
                self.status[proto] = 'bad packet: %s' % e

    def stop(self):
        self._stop.set()
        for p in list(self._socks):
            self._close(p)
