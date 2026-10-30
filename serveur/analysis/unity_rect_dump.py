#!/usr/bin/env python3
"""Dump compact des RectTransform d'un prefab/scene Unity (YAML AssetRipper).

Affiche pour chaque noeud : nom, etat actif, ancres, position ancree,
sizeDelta, pivot et echelle. Sert a reproduire la mise en page exacte d'un
menu sans ouvrir Unity.

Usage :
    python unity_rect_dump.py <fichier.prefab|.unity> [options]

Options :
    --depth N       profondeur maximale (defaut 99)
    --path TEXTE    ne garde que le noeud dont le chemin contient TEXTE
    --all           affiche aussi les noeuds inactifs
    --components    ajoute le nombre de composants et les scripts Mono
    --json          sortie JSON (liste plate)

Le script ne modifie rien.
"""
from __future__ import annotations

import argparse
import json
import re
import sys
from pathlib import Path

DOC_RE = re.compile(r"^--- !u!(\d+) &(\d+)(?: stripped)?\s*$", re.M)
NUM_RE = re.compile(r"-?\d+(?:\.\d+)?(?:e-?\d+)?")


def parse_vec(body: str, name: str) -> dict[str, float] | None:
    m = re.search(r"^  " + re.escape(name) + r":\s*\{([^}]*)\}", body, re.M)
    if not m:
        return None
    out: dict[str, float] = {}
    for part in m.group(1).split(","):
        if ":" not in part:
            continue
        k, v = part.split(":", 1)
        try:
            out[k.strip()] = float(v.strip())
        except ValueError:
            pass
    return out


def parse_scalar(body: str, name: str) -> str | None:
    m = re.search(r"^  " + re.escape(name) + r":\s*(.*)$", body, re.M)
    return m.group(1).strip() if m else None


def fmt(v: dict[str, float] | None) -> str:
    if not v:
        return "-"
    if "x" in v and "y" in v:
        return f"({v['x']:g},{v['y']:g})"
    return "(" + ",".join(f"{k}:{v[k]:g}" for k in sorted(v)) + ")"


def load(path: Path):
    text = path.read_text(encoding="utf-8", errors="replace")
    docs = list(DOC_RE.finditer(text))
    objs: dict[str, dict] = {}
    for i, m in enumerate(docs):
        cls, oid = int(m.group(1)), m.group(2)
        start = m.end()
        end = docs[i + 1].start() if i + 1 < len(docs) else len(text)
        body = text[start:end]
        objs[oid] = {"class": cls, "body": body}
    return objs


def build(path: Path):
    objs = load(path)
    gos: dict[str, dict] = {}
    rects: dict[str, dict] = {}
    for oid, obj in objs.items():
        cls, body = obj["class"], obj["body"]
        if cls == 1:  # GameObject
            name = parse_scalar(body, "m_Name") or "?"
            active = parse_scalar(body, "m_IsActive") != "0"
            comps = re.findall(r"- component: \{fileID: (\d+)\}", body)
            gos[oid] = {"id": oid, "name": name, "active": active, "components": comps}
        elif cls in (4, 224):  # Transform / RectTransform
            go_m = re.search(r"m_GameObject: \{fileID: (\d+)\}", body)
            father_m = re.search(r"m_Father: \{fileID: (\d+)\}", body)
            children = re.findall(r"- \{fileID: (\d+)\}", body)
            rects[oid] = {
                "id": oid,
                "class": cls,
                "go": go_m.group(1) if go_m else None,
                "father": father_m.group(1) if father_m else None,
                "children": children,
                "anchor_min": parse_vec(body, "m_AnchorMin"),
                "anchor_max": parse_vec(body, "m_AnchorMax"),
                "anchored": parse_vec(body, "m_AnchoredPosition"),
                "size": parse_vec(body, "m_SizeDelta"),
                "pivot": parse_vec(body, "m_Pivot"),
                "local_pos": parse_vec(body, "m_LocalPosition"),
                "local_scale": parse_vec(body, "m_LocalScale"),
                "local_rot": parse_vec(body, "m_LocalRotation"),
            }
    # go -> rect
    go_rect: dict[str, dict] = {}
    for r in rects.values():
        if r["go"]:
            go_rect[r["go"]] = r
    # roots = rects whose father is 0
    roots = [r for r in rects.values() if not r["father"] or r["father"] == "0"]
    # children may reference transform ids
    by_id = {r["id"]: r for r in rects.values()}

    rows: list[dict] = []

    def walk(r: dict, depth: int, prefix: str):
        go = gos.get(r["go"] or "", {})
        name = go.get("name", "?")
        path_str = prefix + "/" + name if prefix else name
        rows.append(
            {
                "depth": depth,
                "path": path_str,
                "name": name,
                "active": go.get("active", True),
                "anchor_min": r["anchor_min"],
                "anchor_max": r["anchor_max"],
                "anchored": r["anchored"],
                "size": r["size"],
                "pivot": r["pivot"],
                "local_pos": r["local_pos"],
                "local_scale": r["local_scale"],
                "components": go.get("components", []),
            }
        )
        if depth >= args.depth:
            return
        for cid in r["children"]:
            child = by_id.get(cid)
            if child:
                walk(child, depth + 1, path_str)

    for r in roots:
        walk(r, 0, "")
    return rows, gos, objs


def main() -> int:
    global args
    ap = argparse.ArgumentParser()
    ap.add_argument("file")
    ap.add_argument("--depth", type=int, default=99)
    ap.add_argument("--path", default=None)
    ap.add_argument("--all", action="store_true")
    ap.add_argument("--components", action="store_true")
    ap.add_argument("--json", action="store_true")
    args = ap.parse_args()
    path = Path(args.file)
    if not path.is_file():
        print(f"introuvable: {path}", file=sys.stderr)
        return 2
    rows, gos, objs = build(path)
    if args.path:
        needle = args.path.lower()
        rows = [r for r in rows if needle in r["path"].lower()]
    if not args.all:
        rows = [r for r in rows if r["active"]]
    if args.json:
        print(json.dumps(rows, indent=1))
        return 0
    for r in rows:
        flag = "" if r["active"] else " [off]"
        comp = f" comps={len(r['components'])}" if args.components else ""
        print(
            f"{'  ' * r['depth']}{r['name']}{flag}{comp} "
            f"anchor={fmt(r['anchor_min'])}..{fmt(r['anchor_max'])} "
            f"pos={fmt(r['anchored'])} size={fmt(r['size'])} "
            f"pivot={fmt(r['pivot'])} scale={fmt(r['local_scale'])}"
        )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
