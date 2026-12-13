"""Read selected resource ranges without expanding the multi-GB Eco core bundle."""
from bisect import bisect_right
from collections import OrderedDict
from UnityPy.streams import EndianBinaryReader
from UnityPy.helpers import CompressionHelper


class UnityFSResources:
    def __init__(self, path):
        self.file = open(path, 'rb')
        r = EndianBinaryReader(self.file)
        if r.read_string_to_null() != 'UnityFS':
            raise ValueError('Expected UnityFS')
        version = r.read_u_int()
        r.read_string_to_null()
        r.read_string_to_null()
        r.read_long()
        compressed, expanded, flags = r.read_u_int(), r.read_u_int(), r.read_u_int()
        if version >= 7:
            r.align_stream(16)
        start = r.Position
        if flags & 0x80:
            r.Position = r.Length - compressed
        info = self.expand(r.read_bytes(compressed), expanded, flags)
        r.Position = start if flags & 0x80 else start + compressed
        if flags & 0x200:
            r.align_stream(16)
        block_start = r.Position
        b = EndianBinaryReader(info)
        b.read_bytes(16)
        entries = [(b.read_u_int(), b.read_u_int(), b.read_u_short()) for _ in range(b.read_int())]
        self.blocks, self.starts = [], []
        u, c = 0, block_start
        for usize, csize, compression in entries:
            self.starts.append(u)
            self.blocks.append((u, usize, c, csize, compression))
            u += usize
            c += csize
        self.nodes = {}
        for _ in range(b.read_int()):
            offset, size, node_flags = b.read_long(), b.read_long(), b.read_u_int()
            self.nodes[b.read_string_to_null()] = (offset, size)
        self.cache = OrderedDict()

    @staticmethod
    def expand(payload, size, flags):
        mode = flags & 63
        if mode == 0:
            result = payload
        elif mode in (2, 3):
            result = CompressionHelper.decompress_lz4(payload, size)
        elif mode == 1:
            result = CompressionHelper.decompress_lzma(payload)
        else:
            raise ValueError('Unsupported UnityFS compression '+str(mode))
        if len(result) != size:
            raise ValueError('Resource block size mismatch')
        return result

    def read(self, path, offset, size):
        base, length = self.nodes[path.replace('\\', '/').rsplit('/', 1)[-1]]
        if offset < 0 or size < 0 or offset + size > length:
            raise ValueError('Resource range outside archive entry')
        start, end = base + offset, base + offset + size
        pieces = []
        index = max(0, bisect_right(self.starts, start)-1)
        while start < end:
            u, usize, c, csize, compression = self.blocks[index]
            if index not in self.cache:
                self.file.seek(c)
                self.cache[index] = self.expand(self.file.read(csize), usize, compression)
                if len(self.cache) > 16:
                    self.cache.popitem(last=False)
            chunk_end = min(end, u+usize)
            pieces.append(self.cache[index][start-u:chunk_end-u])
            start = chunk_end
            index += 1
        return b''.join(pieces)

    def close(self):
        self.file.close()
