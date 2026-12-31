"""Table Markdown des 33 types LOT-09.

Usage :
    python -u _fog_table.py
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_fog_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

RX_FIELD = re.compile(
    r"^\t(?:public|private|protected|internal)\s+(?:static\s+|readonly\s+|const\s+)*"
    r"([\w<>\[\],\.` ]+?)\s+([\w<>`]+);\s*//Field offset:\s*(0x[0-9A-Fa-f]+)")

NESTED_FIELDS = {
    "FoWUnitData": "VisionRange:float@0x0",
    "GpuFootprint": "SquarePayload:Vector4@0x0 ; Color:Vector4@0x10",
    "SGParam": "NameId:int@0x10 ; Name:string@0x18 ; Type:SGParamType@0x20 ; T:Texture@0x28 ; V:Vector4@0x30",
    "SGParamType": "Texture=0 ; Float=1 ; Vector2=2 ; Vector3=3 ; Color=4 ; Max=5",
    "SimProfileId": "Init=0 ; UpdateForceAndConfine=1 ; SimLBMD3Q19=2 ; SimLBMD3Q27=3 ; UpdateRmin=4 ; UpdateEnemyRmin=5 ; UpdateFog=6 ; AdvectDen=7 ; MipGenDen=8 ; MaxId=9",
}


def family(name, kind):
    if name in ("FogOfWarManager", "FoWUnitData", "MapInfo",
                "RefreshFogOfWarModeSignal", "FogOfWarQuality"):
        return "Fog of War (cœur)"
    if name in ("VisibilityRendererCompute", "Blur", "BlurType"):
        return "Visibilité / blur"
    if name in ("FogOfWarOverlayPass", "OverlayFogPreview"):
        return "Overlay HDRP"
    if name.startswith("Volumetric") or name.startswith("VolumetricWar") or \
            name in ("SGParam", "SGParamType", "SimProfileId",
                     "EnemyUnitFogData", "FriendlyUnitFogData"):
        return "Volumétrique (LQT)"
    if name.startswith("Minimap") or name == "GpuFootprint" or name == "ArmyMinimapColors":
        return "Minimap"
    if name == "DebugModifyFogOfWarCommand":
        return "Debug"
    return "Divers"


rows = []
for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) < 3:
        continue
    name, kind, rel = parts
    if name in NESTED_FIELDS:
        fields = [NESTED_FIELDS[name]]
    else:
        text = open(os.path.join(DIFF, rel), encoding="utf-8-sig", errors="replace").read()
        fields = []
        for raw in text.splitlines():
            m = RX_FIELD.match(raw)
            if m:
                fields.append("%s:%s@%s" % (m.group(2), m.group(1).strip(), m.group(3)))
        fields = [" ; ".join(fields)] if fields else []
    rows.append((name, kind, rel, family(name, kind), fields[0] if fields else "\u2014"))

rows.sort(key=lambda r: (r[3], r[0]))
lines = ["| Type | Genre | Famille | Fichier | Champs (offset) |", "|---|---|---|---|---|"]
for name, kind, rel, fam, fields in rows:
    lines.append("| `%s` | %s | %s | `%s` | %s |" % (name, kind, fam, rel, fields))
out = os.path.join(HERE, "_fog_table.md")
open(out, "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
print(len(rows), "rows ->", out)