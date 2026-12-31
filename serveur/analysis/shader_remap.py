#!/usr/bin/env python3
"""Remappe les materiaux des copies de shaders AssetRipper vers les vrais shaders du paquet HDRP.

Probleme
--------
AssetRipper exporte chaque variante de bundle comme un shader distinct :
`HDRP_Lit.shader`, `HDRP_Lit_0.shader` ... `HDRP_Lit_51.shader`, tous nommes
`HDRP/Lit`. Les 213 materiaux HDRP/Lit pointent donc vers ces copies (GUID
exporte) et non vers le shader du paquet HDRP 17.6.

Solution
--------
Le nom du shader est conserve dans le fichier `.shader`. On construit :

    GUID exporte -> nom de shader          (depuis Assets)
    nom de shader -> GUID du paquet        (depuis le paquet HDRP)

puis on reecrit `m_Shader` des materiaux dont le nom existe dans le paquet
(`HDRP/Lit`, `HDRP/Unlit`, `HDRP/Decal`, `HDRP/TerrainLit`, ...).

Les shaders Shader Graph retail (`Shader Graphs/SG_*`) n'ont pas d'equivalent
dans le paquet : ils sont seulement listes dans le rapport.

Usage
-----
    python shader_remap.py --assets ... --report
    python shader_remap.py --assets ... --apply
"""
from __future__ import annotations

import argparse
import re
import shutil
from collections import Counter
from pathlib import Path

SHADER_NAME_RE = re.compile(r'^Shader\s+"([^"]+)"', re.MULTILINE)
GUID_RE = re.compile(r"^guid:\s*([0-9a-f]{32})", re.MULTILINE)
MAT_SHADER_RE = re.compile(r"m_Shader:\s*\{fileID:\s*(-?\d+),\s*guid:\s*([0-9a-f]{32})")

UNITY = Path(r"D:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Data\Resources"
             r"\PackageManager\BuiltInPackages")
DEFAULT_PACKAGES = [
    UNITY / "com.unity.render-pipelines.high-definition",
    UNITY / "com.unity.render-pipelines.core",
]
DEFAULT_ASSETS = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets"
DEFAULT_BACKUP = r"E:\BattleAces_shader_remap_backup"


def shader_table(root: Path) -> dict[str, str]:
    """GUID -> nom de shader pour tous les .shader sous root."""
    table: dict[str, str] = {}
    for meta in root.rglob("*.shader.meta"):
        source = meta.with_suffix("")
        if not source.is_file():
            continue
        name = SHADER_NAME_RE.search(source.read_text(encoding="utf-8", errors="replace"))
        guid = GUID_RE.search(meta.read_text(encoding="utf-8", errors="replace"))
        if name and guid:
            table[guid.group(1)] = name.group(1)
    return table


def package_table(packages: list[Path]) -> dict[str, str]:
    """Nom de shader -> GUID, en ne gardant que Runtime/ (le premier gagne)."""
    table: dict[str, str] = {}
    for package in packages:
        runtime = package / "Runtime"
        if not runtime.is_dir():
            continue
        for guid, name in shader_table(runtime).items():
            table.setdefault(name, guid)
    return table


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", default=DEFAULT_ASSETS)
    parser.add_argument("--backup", default=DEFAULT_BACKUP)
    parser.add_argument("--apply", action="store_true")
    parser.add_argument("--report", action="store_true")
    args = parser.parse_args()

    assets = Path(args.assets)
    exported = shader_table(assets)
    package = package_table(DEFAULT_PACKAGES)
    print(f"shaders exportes : {len(exported)}")
    print(f"shaders du paquet : {len(package)}")

    remap: dict[str, tuple[str, str]] = {}
    for guid, name in exported.items():
        target = package.get(name)
        if target is not None:
            remap[guid] = (target, name)

    changed = 0
    per_name: Counter[str] = Counter()
    unmapped: Counter[str] = Counter()
    files = 0

    for mat in assets.rglob("*.mat"):
        text = mat.read_text(encoding="utf-8", errors="replace")
        match = MAT_SHADER_RE.search(text)
        if not match:
            continue
        files += 1
        guid = match.group(2)
        entry = remap.get(guid)
        if entry is None:
            name = exported.get(guid, "<inconnu>")
            if name.startswith(("Shader Graphs/", "Graphy/", "Sprite Shaders", "SimpleRenderer/")):
                unmapped[name] += 1
            continue
        target, name = entry
        if guid == target:
            continue
        new_text = MAT_SHADER_RE.sub(
            f"m_Shader: {{fileID: 4800000, guid: {target}", text, count=1)
        # Le motif s'arrete apres le GUID : `, type: 3}` reste intact.
        if new_text == text:
            continue
        changed += 1
        per_name[name] += 1
        if args.apply:
            backup = Path(args.backup) / mat.relative_to(assets)
            backup.parent.mkdir(parents=True, exist_ok=True)
            if not backup.exists():
                shutil.copy2(mat, backup)
            mat.write_text(new_text, encoding="utf-8", errors="surrogateescape")

    print(f"materiaux lus : {files}")
    print(f"materiaux {'modifies' if args.apply else 'a modifier'} : {changed}")
    for name, count in per_name.most_common():
        print(f"  {count:5d}  {name}")
    if unmapped:
        print("shaders sans equivalent dans le paquet (non remappes) :")
        for name, count in unmapped.most_common(20):
            print(f"  {count:5d}  {name}")
    if args.apply:
        print(f"sauvegarde : {args.backup}")
    else:
        print("simulation : aucun fichier ecrit (relancer avec --apply)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
