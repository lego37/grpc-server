"""Construit la table id -> (cle, nom) des cosmetiques du build 37822.

Sources (extraites des bundles du client, cf. dump_assets.py) :
  CosmeticItemTable.asset.raw    : entetes + N * (uint32 id, uint32 type, uint64 cle)
  CosmeticItems_fr-FR.asset.raw  : entrees (uint64 cle, int32 len, utf8 nom)

Sortie : analysis/cosmetic_ids.tsv  (id, type, cle hex, nom)
"""
import struct

TABLE = r"E:\Battle Aces (Beta)\work\serveur\analysis\CosmeticItemTable.asset.raw"
LOC = r"E:\Battle Aces (Beta)\work\serveur\analysis\CosmeticItems_fr-FR.asset.raw"
OUT = r"E:\Battle Aces (Beta)\work\serveur\analysis\cosmetic_ids.tsv"

t = open(TABLE, "rb").read()
count = struct.unpack_from("<I", t, 0x34)[0]
print("entrees annoncees :", count)
rows = []
o = 0x38
for i in range(count):
    cid, ctype, key = struct.unpack_from("<IIQ", t, o)
    rows.append([cid, ctype, key, ""])
    o += 16
print("table lue jusqu'a 0x%x (taille 0x%x)" % (o, len(t)))

loc = {}
d = open(LOC, "rb").read()
for off in range(0x30, len(d) - 12):
    key = struct.unpack_from("<Q", d, off)[0]
    ln = struct.unpack_from("<i", d, off + 8)[0]
    if 1 <= ln <= 200 and off + 12 + ln <= len(d):
        try:
            s = d[off + 12:off + 12 + ln].decode("utf-8")
        except UnicodeDecodeError:
            continue
        if s and all(31 < ord(c) for c in s) and s not in loc:
            loc[key] = s

print("noms localises :", len(loc))
missing = 0
for r in rows:
    r[3] = loc.get(r[2], "")
    if not r[3]:
        missing += 1
print("sans nom :", missing)

with open(OUT, "w", encoding="utf-8") as f:
    f.write("id\ttype\tcle fr\n")
    for cid, ctype, key, name in rows:
        f.write("%d\t%d\t0x%016x\t%s\n" % (cid, ctype, key, name))
print("ecrit", OUT)
for r in rows[:12]:
    print(r[0], r[1], "0x%016x" % r[2], r[3])
