#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import base64, json, re

CAT = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json"
cat = json.load(open(CAT, encoding="utf-8"))
kd = base64.b64decode(cat["m_KeyDataString"])


def show(needle, limit=6, span=140):
    print("=== %r ===" % needle)
    n = 0
    start = 0
    while True:
        i = kd.find(needle, start)
        if i < 0:
            break
        chunk = kd[max(0, i - span):i + span]
        txt = "".join(chr(c) if 32 <= c < 127 else "." for c in chunk)
        print("  @%d : %s" % (i, txt))
        n += 1
        start = i + 1
        if n >= limit:
            break
    if n == 0:
        print("  (aucune)")
    print()


show(b".unity", 4)
show(b"/Scene/", 6)
show(b"RGameFTUE", 4)
show(b"RGameTutorial", 4)
show(b"RGame1v1.unity", 4)
print("=== tous les GUID 32-hex dans le blob : nombre ===")
pat = re.compile(rb"[0-9a-f]{32}")
print("  ", len(pat.findall(kd)))
