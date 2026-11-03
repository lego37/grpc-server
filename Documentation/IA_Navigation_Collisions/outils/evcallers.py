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
md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64)
md.detail = True
targets = {0x18016C640: 'anchored', 0x18016C790: 'boundary', 0x18016C880: 'entity'}
callers = {k: [] for k in targets}
code = d[text_rp:text_rp + text_rs]
for ins in md.disasm(code, base + text_va):
    if ins.mnemonic == 'call' and ins.operands and ins.operands[0].type == capstone.x86.X86_OP_IMM:
        t = ins.operands[0].imm
        if t in targets:
            callers[t].append(ins.address)
for t, name in targets.items():
    print(name, hex(t), [hex(x) for x in callers[t]])
