#!/usr/bin/env python3
"""Initialise les champs VolumeParameter nuls des scripts decompiles.

Probleme
--------
AssetRipper Level2 a exporte les scripts `IE.RichFX` (40 composants de
post-traitement) et `Colorblindness.cs` sans les initialiseurs de champs.
Or `VolumeComponent.FindParameters` appelle `AddVolumeParameterDebugId`
avant de verifier la nullite (sous `UNITY_ENABLE_CHECKS`, donc en editeur).
Un seul champ nul fait donc echouer le constructeur de `HDRenderPipeline` :

    NullReferenceException: VolumeDebugData.AddVolumeParameterDebugId
      <- VolumeComponent.FindParameters
      <- VolumeComponent.OnEnable
      <- VolumeManager.EvaluateVolumeDefaultState
      <- HDRenderPipeline..ctor

Solution
--------
Ajouter un initialiseur typé a chaque champ `public XxxParameter nom;`.
Les valeurs par defaut n'ont pas d'importance visuelle : les profils de
volume serialises ecrasent ces valeurs au chargement. Elles servent
uniquement a creer un etat par defaut non nul pour le `VolumeManager`.

Les types maison (`GradientParameter`, `AspectRatioParameter`, ...) n'ont
pas de constructeur declare : le compilateur genere un constructeur sans
parametre, d'ou `new XxxParameter()`.

Usage
-----
    python fix_volume_params.py
    python fix_volume_params.py --apply
"""
from __future__ import annotations

import argparse
import re
import shutil
from collections import Counter
from pathlib import Path

DEFAULT_ASSETS = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets"
DEFAULT_BACKUP = r"E:\BattleAces_richfx_backup"

FIELD_RE = re.compile(
    r"^(\s*)public\s+([A-Za-z_][A-Za-z0-9_]*(?:Parameter|Param))\s+"
    r"([A-Za-z_][A-Za-z0-9_]*)\s*;\s*$",
    re.MULTILINE,
)

BASE_MARKERS = (
    "CustomPostProcessVolumeComponent",
    "VolumeComponentWithQuality",
    ": VolumeComponent",
    ":VolumeComponent",
    ": SkySettings",
    ":SkySettings",
    "VolumeComponentMenu",
)

INITIALIZERS = {
    "FloatParameter": "new FloatParameter(0f)",
    "ClampedFloatParameter": "new ClampedFloatParameter(0f, 0f, 1f)",
    "MinFloatParameter": "new MinFloatParameter(0f, 0f)",
    "MaxFloatParameter": "new MaxFloatParameter(0f, 1f)",
    "IntParameter": "new IntParameter(0)",
    "ClampedIntParameter": "new ClampedIntParameter(0, 0, 1)",
    "BoolParameter": "new BoolParameter(false)",
    "ColorParameter": "new ColorParameter(Color.white)",
    "Vector2Parameter": "new Vector2Parameter(Vector2.zero)",
    "Vector3Parameter": "new Vector3Parameter(Vector3.zero)",
    "Vector4Parameter": "new Vector4Parameter(Vector4.zero)",
    "TextureParameter": "new TextureParameter(null, TextureDimension.Tex2D)",
    "GradientParameter": "new GradientParameter()",
    "AspectRatioParameter": "new AspectRatioParameter()",
    "BlendModeParameter": "new BlendModeParameter()",
    "SourceTypeParameter": "new SourceTypeParameter()",
    "EdgeSourceParameter": "new EdgeSourceParameter()",
    "DitherTypeParameter": "new DitherTypeParameter()",
    "colorblindness_Types_Parameter":
        "new colorblindness_Types_Parameter(colorblindness_Types.Protanopia, false)",
    "ColorPaletteTypeParam": "new ColorPaletteTypeParam()",
}


def is_volume_component(text: str) -> bool:
    return any(marker in text for marker in BASE_MARKERS)


def patch(text: str) -> tuple[str, Counter[str], list[str]]:
    counts: Counter[str] = Counter()
    unknown: list[str] = []

    def replace(match: re.Match[str]) -> str:
        indent, type_name, field = match.group(1), match.group(2), match.group(3)
        initializer = INITIALIZERS.get(type_name)
        if initializer is None:
            unknown.append(f"{type_name} {field}")
            return match.group(0)
        counts[type_name] += 1
        return f"{indent}public {type_name} {field} = {initializer};"

    return FIELD_RE.sub(replace, text), counts, unknown


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", default=DEFAULT_ASSETS)
    parser.add_argument("--backup", default=DEFAULT_BACKUP)
    parser.add_argument("--apply", action="store_true")
    args = parser.parse_args()

    assets = Path(args.assets)
    files = 0
    patched = 0
    total: Counter[str] = Counter()
    unknowns: list[str] = []

    for source in assets.rglob("*.cs"):
        text = source.read_text(encoding="utf-8", errors="surrogateescape")
        if not is_volume_component(text):
            continue
        files += 1
        new_text, counts, unknown = patch(text)
        if unknown:
            unknowns.extend(f"{source.relative_to(assets)}: {item}" for item in unknown)
        if new_text == text:
            continue
        patched += 1
        total.update(counts)
        if args.apply:
            backup = Path(args.backup) / source.relative_to(assets)
            backup.parent.mkdir(parents=True, exist_ok=True)
            if not backup.exists():
                shutil.copy2(source, backup)
            source.write_text(new_text, encoding="utf-8", errors="surrogateescape")

    print(f"scripts VolumeComponent : {files}")
    print(f"scripts a modifier      : {patched}")
    print(f"champs initialises      : {sum(total.values())}")
    for name, count in total.most_common():
        print(f"  {count:4d}  {name}")
    if unknowns:
        print("types sans initialiseur (non modifies) :")
        for item in unknowns:
            print("  " + item)
    if args.apply:
        print(f"sauvegarde : {args.backup}")
    else:
        print("simulation : aucun fichier ecrit (relancer avec --apply)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
