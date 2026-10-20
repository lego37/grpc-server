#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import base64
import json
import re
import sys

CAT = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json"
cat = json.load(open(CAT, encoding="utf-8"))

wanted = sys.argv[1:] or ["RGameFTUE", "RGameTutorial", "RGame1v1"]

print("=== m_InternalIds : entrees contenant un nom de carte ===")
for iid in cat["m_InternalIds"]:
    if any(w in iid for w in wanted):
        print("   ", iid)

print()
print("=== m_KeyDataString decode : recherche des noms ===")
kd = base64.b64decode(cat["m_KeyDataString"])
print("taille decodee :", len(kd))
for w in wanted:
    for m in re.finditer(re.escape(w.encode()), kd):
        s = max(0, m.start() - 80)
        chunk = kd[s:m.start() + 80]
        txt = "".join(chr(c) if 32 <= c < 127 else "." for c in chunk)
        print("   %-14s @%d : %s" % (w, m.start(), txt))

print()
print("=== cle d'asset du replay e5faefada0b4fb94dac8a23c675ab696 ===")
h = "e5faefada0b4fb94dac8a23c675ab696"
for i, iid in enumerate(cat["m_InternalIds"]):
    if h in iid:
        print("   m_InternalIds[%d] = %s" % (i, iid))
if h.encode() in kd:
    print("   present dans m_KeyDataString @%d" % kd.find(h.encode()))
else:
    print("   absent de m_KeyDataString")
