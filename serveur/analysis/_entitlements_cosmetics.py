"""Extrait les `EntitlementKey._id` des `CosmeticDefinition` (export 2026).

Usage : python -u _entitlements_cosmetics.py [root]
"""
import glob
import os
import re
import sys

ROOT = sys.argv[1] if len(sys.argv) > 1 else (
    r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject"
    r"\Assets\RGame\ScriptableObject\CosmeticDefinitions")

rows = []
for p in sorted(glob.glob(os.path.join(ROOT, "**", "*.asset"), recursive=True)):
    t = open(p, encoding="utf-8", errors="replace").read()
    m = re.search(r"EntitlementKey:\s*\n\s*_id:\s*(-?\d+)", t)
    ent = int(m.group(1)) if m else None
    dev = re.search(r"_devName:\s*(.*)", t)
    lab = re.search(r"Label:\s*\n\s*_id:\s*(-?\d+)", t)
    rows.append((os.path.relpath(p, ROOT).replace("\\", "/"),
                 dev.group(1).strip() if dev else "",
                 int(lab.group(1)) if lab else None,
                 ent))

nz = [r for r in rows if r[3] not in (None, 0)]
print("# total %d, entitlement != 0 : %d" % (len(rows), len(nz)))
for r in rows:
    print("%s\t%s\t%s\t%s" % (r[0], r[1], r[2], r[3]))