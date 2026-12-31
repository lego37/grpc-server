#!/usr/bin/env python3
"""Resume les proprietes texture des materiaux par shader d'origine.

Objectif : savoir quelles familles Shader Graph peuvent etre remappees vers
`HDRP/Lit` sans perte (memes noms de proprietes) et lesquelles utilisent
`_MainTex` comme albedo (a dupliquer en `_BaseColorMap`).

Usage :
    python material_props_by_shader.py --assets ... --out rapport.txt
"""
from __future__ import annotations

import argparse
import re
from collections import Counter, defaultdict
from pathlib import Path

SHADER_NAME_RE = re.compile(r'^Shader\s+"([^"]+)"', re.MULTILINE)
GUID_RE = re.compile(r"^guid:\s*([0-9a-f]{32})", re.MULTILINE)
MAT_SHADER_RE = re.compile(r"m_Shader:\s*\{fileID:\s*(-?\d+),\s*guid:\s*([0-9a-f]{32})")
SECTION_RE = re.compile(r"^    m_(TexEnvs|Floats|Colors|Ints):")
PROP_RE = re.compile(r"^      (_\w+):")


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


def props(text: str) -> dict[str, list[str]]:
    result: dict[str, list[str]] = defaultdict(list)
    section = None
    for line in text.splitlines():
        match = SECTION_RE.match(line)
        if match:
            section = match.group(1)
            continue
        if section:
            prop = PROP_RE.match(line)
            if prop:
                result[section].append(prop.group(1))
    return result


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", required=True)
    parser.add_argument("--out", required=True)
    args = parser.parse_args()

    assets = Path(args.assets)
    names = shader_table(assets)
    counts: Counter[str] = Counter()
    tex: dict[str, Counter[str]] = defaultdict(Counter)
    floats: dict[str, Counter[str]] = defaultdict(Counter)
    colors: dict[str, Counter[str]] = defaultdict(Counter)

    for mat in assets.rglob("*.mat"):
        text = mat.read_text(encoding="utf-8", errors="replace")
        match = MAT_SHADER_RE.search(text)
        if not match:
            continue
        name = names.get(match.group(2), "<shader absent>")
        counts[name] += 1
        parsed = props(text)
        for key in parsed.get("TexEnvs", []):
            tex[name][key] += 1
        for key in parsed.get("Floats", []):
            floats[name][key] += 1
        for key in parsed.get("Colors", []):
            colors[name][key] += 1

    lines: list[str] = []
    for name, count in counts.most_common():
        lines.append(f"== {name}  ({count} materiaux)")
        lines.append("  textures: " + ", ".join(f"{k}x{v}" for k, v in tex[name].most_common(12)))
        lines.append("  couleurs: " + ", ".join(f"{k}x{v}" for k, v in colors[name].most_common(8)))
        lines.append("  floats:   " + ", ".join(f"{k}x{v}" for k, v in floats[name].most_common(10)))
        lines.append("")

    text = "\n".join(lines)
    Path(args.out).write_text(text, encoding="utf-8")
    print(text[:6000])
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
