"""Genere la table 'valeurs qui comptent' de la fiche 06 (usage interne)."""
import json
import os

ROOT = os.path.dirname(os.path.abspath(__file__))
mv = json.load(open(os.path.join(ROOT, "_ui_material_values.json"), encoding="utf-8"))
pb = json.load(open(os.path.join(ROOT, "_ui_ssu_param_blobs.json"), encoding="utf-8"))

SKIP = {"_SHADERSPACE_UV", "_SHADERFADING_NONE"}
FEATURES = (
    "_ENABLEADDCOLOR_ON", "_ENABLESHINE_ON", "_ENABLEBRIGHTNESS_ON",
    "_ENABLEPINGPONGGLOW_ON", "_ENABLEINNEROUTLINE_ON", "_ENABLEHOLOGRAM_ON",
    "_ENABLEGLITCH_ON", "_ENABLEPIXELATE_ON", "_ENABLESATURATION_ON",
    "_ENABLESINESCALE_ON", "_ADDCOLORCONTRASTTOGGLE_ON",
    "_SINEGLOWMASKTOGGLE_ON",
)

WANTED = [
    "UI_AddColor_White",
    "UI_AddColor_MenuButtonsBorder",
    "UI_AddColor_YellowWin",
    "UI_AddColor_LeagueIcon",
    "UI_AddColor_UIGrid",
    "UI_AddColor_PlayButtonStatic",
    "UI_AddColor_UnlockCosmeticPostGame",
    "UI_AddColor_UnlockEmotePostGame",
    "UI_AddColor_UnlockUnitPostGame_Bright",
    "UI_AddColor_PlayButtonPulse",
    "UI_AddColor_UnlockUnitPostGame",
    "UI_AddColor_UnlockIconReward",
    "UI_AddColor_MenuButtonsBg",
    "UI_AddColor_ButtonCorners",
]


def vec(value):
    if isinstance(value, dict):
        return "(%g, %g, %g)" % (value["r"], value["g"], value["b"])
    return "(%g)" % value


def num(value):
    if isinstance(value, dict):
        return "%g" % value["r"]
    return "%g" % value


def active_blob(shader, keywords):
    wanted = frozenset(k for k in keywords if k in FEATURES)
    for group in pb["shaders"][shader]["stages"]["pixel"]:
        for sub in group["subprograms"]:
            have = frozenset(k for k in sub["keywords"] if k in FEATURES)
            if have == wanted:
                return sub["blob_index"], sub["keywords"]
    return None, None


def describe(shader, mat):
    blob, keywords = active_blob(shader, mat["keywords"])
    if blob is None:
        return blob, "?"
    have = {k for k in keywords if k in FEATURES}
    values = mat["values"]
    parts = []
    if "_Color" in values:
        c = values["_Color"]
        parts.append("`_Color` (%g, %g, %g, %g)" % (c["r"], c["g"], c["b"], c["a"]))
    if "_ENABLEADDCOLOR_ON" in have:
        parts.append(
            "AddColor %s, fade %s, c %s"
            % (vec(values["_AddColorColor"]), num(values["_AddColorFade"]),
               num(values["_AddColorContrast"]))
        )
    if "_ENABLEPINGPONGGLOW_ON" in have:
        parts.append(
            "Ping %s -> %s, f %s, fade %s, c %s"
            % (vec(values["_PingPongGlowFrom"]), vec(values["_PingPongGlowTo"]),
               num(values["_PingPongGlowFrequency"]), num(values["_PingPongGlowFade"]),
               num(values["_PingPongGlowContrast"]))
        )
    if "_ENABLEINNEROUTLINE_ON" in have:
        parts.append(
            "Inner %s, w %s, fade %s"
            % (vec(values["_InnerOutlineColor"]), num(values["_InnerOutlineWidth"]),
               num(values["_InnerOutlineFade"]))
        )
    if "_ENABLESHINE_ON" in have:
        shine = "Shine %s, fade %s, f %s, w %s, sat %s, c %s, rot %s, speed %s" % (
            vec(values["_ShineColor"]), num(values["_ShineFade"]),
            num(values["_ShineFrequency"]), num(values["_ShineWidth"]),
            num(values["_ShineSaturation"]), num(values["_ShineContrast"]),
            num(values["_ShineRotation"]), num(values["_ShineSpeed"]),
        )
        if "_ENABLEBRIGHTNESS_ON" in have:
            shine += ", brightness %s" % num(values["_Brightness"])
        parts.append(shine)
    if "_ENABLEHOLOGRAM_ON" in have:
        parts.append(
            "Holo %s, fade %s, c %s, line %s/%s/%s, min %s, dist %s/%s/%s/%s"
            % (vec(values["_HologramTint"]), num(values["_HologramFade"]),
               num(values["_HologramContrast"]), num(values["_HologramLineSpeed"]),
               num(values["_HologramLineFrequency"]), num(values["_HologramLineGap"]),
               num(values["_HologramMinAlpha"]), num(values["_HologramDistortionSpeed"]),
               num(values["_HologramDistortionDensity"]),
               num(values["_HologramDistortionScale"]),
               num(values["_HologramDistortionOffset"]))
        )
    if "_ENABLEGLITCH_ON" in have:
        parts.append(
            "Glitch dist %s/%s/%s, mask %s/%s/%s, fade %s, bright %s, noise %s/%s, hue %s"
            % (vec(values["_GlitchDistortionSpeed"]), vec(values["_GlitchDistortionScale"]),
               vec(values["_GlitchDistortion"]), vec(values["_GlitchMaskSpeed"]),
               vec(values["_GlitchMaskScale"]), num(values["_GlitchMaskMin"]),
               num(values["_GlitchFade"]), num(values["_GlitchBrightness"]),
               vec(values["_GlitchNoiseSpeed"]), vec(values["_GlitchNoiseScale"]),
               num(values["_GlitchHueSpeed"]))
        )
    if "_ENABLEPIXELATE_ON" in have:
        parts.append(
            "Pixelate %s/%s, fade %s"
            % (num(values["_PixelatePixelDensity"]), num(values["_PixelatePixelsPerUnit"]),
               num(values["_PixelateFade"]))
        )
    if "_ENABLESATURATION_ON" in have:
        parts.append("Sat %s" % num(values["_Saturation"]))
    if "_ENABLESINESCALE_ON" in have:
        parts.append(
            "SineScale f %s, factor %s"
            % (num(values.get("_SineScaleFrequency", 0)),
               vec(values.get("_SineScaleFactor", {"r": 0, "g": 0, "b": 0})))
        )
    return blob, "; ".join(parts)


for shader in ("Sprite Shaders Ultimate/GUI SSU", "Sprite Shaders Ultimate/Additive SSU"):
    print("=====", shader)
    fam = mv["families"][shader]["materials"]
    for name in WANTED:
        mat = fam.get(name)
        if not mat:
            continue
        blob, text = describe(shader, mat)
        print("| `%s` | %s | %s |" % (name, blob, text))
