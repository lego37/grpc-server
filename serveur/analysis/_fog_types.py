"""Fige la liste LOT-09 (Fog of War + minimap + volumétrique).

Pas de namespace unique : ``Uncapped.FogOfWar``, ``Uncapped``, ``LQT`` et
``GamePb``. La liste combine des fichiers explicites et quelques types imbriqués
(FoWUnitData, GpuFootprint, SGParam, SGParamType, SimProfileId).

Sortie : ``_fog_types.txt`` (nom<TAB>genre<TAB>chemin).
"""
import os
import re

DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"
OUT_DIR = os.path.dirname(os.path.abspath(__file__))

FILES = [
    "RGame/Uncapped/FogOfWar/Blur.cs",
    "RGame/Uncapped/FogOfWar/BlurType.cs",
    "RGame/Uncapped/FogOfWar/FogOfWarManager.cs",
    "RGame/Uncapped/FogOfWar/FogOfWarOverlayPass.cs",
    "RGame/Uncapped/FogOfWar/MapInfo.cs",
    "RGame/Uncapped/FogOfWar/OverlayFogPreview.cs",
    "RGame/Uncapped/FogOfWar/RefreshFogOfWarModeSignal.cs",
    "RGame/Uncapped/FogOfWar/VisibilityRendererCompute.cs",
    "RGame/Uncapped/MinimapComputeLayer.cs",
    "RGame/Uncapped/MinimapElementComponent.cs",
    "RGame/Uncapped/MinimapElementPool.cs",
    "RGame/Uncapped/MinimapFootprint.cs",
    "RGame/Uncapped/MinimapInfo.cs",
    "RGame/Uncapped/MinimapInputHandler.cs",
    "RGame/Uncapped/MinimapManager.cs",
    "RGame/Uncapped/MinimapRenderer.cs",
    "RGame/Uncapped/ArmyMinimapColors.cs",
    "RGame.VariableRegister/Uncapped/FogOfWarQuality.cs",
    "RGame/Uncapped/DebugModifyFogOfWarCommand.cs",
    "RGame.Generated/GamePb/DebugModifyFogOfWarCommand.cs",
    "VolumetricWarFogRuntime/LQT/VolumetricFogOfWar.cs",
    "VolumetricWarFogRuntime/LQT/VolumetricFogOfWarCustomPass.cs",
    "VolumetricWarFogRuntime/LQT/VolumetricFogOfWarParameters.cs",
    "VolumetricWarFogRuntime/LQT/VolumetricFogSimData.cs",
    "VolumetricWarFogRuntime/LQT/VolumetricWarFogRenderer.cs",
    "VolumetricWarFogRuntime/LQT/VolumetricWarFogSimulation.cs",
    "VolumetricWarFogRuntime/LQT/EnemyUnitFogData.cs",
    "VolumetricWarFogRuntime/LQT/FriendlyUnitFogData.cs",
]

NESTED = [
    ("FoWUnitData", "struct", "RGame/Uncapped/FogOfWar/FogOfWarManager.cs"),
    ("GpuFootprint", "struct", "RGame/Uncapped/MinimapComputeLayer.cs"),
    ("SGParam", "class", "VolumetricWarFogRuntime/LQT/VolumetricFogOfWarCustomPass.cs"),
    ("SGParamType", "enum", "VolumetricWarFogRuntime/LQT/VolumetricFogOfWarCustomPass.cs"),
    ("SimProfileId", "enum", "VolumetricWarFogRuntime/LQT/VolumetricWarFogSimulation.cs"),
]

RX_TYPE = re.compile(
    r"^(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)

rows = []
for rel in FILES:
    path = os.path.join(DIFF, rel)
    text = open(path, encoding="utf-8-sig", errors="replace").read()
    for tm in RX_TYPE.finditer(text):
        rows.append((tm.group(2), tm.group(1), rel))
for name, kind, rel in NESTED:
    rows.append((name, kind, rel))

seen = set()
unique = []
for row in rows:
    key = (row[0], row[2])
    if key in seen:
        continue
    seen.add(key)
    unique.append(row)
unique.sort(key=lambda r: (r[0], r[2]))

with open(os.path.join(OUT_DIR, "_fog_types.txt"), "w",
          encoding="utf-8", newline="\n") as fh:
    for name, kind, rel in unique:
        fh.write("%s\t%s\t%s\n" % (name, kind, rel))

print(len(unique), "types ->", os.path.join(OUT_DIR, "_fog_types.txt"))
for name, kind, rel in unique:
    print("%-42s %-9s %s" % (name, kind, rel))