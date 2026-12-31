import collections
import os

from paths import GAME_ROOT

EXPORT = os.path.join(GAME_ROOT, "unity", "ripped_2026_2_0_0",
                      "ExportedProject", "Assets")

by_field = collections.Counter()
examples = collections.defaultdict(list)
fileid_by_field = collections.defaultdict(collections.Counter)

for dirpath, _dn, files in os.walk(EXPORT):
    for name in files:
        if not name.endswith(".asset"):
            continue
        path = os.path.join(dirpath, name)
        try:
            text = open(path, encoding="utf-8", errors="replace").read()
        except OSError:
            continue
        for field in ("_castType:", "_statusEffects:", "_targetAbilityConstraint:",
                      "_deckSlot:", "_loadCapacity:", "_setupTime:",
                      "_unloadRange:", "_immunityTargetFilter:",
                      "_modifierTargetFilter:", "_availabilityFilter:",
                      "TargetFilters:", "_charges:", "_resourceCost:"):
            if field in text:
                by_field[field] += 1
                if len(examples[field]) < 3:
                    examples[field].append(name)
                pos = text.find("m_Script: {fileID: ")
                if pos >= 0:
                    fid = text[pos + len("m_Script: {fileID: "):].split(",")[0].strip()
                    fileid_by_field[field][fid] += 1

for field, n in by_field.most_common():
    print("%-32s %4d  %s" % (field, n, ", ".join(examples[field])))
    for fid, c in fileid_by_field[field].most_common(3):
        print("        fileID %-12s %d" % (fid, c))

print("\n-- assets Ability*/StatusEffect*/TargetPriority* --")
names = []
for dirpath, _dn, files in os.walk(EXPORT):
    for name in files:
        if name.endswith(".asset") and (
                name.startswith("Ability") or name.startswith("StatusEffect")
                or name.startswith("TargetPriority")):
            names.append(name)
print(len(names), "assets")
for n in sorted(names)[:40]:
    print("   ", n)