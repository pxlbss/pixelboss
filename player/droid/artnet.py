"""Art-Net output (ArtDmx + optional ArtSync), no dependencies."""
import socket
import struct

HEADER = b'Art-Net\x00'
OP_DMX, OP_SYNC = 0x5000, 0x5200
PROT = 14


class ArtNetSender:
    def __init__(self, host, port=6454, sync=False):
        self.host, self.port, self.sync = host, port, sync
        self.seq = 1
        self.sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
        self.sock.setsockopt(socket.SOL_SOCKET, socket.SO_BROADCAST, 1)
        self.sock.setblocking(False)  # never stall the render loop (macOS can block sendto while the controller is unreachable)
        self.packets = 0
        self.errors = 0
        self.last_error = ''

    def _send(self, pkt):
        try:
            self.sock.sendto(pkt, (self.host, self.port))
            self.packets += 1
        except OSError as e:          # cable unplugged, wrong subnet ... keep running
            self.errors += 1
            self.last_error = str(e)

    def send_universe(self, universe, data):
        n = len(data)
        if n % 2:
            data = bytes(data) + b'\x00'
            n += 1
        pkt = (HEADER + struct.pack('<H', OP_DMX) + struct.pack('>H', PROT)
               + bytes([self.seq, 0]) + struct.pack('<H', universe & 0x7FFF) + struct.pack('>H', n) + bytes(data))
        self._send(pkt)

    def send_frame(self, universes):
        """universes: dict {art-net universe: bytes}"""
        for u in sorted(universes):
            self.send_universe(u, universes[u])
        if self.sync:
            self._send(HEADER + struct.pack('<H', OP_SYNC) + struct.pack('>H', PROT) + b'\x00\x00')
        self.seq = self.seq % 255 + 1

    def close(self):
        try:
            self.sock.close()
        except OSError:
            pass


class SACNSender:
    """sACN / E1.31 output (unicast to the controller, or multicast when host is empty)."""

    def __init__(self, host, port=5568, sync=False, name='Pixelboss'):
        import uuid
        self.host, self.port = host, port
        self.seq = 0
        self.cid = uuid.uuid4().bytes
        self.name = name.encode('utf-8')[:63].ljust(64, b'\x00')
        self.sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
        self.sock.setsockopt(socket.IPPROTO_IP, socket.IP_MULTICAST_TTL, 4)
        self.sock.setblocking(False)  # never stall the render loop
        self.packets = 0
        self.errors = 0
        self.last_error = ''

    def packet(self, universe, data):
        n = len(data)
        total = 126 + n
        root = (struct.pack('>HH', 0x0010, 0x0000) + b'ASC-E1.17\x00\x00\x00'
                + struct.pack('>HI', 0x7000 | (total - 16), 0x00000004) + self.cid)
        frame = (struct.pack('>HI', 0x7000 | (total - 38), 0x00000002) + self.name
                 + struct.pack('>BHBBH', 100, 0, self.seq, 0, universe))
        dmp = struct.pack('>HBBHHH', 0x7000 | (total - 115), 0x02, 0xA1, 0x0000, 0x0001, n + 1) + b'\x00' + bytes(data)
        return root + frame + dmp

    def send_frame(self, universes):
        for u in sorted(universes):
            if not 1 <= u <= 63999:
                continue
            host = self.host or '239.255.%d.%d' % (u >> 8, u & 0xFF)
            try:
                self.sock.sendto(self.packet(u, universes[u]), (host, self.port))
                self.packets += 1
            except OSError as e:
                self.errors += 1
                self.last_error = str(e)
        self.seq = (self.seq + 1) % 256

    def close(self):
        try:
            self.sock.close()
        except OSError:
            pass
