#!/usr/bin/env python3
"""Extrait un .unitypackage (tar.gz de dossiers GUID) vers un projet Unity.

Format : chaque entree est un dossier nomme par le GUID de l'asset contenant
    <guid>/pathname   chemin cible dans le projet (texte)
    <guid>/asset      contenu binaire de l'asset (absent pour un dossier)
    <guid>/asset.meta fichier .meta (contient le GUID)

Usage :
    python unitypackage_extract.py paquet.unitypackage --dest "E:\\projet"
    python unitypackage_extract.py paquet.unitypackage --dest ... --list

Options :
    --list      n'ecrit rien, liste seulement les chemins
    --force     ecrase les fichiers existants (par defaut aussi, mais le dit)
    --prefix    ne garde que les chemins commencant par ce prefixe
"""
from __future__ import annotations

import argparse
import io
import sys
import tarfile
from pathlib import Path


def read_entries(package: Path) -> list[tuple[str, str, bytes | None, bytes | None]]:
    entries: list[tuple[str, str, bytes | None, bytes | None]] = []
    with tarfile.open(package, "r:gz") as tar:
        members = {}
        for member in tar.getmembers():
            parts = member.name.split("/")
            if len(parts) != 2:
                continue
            members.setdefault(parts[0], {})[parts[1]] = member

        for guid, files in members.items():
            pathname_member = files.get("pathname")
            if pathname_member is None:
                continue
            pathname = tar.extractfile(pathname_member).read().decode("utf-8").strip()
            asset = tar.extractfile(files["asset"]).read() if "asset" in files else None
            meta = tar.extractfile(files["asset.meta"]).read() if "asset.meta" in files else None
            entries.append((guid, pathname, asset, meta))
    return entries


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("package")
    parser.add_argument("--dest", required=True)
    parser.add_argument("--list", action="store_true")
    parser.add_argument("--prefix", default="")
    args = parser.parse_args()

    package = Path(args.package)
    if not package.is_file():
        print(f"paquet introuvable : {package}", file=sys.stderr)
        return 2

    dest = Path(args.dest)
    entries = read_entries(package)
    written = 0
    folders = 0
    for guid, pathname, asset, meta in entries:
        if args.prefix and not pathname.startswith(args.prefix):
            continue
        if args.list:
            kind = "dossier" if asset is None else f"{len(asset)} octets"
            print(f"{guid}  {pathname}  ({kind})")
            continue
        target = dest / pathname
        if asset is None:
            target.mkdir(parents=True, exist_ok=True)
            folders += 1
            continue
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_bytes(asset)
        if meta is not None:
            Path(str(target) + ".meta").write_bytes(meta)
        written += 1

    if not args.list:
        print(f"extrait : {written} fichiers, {folders} dossiers -> {dest}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
