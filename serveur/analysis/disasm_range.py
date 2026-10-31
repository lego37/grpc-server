"""Desassemble une plage d'adresses exacte (sans s'arreter au premier ret).

    python disasm_range.py 0x183DEDC90 0x183DEDDD0
    python disasm_range.py 0x183DEDE00 0x183DEE0C0 --calls

Utile quand deux methodes se suivent (pas de frontiere dans il2cpp.json) ou
quand un `ret` precoce masque la fin d'une methode.
"""
import sys

import capstone
import pefile

import os
from paths import ANALYSIS, GAME_ROOT

PE = os.path.join(GAME_ROOT, "default", "GameAssembly.dll")
LABELS = os.path.join(ANALYSIS, "names_index.tsv")

pe = pefile.PE(PE, fast_load=True)
IB = pe.OPTIONAL_HEADER.ImageBase
secs = []
for s in pe.sections:
    secs.append((s.Name.decode(errors="replace").rstrip("\x00"),
                 IB + s.VirtualAddress, s.Misc_VirtualSize,
                 s.PointerToRawData, s.SizeOfRawData))


def read(addr, n):
    for _name, va, vs, off, rs in secs:
        if va <= addr < va + max(vs, rs):
            fo = off + (addr - va)
            return pe.__data__[fo:fo + n]
    return b""


labels = {}
with open(LABELS, encoding="utf-8", errors="replace") as f:
    for line in f:
        p = line.rstrip("\n").split("\t")
        if len(p) >= 3:
            try:
                a = IB + int(p[0], 16)
            except ValueError:
                continue
            labels.setdefault(a, p[1] + "." + p[2])

md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64)
md.detail = True

start = int(sys.argv[1], 16)
end = int(sys.argv[2], 16)
calls_only = "--calls" in sys.argv

data = read(start, end - start)
for ins in md.disasm(data, start):
    if ins.address >= end:
        break
    ann = ""
    for op in ins.operands:
        if (op.type == capstone.x86.X86_OP_MEM
                and op.mem.base == capstone.x86.X86_REG_RIP):
            tgt = ins.address + ins.size + op.mem.disp
            if labels.get(tgt):
                ann += " ; " + labels[tgt]
            else:
                b = read(tgt, 160)
                if b:
                    st = b.split(b"\x00")[0]
                    try:
                        s = st.decode("utf-8")
                        if 3 <= len(s) <= 120 and all(
                                c.isprintable() or c in "\r\n\t" for c in s):
                            ann += " ; STR " + repr(s)
                    except UnicodeDecodeError:
                        pass
        if op.type == capstone.x86.X86_OP_IMM and labels.get(op.imm):
            ann += " ; " + labels[op.imm]
    if calls_only and not (ins.mnemonic.startswith("call")
                           or ins.mnemonic.startswith("jmp")
                           or "STR" in ann):
        continue
    print("%016X  %-30s %-10s %s%s"
          % (ins.address, ins.bytes.hex(), ins.mnemonic, ins.op_str, ann))
