"""Trouve les appelants directs (E8 rel32) d'une ou plusieurs adresses.

Usage : python scan_callers_fast.py 0x183DDDAB0 [0x183DDC960 ...]

IMPORTANT : le code du jeu n'est PAS dans .text (7 Mo) mais dans la section
`il2cpp` (82 Mo). L'ancienne version ne scannait que .text et renvoyait donc
"aucun appelant" pour toutes les methodes du jeu (Replay.*, RGameSingleton.*,
UIInGameReplayController.*, ...). Les deux sections sont scannees ici.
"""
import struct, sys, bisect

from paths import ANALYSIS, GAME

DLL = GAME + r"\GameAssembly.dll"
NAMES_PATH = ANALYSIS + r"\names_index.tsv"
BASE = 0x180000000
with open(DLL, "rb") as f:
    data = f.read()
e = struct.unpack_from("<I", data, 0x3C)[0]
nsec = struct.unpack_from("<H", data, e + 6)[0]
sizeopt = struct.unpack_from("<H", data, e + 20)[0]
base = e + 24 + sizeopt
secs = []
for i in range(nsec):
    b = data[base + i * 40: base + (i + 1) * 40]
    secs.append((b[:8].rstrip(b"\0").decode(), struct.unpack_from("<I", b, 12)[0],
                 struct.unpack_from("<I", b, 8)[0], struct.unpack_from("<I", b, 20)[0],
                 struct.unpack_from("<I", b, 16)[0]))
NAMES = {}
with open(NAMES_PATH, encoding="utf-8") as f:
    for line in f:
        p = line.rstrip("\n").split("\t")
        if len(p) >= 2:
            NAMES.setdefault(int(p[0], 16), p[1])
ADDRS = sorted(NAMES)


def owner(va):
    i = bisect.bisect_right(ADDRS, va) - 1
    if i < 0:
        return "?"
    return NAMES[ADDRS[i]]


targets = [int(a, 16) for a in sys.argv[1:]]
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
            src = va + pos
            tgt = BASE + src + 5 + rel
            if tgt in tset:
                print("target %#x <- call at %#x in %s [%s]"
                      % (tgt, BASE + src, owner(BASE + src), nm))
                found += 1
        pos = blob.find(b"\xe8", pos + 1)
print("total", found)
