# Mini-desassembleur IL2CPP : disassemble des fonctions de GameAssembly.dll
# en annotant les references RIP-relatives avec les noms/symboles issus d'il2cpp.json
# (donc SANS Ghidra). Usage :
#     python il2cpp_disasm.py 0x183795520 0x1837957A0 ...
#
# Les chemins viennent de paths.py : le depot peut etre deplace, et
# BA_GAME peut pointer une autre installation du jeu.
import json, os, struct, sys, bisect

from paths import GAME, ROOT

JSON = os.path.join(ROOT, "Il2CppInspector_output", "il2cpp.json")
DLL = os.path.join(GAME, "GameAssembly.dll")

from capstone import Cs, CS_ARCH_X86, CS_MODE_64, CS_OP_MEM, CS_OP_IMM
from capstone.x86 import X86_REG_RIP

# ---------------------------------------------------------------- PE
with open(DLL, "rb") as f:
    DATA = f.read()
e_lfanew = struct.unpack_from("<I", DATA, 0x3C)[0]
assert DATA[e_lfanew:e_lfanew+4] == b"PE\0\0", "pas un PE"
_nsec = struct.unpack_from("<H", DATA, e_lfanew+6)[0]
_size_opt = struct.unpack_from("<H", DATA, e_lfanew+20)[0]
_opt = e_lfanew + 24
_magic = struct.unpack_from("<H", DATA, _opt)[0]
if _magic == 0x20B:                                   # PE32+ (x64)
    IMAGE_BASE = struct.unpack_from("<Q", DATA, _opt + 24)[0]
else:                                                 # PE32
    IMAGE_BASE = struct.unpack_from("<I", DATA, _opt + 28)[0]
_base = _opt + _size_opt
SECS = []
for i in range(_nsec):
    b = DATA[_base + i*40: _base + (i+1)*40]
    SECS.append((b[:8].rstrip(b"\0").decode("ascii", "replace"),
                 struct.unpack_from("<I", b, 12)[0],   # VirtualAddress
                 struct.unpack_from("<I", b, 8)[0],    # VirtualSize
                 struct.unpack_from("<I", b, 20)[0],   # PointerToRawData
                 struct.unpack_from("<I", b, 16)[0]))  # SizeOfRawData

def va_to_off(va):
    rva = va - IMAGE_BASE
    for name, vaddr, vsize, paddr, psize in SECS:
        if vaddr <= rva < vaddr + max(vsize, psize):
            return paddr + (rva - vaddr)
    return None

def fit(va, size):
    off = va_to_off(va)
    return DATA[off:off+size] if off is not None else b""

# ---------------------------------------------------------------- symboles
_d = json.load(open(JSON, encoding="utf-8"))["addressMap"]
NAMES, STRINGS, ALL_ADDR = {}, {}, set()
for m in _d["methodDefinitions"]:
    a = int(m["virtualAddress"], 16)
    NAMES.setdefault(a, m.get("dotNetSignature") or m.get("name"))
    ALL_ADDR.add(a)
for k in ("apis", "exports"):
    for m in _d[k]:
        NAMES.setdefault(int(m["virtualAddress"], 16), m.get("name"))
for t in _d["typeInfoPointers"]:
    NAMES.setdefault(int(t["virtualAddress"], 16), "TypeInfo:" + t.get("dotNetType", ""))
for s in _d["stringLiterals"]:
    STRINGS[int(s["virtualAddress"], 16)] = s["string"]
ALL_ADDR = sorted(ALL_ADDR)
del _d

def label(va):
    if va in NAMES:
        return "  ;= %s" % NAMES[va]
    if va in STRINGS:
        t = STRINGS[va]
        return '  ;= "%s"' % (t[:100] + ("..." if len(t) > 100 else ""))
    return ""

md = Cs(CS_ARCH_X86, CS_MODE_64)
md.detail = True

def disasm(va, max_insn=2000):
    nxt = ALL_ADDR[bisect.bisect_right(ALL_ADDR, va)] if va in ALL_ADDR else None
    end_va = nxt if nxt and nxt - va < 0x4000 else va + 0x1200
    code = fit(va, end_va - va)
    print("=" * 110)
    print("### %s   (0x%X, taille max 0x%X)" % (NAMES.get(va, "?"), va, end_va - va))
    if not code:
        print("   !! octets introuvables (VA hors image ?)")
        return
    pad = 0
    for i, insn in enumerate(md.disasm(code, va)):
        anns = []
        for op in insn.operands:
            if op.type == CS_OP_MEM and op.mem.base == X86_REG_RIP:
                tgt = insn.address + insn.size + op.mem.disp
                anns.append("0x%X%s" % (tgt, label(tgt)))
            elif op.type == CS_OP_IMM:
                v = op.imm & 0xFFFFFFFFFFFFFFFF
                if v in NAMES:
                    anns.append("0x%X%s" % (v, label(v)))
        if insn.mnemonic in ("int3", "nop") and len(insn.bytes) > 1:
            pad += 1
            if pad > 6:
                print("   ... (padding)")
                break
        else:
            pad = 0
        print("   0x%X: %-38s %s" % (insn.address, insn.mnemonic + " " + insn.op_str, " | ".join(anns)))
        if i >= max_insn:
            print("   ... (limite atteinte)")
            break

if __name__ == "__main__":
    for a in sys.argv[1:]:
        disasm(int(a, 16))
