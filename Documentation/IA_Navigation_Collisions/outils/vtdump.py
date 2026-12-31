import sys, struct

class PE:
    def __init__(self, path):
        self.d = open(path, 'rb').read()
        d = self.d
        pe = struct.unpack_from('<I', d, 0x3C)[0]
        self.base = struct.unpack_from('<Q', d, pe + 24 + 24)[0]
        ns = struct.unpack_from('<H', d, pe + 6)[0]
        osz = struct.unpack_from('<H', d, pe + 20)[0]
        self.secs = []
        off = pe + 24 + osz
        for i in range(ns):
            s = d[off + 40 * i:off + 40 * (i + 1)]
            name = s[:8].rstrip(b'\0').decode()
            vs, va, rs, rp = struct.unpack_from('<IIII', s, 8)
            self.secs.append((name, va, vs, rp, rs))

    def off(self, rva):
        for n, va, vs, rp, rs in self.secs:
            if va <= rva < va + rs:
                return rp + rva - va
        return None

    def sec_of(self, rva):
        for s in self.secs:
            n, va, vs, rp, rs = s
            if va <= rva < va + rs:
                return n
        return None

    def cstr(self, rva):
        o = self.off(rva)
        if o is None:
            return None
        raw = self.d[o:o + 300].split(b'\0')[0]
        if len(raw) < 3:
            return None
        try:
            txt = raw.decode('latin-1')
        except Exception:
            return None
        if all(32 <= ord(c) < 127 for c in txt):
            return txt
        return None

def main():
    path = sys.argv[1]
    start = int(sys.argv[2], 16)
    n = int(sys.argv[3], 16) if len(sys.argv) > 3 else 8
    pe = PE(path)
    o = pe.off(start - pe.base)
    for i in range(n):
        q = struct.unpack_from('<Q', pe.d, o + 8 * i)[0]
        s = pe.sec_of(q - pe.base) if pe.base <= q < pe.base + 0x10000000 else None
        txt = pe.cstr(q - pe.base) if s else None
        print('%016X [%02d] %016X  %-8s %s' % (start + 8 * i, i, q, s or '', ('"%s"' % txt) if txt else ''))

if __name__ == '__main__':
    main()
