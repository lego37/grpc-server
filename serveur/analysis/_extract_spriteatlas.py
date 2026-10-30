#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Extrait les SpriteAtlas retail depuis le bundle Addressables principal.

Les objets SpriteAtlas ne sont pas exportes par AssetRipper (ni en level 2,
ni en level 3) : ils existent uniquement dans le bundle. Ce script les lit
avec UnityPy, puis extrait les sprites avec le meme code que UnityPy
(crop sur textureRect, rotation, masque du maillage tight, flip vertical).

Exemples :
  python -u _extract_spriteatlas.py --list
  python -u _extract_spriteatlas.py --atlas MenuSpriteAtlas --out C:/temp/menu
  python -u _extract_spriteatlas.py --atlas MenuSpriteAtlas --json _spriteatlas_menu.json
"""

from __future__ import annotations

import argparse
import json
import os
import re
import sys

import UnityPy
from UnityPy.enums import SpriteMeshType, SpritePackingMode, SpritePackingRotation
from UnityPy.export.SpriteHelper import get_image_from_sprite

BUNDLE = (
    r"E:\Battle Aces (Beta)\Battle Aces (Beta) - free"
    r"\Battle Aces_Data\StreamingAssets\aa\StandaloneWindows64"
    r"\2fa2b6e70fed51f3d26c422052c7443a.bundle"
)

INVALID = re.compile(r'[<>:"/\\|?*\x00-\x1f]')


def safe_name(name: str) -> str:
    name = INVALID.sub("_", name).strip(" .")
    return name or "sprite"


def iter_atlases(env):
    for obj in env.objects:
        if obj.type.name != "SpriteAtlas":
            continue
        try:
            yield obj.read()
        except Exception as exc:  # objet illisible : on continue
            print("  ! SpriteAtlas illisible", obj.path_id, exc, file=sys.stderr)


def sprite_meta(sprite, packed) -> dict:
    """packed = entree m_RenderDataMap (rect, texture, settings).

    Le maillage tight reste dans sprite.m_RD : SpriteAtlasData ne contient
    que le placement dans la page, pas les vertices/index du sprite.
    """
    source = sprite.m_RD
    tex = packed.texture.deref_parse_as_object() if packed.texture else None
    rect = packed.textureRect
    settings = int(packed.settingsRaw)
    submesh = source.m_SubMeshes[0] if source.m_SubMeshes else None
    return {
        "name": sprite.m_Name,
        "path_id": sprite.object_reader.path_id if sprite.object_reader else None,
        "page": tex.m_Name if tex else None,
        "page_width": tex.m_Width if tex else None,
        "page_height": tex.m_Height if tex else None,
        "texture_rect": {
            "x": rect.x,
            "y": rect.y,
            "width": rect.width,
            "height": rect.height,
        },
        "atlas_rect_offset": {
            "x": packed.atlasRectOffset.x,
            "y": packed.atlasRectOffset.y,
        },
        "uv_transform": {
            "scale_x": packed.uvTransform.x,
            "center_x": packed.uvTransform.y,
            "scale_y": packed.uvTransform.z,
            "center_y": packed.uvTransform.w,
        },
        "settings_raw": settings,
        "packed": bool(settings & 1),
        "packing_mode": SpritePackingMode((settings >> 1) & 1).name,
        "packing_rotation": SpritePackingRotation((settings >> 2) & 0xF).name,
        "mesh_type": SpriteMeshType((settings >> 6) & 1).name,
        "vertex_count": source.m_VertexData.m_VertexCount if source.m_VertexData else 0,
        "index_count": submesh.indexCount if submesh else 0,
    }


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--bundle", default=BUNDLE, help="bundle Addressables a lire")
    ap.add_argument("--list", action="store_true", help="liste les atlas et quitte")
    ap.add_argument("--atlas", help="nom exact du SpriteAtlas a extraire")
    ap.add_argument("--out", help="dossier de sortie des PNG")
    ap.add_argument("--json", help="fichier JSON de metadonnees")
    args = ap.parse_args()

    if not os.path.isfile(args.bundle):
        print("bundle introuvable :", args.bundle, file=sys.stderr)
        return 2

    env = UnityPy.load(args.bundle)
    atlases = list(iter_atlases(env))
    if not atlases:
        print("aucun SpriteAtlas dans le bundle", file=sys.stderr)
        return 1

    if args.list or not args.atlas:
        for atlas in atlases:
            pages = {}
            for _, data in atlas.m_RenderDataMap:
                tex = data.texture.deref_parse_as_object() if data.texture else None
                pages[tex.m_Name if tex else "?"] = pages.get(tex.m_Name if tex else "?", 0) + 1
            print("%-20s %4d sprites  %2d pages" % (atlas.m_Name, len(atlas.m_RenderDataMap), len(pages)))
            for page, count in sorted(pages.items()):
                print("    %-52s %3d" % (page, count))
        if not args.atlas:
            return 0

    atlas = next((a for a in atlases if a.m_Name == args.atlas), None)
    if atlas is None:
        print("atlas introuvable :", args.atlas, file=sys.stderr)
        return 1

    packed_by_key = {key: value for key, value in atlas.m_RenderDataMap}
    sprites = []
    for ptr in atlas.m_PackedSprites or []:
        try:
            sprite = ptr.deref_parse_as_object()
        except Exception as exc:
            print("  ! sprite illisible", exc, file=sys.stderr)
            continue
        packed = packed_by_key.get(sprite.m_RenderDataKey)
        if packed is None:
            print("  ! m_RenderDataKey absent pour", sprite.m_Name, file=sys.stderr)
            continue
        sprites.append((sprite, packed))

    if args.out:
        os.makedirs(args.out, exist_ok=True)
        used = {}
        for sprite, _packed in sprites:
            base = safe_name(sprite.m_Name)
            n = used.get(base, 0) + 1
            used[base] = n
            filename = base + ("" if n == 1 else "_%d" % n) + ".png"
            try:
                image = get_image_from_sprite(sprite)
            except Exception as exc:
                print("  ! extraction", sprite.m_Name, exc, file=sys.stderr)
                continue
            image.save(os.path.join(args.out, filename))
        print("PNG ecrits :", len(sprites), "->", args.out)

    if args.json:
        payload = {
            "bundle": args.bundle,
            "atlas": atlas.m_Name,
            "sprite_count": len(sprites),
            "sprites": [sprite_meta(s, p) for s, p in sprites],
        }
        with open(args.json, "w", encoding="utf-8") as fh:
            json.dump(payload, fh, ensure_ascii=False, indent=1)
        print("JSON ecrit :", args.json)

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
