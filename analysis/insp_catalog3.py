#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import base64
import json
import re

CAT = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json"
cat = json.load(open(CAT, encoding="utf-8"))
kd = base64.b64decode(cat["m_KeyDataString"])

pat = re.compile(rb"([0-9a-f]{32})[\x00-\xff]{1,3}([ -~]{4,})")
pairs = []
for m in pat.finditer(kd):
    g = m.group(1).decode()
    addr = m.group(2).decode("ascii", "replace")
    pairs.append((g, addr))
print("paires guid->adresse : %d" % len(pairs))

print()
print("=== adresses contenant '/Scene/' ou '.unity' et liees aux cartes ===")
for g, a in pairs:
    if ("unity" in a.lower() or "/Scene/" in a) and ("RGame" in a):
        print("   %s -> %s" % (g, a))

print()
print("=== adresses contenant RGameFTUE / RGameTutorial / RGame1v1 (toutes) ===")
for g, a in pairs:
    if "RGameFTUE" in a or "RGameTutorial" in a:
        print("   %s -> %s" % (g, a))

print()
print("=== guid e5faefada0b4fb94dac8a23c675ab696 ? ===")
for g, a in pairs:
    if g == "e5faefada0b4fb94dac8a23c675ab696":
        print("   -> %s" % a)
print("(fin)")
