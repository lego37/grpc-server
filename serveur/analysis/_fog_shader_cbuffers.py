"""Extrait les constant buffers (noms/offsets/types) des compute shaders LOT-09."""
import os
import UnityPy

BUNDLES = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
TARGETS = {"FogOfWarVisibility", "FogOfWarUpSample", "MinimapCompute",
           "VolumetricFogOfWarRayMarching", "VolumetricWarFogSim"}

found = {}
for name in sorted(os.listdir(BUNDLES)):
    if not name.endswith(".bundle"):
        continue
    try:
        env = UnityPy.load(os.path.join(BUNDLES, name))
        for obj in env.objects:
            if obj.type.name != "ComputeShader":
                continue
            d = obj.read()
            if d.m_Name in TARGETS and d.m_Name not in found:
                found[d.m_Name] = d
    except Exception:
        pass

lines = ["| Shader | CBuffer | Champ | Type | Offset | Taille |", "|---|---|---|---|---:|---|"]
for shader in sorted(found):
    d = found[shader]
    for var in d.variants or []:
        for cb in var.constantBuffers or []:
            if not cb.params:
                continue
            for p in cb.params:
                lines.append("| `%s` | `%s` | `%s` | %s | %s | %sx%s |" % (
                    shader, cb.name, p.name, p.type, p.offset,
                    p.rowCount, p.colCount))
            break  # un seul variant suffit

out = os.path.join(os.path.dirname(os.path.abspath(__file__)), "_fog_shader_cbuffers.md")
open(out, "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
print(len(lines) - 2, "parametres ->", out)
print("\n".join(lines[:12]))