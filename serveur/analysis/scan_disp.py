import json, struct, sys
from capstone import Cs, CS_ARCH_X86, CS_MODE_64, CS_OP_MEM
from capstone.x86 import X86_REG_RIP

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
DLL = r"E:\Battle Aces (Beta)\Battle Aces (Beta)\GameAssembly.dll"
IMAGE_BASE = 0x180000000

with open(DLL, "rb") as f:
    DATA = f.read()
e_lfanew = struct.unpack_from("<I", DATA, 0x3C)[0]
_nsec = struct.unpack_from("<H", DATA, e_lfanew + 6)[0]
_size_opt = struct.unpack_from("<H", DATA, e_lfanew + 20)[0]
_b = e_lfanew + 24 + _size_opt
SECS = []
for i in range(_nsec):
    b = DATA[_b + i * 40: _b + (i + 1) * 40]
    SECS.append((struct.unpack_from("<I", b, 12)[0], struct.unpack_from("<I", b, 8)[0],
                 struct.unpack_from("<I", b, 20)[0], struct.unpack_from("<I", b, 16)[0]))

def va_to_off(va):
    rva = va - IMAGE_BASE
    for vaddr, vsize, paddr, psize in SECS:
        if vaddr <= rva < vaddr + max(vsize, psize):
            return paddr + (rva - vaddr)
    return None

def fit(va, size):
    off = va_to_off(va)
    return DATA[off:off + size] if off is not None else b""

am = json.load(open(JSON, encoding="utf-8"))["addressMap"]
NAMES = {}
for m in am["methodDefinitions"]:
    NAMES.setdefault(int(m["virtualAddress"], 16), m.get("dotNetSignature") or m.get("name"))
STRINGS = {int(s["virtualAddress"], 16): s["string"] for s in am["stringLiterals"]}

GROUP_FILTER = sys.argv[1] if len(sys.argv) > 1 else "FrontServerIntegration"
DISP = int(sys.argv[2], 16) if len(sys.argv) > 2 else 0x90

methods = [(int(m["virtualAddress"], 16), m.get("dotNetSignature"), m.get("group", ""))
           for m in am["methodDefinitions"] if GROUP_FILTER in (m.get("group") or "")]
methods = sorted(set(methods))
addrs = sorted({int(m["virtualAddress"], 16) for m in am["methodDefinitions"]})
import bisect

md = Cs(CS_ARCH_X86, CS_MODE_64)
md.detail = True

def label(va):
    if va in NAMES:
        return "  ;= " + NAMES[va]
    if va in STRINGS:
        t = STRINGS[va]
        return '  ;= "%s"' % (t[:90] + ("..." if len(t) > 90 else ""))
    return ""

print("### %d methodes du groupe '%s' ; recherche displacement 0x%X" % (len(methods), GROUP_FILTER, DISP))
for va, sig, grp in methods:
    i = bisect.bisect_right(addrs, va)
    nxt = addrs[i] if i < len(addrs) else va + 0x400
    size = nxt - va
    if size <= 0 or size > 0x8000:
        size = 0x800
    code = fit(va, size)
    if not code:
        continue
    insns = list(md.disasm(code, va))
    hits = []
    for k, insn in enumerate(insns):
        for op in insn.operands:
            if op.type == CS_OP_MEM and op.mem.disp == DISP and op.mem.base != X86_REG_RIP:
                hits.append(k)
                break
    if hits:
        print("-" * 100)
        print("## %s  (0x%X)" % (sig, va))
        for k in hits:
            for j in range(max(0, k - 4), min(len(insns), k + 3)):
                insn = insns[j]
                anns = []
                for op in insn.operands:
                    if op.type == CS_OP_MEM and op.mem.base == X86_REG_RIP:
                        t = insn.address + insn.size + op.mem.disp
                        anns.append("0x%X%s" % (t, label(t)))
                    elif op.type == CS_OP_MEM and op.mem.disp == DISP:
                        anns.append("<<+0x%X>>" % DISP)
                mark = "  >>>" if j == k else "     "
                print("%s 0x%X: %-42s %s" % (mark, insn.address, insn.mnemonic + " " + insn.op_str, " | ".join(anns)))
