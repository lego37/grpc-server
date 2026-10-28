#!/usr/bin/env python3
"""Dump cible de composants UI d'un prefab Unity (YAML AssetRipper).

Sert au diagnostic du rendu : couleurs et sprites des Image, textes TMP,
CanvasGroup, boutons. Ne modifie rien.

Usage :
    python unity_ui_images.py <prefab> --path LoadoutButton
    python unity_ui_images.py <prefab> --path PlayButton --depth 3
"""
from __future__ import annotations

import argparse
import re
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from unity_prefab_tree import load, build_tree, index_components, transform_of  # noqa: E402


def short(value: str, limit: int = 70) -> str:
    value = " ".join(value.split())
    return value if len(value) <= limit else value[: limit - 1] + "~"


def resolve_names(assets_root: Path, cache_path: Path) -> dict[str, str]:
    """guid -> nom d'asset (cache JSON). Construit en lisant les .meta."""
    if cache_path.is_file():
        try:
            import json
            return json.loads(cache_path.read_text(encoding="utf-8"))
        except Exception:
            pass
    import json
    import os
    mapping: dict[str, str] = {}
    for root, _dirs, files in os.walk(assets_root):
        for name in files:
            if not name.endswith(".meta"):
                continue
            path = Path(root) / name
            try:
                head = path.read_text(encoding="utf-8", errors="replace")[:200]
            except Exception:
                continue
            for line in head.splitlines()[:3]:
                match = re.search(r"guid:\s*([0-9a-f]{32})", line)
                if match:
                    mapping[match.group(1)] = name[: -len(".meta")]
                    break
    try:
        cache_path.write_text(json.dumps(mapping), encoding="utf-8")
    except Exception:
        pass
    return mapping


def sprite_name(value: str, names: dict[str, str]) -> str:
    match = re.search(r"guid:\s*([0-9a-f]{32})", value or "")
    if not match:
        return "builtin" if "fileID: 0" in (value or "") else "?"
    return names.get(match.group(1), match.group(1)[:8])


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("prefab")
    parser.add_argument("--path", required=True, help="fragment du chemin (ex. LoadoutButton)")
    parser.add_argument("--depth", type=int, default=4)
    args = parser.parse_args()

    uy = load(Path(args.prefab))
    assets = Path(args.prefab).parent
    while assets.name != "Assets" and assets.parent != assets:
        assets = assets.parent
    names = resolve_names(assets, Path(r"E:\BattleAces_guid_names.json")) if assets.is_dir() else {}
    comps = index_components(uy)
    transforms = transform_of(uy)
    roots, children = build_tree(uy)

    def name_of(go_id: str) -> str:
        return uy.objects[go_id].name if go_id in uy.objects else "?"

    def go_of_transform(tr_id: str) -> str:
        for gid, tr in transforms.items():
            if tr.file_id == tr_id:
                return gid
        return ""

    def walk(go_id: str, path: str, depth: int) -> None:
        if depth < 0:
            return
        current = f"{path}/{name_of(go_id)}" if path else name_of(go_id)
        if args.path.lower() in current.lower():
            dump_node(go_id, current)
        for child_id in children.get(go_id, []):
            walk(child_id, current, depth - 1)

    def dump_node(go_id: str, path: str) -> None:
        obj = uy.objects.get(go_id)
        active = obj.fields.get("m_IsActive", "?") if obj else "?"
        print(f"\n== {path} active={active}")
        tr = transforms.get(go_id)
        if tr is not None:
            for key in ("m_AnchoredPosition", "m_SizeDelta", "m_LocalScale"):
                if key in tr.fields:
                    print(f"   {key}: {short(tr.fields[key])}")
        for comp in comps.get(go_id, []):
            fields = comp.fields
            kind = ""
            details = []
            if "m_Sprite" in fields:
                kind = "Image"
                details.append("color=" + short(fields.get("m_Color", "")))
                details.append("sprite=" + sprite_name(fields.get("m_Sprite", ""), names))
                details.append("type=" + short(fields.get("m_Type", "")))
                details.append("enabled=" + fields.get("m_Enabled", "?"))
            elif "m_text" in fields:
                kind = "TMP"
                details.append("text=" + repr(short(fields.get("m_text", ""), 60)))
                details.append("color=" + short(fields.get("m_fontColor", fields.get("m_color", "")), 60))
                details.append("font=" + short(fields.get("m_fontAsset", ""), 60))
                details.append("enabled=" + fields.get("m_Enabled", "?"))
            elif "m_Alpha" in fields or "m_alpha" in fields:
                kind = "CanvasGroup"
                details.append("alpha=" + fields.get("m_Alpha", fields.get("m_alpha", "?")))
            elif "m_OnClick" in fields or "m_TargetGraphic" in fields:
                kind = "Button"
                details.append("enabled=" + fields.get("m_Enabled", "?"))
                details.append("target=" + short(fields.get("m_TargetGraphic", ""), 50))
            elif comp.class_id == "114":
                kind = "Mono"
                m = re.search(r"guid:\s*([0-9a-f]+)", fields.get("m_Script", ""))
                details.append("script=" + (m.group(1) if m else "?"))
                keys = [k for k in fields if not k.startswith("m_")]
                if keys:
                    details.append("fields=" + ",".join(keys[:10]))
                details.append("enabled=" + fields.get("m_Enabled", "?"))
            else:
                continue
            print(f"   {kind}: " + " ".join(details))

    for root in roots:
        walk(root, "", args.depth)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
