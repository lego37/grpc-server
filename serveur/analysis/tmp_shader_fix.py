#!/usr/bin/env python3
"""Repointe les materiaux TMP vers les vrais shaders (TMP Essential Resources).

AssetRipper exporte tous les shaders du jeu en *shaders factices*
(commentaire `//DummyShaderTextExporter`) qui echantillonnent `_MainTex` sans
alpha et sans blending. Les materiaux TextMeshPro affichent donc des rectangles
noirs (l'atlas SDF a un RGB noir et la forme dans l'alpha).

Ce script :
  1. repere les shaders factices dont le nom commence par "TextMeshPro/",
  2. associe chaque nom au vrai shader extrait dans
     `Assets/TextMesh Pro/Shaders/` (paquet com.unity.ugui),
  3. remplace la reference `m_Shader` des materiaux par le GUID du vrai shader,
  4. supprime les shaders factices devenus inutiles (option --delete-dummies).

Usage :
    python tmp_shader_fix.py --assets "<projet>\\Assets" --report
    python tmp_shader_fix.py --assets "<projet>\\Assets" --apply --delete-dummies
"""
from __future__ import annotations

import argparse
import re
from collections import Counter
from pathlib import Path

SHADER_NAME_RE = re.compile(r'^\s*Shader\s+"([^"]+)"', re.MULTILINE)
GUID_RE = re.compile(r"^guid:\s*([0-9a-f]{32})", re.MULTILINE)
DUMMY_MARKER = "DummyShaderTextExporter"
SCAN_EXTENSIONS = {".mat", ".asset", ".prefab", ".unity"}


def guid_of(path: Path) -> str | None:
    meta = Path(str(path) + ".meta")
    if not meta.is_file():
        return None
    match = GUID_RE.search(meta.read_text(encoding="utf-8", errors="replace"))
    return match.group(1) if match else None


def shader_name(path: Path) -> str | None:
    text = path.read_text(encoding="utf-8-sig", errors="replace")
    match = SHADER_NAME_RE.search(text)
    return match.group(1) if match else None


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", required=True)
    parser.add_argument("--real-dir", default="TextMesh Pro/Shaders")
    parser.add_argument("--apply", action="store_true")
    parser.add_argument("--delete-dummies", action="store_true")
    parser.add_argument("--report", action="store_true")
    args = parser.parse_args()

    assets = Path(args.assets)
    real_dir = assets / args.real_dir
    if not real_dir.is_dir():
        print(f"dossier de shaders reels introuvable : {real_dir}")
        return 2

    real: dict[str, str] = {}
    for shader in real_dir.rglob("*.shader"):
        name = shader_name(shader)
        guid = guid_of(shader)
        if name and guid:
            real[name] = guid
    print(f"shaders reels disponibles : {len(real)}")

    dummies: dict[str, list[tuple[Path, str]]] = {}
    for shader in assets.rglob("*.shader"):
        if "TextMesh Pro" in shader.parts:
            continue
        try:
            text = shader.read_text(encoding="utf-8", errors="replace")
        except OSError:
            continue
        if DUMMY_MARKER not in text:
            continue
        name = shader_name(shader)
        guid = guid_of(shader)
        if name and guid:
            dummies.setdefault(name, []).append((shader, guid))

    remap: dict[str, str] = {}
    missing: list[str] = []
    for name, entries in sorted(dummies.items()):
        if name.startswith("TextMeshPro/") and name in real:
            for _, guid in entries:
                remap[guid] = real[name]
        else:
            missing.append(name)
            if args.report:
                print(f"  sans equivalent : {name} ({len(entries)} shader(s))")

    print(f"shaders factices TMP : {sum(len(v) for n, v in dummies.items() if n.startswith('TextMeshPro/'))}"
          f"  -> {len(remap)} GUID a repointers")
    if missing:
        print(f"shaders factices hors TMP ou sans equivalent : {len(missing)}")

    counts: Counter[str] = Counter()
    modified = 0
    for path in assets.rglob("*"):
        if path.suffix.lower() not in SCAN_EXTENSIONS or not path.is_file():
            continue
        text = path.read_text(encoding="utf-8", errors="replace")
        if "m_Shader:" not in text:
            continue
        new_text = text
        for old_guid, new_guid in remap.items():
            if old_guid not in new_text:
                continue
            pattern = re.compile(r"m_Shader:\s*\{fileID:\s*4800000,\s*guid:\s*" + old_guid + r",\s*type:\s*3\}")
            new_text, n = pattern.subn(f"m_Shader: {{fileID: 4800000, guid: {new_guid}, type: 3}}", new_text)
            if n:
                counts[old_guid] += n
        if new_text != text:
            modified += 1
            if args.apply:
                path.write_text(new_text, encoding="utf-8", errors="surrogateescape")

    print(f"materiaux/assets {'modifies' if args.apply else 'a modifier'} : {modified}"
          f"  references : {sum(counts.values())}")

    if args.delete_dummies:
        deleted = 0
        for name, entries in dummies.items():
            if not name.startswith("TextMeshPro/") or name not in real:
                continue
            for shader, _ in entries:
                meta = Path(str(shader) + ".meta")
                shader.unlink(missing_ok=True)
                meta.unlink(missing_ok=True)
                deleted += 1
        print(f"shaders factices supprimes : {deleted}")

    if not args.apply:
        print("simulation : aucun fichier ecrit (relancer avec --apply)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
