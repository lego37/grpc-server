"""Table Markdown des 51 types LOT-06.

Usage :
    python -u _anim_table.py > _anim_table.md
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_anim_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

RX_FIELD = re.compile(
    r"^\s*(?:public|private|protected|internal)\s+(?:static\s+|readonly\s+|const\s+)*"
    r"([\w<>\[\],\.` ]+?)\s+([\w<>`]+);\s*//Field offset:\s*(0x[0-9A-Fa-f]+)")


def family(name, kind):
    if kind == "interface":
        return "Interface"
    if kind == "enum":
        return "Enum"
    if name == "AnimatorParameterTable":
        return "Table d'assets"
    if name.startswith("AnimatorParameter"):
        return "Parametre"
    if "Sync" in name or name == "AnimationSimSyncMode":
        return "Synchronisation"
    if "TriggerEvent" in name or name.startswith("TriggerEventProperty"):
        return "Trigger"
    if name.startswith("AnimationEvent") or name == "EventClipIndex":
        return "Evenement"
    if "Clip" in name or name in ("SoundClip",):
        return "Clip"
    if name.endswith("Config"):
        return "Config"
    if name.endswith("Component") or name in ("AnimAttackEvent", "HealthTimeline",
                                              "InGameTimelineController",
                                              "AudioContainerPlayable",
                                              "AudioContainerPlayableAsset",
                                              "VFXAnimationClipBinder",
                                              "CosmeticItemAssetReferenceAnimation",
                                              "OneOffAnimation"):
        return "Composant / runtime"
    return "Divers"


rows = []
for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) < 3:
        continue
    name, kind, rel = parts
    text = open(os.path.join(DIFF, rel), encoding="utf-8-sig",
                errors="replace").read()
    fields = []
    for raw in text.splitlines():
        m = RX_FIELD.match(raw)
        if m:
            fields.append("%s:%s@%s" % (m.group(2), m.group(1).strip(), m.group(3)))
    rows.append((name, kind, rel, family(name, kind), fields))

print("| Type | Genre | Famille | Champs (offset) |")
print("|---|---|---|---|")
for name, kind, rel, fam, fields in rows:
    ch = " ; ".join(fields) if fields else "—"
    print("| `%s` | %s | %s | %s |" % (name, kind, fam, ch))