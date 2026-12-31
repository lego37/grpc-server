"""Scan a code range of a stripped x64 DLL for entt component hashes.

Usage:
    python ba_hash_scan.py <dll> <start-va-hex> <end-va-hex> [--min N]

The script:
  1. parses the PE (sections, ImageBase);
  2. collects every ``struct Uncapped::<Name>`` string shipped in the binary;
  3. computes the EnTT hash (FNV-1a 32 over the full type name);
  4. disassembles the requested range and reports every ``mov reg, imm32``
     whose immediate is one of those hashes.

Result format::

    CollisionComponent        0x1801697CA 0x18016CB3A 0x18016EFAF  (15)

A hit is only an *indication*: confirm with the calling context (the accessor
``0x18016AA30`` / ``0x18016A7D0`` in Simulation.dll).

Requires: capstone.
"""
import re
import struct
import sys

import capstone


class PE:
    def __init__(self, path):
        self.d = open(path, 'rb').read()
        d = self.d
        pe = struct.unpack_from('<I', d, 0x3C)[0]
        self.pe = pe
        self.base = struct.unpack_from('<Q', d, pe + 24 + 24)[0]
        nsec = struct.unpack_from('<H', d, pe + 6)[0]
        optsz = struct.unpack_from('<H', d, pe + 20)[0]
        self.secs = []
        off = pe + 24 + optsz
        for i in range(nsec):
            s = d[off + 40 * i:off + 40 * (i + 1)]
            name = s[:8].rstrip(b'\0').decode()
            vs, va, rs, rp = struct.unpack_from('<IIII', s, 8)
            self.secs.append((name, va, vs, rp, rs))

    def off(self, rva):
        for name, va, vs, rp, rs in self.secs:
            if va <= rva < va + rs:
                return rp + rva - va
        return None


def fnv1a32(text):
    h = 0x811C9DC5
    for c in text.encode('utf-8'):
        h = ((h ^ c) * 0x01000193) & 0xFFFFFFFF
    return h


def build_hash_table(pe):
    names = set(m.decode('latin-1') for m in
                re.findall(rb'struct Uncapped::([A-Za-z0-9_]+)', pe.d))
    table = {}
    for n in names:
        table[fnv1a32('struct Uncapped::' + n)] = n
    return table


def main():
    if len(sys.argv) < 4:
        print(__doc__)
        return 1
    path = sys.argv[1]
    start = int(sys.argv[2], 16)
    end = int(sys.argv[3], 16)
    pe = PE(path)
    table = build_hash_table(pe)
    md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64)
    md.detail = True

    o = pe.off(start - pe.base)
    if o is None:
        print('start VA not mapped:', hex(start))
        return 2
    code = pe.d[o:o + (end - start)]

    found = {}
    for ins in md.disasm(code, start):
        if ins.mnemonic not in ('mov', 'cmp'):
            continue
        if len(ins.operands) < 2:
            continue
        dst, src = ins.operands[0], ins.operands[1]
        if dst.type != capstone.x86.X86_OP_REG:
            continue
        if src.type != capstone.x86.X86_OP_IMM:
            continue
        name = table.get(src.imm)
        if name:
            found.setdefault(name, []).append(ins.address)

    for name in sorted(found):
        addrs = found[name]
        shown = ' '.join(hex(a) for a in addrs[:4])
        print('%-38s %s  (%d)' % (name, shown, len(addrs)))
    print('-- %d distinct components, %d hits' %
          (len(found), sum(len(v) for v in found.values())))
    return 0


if __name__ == '__main__':
    sys.exit(main())
