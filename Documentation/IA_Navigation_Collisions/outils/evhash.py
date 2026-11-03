import struct, sys
import capstone

p = r'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\Plugins\x86_64\Simulation.dll'
d = open(p, 'rb').read()
pe = struct.unpack_from('<I', d, 0x3C)[0]
base = struct.unpack_from('<Q', d, pe + 24 + 24)[0]
ns = struct.unpack_from('<H', d, pe + 6)[0]
osz = struct.unpack_from('<H', d, pe + 20)[0]
secs = []
off = pe + 24 + osz
for i in range(ns):
    s = d[off + 40 * i:off + 40 * (i + 1)]
    nm = s[:8].rstrip(b'\0').decode()
    vs, va, rs, rp = struct.unpack_from('<IIII', s, 8)
    secs.append((nm, va, vs, rp, rs))

def sec(name):
    for n, va, vs, rp, rs in secs:
        if n == name:
            return va, vs, rp, rs

text_va, text_vs, text_rp, text_rs = sec('.text')
text = d[text_rp:text_rp + text_rs]

md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64)
md.detail = True

for val in (0x7323E51E, 0xF6F10D6B, 0xB9E6FB45):
    needle = struct.pack('<I', val)
    hits = []
    st = 0
    while True:
        i = text.find(needle, st)
        if i < 0:
            break
        st = i + 1
        hits.append(base + text_va + i)
    print('==== %08X hits=%d' % (val, len(hits)))
    for h in hits:
        start = h - 24
        o = text_rp + (start - base - text_va)
        code = d[o:o + 56]
        print('--- near %X' % h)
        for ins in md.disasm(code, start):
            mark = ' <==' if ins.address <= h < ins.address + ins.size else ''
            print('  %X: %-8s %s%s' % (ins.address, ins.mnemonic, ins.op_str, mark))
