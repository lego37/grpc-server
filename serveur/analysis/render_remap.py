#!/usr/bin/env python3
"""Remappe les references de script HDRP/Core/VFX des DLL retail vers les paquets Unity 6.

Contexte
--------
Le projet exporte par AssetRipper contient les assemblies retail :

    Assets/Plugins/Unity.RenderPipelines.HighDefinition.Runtime.dll   48132c8dbc97f956e52e75e839ab46f9
    Assets/Plugins/Unity.RenderPipelines.Core.Runtime.dll             57c9a3e5193e26c4b968cc86e528416d
    Assets/Plugins/Unity.RenderPipelines.HighDefinition.Config.Runtime.dll e1a5b9c4cfd8284aee79b72c3a9b75f8
    Assets/Plugins/Unity.VisualEffectGraph.Runtime.dll                8b25d78d443c80b6b3b8c89d3a3cdab7

Les scenes/prefabs/assets referencent leurs composants via
`m_Script: {fileID: <id>, guid: <guid de la DLL>, type: 3}`. Pour installer
HDRP 17.6.0, ces DLL doivent disparaitre d'Assets/ et chaque reference doit
pointer vers le script `.cs` du paquet (`fileID: 11500000`).

Le remappage se fait par **nom complet de type** (namespace + classe) et non
par nom de fichier : les paquets contiennent des classes partielles et des
homonymes entre Core et HDRP.

Entree : le JSON de `Assets/App/Editor/ScriptRefDump.cs`
         (cle "guid:fileID" -> nom de type .NET).

Usage
-----
    python render_remap.py --refs E:\\BattleAces_scriptrefs_hdrp.json --report
    python render_remap.py --refs E:\\BattleAces_scriptrefs_hdrp.json --apply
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

UNITY = Path(r"D:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Data\Resources"
             r"\PackageManager\BuiltInPackages")
DEFAULT_PACKAGES = [
    UNITY / "com.unity.render-pipelines.high-definition",
    UNITY / "com.unity.render-pipelines.core",
    UNITY / "com.unity.render-pipelines.high-definition-config",
    UNITY / "com.unity.visualeffectgraph",
]
DEFAULT_ASSETS = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets"
DEFAULT_BACKUP = r"E:\BattleAces_renderref_backup"

# GUID des DLL retail a remplacer.
SOURCE_GUIDS = {
    "48132c8dbc97f956e52e75e839ab46f9": "HDRP",
    "57c9a3e5193e26c4b968cc86e528416d": "Core",
    "e1a5b9c4cfd8284aee79b72c3a9b75f8": "HDRP-Config",
    "8b25d78d443c80b6b3b8c89d3a3cdab7": "VFX",
}

GUID_RE = re.compile(r"^guid:\s*([0-9a-f]{32})", re.MULTILINE)
NAMESPACE_RE = re.compile(r"^\s*namespace\s+([\w.]+)", re.MULTILINE)
TYPE_RE = re.compile(r"^\s*(?:public|internal|protected|private)?\s*(?:sealed\s+|abstract\s+|static\s+|partial\s+)*"
                     r"(?:class|struct|enum)\s+(\w+)", re.MULTILINE)


def package_types(packages: list[Path]) -> tuple[dict[str, str], dict[str, list[str]]]:
    """Nom complet (namespace.classe) -> guid du .cs.

    Les paquets utilisent des classes partielles : `Deprecated.cs` redeclare
    `partial class HDAdditionalLightData`, `partial class HDRenderPipelineGlobalSettings`, etc.
    Sans score, ces agregats volent le GUID du vrai fichier. On privilegie donc
    le fichier dont le nom est exactement le nom du type.
    """
    candidates: dict[str, list[tuple[int, str]]] = defaultdict(list)
    for package in packages:
        for folder in ("Runtime", "Editor"):
            root = package / folder
            if not root.is_dir():
                continue
            for meta in root.rglob("*.cs.meta"):
                source = meta.with_suffix("")  # retire .meta
                if not source.is_file():
                    continue
                text = source.read_text(encoding="utf-8", errors="replace")
                guid_match = GUID_RE.search(meta.read_text(encoding="utf-8", errors="replace"))
                if not guid_match:
                    continue
                guid = guid_match.group(1)
                ns_match = NAMESPACE_RE.search(text)
                namespace = ns_match.group(1) if ns_match else ""
                for type_name in TYPE_RE.findall(text):
                    full = f"{namespace}.{type_name}" if namespace else type_name
                    score = 2 if source.stem == type_name else 1
                    if folder == "Editor":
                        score -= 1  # un script runtime reste prioritaire
                    candidates[full].append((score, guid))

    mapping: dict[str, str] = {}
    duplicates: dict[str, list[str]] = {}
    for full, entries in candidates.items():
        entries.sort(key=lambda entry: -entry[0])
        mapping[full] = entries[0][1]
        guids = [guid for _, guid in entries]
        if len(set(guids)) > 1:
            duplicates[full] = guids
    return mapping, duplicates


def build_remap(refs: dict[str, str], types: dict[str, str]):
    remap: dict[tuple[str, str], tuple[str, str]] = {}
    unmapped: list[tuple[str, str]] = []
    ignored: list[tuple[str, str]] = []
    for key, type_name in refs.items():
        guid, file_id = key.split(":", 1)
        if guid not in SOURCE_GUIDS:
            ignored.append((key, type_name))
            continue
        new_guid = types.get(type_name)
        if new_guid is None:
            unmapped.append((key, type_name))
            continue
        remap[(guid, file_id)] = (new_guid, type_name)
    return remap, unmapped, ignored


def scan(assets: Path, extensions: tuple[str, ...], remap, apply: bool, backup: Path):
    files = [p for p in assets.rglob("*") if p.suffix.lower() in extensions and p.is_file()]
    print(f"fichiers a scanner : {len(files)}")
    modified = 0
    total_refs = 0
    per_type: Counter[str] = Counter()
    unresolved: Counter[str] = Counter()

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
            entry = remap.get((guid, file_id))
            if entry is None:
                if guid in SOURCE_GUIDS:
                    unresolved[f"{guid}:{file_id}"] += 1
                return match.group(0)
            new_guid, type_name = entry
            total_refs += 1
            per_type[type_name] += 1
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
    print(f"references remplacees : {total_refs} ({len(per_type)} types distincts)")
    if unresolved:
        print(f"references NON resolues : {len(unresolved)} paires, {sum(unresolved.values())} occurrences")
        for key, count in unresolved.most_common(20):
            print(f"  {key} x{count}")
    return modified, total_refs


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--refs", required=True)
    parser.add_argument("--assets", default=DEFAULT_ASSETS)
    parser.add_argument("--backup", default=DEFAULT_BACKUP)
    parser.add_argument("--ext", default=".prefab,.unity,.asset")
    parser.add_argument("--apply", action="store_true")
    parser.add_argument("--report", action="store_true")
    args = parser.parse_args()

    refs = json.loads(Path(args.refs).read_text(encoding="utf-8"))
    print(f"references distinctes dans le dump : {len(refs)}")
    types, ambiguous = package_types(DEFAULT_PACKAGES)
    print(f"types de script dans les paquets : {len(types)}")
    if ambiguous:
        print(f"noms ambigus (premier garde) : {len(ambiguous)}")

    remap, unmapped, ignored = build_remap(refs, types)
    print(f"types retail remappes : {len(remap)}")
    print(f"references hors DLL retail (ignorees) : {len(ignored)}")
    if unmapped:
        print(f"types retail SANS script dans les paquets : {len(unmapped)}")
        for key, type_name in sorted(unmapped, key=lambda kv: kv[1]):
            print(f"  {type_name} ({key})")

    if args.report:
        for (guid, file_id), (new_guid, type_name) in sorted(
                remap.items(), key=lambda kv: kv[1][1]):
            print(f"  {SOURCE_GUIDS[guid]:11s} {type_name:70s} {new_guid}")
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
