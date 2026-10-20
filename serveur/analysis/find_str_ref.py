# Retrouve la methode qui reference une chaine litteurale ("ratisser large").
#   python find_str_ref.py "does not have ai tuning assigned"
#   python find_str_ref.py "sur un fragment" "autre fragment"
# 1) cherche la chaine dans il2cpp.json (stringLiterals) -> adresse virtuelle
# 2) balaie les sections executables de GameAssembly.dll a la recherche d'une
#    reference RIP-relative vers cette adresse
# 3) affiche la methode qui contient l'instruction (via methodDefinitions)
import json, struct, sys
from bisect import bisect_right

JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"
DLL = r"E:\Battle Aces (Beta)\Battle Aces (Beta)\GameAssembly.dll"
BASE = 0x180000000

pats = [p.lower() for p in sys.argv[1:]]
if not pats:
    sys.exit("usage: find_str_ref.py <fragment de chaine> [...]")

d = json.load(open(JSON, encoding="utf-8"))["addressMap"]

# ---------------------------------------------------------------- chaines
targets = {}
for s in d["stringLiterals"]:
    txt = s.get("string") or ""
    for p in pats:
        if p in txt.lower():
            targets[int(s["virtualAddress"], 16)] = txt
            break
print("=== chaines trouvees ===")
for a, t in targets.items():
    print("  %#x  %r" % (a, t[:160]))
if not targets:
    sys.exit("aucune chaine ne correspond")

# ---------------------------------------------------------------- methodes
NAMES = {}
for m in d["methodDefinitions"]:
    NAMES.setdefault(int(m["virtualAddress"], 16),
                     (m.get("group", "?").split("/")[-1] + "." +
                      (m.get("dotNetSignature") or m.get("name"))))
A = sorted(NAMES)


def owner(va):
    i = bisect_right(A, va) - 1
    return NAMES[A[i]] if i >= 0 else "?"


# ---------------------------------------------------------------- PE
data = open(DLL, "rb").read()
e = struct.unpack_from("<I", data, 0x3C)[0]
nsec = struct.unpack_from("<H", data, e + 6)[0]
szopt = struct.unpack_from("<H", data, e + 20)[0]
sb = e + 24 + szopt
secs = []
for i in range(nsec):
    b = data[sb + i * 40: sb + (i + 1) * 40]
    name = b[:8].rstrip(b"\0").decode("ascii", "replace")
    vsize, va, rawsize, raw = struct.unpack_from("<IIII", b, 8)
    flags = struct.unpack_from("<I", b, 36)[0]
    secs.append((name, va, vsize, raw, rawsize, flags))

hits = []
for name, va, vsize, raw, rawsize, flags in secs:
    if not (flags & 0x20000000):        # pas executable
        continue
    blob = data[raw:raw + rawsize]
    print("scan %s (%d octets)" % (name, len(blob)))
    for off in range(0, len(blob) - 6):
        d32 = struct.unpack_from("<i", blob, off)[0]
        tgt = BASE + va + off + 4 + d32
        if tgt in targets:
            hits.append((BASE + va + off, tgt))

print("=== references ===")
seen = set()
for va, tgt in hits:
    key = (va, tgt)
    if key in seen:
        continue
    seen.add(key)
    print("  %#x -> %#x  %r\n      dans %s" % (va, tgt, targets[tgt][:70], owner(va)))
if not hits:
    print("  aucune reference RIP-relative (peut-etre un tableau de pointeurs)")
