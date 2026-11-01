#!/usr/bin/env python
"""Inventaire des shaders et materiaux de l'UI de Battle Aces (retail).

Sorties :
  _ui_shaders_meta.json   : shaders UI (m_ParsedForm complet, proprietes,
                            keywords, subshaders, passes, etat de rendu,
                            proprietes du bloc Properties exporte).
  _ui_materials_props.json: materiaux UI/portrait/TMP avec leurs proprietes
                            sauvegardees, keywords et shader resolu.

Sources :
  - bundles Addressables du build retail (Shader, Material, Texture2D) ;
  - export AssetRipper 2022.3.40f1 pour le bloc Properties lisible et le
    marqueur DummyShaderTextExporter.

Le script ne lit que les objets Shader, Material et les Texture2D referencees :
il ne parcourt jamais les MonoBehaviours, qui font planter UnityPy sur le
bundle 2fa2 (1,1 Go).
"""
from __future__ import annotations

import hashlib
import json
import os
import re
import sys
import time
from collections import OrderedDict

import UnityPy

ROOT = os.path.dirname(os.path.abspath(__file__))
AA = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
BUNDLES = OrderedDict(
    [
        ("2fa2b6e70fed51f3d26c422052c7443a", os.path.join(AA, "2fa2b6e70fed51f3d26c422052c7443a.bundle")),
        ("c072a1a956f8f9f33c43dc30422eafb5", os.path.join(AA, "c072a1a956f8f9f33c43dc30422eafb5.bundle")),
        ("393d50e2dcba19c82fc70e75224c2c85", os.path.join(AA, "393d50e2dcba19c82fc70e75224c2c85.bundle")),
    ]
)
EXPORT = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets"

PROP_RE = re.compile(r'^(?P<name>\w+)\s*\(\s*"(?P<desc>[^"]*)"\s*,\s*(?P<type>[^)]+)\)\s*=\s*(?P<default>.*)$')
ATTR_RE = re.compile(r"^\s*\[([^\]]*)\]")

TYPE_NAMES = {0: "Color", 1: "Vector", 2: "Float", 3: "Range", 4: "Texture"}
PROP_FLAGS = {
    1: "HideInInspector",
    2: "PerRendererData",
    4: "NoScaleOffset",
    8: "Normal",
    16: "HDR",
    32: "Gamma",
    64: "NonModifiableTextureData",
    128: "MainTexture",
    256: "MainColor",
}


def log(*a):
    print(*a, flush=True)


def sha256_file(path, limit=None):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        while True:
            chunk = f.read(1 << 20)
            if not chunk:
                break
            h.update(chunk)
            if limit and f.tell() >= limit:
                break
    return h.hexdigest()


def parse_export_properties(path):
    """Lit le bloc Properties { ... } d'un .shader exporte."""
    with open(path, "r", encoding="utf-8", errors="replace") as f:
        text = f.read()
    lines = text.splitlines()
    props = []
    in_block = False
    depth = 0
    for raw in lines:
        line = raw.rstrip()
        if not in_block:
            if re.match(r"^\s*Properties\s*\{", line):
                in_block = True
                depth = 1
                continue
            continue
        depth += line.count("{") - line.count("}")
        if depth <= 0:
            break
        s = line.strip()
        if not s or s.startswith("//"):
            continue
        attrs = []
        while True:
            m = ATTR_RE.match(s)
            if not m:
                break
            attrs.append(m.group(1))
            s = s[m.end():].strip()
        m = PROP_RE.match(s)
        if not m:
            continue
        props.append(
            {
                "name": m.group("name"),
                "display": m.group("desc"),
                "type": m.group("type").strip(),
                "default": m.group("default").strip(),
                "attributes": attrs,
                "raw": raw.strip(),
            }
        )
    return {
        "path": path,
        "size": os.path.getsize(path),
        "dummy": "DummyShaderTextExporter" in text,
        "properties": props,
        "sha256": sha256_file(path),
    }


def find_export_shader(name, index):
    """AssetRipper remplace les '/' du nom de shader par '_'.

    On essaie le nom complet, puis la variante aplatie, puis les copies
    suffixees _0/_1 produites par l'export.
    """
    candidates = [name, name.replace("/", "_")]
    candidates += [name.replace("/", "_") + "_%d" % i for i in range(4)]
    for base in candidates:
        for cand in index.get(base, []):
            return cand
    base = name.split("/")[-1]
    for cand in index.get(base, []):
        return cand
    return None


def build_export_index():
    index = {}
    for dirpath, _dirnames, filenames in os.walk(EXPORT):
        for fn in filenames:
            if fn.endswith(".shader"):
                index.setdefault(fn[:-7], []).append(os.path.join(dirpath, fn))
    return index


def prop_to_dict(p):
    flags = int(p.get("m_Flags", 0))
    t = int(p.get("m_Type", 0))
    tex = p.get("m_DefTexture") or {}
    return {
        "name": p.get("m_Name"),
        "description": p.get("m_Description"),
        "type": TYPE_NAMES.get(t, t),
        "flags": flags,
        "flag_names": [n for b, n in PROP_FLAGS.items() if flags & b],
        "default": [p.get("m_DefValue[0]"), p.get("m_DefValue[1]"), p.get("m_DefValue[2]"), p.get("m_DefValue[3]")],
        "default_texture": tex.get("m_DefaultName"),
        "texture_dim": tex.get("m_TexDim"),
    }


def state_to_dict(st):
    out = {"name": st.get("m_Name")}
    blends = []
    for i in range(8):
        b = st.get("rtBlend%d" % i) or {}
        if not b:
            continue
        entry = {
            "slot": i,
            "src": (b.get("srcBlend") or {}).get("val"),
            "src_name": (b.get("srcBlend") or {}).get("name"),
            "dst": (b.get("destBlend") or {}).get("val"),
            "dst_name": (b.get("destBlend") or {}).get("name"),
            "src_alpha": (b.get("srcBlendAlpha") or {}).get("val"),
            "dst_alpha": (b.get("destBlendAlpha") or {}).get("val"),
            "op": (b.get("blendOp") or {}).get("val"),
            "op_alpha": (b.get("blendOpAlpha") or {}).get("val"),
        }
        blends.append(entry)
    out["blend"] = blends
    for k in (
        "rtSeparateBlend",
        "zWrite",
        "zTest",
        "cull",
        "conservative",
        "offsetFactor",
        "offsetUnits",
        "alphaToMask",
        "fog",
        "lighting",
        "renderQueue",
    ):
        if k in st:
            out[k] = st.get(k)
    stencil = st.get("stencil") or {}
    if stencil:
        out["stencil"] = {
            k: stencil.get(k)
            for k in ("enabled", "ref", "readMask", "writeMask", "comp", "pass", "fail", "zfail")
            if k in stencil
        }
    return out


def shader_to_dict(env, obj, bundle_key, export_index, texture_cache):
    d = obj.read_typetree()
    pf = d.get("m_ParsedForm") or {}
    name = pf.get("m_Name") or d.get("m_Name")
    props = [prop_to_dict(p) for p in (pf.get("m_PropInfo") or {}).get("m_Props", [])]
    subshaders = []
    for ss in pf.get("m_SubShaders") or []:
        passes = []
        for p in ss.get("m_Passes") or []:
            passes.append(
                {
                    "state": state_to_dict(p.get("m_State") or {}),
                    "tags": p.get("m_Tags") or {},
                    "program_mask": p.get("m_ProgramMask"),
                    "has_instancing": p.get("m_HasInstancingVariant"),
                    "name_indices": p.get("m_NameIndices"),
                    "type": p.get("m_Type"),
                }
            )
        subshaders.append(
            {
                "tags": ss.get("m_Tags") or {},
                "lod": ss.get("m_LOD"),
                "passes": passes,
            }
        )
    keywords = []
    for kn, kf in zip(pf.get("m_KeywordNames") or [], pf.get("m_KeywordFlags") or []):
        keywords.append({"name": kn, "flags": kf})

    export = None
    path = find_export_shader(name, export_index) if name else None
    if path:
        export = parse_export_properties(path)

    return {
        "name": name,
        "bundle": bundle_key,
        "path_id": obj.path_id,
        "custom_editor": pf.get("m_CustomEditorName"),
        "fallback": pf.get("m_FallbackName"),
        "dependencies": pf.get("m_Dependencies") or [],
        "keywords": keywords,
        "properties": props,
        "subshaders": subshaders,
        "platforms": d.get("platforms") or [],
        "decompressed_lengths": d.get("decompressedLengths") or [],
        "stage_counts": d.get("stageCounts") or [],
        "shader_is_baked": d.get("m_ShaderIsBaked"),
        "platform_blob_bytes": sum(
            int(x) for arr in (d.get("decompressedLengths") or []) for x in (arr if isinstance(arr, list) else [arr])
        ),
        "export": export,
    }


def resolve_texture(env, pptr, cache):
    if not pptr:
        return None
    pid = pptr.get("m_PathID")
    fid = pptr.get("m_FileID")
    if not pid:
        return None
    key = (id(env), pid)
    if key in cache:
        return cache[key]
    val = {"path_id": pid, "file_id": fid}
    if fid == 0:
        for o in env.objects:
            if o.path_id == pid:
                try:
                    t = o.read_typetree()
                    val["name"] = t.get("m_Name")
                    val["type"] = o.type.name
                    if o.type.name == "Texture2D":
                        val["width"] = t.get("m_Width")
                        val["height"] = t.get("m_Height")
                        val["format"] = t.get("m_TextureFormat")
                except Exception as exc:  # pragma: no cover - defensive
                    val["error"] = str(exc)
                break
    cache[key] = val
    return val


def material_to_dict(env, obj, bundle_key, shader_names, texture_cache):
    d = obj.read_typetree()
    sp = d.get("m_SavedProperties") or {}
    shader_ref = d.get("m_Shader") or {}
    shader_name = shader_names.get((bundle_key, shader_ref.get("m_PathID")))
    texenvs = []
    for name, val in sp.get("m_TexEnvs") or []:
        texenvs.append(
            {
                "name": name,
                "texture": resolve_texture(env, val.get("m_Texture"), texture_cache),
                "scale": val.get("m_Scale"),
                "offset": val.get("m_Offset"),
            }
        )
    return {
        "name": d.get("m_Name"),
        "bundle": bundle_key,
        "path_id": obj.path_id,
        "shader": shader_name,
        "shader_path_id": shader_ref.get("m_PathID"),
        "shader_file_id": shader_ref.get("m_FileID"),
        "valid_keywords": d.get("m_ValidKeywords") or [],
        "invalid_keywords": d.get("m_InvalidKeywords") or [],
        "custom_render_queue": d.get("m_CustomRenderQueue"),
        "double_sided_gi": d.get("m_DoubleSidedGI"),
        "enable_instancing": d.get("m_EnableInstancingVariants"),
        "string_tags": d.get("stringTagMap") or [],
        "disabled_passes": d.get("disabledShaderPasses") or [],
        "floats": dict(sp.get("m_Floats") or []),
        "colors": dict(sp.get("m_Colors") or []),
        "ints": dict(sp.get("m_Ints") or []),
        "texenvs": texenvs,
    }


def main():
    t0 = time.time()
    export_index = build_export_index()
    log("export shaders:", sum(len(v) for v in export_index.values()))

    envs = {}
    for key, path in BUNDLES.items():
        log("load", key, "...")
        envs[key] = UnityPy.load(path)
        log("  objects", len(envs[key].objects))

    wanted_materials = set()
    inventory_path = os.path.join(ROOT, "_ui_visual_inventory.json")
    if os.path.exists(inventory_path):
        inv = json.load(open(inventory_path, encoding="utf-8"))
        for item in inv["materials"]["items"]:
            if item.get("name"):
                wanted_materials.add(item["name"])

    texture_cache = {}
    shader_names = {}
    materials = {}

    # Passe 1 : lire tous les materiaux des trois bundles. Le nom du shader
    # n'est pas encore resolu ; le filtrage par famille se fait en passe 3.
    # Ce balayage est volontairement large : deux materiaux UI ne suivent pas
    # la convention de nommage `UI_*` (`UIHologram`, `Banner_Ghosts_01`) et
    # etaient perdus par l'ancien filtre.
    for key in BUNDLES:
        env = envs[key]
        for obj in env.objects:
            if obj.type.name != "Material":
                continue
            try:
                d = obj.read_typetree()
            except Exception:
                continue
            name = d.get("m_Name")
            if not name:
                continue
            if name in materials:
                continue
            materials[name] = (key, obj.path_id)
            shader_ref = d.get("m_Shader") or {}
            shader_names[(key, shader_ref.get("m_PathID"))] = shader_ref

    # Passe 2 : lire les shaders de tous les bundles, resoudre les noms.
    shaders = {}
    shader_by_pid = {}
    for key, env in envs.items():
        for obj in env.objects:
            if obj.type.name != "Shader":
                continue
            try:
                d = obj.read_typetree()
            except Exception:
                continue
            pf = d.get("m_ParsedForm") or {}
            name = pf.get("m_Name") or d.get("m_Name")
            shader_by_pid[(key, obj.path_id)] = name
            if name in shaders:
                continue
            shaders[name] = shader_to_dict(env, obj, key, export_index, texture_cache)

    # Passe 3 : relire les materiaux avec les noms de shaders resolus, puis
    # ne conserver que les familles UI. Le filtre s'applique au shader, pas au
    # nom du materiau : `UIHologram` et `Banner_Ghosts_01` sont des materiaux
    # UI malgre leur nom.
    #
    # Les materiaux du bundle portraits (`393d...`) referencent le shader par
    # chemin logique : le `m_PathID` est celui du bundle shaders (`c072...`).
    # Un index global par PathID evite de perdre 47 portraits sur 48.
    shader_name_global = {pid: name for (key, pid), name in shader_by_pid.items()}
    KEEP_PREFIXES = (
        "Shader Graphs/SG_Ui",
        "Shader Graphs/SG_UI",
        "Sprite Shaders Ultimate/",
        "UI/",
        "TextMeshPro/",
    )
    materials_out = []
    skipped = 0
    for name, (key, pid) in sorted(materials.items()):
        env = envs[key]
        obj = next((o for o in env.objects if o.path_id == pid), None)
        if obj is None:
            continue
        rec = material_to_dict(env, obj, key, shader_by_pid, texture_cache)
        if rec["shader"] is None:
            ref = shader_names.get((key, rec["shader_path_id"]))
            if ref:
                rec["shader"] = shader_by_pid.get((key, ref.get("m_PathID")))
        if rec["shader"] is None:
            rec["shader"] = shader_name_global.get(rec.get("shader_path_id"))
        keep = (
            (rec["shader"] or "").startswith(KEEP_PREFIXES)
            or name.startswith(("Portrait_", "Tomorrow-", "UI_"))
            or name in wanted_materials
        )
        if not keep:
            skipped += 1
            continue
        materials_out.append(rec)
    log("materials kept", len(materials_out), "skipped", skipped)

    shaders_out = {}
    for name, rec in shaders.items():
        if not name:
            continue
        if not (
            name.startswith("Shader Graphs/SG_Ui")
            or name.startswith("Shader Graphs/SG_UI")
            or name.startswith("Sprite Shaders Ultimate/")
            or name.startswith("UI/")
            or name.startswith("TextMeshPro/")
            or "UI" in name
        ):
            continue
        shaders_out[name] = rec

    meta = {
        "generated": time.strftime("%Y-%m-%dT%H:%M:%S"),
        "bundles": {k: {"path": v, "size": os.path.getsize(v)} for k, v in BUNDLES.items()},
        "shader_count": len(shaders_out),
        "material_count": len(materials_out),
        "shaders": shaders_out,
        "materials": materials_out,
    }
    out = os.path.join(ROOT, "_ui_shaders_meta.json")
    with open(out, "w", encoding="utf-8") as f:
        json.dump(meta, f, ensure_ascii=False, indent=1)
    log("wrote", out, os.path.getsize(out), "bytes")
    log("shaders", len(shaders_out), "materials", len(materials_out), "in", round(time.time() - t0, 1), "s")

    summary = {
        "generated": meta["generated"],
        "shaders": {
            n: {
                "bundle": s["bundle"],
                "properties": len(s["properties"]),
                "keywords": len(s["keywords"]),
                "passes": sum(len(ss["passes"]) for ss in s["subshaders"]),
                "fallback": s["fallback"],
                "export_dummy": (s["export"] or {}).get("dummy"),
                "export_size": (s["export"] or {}).get("size"),
            }
            for n, s in shaders_out.items()
        },
        "materials": {
            m["name"]: {
                "shader": m["shader"],
                "keywords": len(m["valid_keywords"]),
                "floats": len(m["floats"]),
                "colors": len(m["colors"]),
                "texenvs": len(m["texenvs"]),
                "custom_render_queue": m["custom_render_queue"],
            }
            for m in materials_out
        },
    }
    with open(os.path.join(ROOT, "_ui_shaders_summary.json"), "w", encoding="utf-8") as f:
        json.dump(summary, f, ensure_ascii=False, indent=1)
    log(json.dumps(summary["shaders"], ensure_ascii=False, indent=1)[:6000])


if __name__ == "__main__":
    sys.exit(main())
