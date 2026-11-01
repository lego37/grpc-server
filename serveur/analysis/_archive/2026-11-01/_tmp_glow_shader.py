"""Dump du shader UI/Glow : etat serialise complet et proprietes."""
import json
import os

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
    print("renderQueue", d.get("m_RenderQueue"))
    print("customEditor", d.get("m_CustomEditor"))
    print("defaultTextures", json.dumps(d.get("m_DefaultTextures"), ensure_ascii=False)[:1200])
    print("keywords", [k.get("name") for k in d.get("m_KeywordNames") or []])
    print("subshaders", len(pf.get("m_SubShaders") or []))
    for si, sub in enumerate(pf.get("m_SubShaders") or []):
        print("== subshader", si, "tags", json.dumps(sub.get("m_Tags"), ensure_ascii=False))
        for pi, pa in enumerate(sub.get("m_Passes") or []):
            print("== pass", pi, pa.get("m_Name"), "tags", json.dumps(pa.get("m_Tags"), ensure_ascii=False))
            state = pa.get("m_State") or {}
            for key in ("rtBlend0", "m_ZWrite", "m_ZTest", "m_CullMode", "m_StencilRef",
                        "m_StencilReadMask", "m_StencilWriteMask", "m_StencilOp",
                        "m_ColorMask", "m_OffsetFactor", "m_OffsetUnits", "m_AlphaToMask"):
                if key in state:
                    print("   ", key, json.dumps(state[key], ensure_ascii=False))
            print("    progVertex cb:", json.dumps((pa.get("progVertex") or {}).get("m_CommonParameters"), ensure_ascii=False)[:900])
            print("    progFragment cb:", json.dumps((pa.get("progFragment") or {}).get("m_CommonParameters"), ensure_ascii=False)[:900])
    props = pf.get("m_PropInfo") or {}
    print("props", json.dumps(props, ensure_ascii=False)[:4000])
    break
