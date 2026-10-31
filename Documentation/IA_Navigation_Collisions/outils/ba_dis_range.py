"""Disassemble one VA range of a PE and resolve call targets + rip-relative data.

Usage:
    python ba_dis_range.py <dll> <start-va-hex> <length-hex> [--strings]

Works on absolute VAs (image base included). Prints one line per instruction and,
for `call`, the target; for rip-relative memory operands pointing into .rdata,
the ASCII string when printable.
"""
import sys, struct
import capstone

sys.path.insert(0, r'C:\Users\lego37\AppData\Local\Temp\opencode')


class PE:
    def __init__(self, path):
        self.path = path
        self.d = open(path, 'rb').read()
        d = self.d
        pe = struct.unpack_from('<I', d, 0x3C)[0]
        self.pe = pe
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
                return s
        return None

    def cstr(self, rva):
        o = self.off(rva)
        if o is None:
            return None
        raw = self.d[o:o + 200].split(b'\0')[0]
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
    length = int(sys.argv[3], 16)
    want_strings = '--strings' in sys.argv
    pe = PE(path)
    md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64)
    md.detail = True
    o = pe.off(start - pe.base)
    code = pe.d[o:o + length]
    for ins in md.disasm(code, start):
        line = '%016X: %-8s %s' % (ins.address, ins.mnemonic, ins.op_str)
        extra = ''
        if ins.mnemonic == 'call' and ins.operands:
            op = ins.operands[0]
            if op.type == capstone.x86.X86_OP_IMM:
                extra = '   ; -> %X' % op.imm
        if want_strings:
            for op in ins.operands:
                if op.type == capstone.x86.X86_OP_MEM and op.mem.base == capstone.x86.X86_REG_RIP:
                    tgt = ins.address + ins.size + op.mem.disp
                    s = pe.cstr(tgt - pe.base)
                    if s:
                        extra += '   ; "%s"' % s
                        break
        print(line + extra)


if __name__ == '__main__':
    main()
