"""Dump m_CommonParameters des passes SSU (usage interne)."""
import json

import UnityPy

BUNDLE = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64\2fa2b6e70fed51f3d26c422052c7443a.bundle"
SHADER = "Sprite Shaders Ultimate/GUI SSU"

env = UnityPy.load(BUNDLE)
for obj in env.objects:
    if obj.type.name != "Shader":
        continue
    d = obj.read_typetree()
    pf = d.get("m_ParsedForm") or {}
    if pf.get("m_Name") != SHADER:
        continue
    pa = pf["m_SubShaders"][0]["m_Passes"][0]
    for key in ("progVertex", "progFragment"):
        prog = pa.get(key) or {}
        print("=====", key)
        print("m_CommonParameters:", json.dumps(prog.get("m_CommonParameters"), ensure_ascii=False)[:3000])
    break
