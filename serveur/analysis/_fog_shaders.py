"""Extrait l'interface des ComputeShader Fog of War / minimap / volumétrique.

Lit les bundles Addressables et écrit :
- ``_fog_shaders.json`` : métadonnées brutes (kernels, cbuffers, bindings) ;
- ``_fog_shaders.md``  : table Markdown.

Le corps HLSL n'est pas dans le build (bytecode DXBC compile) ; on documente
l'interface (noms de kernels, cbuffers, buffers/textures lies).
"""
import json
import os
import UnityPy

BUNDLES = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
TARGETS = {
    "FogOfWarVisibility",
    "FogOfWarUpSample",
    "MinimapCompute",
    "VolumetricFogOfWarRayMarching",
    "VolumetricWarFogSim",
}

found = {}
for name in sorted(os.listdir(BUNDLES)):
    if not name.endswith(".bundle"):
        continue
    path = os.path.join(BUNDLES, name)
    try:
        env = UnityPy.load(path)
        for obj in env.objects:
            if obj.type.name != "ComputeShader":
                continue
            d = obj.read()
            if d.m_Name not in TARGETS or d.m_Name in found:
                continue
            tree = obj.read_typetree()
            found[d.m_Name] = {"bundle": name, "tree": tree}
    except Exception:
        pass

base = os.path.dirname(os.path.abspath(__file__))
with open(os.path.join(base, "_fog_shaders.json"), "w", encoding="utf-8") as fh:
    json.dump(found, fh, indent=2, default=str)

lines = ["| Shader | Kernel | CBuffer | Buffers / textures lies |", "|---|---|---|---|"]
for shader in sorted(found):
    tree = found[shader]["tree"]
    for var in tree.get("variants", []):
        for k in var.get("kernels", []):
            for uv in k.get("uniqueVariants", []):
                cbs = ", ".join(c.get("name", "?") for c in uv.get("cbs", []))
                binds = []
                for t in uv.get("textures", []):
                    binds.append("tex:%s" % t.get("name"))
                for t in uv.get("inBuffers", []):
                    binds.append("in:%s" % t.get("name"))
                for t in uv.get("outBuffers", []):
                    binds.append("out:%s" % t.get("name"))
                lines.append("| `%s` | `%s` | %s | %s |" % (
                    shader, k.get("name"), cbs or "—",
                    " ; ".join(binds) or "—"))
            if not k.get("uniqueVariants"):
                lines.append("| `%s` | `%s` | — | — |" % (shader, k.get("name")))

open(os.path.join(base, "_fog_shaders.md"), "w", encoding="utf-8",
     newline="\n").write("\n".join(lines) + "\n")
print("shaders:", len(found))
for shader in sorted(found):
    print("-", shader, "from", found[shader]["bundle"])
print("-> _fog_shaders.json / _fog_shaders.md")