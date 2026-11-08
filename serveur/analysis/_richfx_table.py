"""Table Markdown des 60 types LOT-18 (IE.RichFX), par famille.

Usage :
    python -u _richfx_table.py
"""
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import _richfx_extract as E  # noqa: E402

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_richfx_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

BLOOM = {"BloomStreak", "ShaderIDs", "StreakPyramid"}
COLOR = {"CGAFilter", "EGAFilter", "EightColor", "IDs", "ColorPalette",
         "ColorPaletteTypeParam", "ColorPalettes", "GrayScale",
         "HueSaturationInvert", "Recolor", "DitherType", "DitherTypeParameter",
         "EdgeSource", "EdgeSourceParameter", "RainbowFlow", "Nightvision",
         "Posterize"}
BLUR = {"DirectionalBlur", "RadialBlur", "GaussianBlur", "SimpleGaussianBlur",
        "SimpleFrostedGlass", "TextureDistortion", "DisplaceView", "Wobble",
        "Underwater", "Zoom", "Pixelate", "Oil", "SketchMotion", "PencilSketch",
        "SimpleOutline", "EdgeDetection", "ColorEdges", "Distort"}
GLITCH = {"Glitch", "ScreenGlitch", "ScreenFuzz", "RGBDistortion", "RGBSplit",
          "Scanlines", "ChromaLines", "Sharpen", "Slice", "LetterBox",
          "AspectRatioParameter", "AspectRatioType", "Overlay", "BlendMode",
          "BlendModeParameter", "SourceType", "SourceTypeParameter", "LowLightCam",
          "RichFXExampleSceneController"}
UTIL = {"GradientColorKeyExtension", "GradientParameter", "GradientUtility"}


def family(name):
    if name in BLOOM:
        return "Bloom et streaks"
    if name in COLOR:
        return "Filtres couleur"
    if name in BLUR:
        return "Blur et deformation"
    if name in GLITCH:
        return "Glitch, cadrage et overlay"
    if name in UTIL:
        return "Gradient et utilitaires"
    return "Divers"


wanted = {}
for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) >= 3:
        wanted.setdefault(parts[2], []).append((parts[0], parts[1]))

rows = []
for rel, names in wanted.items():
    table = E.parse(os.path.join(DIFF, rel))
    for name, kind in names:
        d = table.get(name, {"fields": []})
        ch = " ; ".join("%s:%s@%s" % (f[0], f[1], f[2]) for f in d["fields"]) or "—"
        rows.append((name, kind, family(name), ch))

rows.sort(key=lambda r: (r[2], r[0]))
lines = ["| Type | Genre | Famille | Champs (offset) |", "|---|---|---|---|"]
for name, kind, fam, ch in rows:
    lines.append("| `%s` | %s | %s | %s |" % (name, kind, fam, ch))
out = os.path.join(HERE, "_richfx_table.md")
open(out, "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
print(len(rows), "rows ->", out)
