"""Dump complet de l'etat de la passe UI/Glow."""
import json

import UnityPy

BUNDLE = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\2fa2b6e70fed51f3d26c422052c7443a.bundle"
SHADER = "UI/Glow"

env = UnityPy.load(BUNDLE)
for obj in env.objects:
    if obj.type.name != "Shader":
        continue
    d = obj.read_typetree()
    pf = d.get("m_ParsedForm") or {}
    if pf.get("m_Name") != SHADER:
        continue
    pa = pf["m_SubShaders"][0]["m_Passes"][0]
    state = pa.get("m_State") or {}
    print("state keys:", sorted(state.keys()))
    print(json.dumps(state, ensure_ascii=False, indent=1))
    print("parsed form keys:", sorted(pf.keys()))
    print("render queue:", d.get("m_RenderQueue"), "parsed:", pf.get("m_RenderQueue"))
    break
