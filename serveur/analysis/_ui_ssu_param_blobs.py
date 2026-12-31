"""Extrait les layouts exacts des constant buffers des shaders SSU.

Les shaders ``Sprite Shaders Ultimate`` n'ont pas de ``m_CommonParameters``
pour le pixel shader : Unity stocke les layouts dans des *parameter blobs*
separes, references par ``m_ParameterBlobIndices[3][i]``.

Format d'un parameter blob (little-endian), verifie sur GUI SSU et
Additive SSU :

```text
0x00  uint32  magic 0x0c0a75ba
0x04  uint32  nombre de sections
0x08  16 octets nuls
0x18  premiere section
```

Une section commence par un ``uint32`` :

* ``8``  : section de constant buffers. Les cbuffers se suivent jusqu'a un
  ``uint32`` nul. Chaque cbuffer est :
  ``nameLen, name (nameLen octets, aligne sur 4), size, vectorCount,
  nameIndex`` puis ``vectorCount`` vecteurs.
* ``0``  : liste de textures : ``0, count`` puis ``count`` records
  ``nameLen, name (aligne), 4 champs``.
* ``1``  : texture unique (blob sans constant buffer), meme record.

Un vecteur est ``nameLen, name (aligne), 6 uint32`` ; le champ 2 est la
dimension (1 a 4) et le champ 5 l'offset en octets dans le cbuffer.

Sorties :
  _ui_ssu_param_blobs.json   layouts par shader / etape / sous-programme
  annotation des .asm SSU    en-tete et commentaires cb0[...] exacts
  _ui_shader_asm_index.json  constant_buffers.pixel completes
"""
from __future__ import annotations

import argparse
import json
import os
import re
import struct
import time

import lz4.block
import UnityPy

ROOT = os.path.dirname(os.path.abspath(__file__))
AA = r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
BUNDLE = os.path.join(AA, "2fa2b6e70fed51f3d26c422052c7443a.bundle")
SHADERS = (
    "Sprite Shaders Ultimate/GUI SSU",
    "Sprite Shaders Ultimate/Additive SSU",
)
ASM_DIR = os.path.join(ROOT, "_ui_shader_asm_annotated")
INDEX_PATH = os.path.join(ROOT, "_ui_shader_asm_index.json")
OUT_PATH = os.path.join(ROOT, "_ui_ssu_param_blobs.json")
MAGIC = 0x0C0A75BA


def u32(data, off):
    return struct.unpack_from("<I", data, off)[0]


def read_name(data, off):
    """Lit ``nameLen`` puis le nom, et retourne (nom, offset aligne suivant)."""
    n = u32(data, off)
    if n <= 0 or n > 256 or off + 4 + n > len(data):
        raise ValueError("longueur de nom invalide a 0x%x: %d" % (off, n))
    raw = data[off + 4 : off + 4 + n]
    try:
        name = raw.decode("ascii")
    except UnicodeDecodeError as exc:
        raise ValueError("nom non ASCII a 0x%x" % off) from exc
    if not name or any(ord(c) < 32 or ord(c) > 126 for c in name):
        raise ValueError("nom invalide a 0x%x: %r" % (off, name))
    return name, (off + 4 + n + 3) & ~3


def looks_like_cbuffer(data, off):
    """Vrai si ``off`` ressemble a un en-tete de constant buffer."""
    if off + 8 > len(data):
        return False
    n = u32(data, off)
    if not 1 <= n <= 256 or off + 4 + n > len(data):
        return False
    raw = data[off + 4 : off + 4 + n]
    if any(b < 32 or b > 126 for b in raw):
        return False
    after = (off + 4 + n + 3) & ~3
    if after + 8 > len(data):
        return False
    size = u32(data, after)
    count = u32(data, after + 4)
    return 0 < size <= 4096 and count <= 128


def parse_param_blob(data):
    """Retourne la liste des constant buffers d'un parameter blob."""
    if len(data) < 0x1C or u32(data, 0) != MAGIC:
        raise ValueError("magic parameter blob invalide")
    sections = u32(data, 4)
    first = u32(data, 0x18)
    out = []
    if first != 8:
        # Blob sans constant buffer : uniquement des textures.
        return {"sections": sections, "constant_buffers": []}
    pos = 0x18
    while pos + 4 <= len(data):
        name_len = u32(data, pos)
        if name_len == 0:
            # Un zero separe deux constant buffers, ou introduit la liste
            # de textures (0, count, records...).
            if looks_like_cbuffer(data, pos + 4):
                pos += 4
                continue
            break
        name, pos = read_name(data, pos)
        if pos + 12 > len(data):
            raise ValueError("en-tete de cbuffer tronque")
        size = u32(data, pos)
        vector_count = u32(data, pos + 4)
        pos += 8
        members = []
        for _ in range(vector_count):
            member_name, pos = read_name(data, pos)
            if pos + 24 > len(data):
                raise ValueError("vecteur tronque")
            fields = struct.unpack_from("<6I", data, pos)
            pos += 24
            dim = fields[2]
            offset = fields[5]
            if not 1 <= dim <= 4 or offset % 4:
                raise ValueError(
                    "vecteur %s invalide (dim=%d offset=%d)" % (member_name, dim, offset)
                )
            members.append(
                {
                    "name": member_name,
                    "offset": offset,
                    "size": dim * 4,
                    "dim": dim,
                }
            )
        members.sort(key=lambda m: (m["offset"], m["name"]))
        out.append(
            {
                "name": name,
                "size": size,
                "members": members,
            }
        )
    return {"sections": sections, "constant_buffers": out}


def blob_entries(d):
    raw = lz4.block.decompress(
        bytes(d["compressedBlob"]), uncompressed_size=int(d["decompressedLengths"][0][0])
    )
    count = u32(raw, 0)
    entries = []
    for i in range(count):
        off, size, _pad = struct.unpack_from("<III", raw, 4 + 12 * i)
        entries.append((off, size))
    return raw, entries


def extract():
    env = UnityPy.load(BUNDLE)
    result = {
        "generated": time.strftime("%Y-%m-%dT%H:%M:%S"),
        "format": "ui-ssu-param-blobs-v1",
        "source": {
            "bundle": os.path.basename(BUNDLE),
            "blob_format": "magic 0x0c0a75ba; sections; cbuffer->vectors; textures",
        },
        "shaders": {},
    }
    for obj in env.objects:
        if obj.type.name != "Shader":
            continue
        d = obj.read_typetree()
        pf = d.get("m_ParsedForm") or {}
        name = pf.get("m_Name")
        if name not in SHADERS:
            continue
        raw, entries = blob_entries(d)
        parsed_cache = {}
        shader_rec = {
            "bundle": os.path.basename(BUNDLE),
            "path_id": obj.path_id,
            "stages": {},
        }
        for si, ss in enumerate(pf.get("m_SubShaders") or []):
            for pi, pa in enumerate(ss.get("m_Passes") or []):
                for stage_key, stage_name in (
                    ("progVertex", "vertex"),
                    ("progFragment", "pixel"),
                ):
                    prog = pa.get(stage_key) or {}
                    players = prog.get("m_PlayerSubPrograms") or []
                    if len(players) <= 3 or not players[3]:
                        continue
                    pidx = prog.get("m_ParameterBlobIndices") or [[], [], [], []]
                    pidx = pidx[3] if len(pidx) > 3 else []
                    subs = []
                    for i, sub in enumerate(players[3]):
                        pb = int(pidx[i]) if i < len(pidx) else None
                        rec = {
                            "index": i,
                            "blob_index": pb,
                            "gpu_program_type": sub.get("m_GpuProgramType"),
                            "keywords": [
                                pf["m_KeywordNames"][k]
                                for k in (sub.get("m_KeywordIndices") or [])
                                if k < len(pf.get("m_KeywordNames") or [])
                            ],
                        }
                        if pb is not None and 0 <= pb < len(entries):
                            if pb not in parsed_cache:
                                off, size = entries[pb]
                                parsed_cache[pb] = parse_param_blob(raw[off : off + size])
                            parsed = parsed_cache[pb]
                            rec["constant_buffers"] = [
                                dict(cb, slot=slot)
                                for slot, cb in enumerate(parsed["constant_buffers"])
                            ]
                        else:
                            rec["constant_buffers"] = []
                        subs.append(rec)
                    shader_rec["stages"].setdefault(stage_name, []).append(
                        {
                            "subshader": si,
                            "pass": pi,
                            "subprograms": subs,
                        }
                    )
        result["shaders"][name] = shader_rec
    return result


def load_index():
    if not os.path.exists(INDEX_PATH):
        return None
    with open(INDEX_PATH, encoding="utf-8") as f:
        return json.load(f)


def index_layouts(result, index):
    """Recopie les layouts dans _ui_shader_asm_index.json."""
    if index is None:
        return 0
    updated = 0
    for shader, rec in result["shaders"].items():
        shader_entry = (index.get("shaders") or {}).get(shader)
        if not shader_entry:
            continue
        for pass_rec in shader_entry.get("passes") or []:
            for stage_name in ("vertex", "pixel"):
                stage_subs = [
                    s for s in rec["stages"].get(stage_name, []) if s["pass"] == pass_rec.get("pass")
                ]
                if not stage_subs:
                    continue
                by_index = {s["index"]: s for s in stage_subs[0]["subprograms"]}
                for sub_idx, stage_rec in enumerate(pass_rec.get("stages", {}).get(stage_name) or []):
                    sub = by_index.get(sub_idx)
                    if not sub or not sub.get("constant_buffers"):
                        continue
                    if not any(cb.get("members") for cb in sub["constant_buffers"]):
                        # Ce blob ne serialise aucun membre (souvent une
                        # variante sans propriete custom) : garder le layout
                        # m_CommonParameters existant.
                        continue
                    layout = {}
                    for cb in sub["constant_buffers"]:
                        layout[str(cb["slot"])] = {
                            "name": cb["name"],
                            "size": cb["size"],
                            "members": cb["members"],
                            "stages": [stage_name],
                            "source": "parameter_blob",
                        }
                    stage_rec["parameter_blob"] = sub["blob_index"]
                    stage_rec["constant_buffers"] = layout
                    updated += 1
    return updated


HEADER_START = "//" + "=" * 76
BODY_MARKER = "// Generated by Microsoft"
ANNOT_RE = re.compile(r"\s*/\*[^*]*\*/")


def layout_for_index(result, shader, stage, blob_index):
    for stage_rec in result["shaders"][shader]["stages"].get(stage, []):
        for sub in stage_rec["subprograms"]:
            if sub.get("blob_index") == blob_index and sub.get("constant_buffers"):
                return {
                    str(cb["slot"]): {
                        "name": cb["name"],
                        "size": cb["size"],
                        "members": cb["members"],
                    }
                    for cb in sub["constant_buffers"]
                }
    return {}


def annotate_asm(path, layout, info):
    with open(path, encoding="utf-8", errors="replace") as f:
        lines = f.read().splitlines()
    body = None
    for i, line in enumerate(lines):
        if line.startswith(BODY_MARKER):
            body = lines[max(0, i - 1) :]
            break
    if body is None:
        return False
    body = [ANNOT_RE.sub("", line) if not line.lstrip().startswith("//") else line for line in body]

    header = [HEADER_START]
    header.append("// Shader   : %s" % info["shader"])
    header.append("// Pass     : %s / %s" % (info["pass"], info["pass_name"]))
    header.append("// Stage    : %s" % info["stage"])
    header.append("// Keywords : %s" % (", ".join(info["keywords"]) or "(aucun)"))
    header.append("// Blob     : %s" % info["blob_index"])
    header.append("// DXBC     : %s (%s octets)" % (info["hash"], info["size"]))
    header.append("// Layout   : parameter blob (m_ParameterBlobIndices)")
    header.append("//" + "-" * 76)
    for slot in sorted(layout, key=int):
        cb = layout[slot]
        header.append("// cb%s = %s (%s octets)" % (slot, cb["name"], cb["size"]))
        for m in cb["members"]:
            reg = m["offset"] // 16
            comp = (m["offset"] % 16) // 4
            comps = "xyzw"[comp : comp + max(1, min(4, m["size"] // 4))]
            header.append(
                "//   cb%s[%d].%-4s %-36s off=%d size=%d dim=%d"
                % (slot, reg, comps, m["name"], m["offset"], m["size"], m["dim"])
            )
    header.append(HEADER_START)

    # Annotation inline : on parcourt les slots dans l'ordre, le premier
    # membre dont l'intervalle contient l'offset gagne.
    ranges = []
    for slot, cb in layout.items():
        for m in cb["members"]:
            ranges.append((int(slot), m["offset"], m["offset"] + max(4, m["size"]), m["name"]))

    def repl(match):
        slot = int(match.group("slot"))
        reg = int(match.group("reg"))
        comp = match.group("comp") or ""
        byte = reg * 16 + (("xyzw".index(comp[0]) * 4) if comp else 0)
        for cb_slot, start, end, name in ranges:
            if cb_slot == slot and start <= byte < end:
                return "%s /* %s */" % (match.group(0), name)
        return match.group(0)

    cb_re = re.compile(r"cb(?P<slot>\d+)\[(?P<reg>\d+)\](?:\.(?P<comp>[xyzw]{1,4}))?")
    out = header + [
        cb_re.sub(repl, line) if not line.lstrip().startswith("//") else line for line in body
    ]
    with open(path, "w", encoding="utf-8") as f:
        f.write("\n".join(out) + "\n")
    return True


def apply_annotations(result, index):
    if index is None:
        return 0
    updated = 0
    for shader, rec in result["shaders"].items():
        shader_entry = (index.get("shaders") or {}).get(shader)
        if not shader_entry:
            continue
        for pass_rec in shader_entry.get("passes") or []:
            for stage_name in ("vertex", "pixel"):
                stage_subs = [
                    s for s in rec["stages"].get(stage_name, []) if s["pass"] == pass_rec.get("pass")
                ]
                if not stage_subs:
                    continue
                by_index = {s["index"]: s for s in stage_subs[0]["subprograms"]}
                for sub_idx, stage_rec in enumerate(pass_rec.get("stages", {}).get(stage_name) or []):
                    sub = by_index.get(sub_idx)
                    if not sub or not sub.get("constant_buffers") or not stage_rec.get("file"):
                        continue
                    if not any(cb.get("members") for cb in sub["constant_buffers"]):
                        # Les blobs vertex ne serialisent pas les membres des
                        # cbuffers Unity : conserver l'annotation existante.
                        continue
                    path = os.path.join(ROOT, stage_rec["file"].replace("/", os.sep))
                    if not os.path.exists(path):
                        continue
                    layout = {
                        str(cb["slot"]): {
                            "name": cb["name"],
                            "size": cb["size"],
                            "members": cb["members"],
                        }
                        for cb in sub["constant_buffers"]
                    }
                    info = {
                        "shader": shader,
                        "pass": pass_rec.get("pass"),
                        "pass_name": pass_rec.get("name"),
                        "stage": stage_name,
                        "keywords": sub.get("keywords") or [],
                        "blob_index": sub.get("blob_index"),
                        "hash": stage_rec.get("hash"),
                        "size": stage_rec.get("size"),
                    }
                    if annotate_asm(path, layout, info):
                        updated += 1
    return updated


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--annotate", action="store_true", help="reecrit les .asm SSU avec les layouts")
    ap.add_argument("--index", action="store_true", help="complete _ui_shader_asm_index.json")
    args = ap.parse_args()

    result = extract()
    with open(OUT_PATH, "w", encoding="utf-8") as f:
        json.dump(result, f, ensure_ascii=False, indent=1)
    print("ecrit", OUT_PATH, os.path.getsize(OUT_PATH), "octets")

    for shader, rec in result["shaders"].items():
        print("==", shader)
        for stage in ("vertex", "pixel"):
            groups = rec["stages"].get(stage) or []
            n = sum(len(g["subprograms"]) for g in groups)
            layouts = {
                tuple(
                    (cb["name"], cb["size"], len(cb["members"]), cb["members"][0]["offset"] if cb["members"] else -1)
                    for cb in sub["constant_buffers"]
                )
                for g in groups
                for sub in g["subprograms"]
            }
            print("  %-6s %3d sous-programmes, %d layouts distincts" % (stage, n, len(layouts)))

    index = load_index()
    if args.index and index is not None:
        n = index_layouts(result, index)
        index["format"] = "ui-shader-asm-v3"
        index["ssu_parameter_blobs"] = {
            "generated": result["generated"],
            "file": os.path.basename(OUT_PATH),
            "layouts_indexed": n,
        }
        with open(INDEX_PATH, "w", encoding="utf-8") as f:
            json.dump(index, f, ensure_ascii=False, indent=1)
        print("index mis a jour:", n, "sous-programmes")
    if args.annotate and index is not None:
        n = apply_annotations(result, index)
        print("asm annotes:", n)


if __name__ == "__main__":
    main()
