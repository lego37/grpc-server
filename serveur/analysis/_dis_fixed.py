"""Désassemble une plage fixe (octets) autour d'une VA, avec annotations.

Utile pour les méthodes génériques partagées dont le symbole suivant est loin :
``il2cpp_disasm.py`` retombe alors sur ``va + 0x1200`` et déborde sur les
fonctions voisines.

Usage :
    python -u _dis_fixed.py 0x1817D18A0 0x120
"""
import sys

import il2cpp_disasm as d
from capstone import CS_OP_IMM, CS_OP_MEM
from capstone.x86 import X86_REG_RIP


def disasm_range(va, size):
    code = d.fit(va, size)
    print("=" * 110)
    print("### %s   (0x%X, plage 0x%X)" % (d.NAMES.get(va, "?"), va, size))
    if not code:
        print("   !! octets introuvables")
        return
    for i, insn in enumerate(d.md.disasm(code, va)):
        anns = []
        for op in insn.operands:
            if op.type == CS_OP_MEM and op.mem.base == X86_REG_RIP:
                tgt = insn.address + insn.size + op.mem.disp
                anns.append("0x%X%s" % (tgt, d.label(tgt)))
            elif op.type == CS_OP_IMM:
                v = op.imm & 0xFFFFFFFFFFFFFFFF
                if v in d.NAMES:
                    anns.append("0x%X%s" % (v, d.label(v)))
        print("   0x%X: %-38s %s" % (insn.address,
                                     insn.mnemonic + " " + insn.op_str,
                                     " | ".join(anns)))


if __name__ == "__main__":
    va = int(sys.argv[1], 16)
    size = int(sys.argv[2], 16) if len(sys.argv) > 2 else 0x120
    disasm_range(va, size)