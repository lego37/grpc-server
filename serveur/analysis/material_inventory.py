#!/usr/bin/env python3
"""Inventaire des materiaux retail : familles de shaders et proprietes utilisees.

Sert a dimensionner la bibliotheque de shaders de remplacement : combien de
materiaux par famille, quelles proprietes ils portent reellement, et quels
materiaux n'ont aucune texture de base.

Usage :
    python material_inventory.py --assets "E:\\...\\Assets" --out rapport.txt
"""
from __future__ import annotations

import argparse
import re
from collections import Counter, defaultdict
from pathlib import Path

SHADER_NAME_RE = re.compile(r'^Shader\s+"([^"]+)"', re.MULTILINE)
GUID_RE = re.compile(r"^guid:\s*([0-9a-f]{32})", re.MULTILINE)
MAT_SHADER_RE = re.compile(r"m_Shader:\s*\{fileID:\s*-?\d+,\s*guid:\s*([0-9a-f]{32})")
PROP_SECTION_RE = re.compile(r"^  m_(TexEnvs|Floats|Colors|Ints):", re.MULTILINE)


def shader_names(assets: Path) -> dict[str, str]:
    mapping: dict[str, str] = {}
    for meta in assets.rglob("*.shader.meta"):
        source = meta.with_suffix("")
        if not source.is_file():
            continue
        text = source.read_text(encoding="utf-8", errors="replace")
        name = SHADER_NAME_RE.search(text)
        guid = GUID_RE.search(meta.read_text(encoding="utf-8", errors="replace"))
        if name and guid:
            mapping[guid.group(1)] = name.group(1)
    return mapping


def material_props(text: str) -> dict[str, set[str]]:
    """Retourne les noms de proprietes par section (texenvs, floats, colors)."""
    result: dict[str, set[str]] = defaultdict(set)
    current = None
    for line in text.splitlines():
        section = PROP_SECTION_RE.match(line)
        if section:
            current = section.group(1)
            continue
        if current and line.startswith("    - ") is False and line.startswith("      ") is False:
            pass
        stripped = line.strip()
        if current and stripped.startswith("- ") and ":" in stripped:
            name = stripped[2:].split(":", 1)[0].strip()
            result[current].add(name)
    return result


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", required=True)
    parser.add_argument("--out", required=True)
    args = parser.parse_args()

    assets = Path(args.assets)
    names = shader_names(assets)
    families: Counter[str] = Counter()
    by_shader: Counter[str] = Counter()
    props_by_family: dict[str, Counter[str]] = defaultdict(Counter)
    no_texture: Counter[str] = Counter()
    total = 0
    unknown = 0

    for mat in assets.rglob("*.mat"):
        text = mat.read_text(encoding="utf-8", errors="replace")
        match = MAT_SHADER_RE.search(text)
        total += 1
        if not match:
            unknown += 1
            continue
        guid = match.group(1)
        name = names.get(guid, "<shader absent du projet>")
        by_shader[name] += 1

        # Famille par prefixe / mots-cles du nom.
        lower = name.lower()
        if "vfx" in lower or "particle" in lower or "trail" in lower or "muzzle" in lower:
            family = "VFX"
        elif "additive" in lower or "afterburner" in lower:
            family = "Additif"
        elif "transparent" in lower or "glass" in lower or "fade" in lower:
            family = "Transparent"
        elif "unlit" in lower or "ui/" in lower or lower.startswith("ui"):
            family = "Unlit"
        elif "decal" in lower:
            family = "Decal"
        elif "terrain" in lower:
            family = "Terrain"
        elif "sky" in lower or "cloud" in lower or "fog" in lower:
            family = "Ciel/Atmosphere"
        elif "shader graphs" in lower or "lit" in lower:
            family = "Lit"
        else:
            family = "Autre"
        families[family] += 1
        for section, props in material_props(text).items():
            for prop in props:
                props_by_family[family][prop] += 1
        if not any(p in ("_BaseColorMap", "_MainTex", "_BaseMap") for p in
                   (props_by_family[family])):
            pass

    lines: list[str] = []
    lines.append(f"materiaux total={total} sans shader={unknown} shaders distincts={len(by_shader)}")
    lines.append("")
    lines.append("== familles ==")
    for family, count in families.most_common():
        lines.append(f"{family:20s} {count:5d}")
    lines.append("")
    lines.append("== top 40 shaders ==")
    for name, count in by_shader.most_common(40):
        lines.append(f"{count:5d}  {name}")
    lines.append("")
    lines.append("== proprietes par famille (top 25) ==")
    for family, _ in families.most_common():
        lines.append(f"-- {family}")
        for prop, count in props_by_family[family].most_common(25):
            lines.append(f"   {count:5d}  {prop}")

    text = "\n".join(lines)
    Path(args.out).write_text(text, encoding="utf-8")
    print(text[:4000])
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
