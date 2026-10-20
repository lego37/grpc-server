import base64, collections, json, re, sys
sys.path.insert(0, r"E:\Battle Aces (Beta)\work\serveur\analysis")
import il2cpp_disasm as D
from capstone import CS_OP_MEM, CS_OP_IMM, CS_OP_REG
from capstone.x86 import X86_REG_RIP, X86_REG_R8, X86_REG_EDX

VA = 0x183979D30   # CommonServiceDataPbReflection..ctor
code = D.fit(VA, 0x60000)

insns = list(D.md.disasm(code, VA))
print("instructions:", len(insns))

# cibles d'appel les plus frequentes
cnt = collections.Counter(i.op_str for i in insns if i.mnemonic == "call")
print("top call targets:")
for t, n in cnt.most_common(6):
    print("   ", t, n, D.STRINGS.get(int(t, 16) & 0xFFFFFFFFFFFFFFFF, "")[:60])

# index -> chunk avec appariement strict (distance <= 2 instructions)
pairs, pending, pi = [], None, -99
for n, insn in enumerate(insns):
    if insn.mnemonic == "xor" and len(insn.operands) == 2 and \
       insn.operands[0].type == CS_OP_REG and insn.operands[0].reg == X86_REG_EDX and \
       insn.operands[1].type == CS_OP_REG and insn.operands[1].reg == X86_REG_EDX:
        if pending is not None and n - pi <= 2:
            pairs.append((0, pending))
        pending = None
        continue
    if insn.mnemonic == "mov" and len(insn.operands) == 2:
        o0, o1 = insn.operands
        if o0.type == CS_OP_REG and o1.type == CS_OP_MEM and o1.mem.base == X86_REG_RIP:
            t = insn.address + insn.size + o1.mem.disp
            if o0.reg == X86_REG_R8:
                pending = D.STRINGS.get(t); pi = n
        elif o0.type == CS_OP_REG and o0.reg == X86_REG_EDX and o1.type == CS_OP_IMM:
            if pending is not None and n - pi <= 2:
                pairs.append((o1.imm, pending))
            pending = None

b64 = [(i, s) for i, s in pairs if s and len(s) % 4 == 0 and re.fullmatch(r"[A-Za-z0-9+/]+={0,2}", s)]
idx = {}
for i, s in b64:
    idx.setdefault(i, []).append(s)
ks = sorted(idx)
print("pairs:", len(pairs), "| base64:", len(b64), "| indices:", len(ks), "| min", min(ks), "max", max(ks))
print("doublons:", {k: len(v) for k, v in idx.items() if len(v) > 1})
print("trous:", [k for k in range(min(ks), max(ks) + 1) if k not in idx])
if ks and not any(len(v) > 1 for v in idx.values()):
    raw = b"".join(base64.b64decode(idx[k][0]) for k in ks)
    print("taille:", len(raw))
    print("tete:", raw[:80])
