#!/usr/bin/env python3
"""Remappe les materiaux Shader Graph « ArmyColor » vers HDRP/Lit du paquet.

Constat
-------
Les materiaux `SG_ArmyColorMaster`, `SG_ArmyColorEnv`, `SG_ArmyColorGlass` et
`SG_ArmyColorHQ` ont ete serialises par un Shader Graph HDRP Lit : ils portent
deja `_BaseColor`, `_MaskMap`, `_NormalMap`, `_EmissiveColorMap`, les reglages
de surface (`_SurfaceType`, `_AlphaCutoffEnable`, `_RenderQueueType`, ...).

La seule difference avec `HDRP/Lit` est le nom de l'albedo : ces graphes
utilisent `_MainTex`, alors que `HDRP/Lit` lit `_BaseColorMap`.

Le shader retail exporte est un aplat (AssetRipper Dummy). On peut donc :

1. dupliquer l'entree `_MainTex` en `_BaseColorMap` (meme texture, meme
   tiling/offset) si `_BaseColorMap` est absente ;
2. remplacer `m_Shader` par le vrai `HDRP/Lit` du paquet 17.6.

Resultat : unites et batiments textures, eclaires, avec normal map et
emission, sans ecrire un shader.

Les materiaux `SG_TerrainBlend`, `SG_UI_Portrait`, `Sprite Shaders Ultimate`
et `Graphy` ne sont pas traites : melange multi-textures ou shaders UI.

Usage
-----
    python hdrp_material_fix.py --report
    python hdrp_material_fix.py --apply
"""
from __future__ import annotations

import argparse
import re
import shutil
from collections import Counter
from pathlib import Path

SHADER_NAME_RE = re.compile(r'^Shader\s+"([^"]+)"', re.MULTILINE)
GUID_RE = re.compile(r"^guid:\s*([0-9a-f]{32})", re.MULTILINE)
MAT_SHADER_RE = re.compile(r"m_Shader:\s*\{fileID:\s*-?\d+,\s*guid:\s*([0-9a-f]{32})")
TEXENV_START_RE = re.compile(r"^    m_TexEnvs:\s*$")
TEXENV_END_RE = re.compile(r"^    m_\w+:")
TEXENV_PROP_RE = re.compile(r"^      (_\w+):\s*$")
BLOCK_LINE_RE = re.compile(r"^        \S")

DEFAULT_ASSETS = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets"
DEFAULT_BACKUP = r"E:\BattleAces_hdrp_mat_backup"
HDRP_LIT_GUID = "6e4ae4064600d784cac1e41a9e6f2e59"

DEFAULT_FAMILIES = (
    "Shader Graphs/SG_ArmyColorMaster",
    "Shader Graphs/SG_ArmyColorEnv",
    "Shader Graphs/SG_ArmyColorGlass",
    "Shader Graphs/SG_ArmyColorHQ",
)


def shader_table(assets: Path) -> dict[str, str]:
    table: dict[str, str] = {}
    for meta in assets.rglob("*.shader.meta"):
        source = meta.with_suffix("")
        if not source.is_file():
            continue
        name = SHADER_NAME_RE.search(source.read_text(encoding="utf-8", errors="replace"))
        guid = GUID_RE.search(meta.read_text(encoding="utf-8", errors="replace"))
        if name and guid:
            table[guid.group(1)] = name.group(1)
    return table


def add_base_color_map(text: str) -> tuple[str, bool]:
    """Duplique l'entree `_MainTex` en `_BaseColorMap` dans m_TexEnvs."""
    lines = text.splitlines(keepends=True)
    inside = False
    index = 0
    main_start = None
    base_exists = False
    while index < len(lines):
        line = lines[index]
        if TEXENV_START_RE.match(line.rstrip("\r\n")):
            inside = True
            index += 1
            continue
        if inside and TEXENV_END_RE.match(line.rstrip("\r\n")):
            break
        if inside:
            prop = TEXENV_PROP_RE.match(line.rstrip("\r\n"))
            if prop:
                if prop.group(1) == "_MainTex":
                    main_start = index
                elif prop.group(1) == "_BaseColorMap":
                    base_exists = True
        index += 1

    if base_exists or main_start is None:
        return text, False

    end = main_start + 1
    while end < len(lines) and BLOCK_LINE_RE.match(lines[end].rstrip("\r\n")):
        end += 1
    block = lines[main_start:end]
    if not block or "_MainTex:" not in block[0]:
        return text, False
    duplicate = [line.replace("_MainTex:", "_BaseColorMap:", 1) if i == 0 else line
                 for i, line in enumerate(block)]
    new_lines = lines[:end] + duplicate + lines[end:]
    return "".join(new_lines), True


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", default=DEFAULT_ASSETS)
    parser.add_argument("--backup", default=DEFAULT_BACKUP)
    parser.add_argument("--families", default=",".join(DEFAULT_FAMILIES))
    parser.add_argument("--apply", action="store_true")
    parser.add_argument("--report", action="store_true")
    args = parser.parse_args()

    assets = Path(args.assets)
    families = tuple(name.strip() for name in args.families.split(",") if name.strip())
    names = shader_table(assets)
    print(f"shaders exportes : {len(names)}")
    print("familles ciblees : " + ", ".join(families))

    counts: Counter[str] = Counter()
    added: Counter[str] = Counter()
    skipped: Counter[str] = Counter()
    files = 0

    for mat in assets.rglob("*.mat"):
        text = mat.read_text(encoding="utf-8", errors="replace")
        match = MAT_SHADER_RE.search(text)
        if not match:
            continue
        name = names.get(match.group(1))
        if name not in families:
            continue
        files += 1
        counts[name] += 1

        new_text, inserted = add_base_color_map(text)
        if inserted:
            added[name] += 1
        else:
            skipped[name] += 1
        new_text = MAT_SHADER_RE.sub(
            f"m_Shader: {{fileID: 4800000, guid: {HDRP_LIT_GUID}", new_text, count=1)

        if args.report:
            print(f"  {name:40s} {mat.relative_to(assets)}"
                  + ("  (+_BaseColorMap)" if inserted else ""))
            continue
        if new_text == text:
            continue
        if args.apply:
            target = Path(args.backup) / mat.relative_to(assets)
            target.parent.mkdir(parents=True, exist_ok=True)
            if not target.exists():
                shutil.copy2(mat, target)
            mat.write_text(new_text, encoding="utf-8", errors="surrogateescape")

    print(f"materiaux cibles : {files}")
    for name, count in counts.most_common():
        print(f"  {count:4d}  {name}  (+_BaseColorMap {added[name]}, deja present {skipped[name]})")
    if args.apply:
        print(f"sauvegarde : {args.backup}")
    elif not args.report:
        print("simulation : aucun fichier ecrit (relancer avec --apply)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
