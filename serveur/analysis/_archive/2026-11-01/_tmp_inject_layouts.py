"""Injecte les tableaux de layouts SSU dans la fiche 06 (usage interne)."""
import json
import os

ROOT = os.path.dirname(os.path.abspath(__file__))
FICHE = os.path.join(
    os.path.dirname(os.path.dirname(ROOT)),
    "Documentation", "ui_menus", "shaders", "06_ssu_sprite_shaders.md",
)
PB = json.load(open(os.path.join(ROOT, "_ui_ssu_param_blobs.json"), encoding="utf-8"))

SKIP = {"_SHADERSPACE_UV", "_SHADERFADING_NONE"}


def subprogram(shader, index):
    for group in PB["shaders"][shader]["stages"]["pixel"]:
        for sub in group["subprograms"]:
            if sub["index"] == index:
                return sub
    raise KeyError(index)


def by_blob(shader):
    result = {}
    for group in PB["shaders"][shader]["stages"]["pixel"]:
        for sub in group["subprograms"]:
            result.setdefault(sub["blob_index"], sub)
    return result


def modules(sub):
    names = {
        "_ENABLEADDCOLOR_ON": "AddColor",
        "_ENABLESHINE_ON": "Shine",
        "_ENABLEBRIGHTNESS_ON": "Brightness",
        "_ENABLEPINGPONGGLOW_ON": "PingPongGlow",
        "_ENABLEINNEROUTLINE_ON": "InnerOutline",
        "_ENABLEHOLOGRAM_ON": "Hologram",
        "_ENABLEGLITCH_ON": "Glitch",
        "_ENABLEPIXELATE_ON": "Pixelate",
        "_ENABLESATURATION_ON": "Saturation",
        "_ENABLESINESCALE_ON": "SineScale",
        "_SINEGLOWMASKTOGGLE_ON": "SineGlowMask",
        "_ADDCOLORCONTRASTTOGGLE_ON": "AddColorContrast",
    }
    return ", ".join(names[k] for k in sub["keywords"] if k in names)


def table(sub):
    lines = []
    if not sub["constant_buffers"]:
        lines.append("")
        lines.append("Aucun constant buffer : le pixel shader ne lit que `_MainTex` et la couleur de vertex.")
        return lines
    for cb in sub["constant_buffers"]:
        lines.append("")
        lines.append("`cb%s = %s` (%s octets)" % (cb["slot"], cb["name"], cb["size"]))
        lines.append("")
        lines.append("| offset | propriété | dim |")
        lines.append("|---:|---|---:|")
        for m in cb["members"]:
            lines.append("| %d | `%s` | %d |" % (m["offset"], m["name"], m["dim"]))
    return lines


out = []
gui = "Sprite Shaders Ultimate/GUI SSU"
gui_blobs = by_blob(gui)
out.append("### A.1 `GUI SSU` — variantes de base (blobs 70 à 83)")
out.append("")
out.append(
    "Ces 14 layouts couvrent les variantes sans `UNITY_UI_CLIP_RECT`. "
    "Les variantes `UNITY_UI_ALPHACLIP` réutilisent exactement les mêmes blobs "
    "et les mêmes offsets ; seul le DXBC change (test `clip` ajouté)."
)
out.append("")
for idx, blob in enumerate(range(70, 84)):
    sub = gui_blobs[blob]
    heading = ", ".join(k for k in sub["keywords"] if k not in SKIP)
    out.append("#### Parameter blob %d — `%s`" % (blob, heading or "base"))
    out.extend(table(sub))
    out.append("")

out.append("### A.2 `GUI SSU` — variantes `UNITY_UI_CLIP_RECT` (blobs 84 à 97)")
out.append("")
out.append(
    "Chaque variante `UNITY_UI_CLIP_RECT` a exactement le layout de sa variante "
    "de base, plus `_ClipRect` à l'offset **64** dans `cb0 = $Globals`. "
    "Les variantes `UNITY_UI_CLIP_RECT + UNITY_UI_ALPHACLIP` réutilisent les "
    "mêmes blobs. Il est donc inutile de dupliquer les 14 tableaux : appliquer "
    "la table de base et ajouter `_ClipRect`."
)
out.append("")
out.append("| Blob de base | Blob `CLIP_RECT` | Modules |")
out.append("|---:|---:|---|")
for blob in range(70, 84):
    sub = gui_blobs[blob]
    out.append("| %d | %d | %s |" % (blob, blob + 14, modules(sub) or "base"))
out.append("")

add = "Sprite Shaders Ultimate/Additive SSU"
add_blobs = by_blob(add)
out.append("### A.3 `Additive SSU` (blobs 16 et 17)")
out.append("")
for blob in (16, 17):
    sub = add_blobs[blob]
    heading = ", ".join(k for k in sub["keywords"] if k not in SKIP)
    out.append("#### Parameter blob %d — `%s`" % (blob, heading or "base"))
    out.extend(table(sub))
    out.append("")

annex = "\n".join(out)
text = open(FICHE, encoding="utf-8").read()
marker = "<!-- LAYOUTS -->"
if marker in text:
    text = text.replace(marker, annex)
else:
    start = text.index("### A.1 `GUI SSU`")
    end = text.index("## 10. Annexe B", start)
    text = text[:start] + annex + "\n---\n\n" + text[end:]
with open(FICHE, "w", encoding="utf-8", newline="\n") as f:
    f.write(text)
print("injecte", len(annex), "octets ; fiche", len(text), "octets")
