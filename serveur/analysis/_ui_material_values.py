#!/usr/bin/env python
"""Extrait les valeurs utiles des materiaux UI et leurs layouts de constant buffer.

Entree  : ``_ui_shaders_meta.json`` (proprietes, materiaux, passes)
          ``_ui_shader_asm_index.json`` (layout ``UnityPerMaterial`` par etape)

Sortie  : ``_ui_material_values.json``

Pour chaque famille de shader, le fichier contient :

  * ``used_properties`` : les membres de ``UnityPerMaterial`` reellement
    presents dans le cbuffer compile du pixel shader, avec offset et taille ;
  * ``textures`` : les slots ``tN`` du pixel shader ;
  * ``constant_values`` : valeurs identiques sur tous les materiaux ;
  * ``varying_values`` : proprietes qui changent, avec la liste des valeurs
    distinctes rencontrees ;
  * ``materials`` : pour chaque materiau, uniquement les valeurs qui divergent
    de la valeur par defaut declaree par le shader, plus les mots-cles, la
    file de rendu et les textures non nulles.

Les shaders SSU et TMP n'ont pas de layout annote (leurs blobs sont dans le
bundle ``2fa2...``) : pour eux, ``used_properties`` est l'ensemble des
proprietes declarees, et le fichier signale ``layout_annotated: false``.
"""
from __future__ import annotations

import json
import os
import re

ROOT = os.path.dirname(os.path.abspath(__file__))

FAMILIES = [
    "Shader Graphs/SG_UiBlur",
    "Shader Graphs/SG_UIHologram",
    "Shader Graphs/SG_UI_Portrait",
    "Shader Graphs/SG_UiMinimap",
    "UI/Glow",
    "Sprite Shaders Ultimate/GUI SSU",
    "Sprite Shaders Ultimate/Additive SSU",
    "TextMeshPro/Distance Field",
]

# Proprietes toujours conservees, meme egales au defaut : ce sont elles qui
# portent l'effet visible et servent de point de depart a une reimplementation.
ALWAYS_KEEP = {
    "Shader Graphs/SG_UI_Portrait": {
        "_Zoom", "_BackgroundMult", "_AceMult", "_BGFXMult", "_BGFX_Opacity",
        "_EffectMult", "_Effect_Opacity", "_Effect_Noise", "_Effect_Noise_Speed",
        "_Ace_Offset", "_Parallex_Movement", "_Distortion", "_Glitch",
        "_Background_Tint", "_Effect_Tint", "_Effect_Pulse", "_Scanline_Intensity",
        "_CA_Center_Offset", "_CA_Strength", "_CA_Thickness", "_Distortion_FX_Only",
        "_Background_Effects_Distance", "_Opacity_Mask_Intensity", "_UVDefault_Ace",
        "_UVDefault_BG",
    },
    "Shader Graphs/SG_UIHologram": {
        "_NoiseStrength", "_Emission", "_HologramNoiseUV", "_HologramNoisePanner",
    },
    "Shader Graphs/SG_UiBlur": {
        "_OffScreenRendering", "_RTScale", "_DeExposureMultiplier", "_Color",
        "_UV_Offset",
    },
    "Shader Graphs/SG_UiMinimap": {
        "_UV_Tile_Offset", "_MipBlur", "_Color", "_DeExposureMultiplier",
    },
    "UI/Glow": {"_GlowColor", "_Color"},
}

MATERIAL_ORDER = [
    "UI_CustomBlur",
    "UIHologram",
    "Banner_Ghosts_01",
    "UI_MinimapFOW",
    "UI_Glow_Menus",
]


def load(name):
    with open(os.path.join(ROOT, name), encoding="utf-8") as f:
        return json.load(f)


def prop_index(shader):
    out = {}
    for p in shader.get("properties") or []:
        out[p["name"]] = p
    return out


def layout_for(index, shader_name):
    """Retourne (used_props, textures, annotated) pour un shader annote."""
    entry = (index.get("shaders") or {}).get(shader_name)
    if not entry:
        return None, None, False
    candidates = []
    for p in entry["passes"]:
        cb = (p.get("constant_buffers") or {}).get("pixel") or {}
        for slot, rec in cb.items():
            candidates.append(rec)
    if not candidates:
        return None, None, False
    # Priorite a UnityPerMaterial ; sinon $Globals (UI/Glow), qui porte les
    # proprietes du materiau dans un cbuffer global.
    best = None
    for rec in candidates:
        if rec.get("name") == "UnityPerMaterial":
            if best is None or len(rec["members"]) > len(best["members"]):
                best = rec
    if best is None:
        for rec in candidates:
            if rec.get("name") == "$Globals":
                if best is None or len(rec["members"]) > len(best["members"]):
                    best = rec
    if best is None:
        return None, None, False
    used = [
        {
            "name": m["name"],
            "kind": m["kind"],
            "offset": m["offset"],
            "size": m["size"],
            "dim": m["dim"],
            "array_size": m["array_size"],
        }
        for m in best["members"]
    ]
    textures = {}
    for p in entry["passes"]:
        for slot, tex in ((p.get("textures") or {}).get("pixel") or {}).items():
            textures[int(slot)] = {"name": tex.get("name"), "samplers": tex.get("samplers")}
    tex_list = [
        {"slot": k, "name": v["name"], "samplers": v["samplers"]}
        for k, v in sorted(textures.items())
    ]
    return used, tex_list, True


def fmt(v):
    """Arrondit les floats pour garder un JSON lisible."""
    if isinstance(v, float):
        return round(v, 6)
    if isinstance(v, list):
        return [fmt(x) for x in v]
    return v


def cbuffer_evidence(index, shader_name):
    """Releve les cbuffers declares et les registres utilises dans le DXBC.

    Utilise uniquement quand ``m_CommonParameters`` ne fournit pas de layout
    (passes HDRP ``ForwardOnly`` de SG_UiBlur/SG_UiMinimap) : les noms alors
    indisponibles sont remplaces par le couple ``(cbN, registre)``.
    """
    entry = (index.get("shaders") or {}).get(shader_name) or {}
    out = []
    for p in entry.get("passes") or []:
        subs = (p.get("stages") or {}).get("pixel") or []
        base = next((s for s in subs if s.get("file") and not s.get("keywords")), None)
        if not base:
            continue
        path = os.path.join(ROOT, base["file"])
        if not os.path.exists(path):
            continue
        txt = open(path, encoding="utf-8", errors="replace").read()
        decls = re.findall(r"dcl_constantbuffer CB(\d+)\[(\d+)\]", txt)
        regs = sorted({(int(a), int(b)) for a, b in re.findall(r"cb(\d+)\[(\d+)\]", txt)})
        out.append(
            {
                "pass": p.get("pass"),
                "pass_name": p.get("name"),
                "declared": [{"cb": int(a), "slots": int(b)} for a, b in decls],
                "used": [{"cb": a, "register": b, "byte_offset": b * 16} for a, b in regs],
                "file": base["file"],
            }
        )
    return out


def same(a, b, eps=1e-6):
    if isinstance(a, list) and isinstance(b, list):
        return len(a) == len(b) and all(same(x, y, eps) for x, y in zip(a, b))
    if isinstance(a, (int, float)) and isinstance(b, (int, float)):
        return abs(float(a) - float(b)) <= eps
    return a == b


def main():
    meta = load("_ui_shaders_meta.json")
    index = load("_ui_shader_asm_index.json")
    mats = {m["name"]: m for m in meta["materials"]}

    out = {
        "generated": meta.get("generated"),
        "method": (
            "Valeurs lues dans m_SavedProperties des materiaux ; layout UnityPerMaterial "
            "lu dans m_CommonParameters du pixel shader (m_VectorParams[].m_Index, octets). "
            "Les proprietes dupliquees dans m_Floats/m_Colors sont ignorees."
        ),
        "families": {},
    }

    for shader_name in FAMILIES:
        shader = meta["shaders"].get(shader_name)
        if not shader:
            continue
        props = prop_index(shader)
        used, tex_list, annotated = layout_for(index, shader_name)
        if used is None:
            used = [
                {"name": n, "kind": p.get("type"), "offset": None, "size": None,
                 "dim": len(p.get("default") or []), "array_size": 0}
                for n, p in props.items()
            ]
        used_names = [u["name"] for u in used]
        keep = ALWAYS_KEEP.get(shader_name, set())

        family_mats = [m for m in meta["materials"] if m["shader"] == shader_name]
        # Les materiaux crees automatiquement par Unity a cote d'un ShaderGraph
        # portent le nom du shader, n'ont aucune texture et une file -1 : ce ne
        # sont pas des assets utilises par l'UI.
        default_mats = [m["name"] for m in family_mats if m.get("custom_render_queue") == -1 and m["name"].startswith("SG_")]
        family_mats = [m for m in family_mats if m["name"] not in default_mats]
        family_mats.sort(key=lambda m: (MATERIAL_ORDER.index(m["name"]) if m["name"] in MATERIAL_ORDER else 99, m["name"]))

        per_mat = {}
        values_by_prop = {}
        for m in family_mats:
            floats = {k: fmt(v) for k, v in m["floats"].items()}
            colors = {k: fmt(v) for k, v in m["colors"].items()}
            diff = {}
            for name in used_names:
                p = props.get(name) or {}
                default = p.get("default")
                if name in colors:
                    val = colors[name]
                    differing = default is not None and not same(val, default)
                    if differing or name in keep:
                        diff[name] = val
                elif name in floats:
                    val = floats[name]
                    differing = default is not None and not same(val, default)
                    if differing or name in keep:
                        diff[name] = val
            tex = [
                {"name": t["name"], "texture": (t.get("texture") or {}).get("name"),
                 "size": [(t.get("texture") or {}).get("width"), (t.get("texture") or {}).get("height")]}
                for t in m["texenvs"] if t.get("texture")
            ]
            per_mat[m["name"]] = {
                "render_queue": m.get("custom_render_queue"),
                "keywords": m.get("valid_keywords") or [],
                "values": diff,
                "textures": tex or None,
            }
            for name in used_names:
                if name in colors:
                    values_by_prop.setdefault(name, set()).add(json.dumps(colors[name]))
                elif name in floats:
                    values_by_prop.setdefault(name, set()).add(json.dumps(floats[name]))

        constant, varying = {}, {}
        for name, vals in sorted(values_by_prop.items()):
            decoded = [json.loads(v) for v in vals]
            if len(decoded) == 1:
                constant[name] = decoded[0]
            else:
                varying[name] = sorted(decoded, key=lambda x: json.dumps(x))

        out["families"][shader_name] = {
            "bundle": shader.get("bundle"),
            "layout_annotated": annotated,
            "default_material_assets": default_mats,
            "material_count": len(family_mats),
            "subshaders": len(shader.get("subshaders") or []),
            "keywords_declared": [k["name"] for k in shader.get("keywords") or []],
            "used_properties": used,
            "used_properties_source": "compiled_cbuffer" if annotated else "declared_properties",
            "textures": tex_list,
            "pixel_cbuffer_evidence": None if annotated else cbuffer_evidence(index, shader_name),
            "constant_values": constant,
            "varying_values": varying,
            "materials": per_mat,
        }

    path = os.path.join(ROOT, "_ui_material_values.json")
    with open(path, "w", encoding="utf-8") as f:
        json.dump(out, f, ensure_ascii=False, indent=1)
    print("wrote", path, os.path.getsize(path), "bytes")
    for name, fam in out["families"].items():
        print(
            "%-52s mats=%3d used=%3d const=%3d vary=%3d annotated=%s"
            % (name, fam["material_count"], len(fam["used_properties"]),
               len(fam["constant_values"]), len(fam["varying_values"]), fam["layout_annotated"])
        )


if __name__ == "__main__":
    main()
