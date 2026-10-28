#!/usr/bin/env python3
"""Remappe les references de script UGUI/TMP des stubs AssetRipper vers le vrai paquet.

Contexte
--------
Le projet Unity 6 exporte par AssetRipper contient `Assets/Plugins/UnityEngine.UI.dll`
et `Unity.TextMeshPro.dll` : ce sont des assemblies **stubs** (corps de methodes
vides). Toutes les images/texte du jeu pointent dessus via
`m_Script: {fileID: <id>, guid: <guid de la dll>, type: 3}`. Resultat : couleurs
lues a 0, CanvasRenderer nul, aucun rendu.

Le vrai paquet `com.unity.ugui` (fourni avec l'editeur Unity 6) definit les memes
types mais en scripts `.cs` classiques, references par
`m_Script: {fileID: 11500000, guid: <guid du .cs>, type: 3}`.

Ce script reecrit uniquement les references de script des types UGUI/TMP
(les champs serialises restent intacts), avec sauvegarde des fichiers modifies.

Entree : le JSON produit par Assets/App/Editor/ScriptRefDump.cs
         (ancienne cle "guid:fileID" -> nom de type .NET).

Usage
-----
    python ugui_remap.py --refs E:\\BattleAces_scriptrefs.json --report
    python ugui_remap.py --refs E:\\BattleAces_scriptrefs.json --apply

Options
-------
    --package   racine du paquet com.unity.ugui (defaut : BuiltInPackages de Unity 6)
    --assets    racine Assets du projet
    --backup    dossier de sauvegarde (defaut E:\\BattleAces_scriptref_backup)
    --ext       extensions scannees (defaut .prefab .unity .asset)
"""
from __future__ import annotations

import argparse
import json
import re
import shutil
import sys
from collections import Counter, defaultdict
from pathlib import Path

REF_RE = re.compile(r"\{fileID: (-?\d+), guid: ([0-9a-f]{32}), type: 3\}")

DEFAULT_PACKAGE = (r"D:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Data"
                   r"\Resources\PackageManager\BuiltInPackages\com.unity.ugui")
DEFAULT_ASSETS = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets"
DEFAULT_BACKUP = r"E:\BattleAces_scriptref_backup"

# Namespaces dont les types viennent du paquet UGUI/TMP.
PACKAGE_NAMESPACES = ("UnityEngine.UI.", "UnityEngine.EventSystems.", "TMPro.")


def package_scripts(package: Path) -> tuple[dict[str, str], dict[str, list[str]]]:
    """Nom de fichier .cs -> guid, en ne gardant que Runtime/."""
    mapping: dict[str, str] = {}
    duplicates: dict[str, list[str]] = defaultdict(list)
    for meta in (package / "Runtime").rglob("*.cs.meta"):
        text = meta.read_text(encoding="utf-8", errors="replace")
        match = re.search(r"^guid:\s*([0-9a-f]{32})", text, re.MULTILINE)
        if not match:
            continue
        stem = meta.name[: -len(".cs.meta")]
        mapping.setdefault(stem, match.group(1))
        duplicates[stem].append(match.group(1))
    ambiguous = {k: v for k, v in duplicates.items() if len(set(v)) > 1}
    return mapping, ambiguous


SUBASSET_RE = re.compile(r"^\s+sous-asset (\S+) ([0-9a-f]{32}):(-?\d+)\s*$", re.MULTILINE)


def merge_plugin_log(refs: dict[str, str], log_path: Path) -> int:
    """Complete la table avec les MonoScript declares par les DLL stubs."""
    added = 0
    text = log_path.read_text(encoding="utf-8", errors="replace")
    for type_name, guid, file_id in SUBASSET_RE.findall(text):
        if type_name == "?":
            continue
        key = f"{guid}:{file_id}"
        if key not in refs:
            refs[key] = type_name
            added += 1
    return added


def build_remap(refs: dict[str, str], scripts: dict[str, str]) -> tuple[dict[tuple[str, str], str], list[tuple[str, str]]]:
    """(ancien guid, ancien fileID) -> nouveau guid de script."""
    remap: dict[tuple[str, str], str] = {}
    unmapped: list[tuple[str, str]] = []
    for key, type_name in refs.items():
        if not type_name.startswith(PACKAGE_NAMESPACES):
            continue
        guid, file_id = key.split(":", 1)
        stem = type_name.rsplit(".", 1)[-1]
        new_guid = scripts.get(stem)
        if new_guid is None:
            unmapped.append((key, type_name))
            continue
        remap[(guid, file_id)] = new_guid
    return remap, unmapped


def scan(assets: Path, extensions: tuple[str, ...], remap, apply: bool, backup: Path):
    files = [p for p in assets.rglob("*") if p.suffix.lower() in extensions and p.is_file()]
    print(f"fichiers a scanner : {len(files)}")
    modified = 0
    total_refs = 0
    per_guid: Counter[str] = Counter()
    unresolved: Counter[str] = Counter()
    resolved_samples: dict[tuple[str, str], str] = {}

    for path in files:
        try:
            text = path.read_text(encoding="utf-8", errors="surrogateescape")
        except OSError as error:
            print(f"  lecture impossible {path} : {error}")
            continue
        if "guid:" not in text:
            continue

        def replace(match: re.Match[str]) -> str:
            nonlocal total_refs
            guid, file_id = match.group(2), match.group(1)
            new_guid = remap.get((guid, file_id))
            if new_guid is None:
                if guid in KNOWN_STUB_GUIDS:
                    unresolved[f"{guid}:{file_id}"] += 1
                return match.group(0)
            total_refs += 1
            per_guid[new_guid] += 1
            resolved_samples[(guid, file_id)] = new_guid
            return f"{{fileID: 11500000, guid: {new_guid}, type: 3}}"

        new_text = REF_RE.sub(replace, text)
        if new_text == text:
            continue
        modified += 1
        if apply:
            target = backup / path.relative_to(assets)
            target.parent.mkdir(parents=True, exist_ok=True)
            if not target.exists():
                shutil.copy2(path, target)
            path.write_text(new_text, encoding="utf-8", errors="surrogateescape")

    print(f"fichiers {'modifies' if apply else 'a modifier'} : {modified}")
    print(f"references remplacees : {total_refs} ({len(resolved_samples)} paires distinctes)")
    print(f"guid de scripts cibles distincts : {len(per_guid)}")
    if unresolved:
        print(f"references de stub NON resolues : {len(unresolved)} paires, {sum(unresolved.values())} occurrences")
        for key, count in unresolved.most_common(20):
            print(f"  {key} x{count}")
    return modified, total_refs


# GUIDs des assemblies stubs a remplacer (UnityEngine.UI.dll / Unity.TextMeshPro.dll).
KNOWN_STUB_GUIDS = {
    "d3e719b59ab71ba3f6b398058c866280",
    "67dfb1fdfb2b407222eda8e23ac8b724",
}


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--refs", required=True)
    parser.add_argument("--plugin-log", default="",
                        help="journal de ScriptRefDump (lignes 'sous-asset <type> <guid>:<id>') "
                             "pour completer la table avec tous les types des DLL stubs")
    parser.add_argument("--package", default=DEFAULT_PACKAGE)
    parser.add_argument("--assets", default=DEFAULT_ASSETS)
    parser.add_argument("--backup", default=DEFAULT_BACKUP)
    parser.add_argument("--ext", default=".prefab,.unity,.asset")
    parser.add_argument("--apply", action="store_true", help="ecrit les fichiers (sinon simulation)")
    parser.add_argument("--report", action="store_true", help="affiche seulement la table")
    args = parser.parse_args()

    refs = json.loads(Path(args.refs).read_text(encoding="utf-8"))
    if args.plugin_log:
        added = merge_plugin_log(refs, Path(args.plugin_log))
        print(f"types ajoutes depuis le journal des DLL : {added}")
    scripts, ambiguous = package_scripts(Path(args.package))
    print(f"scripts du paquet : {len(scripts)}")
    if ambiguous:
        print(f"noms ambigus ignores : {ambiguous}")

    remap, unmapped = build_remap(refs, scripts)
    print(f"types UGUI/TMP remappes : {len(remap)}")
    if unmapped:
        print(f"types sans script dans le paquet : {len(unmapped)}")
        for key, type_name in unmapped:
            print(f"  {type_name} ({key})")

    if args.report:
        for (guid, file_id), new_guid in sorted(remap.items(), key=lambda kv: refs[f'{kv[0][0]}:{kv[0][1]}']):
            type_name = refs[f"{guid}:{file_id}"]
            print(f"  {type_name:55s} {new_guid}")
        return 0

    extensions = tuple(e.strip().lower() for e in args.ext.split(",") if e.strip())
    modified, total = scan(Path(args.assets), extensions, remap, args.apply, Path(args.backup))
    if not args.apply:
        print("simulation : aucun fichier ecrit (relancer avec --apply)")
    else:
        print(f"sauvegarde des fichiers modifies : {args.backup}")
    return 0 if modified or total else 1


if __name__ == "__main__":
    raise SystemExit(main())
