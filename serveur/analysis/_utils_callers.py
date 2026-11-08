"""Trouve les appelants directs (E8 rel32) d'une ou plusieurs methodes LOT-20.

Corrige deux defauts de ``scan_callers_fast.py`` :
  * accepte des RVA (0x3B08170) comme des VA (0x183B08170) ;
  * nomme l'appelant en repassant par ``names_index.tsv`` (RVA).

Usage :
    python -u _utils_callers.py 0x3B08170 [0x3B08150 ...]
"""
import bisect
import os
import struct
import sys

from paths import ANALYSIS, GAME

DLL = GAME + r"\GameAssembly.dll"
NAMES_PATH = os.path.join(ANALYSIS, "names_index.tsv")
BASE = 0x180000000

with open(DLL, "rb") as fh:
    data = fh.read()
e = struct.unpack_from("<I", data, 0x3C)[0]
nsec = struct.unpack_from("<H", data, e + 6)[0]
sizeopt = struct.unpack_from("<H", data, e + 20)[0]
base = e + 24 + sizeopt
secs = []
for i in range(nsec):
    b = data[base + i * 40: base + (i + 1) * 40]
    secs.append((b[:8].rstrip(b"\0").decode(),
                 struct.unpack_from("<I", b, 12)[0],
                 struct.unpack_from("<I", b, 8)[0],
                 struct.unpack_from("<I", b, 20)[0],
                 struct.unpack_from("<I", b, 16)[0]))

NAMES = {}
with open(NAMES_PATH, encoding="utf-8", errors="replace") as fh:
    for line in fh:
        p = line.rstrip("\n").split("\t")
        if len(p) >= 2:
            NAMES.setdefault(int(p[0], 16), p[1])
ADDRS = sorted(NAMES)


def owner_rva(rva):
    i = bisect.bisect_right(ADDRS, rva) - 1
    if i < 0:
        return "?"
    return NAMES[ADDRS[i]]


def norm(a):
    v = int(a, 16)
    return v - BASE if v >= BASE else v


targets = [norm(a) for a in sys.argv[1:]]
tset = set(targets)
found = 0
for nm, va, vs, pa, ps in secs:
    if nm not in (".text", "il2cpp"):
        continue
    blob = data[pa:pa + ps]
    pos = blob.find(b"\xe8")
    while pos >= 0:
        if pos + 5 <= len(blob):
            rel = struct.unpack_from("<i", blob, pos + 1)[0]
            src_rva = va + pos
            tgt = BASE + src_rva + 5 + rel
            if tgt in tset:
                print("target 0x%X <- call at 0x%X in %s [%s]"
                      % (tgt, BASE + src_rva, owner_rva(src_rva), nm))
                found += 1
        pos = blob.find(b"\xe8", pos + 1)

called = {}
for nm, va, vs, pa, ps in secs:
    if nm not in (".text", "il2cpp"):
        continue
    blob = data[pa:pa + ps]
    pos = blob.find(b"\xe8")
    while pos >= 0:
        if pos + 5 <= len(blob):
            rel = struct.unpack_from("<i", blob, pos + 1)[0]
            src_rva = va + pos
            tgt = src_rva + 5 + rel
            if tgt in tset:
                called.setdefault(tgt, set()).add(owner_rva(src_rva))
        pos = blob.find(b"\xe8", pos + 1)

print("\n-- resume par cible --")
for t in targets:
    callers = sorted(called.get(t, ()))
    print("0x%X : %d appelant(s)%s"
          % (t, len(callers),
             "" if not callers else " -> " + ", ".join(callers)))
print("total", found)
