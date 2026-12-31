#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Inventorie les sprites et materiaux references par les prefabs UI.

Objectif : distinguer ce qui vient des atlas de ce qui est stocke hors atlas
(icones d'unites, portraits, promotions de boutique, sprays) et verifier si un
asset est addressable dans le catalogue retail.

Le script ne lit que les prefabs listes dans `_uiprefab_table.json` et les
fichiers YAML de l'export. Il ne parcourt pas les MonoBehaviours du bundle.

Usage :
    python -u _ui_visual_inventory.py --assets "<export>\\Assets" \
        --catalog _catalog_guid_addr.tsv --map assets_map.json \
        --prefab-table _uiprefab_table.json --out _ui_visual_inventory.json
"""

from __future__ import annotations

import argparse
import datetime
import json
import re
from collections import Counter, defaultdict
from pathlib import Path

GUID_RE = re.compile(r"^guid: ([0-9a-f]{32})", re.MULTILINE)
SPRITE_MARKER = "\nSprite:\n"
SPRITE_REF_RE = re.compile(
    r"m_Sprite: \{fileID: -?\d+, guid: ([0-9a-f]{32}), type: \d+\}")
MATERIAL_REF_RE = re.compile(
    r"m_Material: \{fileID: -?\d+, guid: ([0-9a-f]{32}), type: \d+\}")
TEXTURE_REF_RE = re.compile(
    r"m_Texture: \{fileID: -?\d+, guid: ([0-9a-f]{32}), type: \d+\}")
NAME_RE = re.compile(r"^  m_Name: (.*)$", re.MULTILINE)
SETTINGS_RE = re.compile(r"settingsRaw: (\d+)")
TEXTURE_RE = re.compile(
    r"texture: \{fileID: -?\d+, guid: ([0-9a-f]{32}), type: \d+\}")
SHADER_RE = re.compile(
    r"m_Shader: \{fileID: -?\d+, guid: ([0-9a-f]{32}), type: \d+\}")
SHADER_NAME_RE = re.compile(r'^Shader\s+"([^"]+)"', re.MULTILINE)


def read_text(path: Path) -> str:
    return path.read_text(encoding="utf-8-sig", errors="replace")


def meta_guid(path: Path) -> str | None:
    meta = Path(str(path) + ".meta")
    if not meta.is_file():
        return None
    match = GUID_RE.search(read_text(meta))
    return match.group(1) if match else None


def normalize_address(address: str) -> str:
    address = address.replace("\\", "/").lstrip("/")
    marker = "Assets/"
    if marker in address:
        address = address.split(marker, 1)[1]
    return address


def load_catalog(path: Path) -> tuple[dict[str, str], dict[str, list[str]],
                                      dict[str, list[str]]]:
    """Retourne (adresse -> guid, basename -> adresses, stem -> adresses)."""
    by_address: dict[str, str] = {}
    by_basename: dict[str, list[str]] = defaultdict(list)
    by_stem: dict[str, list[str]] = defaultdict(list)
    for line in read_text(path).splitlines():
        if "\t" not in line:
            continue
        guid, address = line.split("\t", 1)
        normalized = normalize_address(address)
        by_address[normalized] = guid
        name = Path(normalized).name
        by_basename[name].append(address)
        by_stem[Path(name).stem].append(address)
    return by_address, by_basename, by_stem


def load_asset_map(path: Path) -> dict[str, str]:
    data = json.loads(read_text(path))
    return {key.replace("\\", "/"): value for key, value in data.items()}


def category_for(name: str, relative: str, packed: bool) -> str:
    lower = relative.lower()
    if packed:
        return "atlas"
    if "unitimages" in lower and name.startswith("UnitPreview_"):
        return "unit_preview"
    if name.startswith("Create_"):
        return "unit_icon"
    if "cosmetics/portraits" in lower:
        return "portrait"
    if "storeassets" in lower:
        return "store_promo"
    if "sprays" in lower:
        return "spray"
    if name.startswith("UI-Loading"):
        return "loading"
    if lower.startswith("sprite/"):
        return "ui_shape"
    if name.startswith("UI-"):
        return "ui_misc"
    return "other"


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", required=True)
    parser.add_argument("--catalog", default="_catalog_guid_addr.tsv")
    parser.add_argument("--map", default="assets_map.json")
    parser.add_argument("--prefab-table", default="_uiprefab_table.json")
    parser.add_argument("--out", default="_ui_visual_inventory.json")
    args = parser.parse_args()

    root = Path(args.assets)
    catalog_by_address, catalog_by_basename, catalog_by_stem = load_catalog(
        Path(args.catalog))
    asset_map = load_asset_map(Path(args.map))
    table = json.loads(read_text(Path(args.prefab_table)))

    prefab_names = []
    for entry in table.values():
        name = Path(entry["addr"]).name
        if (root / name).is_file():
            prefab_names.append(name)

    # Index des sprites, materiaux, shaders et textures exportes.
    sprite_by_guid: dict[str, dict] = {}
    texture_by_guid: dict[str, str] = {}
    material_by_guid: dict[str, Path] = {}
    shader_by_guid: dict[str, dict] = {}

    for path in root.rglob("*.asset"):
        text = read_text(path)
        if SPRITE_MARKER not in text[:400]:
            continue
        guid = meta_guid(path)
        if not guid:
            continue
        name = NAME_RE.search(text)
        settings = SETTINGS_RE.search(text)
        texture = TEXTURE_RE.search(text)
        relative = str(path.relative_to(root)).replace("\\", "/")
        sprite_by_guid[guid] = {
            "guid": guid,
            "name": name.group(1) if name else path.stem,
            "path": relative,
            "settings_raw": int(settings.group(1)) if settings else None,
            "texture_guid": texture.group(1) if texture else None,
        }

    for path in root.rglob("*.png"):
        guid = meta_guid(path)
        if guid:
            texture_by_guid[guid] = str(path.relative_to(root)).replace("\\", "/")

    for path in root.rglob("*.mat"):
        guid = meta_guid(path)
        if guid:
            material_by_guid[guid] = path

    for path in root.rglob("*.shader"):
        guid = meta_guid(path)
        if not guid:
            continue
        name = SHADER_NAME_RE.search(read_text(path))
        shader_by_guid[guid] = {
            "name": name.group(1) if name else path.stem,
            "path": str(path.relative_to(root)).replace("\\", "/"),
        }

    sprite_refs: Counter[str] = Counter()
    sprite_prefabs: dict[str, set[str]] = defaultdict(set)
    material_refs: Counter[str] = Counter()
    material_prefabs: dict[str, set[str]] = defaultdict(set)
    texture_refs: Counter[str] = Counter()
    texture_prefabs: dict[str, set[str]] = defaultdict(set)

    for name in prefab_names:
        text = read_text(root / name)
        for match in SPRITE_REF_RE.finditer(text):
            guid = match.group(1)
            sprite_refs[guid] += 1
            sprite_prefabs[guid].add(name)
        for match in MATERIAL_REF_RE.finditer(text):
            guid = match.group(1)
            material_refs[guid] += 1
            material_prefabs[guid].add(name)
        for match in TEXTURE_REF_RE.finditer(text):
            guid = match.group(1)
            texture_refs[guid] += 1
            texture_prefabs[guid].add(name)

    # References portees par les ScriptableObjects (tables d'icones, definitions
    # de cosmetiques, assets TMP...) et par les scenes. On lit le YAML, jamais
    # les MonoBehaviours du bundle.
    sprite_paths = {info["path"] for info in sprite_by_guid.values()}
    data_sprite_refs: Counter[str] = Counter()
    data_sprite_files: dict[str, set[str]] = defaultdict(set)
    data_material_refs: Counter[str] = Counter()
    data_material_files: dict[str, set[str]] = defaultdict(set)
    for path in list(root.rglob("*.asset")) + list(root.rglob("*.unity")):
        relative = str(path.relative_to(root)).replace("\\", "/")
        if relative in sprite_paths:
            continue
        text = read_text(path)
        for guid in set(re.findall(r"[0-9a-f]{32}", text)):
            if guid in sprite_by_guid:
                data_sprite_refs[guid] += 1
                data_sprite_files[guid].add(relative)
            if guid in material_by_guid:
                data_material_refs[guid] += 1
                data_material_files[guid].add(relative)

    def catalog_for(basename: str, relative: str | None = None):
        if relative:
            guid = catalog_by_address.get(normalize_address(relative))
            if guid:
                return guid, "Assets/" + normalize_address(relative)
        addresses = catalog_by_basename.get(basename, [])
        if not addresses:
            addresses = catalog_by_stem.get(Path(basename).stem, [])
        if not addresses:
            return None, None
        return catalog_by_address.get(normalize_address(addresses[0])), addresses[0]

    def bundle_for(relative: str | None) -> str | None:
        if not relative:
            return None
        for key in (relative, "Assets/" + normalize_address(relative),
                    Path(relative).name):
            if key in asset_map:
                return asset_map[key]
        return None

    sprites = []
    sprite_guids = set(sprite_refs) | set(data_sprite_refs)
    for info in sprite_by_guid.values():
        settings = info["settings_raw"]
        if settings is None or not settings & 1:
            sprite_guids.add(info["guid"])
    for guid in sorted(sprite_guids,
                       key=lambda g: (-(sprite_refs[g] + data_sprite_refs[g]),
                                      sprite_by_guid.get(g, {}).get("name", ""))):
        count = sprite_refs[guid]
        info = sprite_by_guid.get(guid)
        # GUID Unity integre (sprite blanc) : pas un asset de l'export.
        if not info:
            sprites.append({
                "guid": guid,
                "name": None,
                "path": None,
                "category": "builtin_or_missing",
                "settings_raw": None,
                "packed": None,
                "texture_guid": None,
                "texture_path": None,
                "catalog_address": None,
                "catalog_guid": None,
                "bundle": None,
                "refs": count,
                "data_refs": data_sprite_refs[guid],
                "source": "prefab" if count else "export",
                "prefabs": sorted(sprite_prefabs[guid]),
                "data_files": sorted(data_sprite_files[guid]),
            })
            continue
        settings = info["settings_raw"]
        packed = bool(settings is not None and settings & 1)
        texture_path = texture_by_guid.get(info["texture_guid"] or "")
        address_guid, address = catalog_for(
            Path(texture_path).name if texture_path else "", texture_path)
        sprites.append({
            **info,
            "category": category_for(info["name"], info["path"], packed),
            "packed": packed,
            "texture_path": texture_path,
            "catalog_address": address,
            "catalog_guid": address_guid,
            "bundle": bundle_for(texture_path or info["path"]),
            "refs": count,
            "data_refs": data_sprite_refs[guid],
            "source": "prefab" if count else "export",
            "prefabs": sorted(sprite_prefabs[guid]),
            "data_files": sorted(data_sprite_files[guid]),
        })

    # Seuls les materiaux portes par un prefab UI sont inventories. Les 542
    # autres materiaux (TMP, HDRP, terrain, fog) viennent des scenes et des
    # assets de donnees ; ils ne concernent pas les menus.
    materials = []
    material_guids = set(material_refs)
    for guid in sorted(material_guids,
                       key=lambda g: (-material_refs[g],
                                      material_by_guid.get(g, Path("")).name)):
        count = material_refs[guid]
        path = material_by_guid.get(guid)
        if not path:
            materials.append({
                "guid": guid,
                "name": None,
                "path": None,
                "shader": None,
                "shader_path": None,
                "catalog_address": None,
                "catalog_guid": None,
                "bundle": None,
                "refs": count,
                "data_refs": data_material_refs[guid],
                "prefabs": sorted(material_prefabs[guid]),
                "data_files": sorted(data_material_files[guid]),
            })
            continue
        text = read_text(path)
        shader_match = SHADER_RE.search(text)
        shader = shader_by_guid.get(shader_match.group(1)) if shader_match else None
        relative = str(path.relative_to(root)).replace("\\", "/")
        address_guid, address = catalog_for(path.name, relative)
        materials.append({
            "guid": guid,
            "name": path.name,
            "path": relative,
            "shader": shader["name"] if shader else None,
            "shader_path": shader["path"] if shader else None,
            "catalog_address": address,
            "catalog_guid": address_guid,
            "bundle": bundle_for(relative),
            "refs": count,
            "data_refs": data_material_refs[guid],
            "prefabs": sorted(material_prefabs[guid]),
            "data_files": sorted(data_material_files[guid]),
        })

    textures = []
    for guid, count in texture_refs.most_common():
        relative = texture_by_guid.get(guid)
        address_guid, address = catalog_for(
            Path(relative).name if relative else "", relative)
        textures.append({
            "guid": guid,
            "path": relative,
            "catalog_address": address,
            "catalog_guid": address_guid,
            "bundle": bundle_for(relative),
            "refs": count,
            "prefabs": sorted(texture_prefabs[guid]),
        })

    def summarize(items: list[dict]) -> dict:
        by_category = Counter(item.get("category", "material") for item in items)
        return {
            "distinct": len(items),
            "refs": sum(item["refs"] for item in items),
            "data_refs": sum(item.get("data_refs", 0) for item in items),
            "by_category": dict(by_category.most_common()),
            "non_atlas_distinct": sum(1 for item in items
                                      if item.get("category") != "atlas"),
            "non_atlas_refs": sum(item["refs"] for item in items
                                  if item.get("category") != "atlas"),
        }

    prefab_sprites = [item for item in sprites if item["refs"]]
    export_sprites = [item for item in sprites if not item["refs"]]
    payload = {
        "generated": datetime.datetime.now().isoformat(timespec="seconds"),
        "assets": str(root),
        "prefabs": len(prefab_names),
        "sprites": {
            "summary": {
                **summarize(sprites),
                "prefab_referenced": summarize(prefab_sprites),
                "export_only": {
                    "distinct": len(export_sprites),
                    "by_category": dict(Counter(
                        item["category"] for item in export_sprites
                    ).most_common()),
                },
            },
            "items": sprites,
        },
        "materials": {
            "summary": {
                **summarize(materials),
                "excluded_data_only": sum(
                    1 for guid in data_material_refs
                    if guid not in material_refs),
            },
            "items": materials,
        },
        "textures": {
            "summary": summarize(textures),
            "items": textures,
        },
    }

    out = Path(args.out)
    out.write_text(json.dumps(payload, ensure_ascii=False, indent=1),
                   encoding="utf-8")

    print(f"prefabs UI : {len(prefab_names)}")
    print(f"sprites distincts : {len(sprites)} ({sum(s['refs'] for s in sprites)} refs)")
    for category, count in summarize(sprites)["by_category"].items():
        print(f"  {category:20s} {count:4d}")
    print(f"materiaux distincts : {len(materials)} ({sum(m['refs'] for m in materials)} refs)")
    for item in materials:
        address = item["catalog_address"] or "(sans adresse)"
        print(f"  {item['refs']:4d} {str(item['name']):48s} {address}")
    print(f"textures distinctes : {len(textures)} ({sum(t['refs'] for t in textures)} refs)")
    print(f"ecrit : {out} ({out.stat().st_size} octets)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
