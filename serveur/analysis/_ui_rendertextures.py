#!/usr/bin/env python
"""Inventorie les RenderTexture des bundles Addressables (UnityPy).

Les ``.renderTexture`` ne sont pas exportes par AssetRipper ; ils n'existent
que dans les bundles. Ce script les liste avec leurs reglages et, si l'asset
est dans ``_catalog_guid_addr.tsv``, son GUID/adresse catalogue.

Sortie : ``_ui_rendertextures.json``

Usage :
    python -u _ui_rendertextures.py
    python -u _ui_rendertextures.py --filter Preview
"""
from __future__ import annotations

import glob
import json
import os
import sys

import UnityPy

from paths import GAME, ROOT

BUNDLES = os.path.join(GAME, "Battle Aces_Data", "StreamingAssets", "aa",
                       "StandaloneWindows64")
CATALOG = os.path.join(ROOT, "analysis", "_catalog_guid_addr.tsv")
OUT = os.path.join(ROOT, "analysis", "_ui_rendertextures.json")

FIELDS = (
    "m_Width", "m_Height", "m_ColorFormat", "m_DepthStencilFormat",
    "m_AntiAliasing", "m_MipCount", "m_MipMap", "m_GenerateMips",
    "m_SRGB", "m_UseDynamicScale", "m_EnableRandomWrite", "m_Dimension",
)


def catalog_lookup():
    out = {}
    if not os.path.exists(CATALOG):
        return out
    for line in open(CATALOG, encoding="utf-8", errors="replace"):
        parts = line.rstrip("\n").split("\t")
        if len(parts) >= 2:
            guid, addr = parts[0], parts[1]
            out[os.path.splitext(os.path.basename(addr))[0]] = {
                "guid": guid, "address": addr}
    return out


def main():
    name_filter = None
    args = sys.argv[1:]
    while args:
        a = args.pop(0)
        if a == "--filter":
            name_filter = args.pop(0)

    catalog = catalog_lookup()
    found = []
    for bundle in sorted(glob.glob(os.path.join(BUNDLES, "*.bundle"))):
        try:
            env = UnityPy.load(bundle)
        except Exception as exc:                      # bundle illisible
            print("skip", os.path.basename(bundle), exc)
            continue
        for obj in env.objects:
            if obj.type.name != "RenderTexture":
                continue
            try:
                tree = obj.read_typetree()
            except Exception:
                continue
            name = tree.get("m_Name", "?")
            if name_filter and name_filter.lower() not in name.lower():
                continue
            entry = {
                "name": name,
                "bundle": os.path.basename(bundle),
                "path_id": obj.path_id,
                "texture_settings": tree.get("m_TextureSettings"),
            }
            for f in FIELDS:
                entry[f] = tree.get(f)
            meta = catalog.get(name)
            if meta:
                entry.update(meta)
            found.append(entry)

    found.sort(key=lambda e: (e["name"], e["bundle"]))
    with open(OUT, "w", encoding="utf-8") as f:
        json.dump(found, f, ensure_ascii=False, indent=1)

    for e in found:
        print("%-32s %-46s %5sx%-5s fmt=%-3s aa=%s mips=%s sRGB=%s" % (
            e["name"], e["bundle"], e.get("m_Width"), e.get("m_Height"),
            e.get("m_ColorFormat"), e.get("m_AntiAliasing"),
            e.get("m_MipMap"), e.get("m_SRGB")))
    print("wrote", OUT, len(found), "entrees")


if __name__ == "__main__":
    main()