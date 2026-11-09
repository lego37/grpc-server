"""Extrait les `EntitlementKey._id` des `UnitDefinition` (export 2026).

L'entitlement d'une unite est `UnitDefinition.EntitlementKey` (offset 0x140),
prouve par desassemblage de `UnitType.Uncapped.IEntitlementEnforced.GetEntitlement`
(`0x183E93ED0` : `mov eax, [rax + 0x140]`).

Usage : python -u _entitlements_units.py [root]
"""
import glob
import os
import re
import sys

ROOT = sys.argv[1] if len(sys.argv) > 1 else (
    r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject"
    r"\Assets\RGame\ScriptableObject\UnitDefinitions")

rows = []
for p in sorted(glob.glob(os.path.join(ROOT, "**", "*.asset"), recursive=True)):
    t = open(p, encoding="utf-8", errors="replace").read()
    ent = re.search(r"EntitlementKey:\s*\n\s*_id:\s*(-?\d+)", t)
    ut = re.search(r"UnitType:\s*\n\s*_id:\s*(-?\d+)", t)
    name = re.search(r"m_Name:\s*(.*)", t)
    rows.append((name.group(1).strip() if name else os.path.basename(p),
                 int(ut.group(1)) if ut else None,
                 int(ent.group(1)) if ent else None))

nz = [r for r in rows if r[2] not in (None, 0)]
print("# total %d, entitlement != 0 : %d" % (len(rows), len(nz)))
for r in rows:
    print("%s\t%s\t%s" % (r[0], r[1], r[2]))
