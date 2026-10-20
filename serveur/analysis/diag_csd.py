import base64, bisect, json, re, sys
sys.path.insert(0, r"E:\Battle Aces (Beta)\work\serveur\analysis")
import il2cpp_disasm as D
from capstone import CS_OP_MEM, CS_OP_IMM, CS_OP_REG
from capstone.x86 import X86_REG_RIP, X86_REG_R8, X86_REG_EDX

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
VA = 0x183979D30   # CommonServiceDataPbReflection..ctor

code = D.fit(VA, 0x60000)
pairs, pending, order = [], None, []
for insn in D.md.disasm(code, VA):
    if insn.mnemonic == "xor" and len(insn.operands) == 2 and \
       insn.operands[0].type == CS_OP_REG and insn.operands[0].reg == X86_REG_EDX and \
       insn.operands[1].type == CS_OP_REG and insn.operands[1].reg == X86_REG_EDX:
        if pending is not None:
            pairs.append((0, pending)); order.append(("xor0", pending))
        pending = None
        continue
    if insn.mnemonic == "mov" and insn.operands:
        o0 = insn.operands[0]
        if o0.type == CS_OP_REG and len(insn.operands) > 1 and insn.operands[1].type == CS_OP_MEM \
           and insn.operands[1].mem.base == X86_REG_RIP:
            t = insn.address + insn.size + insn.operands[1].mem.disp
            s = D.STRINGS.get(t)
            if o0.reg == X86_REG_R8:
                pending = s
            elif s and s not in (None, "") and re.fullmatch(r"[A-Za-z0-9+/]+={0,2}", s) and len(s) % 4 == 0:
                # charge un litteral base64 dans un autre registre : sequence Concat ?
                order.append(("ld", s))
        elif o0.type == CS_OP_REG and o0.reg == X86_REG_EDX and len(insn.operands) > 1 and insn.operands[1].type == CS_OP_IMM:
            if pending is not None:
                pairs.append((insn.operands[1].imm, pending))
            pending = None

b64 = [(i, s) for i, s in pairs if s and len(s) % 4 == 0 and re.fullmatch(r"[A-Za-z0-9+/]+={0,2}", s)]
idx = {}
for i, s in b64:
    idx.setdefault(i, []).append(s)
ks = sorted(idx)
print("pairs total:", len(pairs), "| base64:", len(b64), "| indices:", len(ks),
      "| min", min(ks), "max", max(ks))
print("doublons:", {k: len(v) for k, v in idx.items() if len(v) > 1})
print("trous:", [k for k in range(min(ks), max(ks) + 1) if k not in idx])
print("fraction de litteraux base64 charges dans un autre registre:", sum(1 for k, _ in order if k == "ld"))
print("taille reconstructible:", sum(len(base64.b64decode(idx[k][0])) for k in ks))
print("--- 20 premiers litteraux vus hors R8 (ordre) ---")
n = 0
for k, s in order:
    if k == "ld":
        print("   ", s[:70]); n += 1
        if n >= 20: break
