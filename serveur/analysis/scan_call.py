import json, struct, sys, bisect
from capstone import Cs, CS_ARCH_X86, CS_MODE_64, CS_OP_IMM

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
DLL = r"E:\Battle Aces (Beta)\Battle Aces (Beta)\GameAssembly.dll"
IMAGE_BASE = 0x180000000

with open(DLL, "rb") as f:
    DATA = f.read()
e = struct.unpack_from("<I", DATA, 0x3C)[0]
_n = struct.unpack_from("<H", DATA, e + 6)[0]
_so = struct.unpack_from("<H", DATA, e + 20)[0]
_b = e + 24 + _so
SECS = []
for i in range(_n):
    b = DATA[_b + i * 40: _b + (i + 1) * 40]
    SECS.append((struct.unpack_from("<I", b, 12)[0], struct.unpack_from("<I", b, 8)[0],
                 struct.unpack_from("<I", b, 20)[0], struct.unpack_from("<I", b, 16)[0]))

def va_to_off(va):
    rva = va - IMAGE_BASE
    for v, vs, p, ps in SECS:
        if v <= rva < v + max(vs, ps):
            return p + (rva - v)
    return None

def fit(va, size):
    o = va_to_off(va)
    return DATA[o:o + size] if o is not None else b""

am = json.load(open(JSON, encoding="utf-8"))["addressMap"]
NAMES = {}
for m in am["methodDefinitions"]:
    NAMES.setdefault(int(m["virtualAddress"], 16), m.get("dotNetSignature") or m.get("name"))

target = int(sys.argv[1], 16)
groupf = sys.argv[2] if len(sys.argv) > 2 else ""

meth = []
for m in am["methodDefinitions"]:
    g = m.get("group") or ""
    if groupf and groupf not in g:
        continue
    va = int(m["virtualAddress"], 16)
    if va == 0:
        continue
    meth.append(va)
meth = sorted(set(meth))
addrs = sorted({int(m["virtualAddress"], 16) for m in am["methodDefinitions"] if int(m["virtualAddress"], 16)})

md = Cs(CS_ARCH_X86, CS_MODE_64)
md.detail = True
print("### scan de %d methodes (filtre groupe='%s') ; recherche call 0x%X" % (len(meth), groupf, target))
hits = 0
for va in meth:
    i = bisect.bisect_right(addrs, va)
    nxt = addrs[i] if i < len(addrs) else va + 0x400
    size = nxt - va
    if size <= 0:
        continue
    size = min(size, 0x10000)
    code = fit(va, size)
    if not code:
        continue
    for insn in md.disasm(code, va):
        if insn.mnemonic == "call":
            for op in insn.operands:
                if op.type == CS_OP_IMM and (op.imm & 0xFFFFFFFFFFFFFFFF) == target:
                    print("  %s  (0x%X)  @ 0x%X" % (NAMES.get(va, "?"), va, insn.address))
                    hits += 1
                    break
print("### %d appelant(s)" % hits)
