#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Trouve dans le catalogue Addressables les entrees liees a une carte."""
import json
import sys

CAT = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\catalog.json"

cat = json.load(open(CAT, encoding="utf-8"))
print("cles racine :", list(cat.keys()))
print("m_InternalIds :", len(cat.get("m_InternalIds", [])))
print("m_KeyDataString len :", len(cat.get("m_KeyDataString", "")))
print("m_BucketDataString len :", len(cat.get("m_BucketDataString", "")))
print("m_EntryDataString len :", len(cat.get("m_EntryDataString", "")))

wanted = sys.argv[1:] or ["RGameFTUE", "RGameTutorial", "RGame1v1", "RGameGlobalSettings",
                          "RGameRequiredTables", "RGameInit", "RGameManagers"]

keys = cat.get("m_KeyDataString")
print()
print("=== recherche directe des noms dans m_KeyDataString ===")
kd = cat.get("m_KeyDataString")
if isinstance(kd, str):
    for w in wanted:
        i = kd.find(w)
        print("  %-22s : %s" % (w, ("position %d" % i) if i >= 0 else "absent"))
