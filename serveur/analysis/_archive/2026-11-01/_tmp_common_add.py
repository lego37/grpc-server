"""Dump m_CommonParameters vertex du shader Additive SSU."""
import json

import UnityPy

BUNDLE = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\2fa2b6e70fed51f3d26c422052c7443a.bundle"
SHADER = "Sprite Shaders Ultimate/Additive SSU"

env = UnityPy.load(BUNDLE)
for obj in env.objects:
    if obj.type.name != "Shader":
        continue
    d = obj.read_typetree()
    pf = d.get("m_ParsedForm") or {}
    if pf.get("m_Name") != SHADER:
        continue
    pa = pf["m_SubShaders"][0]["m_Passes"][0]
    prog = pa["progVertex"]
    print(json.dumps(prog.get("m_CommonParameters"), ensure_ascii=False, indent=1))
    print("names:", pf["m_PropNames"][:8] if "m_PropNames" in pf else "?")
    break
