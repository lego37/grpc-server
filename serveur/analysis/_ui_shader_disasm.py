#!/usr/bin/env python
"""Desassemble et annote les shaders UI compiles (DXBC) du build retail.

Le bundle Addressables stocke, pour chaque Shader, un blob LZ4. Le blob
decompresse commence par une table de ``count`` entrees de 12 octets
``(offset, taille, 0)`` ; chaque entree contient soit un programme DXBC, soit
un blob de parametres. Les passes du shader (``m_ParsedForm``) referencent ces
entrees par ``m_BlobIndex`` et fournissent, dans ``m_CommonParameters``, les
noms et offsets exacts des constant buffers, textures et samplers.

Ce script :

  1. decompresse le blob et enumere les entrees ;
  2. associe chaque ``m_BlobIndex`` a son DXBC (par recherche de la signature) ;
  3. lit les layouts de constant buffers (nom, slot cb, offset octet, dimension) ;
  4. desassemble chaque DXBC avec D3DDisassemble (d3dcompiler_47.dll) ;
  5. annotes les acces ``cbX[n].xyzw`` avec le nom du membre et ecrit un
     fichier .asm par programme (passe + etape + mots-cles) ;
  6. produit ``_ui_shader_asm_index.json`` (v2) avec les layouts complets.

Sorties :
  _ui_shader_asm_annotated/*.asm
  _ui_shader_asm_index.json
"""
from __future__ import annotations

import ctypes
import hashlib
import json
import lz4.block
import os
import re
import struct
import sys
import time

import UnityPy

ROOT = os.path.dirname(os.path.abspath(__file__))
OUTDIR = os.path.join(ROOT, "_ui_shader_asm_annotated")
AA = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
BUNDLES = {
    "c072a1a956f8f9f33c43dc30422eafb5": os.path.join(AA, "c072a1a956f8f9f33c43dc30422eafb5.bundle"),
    "2fa2b6e70fed51f3d26c422052c7443a": os.path.join(AA, "2fa2b6e70fed51f3d26c422052c7443a.bundle"),
}
TARGETS = {
    "Shader Graphs/SG_UiBlur",
    "Shader Graphs/SG_UIHologram",
    "Shader Graphs/SG_UI_Portrait",
    "Shader Graphs/SG_UiMinimap",
    "UI/Glow",
    # Les deux shaders SSU sont dans le bundle 2fa2... et portent les 28
    # materiaux UI_AddColor_*. Ils ont beaucoup de variantes de mots-cles :
    # le desassemblage est utile pour prouver AddColor, InnerOutline et
    # PingPongGlow au lieu de les reconstruire.
    "Sprite Shaders Ultimate/GUI SSU",
    "Sprite Shaders Ultimate/Additive SSU",
    # TMP SDF : 8 variantes compilees par etape (base, GLOW_ON,
    # UNITY_UI_CLIP_RECT, UNITY_UI_ALPHACLIP et leurs combinaisons).
    # OUTLINE_ON / UNDERLAY_ON / BEVEL_ON ne sont pas compilees : aucun
    # materiau du build ne les active. Les desassembler prouve la formule
    # du glow des textes et l'absence d'outline malgre _OutlineWidth.
    "TextMeshPro/Distance Field",
}

DLL = ctypes.WinDLL("d3dcompiler_47.dll")
D3D_DISASM_ENABLE_DEFAULT_COMMENTS = 0x2


class ID3DBlob(ctypes.Structure):
    pass


ID3DBlob._fields_ = [("lpVtbl", ctypes.POINTER(ctypes.c_void_p))]


def _blob_bytes(blob_ptr):
    vtbl = blob_ptr.contents.lpVtbl
    get_ptr = ctypes.WINFUNCTYPE(ctypes.c_void_p, ctypes.POINTER(ID3DBlob))(vtbl[3])
    get_size = ctypes.WINFUNCTYPE(ctypes.c_size_t, ctypes.POINTER(ID3DBlob))(vtbl[4])
    release = ctypes.WINFUNCTYPE(ctypes.c_ulong, ctypes.POINTER(ID3DBlob))(vtbl[2])
    ptr = get_ptr(blob_ptr)
    size = get_size(blob_ptr)
    data = ctypes.string_at(ptr, size)
    release(blob_ptr)
    return data


def disassemble(dxbc):
    src = ctypes.create_string_buffer(dxbc, len(dxbc))
    out = ctypes.POINTER(ID3DBlob)()
    hr = DLL.D3DDisassemble(
        src,
        ctypes.c_size_t(len(dxbc)),
        ctypes.c_uint(D3D_DISASM_ENABLE_DEFAULT_COMMENTS),
        None,
        ctypes.byref(out),
    )
    if hr != 0:
        return None, hr
    return _blob_bytes(out).decode("utf-8", "replace"), 0


def u32(data, off):
    return struct.unpack_from("<I", data, off)[0]


SHADER_STAGES = {0: "pixel", 1: "vertex", 2: "geometry", 3: "hull", 4: "domain", 5: "compute"}
STAGE_BY_GpuProgramType = {15: "vertex", 17: "pixel", 16: "geometry", 18: "hull", 19: "domain", 20: "compute"}


def dxbc_stage(dxbc):
    if len(dxbc) < 32:
        return None
    n = u32(dxbc, 28)
    stage = None
    for k in range(min(n, 32)):
        off = u32(dxbc, 32 + 4 * k)
        if off + 8 > len(dxbc):
            continue
        fourcc = dxbc[off : off + 4]
        if fourcc in (b"SHDR", b"SHEX"):
            v = u32(dxbc, off + 8)
            stage = SHADER_STAGES.get((v >> 16) & 0xFFFF, stage)
    return stage


def parse_blob_table(raw):
    """Retourne la liste des (offset, taille) de la table du blob decompresse."""
    if len(raw) < 4:
        return []
    count = u32(raw, 0)
    entries = []
    for i in range(min(count, 4096)):
        base = 4 + 12 * i
        if base + 12 > len(raw):
            break
        off, size, _pad = struct.unpack_from("<III", raw, base)
        if off < 4 + 12 * count or off + size > len(raw) or size == 0:
            # Table end / donnees incoherentes : on s'arrete.
            break
        entries.append((off, size))
    return entries


def entry_dxbc(raw, entry):
    """Cherche le DXBC contenu dans une entree de la table du blob."""
    off, size = entry
    end = min(len(raw), off + size)
    pos = off
    while True:
        i = raw.find(b"DXBC", pos, end)
        if i < 0:
            return None, None
        if i + 28 <= end:
            dxbc_size = u32(raw, i + 24)
            if 28 <= dxbc_size <= end - i:
                return i, raw[i : i + dxbc_size]
        pos = i + 4


def name_map(pass_rec):
    """Index -> nom, depuis m_NameIndices (paires nom, index)."""
    return {int(i): str(n) for n, i in (pass_rec.get("m_NameIndices") or [])}


def cb_layout(pass_rec, names):
    """Construit le layout des constant buffers, par etape.

    Retourne {stage: {slot: {"name":..., "size":..., "members":[...]}}}.
    Les slots de constant buffer sont propres a chaque etape : dans
    SG_UI_Portrait, le vertex a cb0=$Globals/cb1=ShaderVariablesGlobal/cb2=
    UnityPerDraw, alors que le fragment a cb0=ShaderVariablesGlobal/
    cb1=UnityPerMaterial. Les fusionner produirait des annotations fausses.
    """
    out = {}
    for stage_key in ("progVertex", "progFragment", "progGeometry", "progHull", "progDomain"):
        prog = pass_rec.get(stage_key) or {}
        cp = prog.get("m_CommonParameters") or {}
        bindings = {}
        for b in cp.get("m_ConstantBufferBindings") or []:
            bindings[int(b.get("m_NameIndex"))] = int(b.get("m_Index"))
        stage = STAGE_BY_GpuProgramType.get(
            ((prog.get("m_PlayerSubPrograms") or [[], [], [], [{}]])[3] or [{}])[0].get("m_GpuProgramType")
        )
        if not stage:
            stage = {"progVertex": "vertex", "progFragment": "pixel"}.get(stage_key, stage_key)
        stage_out = out.setdefault(stage, {})
        for cb in cp.get("m_ConstantBuffers") or []:
            ni = int(cb.get("m_NameIndex"))
            slot = bindings.get(ni)
            if slot is None:
                continue
            rec = stage_out.setdefault(
                slot,
                {"name": names.get(ni), "size": cb.get("m_Size"), "members": [], "stages": []},
            )
            if stage and stage not in rec["stages"]:
                rec["stages"].append(stage)
            for v in cb.get("m_VectorParams") or []:
                off = int(v.get("m_Index"))
                dim = int(v.get("m_Dim") or 1)
                rec["members"].append(
                    {
                        "name": names.get(int(v.get("m_NameIndex"))),
                        "offset": off,
                        "size": dim * 4,
                        "dim": dim,
                        "array_size": v.get("m_ArraySize") or 0,
                        "kind": "vector",
                    }
                )
            for m in cb.get("m_MatrixParams") or []:
                off = int(m.get("m_Index"))
                rows = int(m.get("m_RowCount") or 4)
                rec["members"].append(
                    {
                        "name": names.get(int(m.get("m_NameIndex"))),
                        "offset": off,
                        "size": rows * 16,
                        "dim": 4,
                        "array_size": m.get("m_ArraySize") or 0,
                        "kind": "matrix",
                    }
                )
            for s in cb.get("m_StructParams") or []:
                rec["members"].append(
                    {
                        "name": names.get(int(s.get("m_NameIndex"))),
                        "offset": int(s.get("m_Index")),
                        "size": 16,
                        "dim": 4,
                        "array_size": 0,
                        "kind": "struct",
                    }
                )
    for stage_slots in out.values():
        for rec in stage_slots.values():
            rec["members"].sort(key=lambda m: (m["offset"], m["name"] or ""))
    return out


def texture_layout(pass_rec, names):
    out = {}
    for stage_key in ("progVertex", "progFragment", "progGeometry", "progHull", "progDomain"):
        prog = pass_rec.get(stage_key) or {}
        cp = prog.get("m_CommonParameters") or {}
        stage = STAGE_BY_GpuProgramType.get(
            ((prog.get("m_PlayerSubPrograms") or [[], [], [], [{}]])[3] or [{}])[0].get("m_GpuProgramType")
        )
        if not stage:
            stage = {"progVertex": "vertex", "progFragment": "pixel"}.get(stage_key, stage_key)
        stage_out = out.setdefault(stage, {})
        for t in cp.get("m_TextureParams") or []:
            idx = int(t.get("m_Index"))
            rec = stage_out.setdefault(idx, {"name": names.get(int(t.get("m_NameIndex"))), "samplers": []})
            rec["samplers"].append(int(t.get("m_SamplerIndex")))
        for s in cp.get("m_Samplers") or []:
            idx = int(s.get("m_Index"))
            rec = stage_out.setdefault(idx, {"name": names.get(int(s.get("m_NameIndex"))), "samplers": []})
            rec["samplers"].append(int(s.get("m_Index")))
    return out


def member_at(layout, cb_slot, byte_offset):
    cb = layout.get(cb_slot)
    if not cb:
        return None
    for m in cb["members"]:
        if m["offset"] <= byte_offset < m["offset"] + max(m["size"], 4):
            return m
    return None


CB_RE = re.compile(r"(?P<cb>cb(?P<slot>\d+)\[(?P<reg>\d+)\](?:\.(?P<comp>[xyzw]{1,4}))?)")


def annotate(asm, layout, textures, shader_name, pass_info):
    lines = []
    lines.append("//" + "=" * 76)
    lines.append("// Shader   : %s" % shader_name)
    lines.append("// Pass     : %s / %s" % (pass_info.get("pass"), pass_info.get("name")))
    lines.append("// Stage    : %s" % pass_info.get("stage"))
    lines.append("// Keywords : %s" % ", ".join(pass_info.get("keywords") or []) or "(aucun)")
    lines.append("// Blob     : %s" % pass_info.get("blob_index"))
    lines.append("// DXBC     : %s (%s octets)" % (pass_info.get("hash"), pass_info.get("size")))
    lines.append("//" + "-" * 76)
    for slot in sorted(layout):
        cb = layout[slot]
        lines.append("// cb%d = %s (%s octets)" % (slot, cb.get("name"), cb.get("size")))
        for m in cb["members"]:
            reg = m["offset"] // 16
            comp = (m["offset"] % 16) // 4
            comps = "xyzw"[comp : comp + max(1, min(4, m["size"] // 4))]
            lines.append(
                "//   cb%d[%d].%-4s %-36s off=%d size=%d dim=%d"
                % (slot, reg, comps, m["name"], m["offset"], m["size"], m["dim"])
            )
    if textures:
        lines.append("//" + "-" * 76)
        for idx in sorted(textures):
            t = textures[idx]
            lines.append("// t%d = %-36s samplers=%s" % (idx, t.get("name"), t.get("samplers")))
    lines.append("//" + "=" * 76)

    def repl(match):
        slot = int(match.group("slot"))
        reg = int(match.group("reg"))
        comp = match.group("comp") or ""
        byte = reg * 16 + (("xyzw".index(comp[0]) * 4) if comp else 0)
        member = member_at(layout, slot, byte)
        if not member:
            return match.group(0)
        suffix = ""
        if comp:
            start = "xyzw".index(comp[0])
            rel = (byte - member["offset"]) // 4
            suffix = "." + comp
            if rel > 0:
                suffix = "." + comp
        return "%s /* %s%s */" % (match.group(0), member["name"], suffix)

    for line in asm.splitlines():
        if line.lstrip().startswith("//"):
            lines.append(line)
            continue
        lines.append(CB_RE.sub(repl, line))
    return "\n".join(lines) + "\n"


def safe_name(s):
    return re.sub(r"[^A-Za-z0-9_.-]+", "_", s).strip("_")


def main():
    os.makedirs(OUTDIR, exist_ok=True)
    index = {
        "generated": time.strftime("%Y-%m-%dT%H:%M:%S"),
        "format": "ui-shader-asm-v2",
        "blob_table": "uint32 count; count * (uint32 offset, uint32 size, uint32 pad); data",
        "shaders": {},
    }
    for bundle_key, path in BUNDLES.items():
        env = UnityPy.load(path)
        for obj in env.objects:
            if obj.type.name != "Shader":
                continue
            d = obj.read_typetree()
            pf = d.get("m_ParsedForm") or {}
            name = pf.get("m_Name")
            if name not in TARGETS:
                continue
            blob = bytes(d.get("compressedBlob") or b"")
            if not blob:
                continue
            dlen = int((d.get("decompressedLengths") or [[0]])[0][0])
            raw = lz4.block.decompress(blob, uncompressed_size=dlen)
            entries = parse_blob_table(raw)
            entry_chunks = {}
            for i, entry in enumerate(entries):
                off, dxbc = entry_dxbc(raw, entry)
                if dxbc:
                    entry_chunks[i] = (off, dxbc, hashlib.sha256(dxbc).hexdigest())

            entry = {
                "bundle": bundle_key,
                "path_id": obj.path_id,
                "blob_size": len(raw),
                "blob_entries": len(entries),
                "dxbc_entries": len(entry_chunks),
                "keywords": list(enumerate(pf.get("m_KeywordNames") or [])),
                "passes": [],
            }
            for si, ss in enumerate(pf.get("m_SubShaders") or []):
                for pi, pa in enumerate(ss.get("m_Passes") or []):
                    names = name_map(pa)
                    layout = cb_layout(pa, names)
                    textures = texture_layout(pa, names)
                    pass_rec = {
                        "subshader": si,
                        "pass": pi,
                        "name": (pa.get("m_State") or {}).get("m_Name") or pa.get("m_Name") or "",
                        "type": pa.get("m_Type"),
                        "program_mask": pa.get("m_ProgramMask"),
                        "state": pa.get("m_State") or {},
                        "tags": pa.get("m_Tags") or {},
                        "name_indices": pa.get("m_NameIndices") or [],
                        "constant_buffers": layout,
                        "textures": textures,
                        "stages": {},
                    }
                    for stage_key, stage_name in (
                        ("progVertex", "vertex"),
                        ("progFragment", "pixel"),
                        ("progGeometry", "geometry"),
                        ("progHull", "hull"),
                        ("progDomain", "domain"),
                    ):
                        prog = pa.get(stage_key) or {}
                        players = prog.get("m_PlayerSubPrograms") or []
                        if len(players) <= 3 or not players[3]:
                            continue
                        subs = []
                        for sub in players[3]:
                            bi = int(sub.get("m_BlobIndex"))
                            kw = [pf["m_KeywordNames"][k] for k in (sub.get("m_KeywordIndices") or []) if k < len(pf.get("m_KeywordNames") or [])]
                            chunk = entry_chunks.get(bi)
                            rec = {
                                "blob_index": bi,
                                "keywords": kw,
                                "gpu_program_type": sub.get("m_GpuProgramType"),
                                "shader_requirements": sub.get("m_ShaderRequirements"),
                                "hash": None,
                                "size": None,
                                "stage": stage_name,
                                "file": None,
                            }
                            if chunk:
                                off, dxbc, digest = chunk
                                rec["hash"] = digest
                                rec["size"] = len(dxbc)
                                rec["dxbc_offset_in_entry"] = off - entries[bi][0] if bi < len(entries) else None
                                stage = dxbc_stage(dxbc) or stage_name
                                rec["stage"] = stage
                                asm, hr = disassemble(dxbc)
                                rec["disasm_hr"] = hr
                                if asm:
                                    pname = "%s__p%s_%s_%s_%s" % (
                                        safe_name(name),
                                        pi,
                                        stage,
                                        "-".join(kw) if kw else "base",
                                        digest[:8],
                                    )
                                    fpath = os.path.join(OUTDIR, pname + ".asm")
                                    with open(fpath, "w", encoding="utf-8") as f:
                                        f.write(
                                            annotate(
                                                asm,
                                                layout.get(stage, {}),
                                                textures.get(stage, {}),
                                                name,
                                                {
                                                    "pass": pi,
                                                    "name": pass_rec["name"],
                                                    "stage": stage,
                                                    "keywords": kw,
                                                    "blob_index": bi,
                                                    "hash": digest,
                                                    "size": len(dxbc),
                                                },
                                            )
                                        )
                                    rec["file"] = os.path.join("_ui_shader_asm_annotated", pname + ".asm")
                            subs.append(rec)
                        if subs:
                            pass_rec["stages"][stage_name] = subs
                    entry["passes"].append(pass_rec)
            index["shaders"][name] = entry
            print(name, "entries", len(entries), "dxbc", len(entry_chunks), flush=True)

    with open(os.path.join(ROOT, "_ui_shader_asm_index.json"), "w", encoding="utf-8") as f:
        json.dump(index, f, ensure_ascii=False, indent=1)
    files = [fn for fn in os.listdir(OUTDIR) if fn.endswith(".asm")]
    total = sum(os.path.getsize(os.path.join(OUTDIR, fn)) for fn in files)
    print("wrote", len(files), "asm files,", total, "bytes")


if __name__ == "__main__":
    sys.exit(main())
