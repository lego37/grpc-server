# Tentative de recuperation des 2 .proto restants : pour chaque index du tableau
# de morceaux base64, on garde TOUS les candidats vus et on cherche la
# combinaison qui parse (petit backtracking).
import base64, bisect, json, os, re, sys, itertools
sys.path.insert(0, r"E:\Battle Aces (Beta)\work\serveur\analysis")
import il2cpp_disasm as D
from capstone import CS_OP_MEM, CS_OP_IMM, CS_OP_REG
from capstone.x86 import X86_REG_RIP, X86_REG_R8, X86_REG_EDX
from google.protobuf import descriptor_pb2

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
OUT = r"E:\Battle Aces (Beta)\work\serveur\analysis\proto"
TARGETS = ["CommonServiceDataPbReflection", "BiServerCommonPbReflection"]

def candidates(va):
    i = bisect.bisect_right(D.ALL_ADDR, va)
    nxt = D.ALL_ADDR[i] if i < len(D.ALL_ADDR) else va + 0x40000
    code = D.fit(va, min(nxt, va + 0x40000) - va)
    pairs, pending = [], None
    for insn in D.md.disasm(code, va):
        if insn.mnemonic == "xor" and len(insn.operands) == 2 and \
           insn.operands[0].type == CS_OP_REG and insn.operands[0].reg == X86_REG_EDX and \
           insn.operands[1].type == CS_OP_REG and insn.operands[1].reg == X86_REG_EDX:
            if pending: pairs.append((0, pending))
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
                elif s and len(s) % 4 == 0 and re.fullmatch(r"[A-Za-z0-9+/]+={0,2}", s):
                    pending = s          # charge un autre registre : candidat possible
            elif o0.type == CS_OP_REG and o0.reg == X86_REG_EDX and len(insn.operands) > 1 and insn.operands[1].type == CS_OP_IMM:
                if pending:
                    pairs.append((insn.operands[1].imm, pending))
                pending = None
    return pairs

def main():
    d = json.load(open(JSON, encoding="utf-8"))["addressMap"]
    va_of = {}
    for m in d["methodDefinitions"]:
        g = m.get("group", "").split("/")
        if len(g) >= 3 and g[2] in TARGETS and m["dotNetSignature"].endswith("()"):
            va_of[g[2]] = int(m["virtualAddress"], 16)
    for cls, va in va_of.items():
        pairs = candidates(va)
        idx = {}
        for i, s in pairs:
            if s and len(s) % 4 == 0 and re.fullmatch(r"[A-Za-z0-9+/]+={0,2}", s):
                idx.setdefault(i, [])
                if s not in idx[i]:
                    idx[i].append(s)
        keys = sorted(idx)
        print(f"### {cls}: {len(keys)} indices, ambiguites:",
              {k: len(v) for k, v in idx.items() if len(v) > 1})
        print("    trous:", [k for k in range(min(keys), max(keys) + 1) if k not in idx])
        # backtracking sur les indices ambigus (limite a 5000 essais)
        amb = [k for k in keys if len(idx[k]) > 1]
        base = {k: idx[k][0] for k in keys}
        tries, found = 0, None
        for combo in itertools.product(*[idx[k] for k in amb]) if amb else [()]:
            cur = dict(base)
            for k, v in zip(amb, combo):
                cur[k] = v
            tries += 1
            if tries > 5000:
                break
            raw = b"".join(base64.b64decode(cur[k]) for k in keys)
            fdp = descriptor_pb2.FileDescriptorProto()
            try:
                fdp.ParseFromString(raw)
            except Exception:
                continue
            if fdp.name:
                found = fdp
                print("    RESOLU en", tries, "essais:", fdp.name)
                break
        if not found:
            print("    non resolu")
            continue

if __name__ == "__main__":
    main()
