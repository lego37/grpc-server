"""Dump compact des valeurs SSU pour verification de la fiche 06."""
import json
import os

ROOT = os.path.dirname(os.path.abspath(__file__))
d = json.load(open(os.path.join(ROOT, "_ui_material_values.json"), encoding="utf-8"))
fam = d["families"]["Sprite Shaders Ultimate/GUI SSU"]["materials"]
keys = [
    "_Color", "_AddColorColor", "_AddColorFade", "_AddColorContrast",
    "_PingPongGlowFrom", "_PingPongGlowTo", "_PingPongGlowFrequency",
    "_PingPongGlowFade", "_PingPongGlowContrast",
    "_InnerOutlineColor", "_InnerOutlineFade", "_InnerOutlineWidth",
    "_ShineColor", "_ShineFade", "_ShineFrequency", "_ShineWidth",
    "_ShineSaturation", "_ShineContrast", "_ShineRotation", "_ShineSpeed",
    "_HologramTint", "_HologramFade", "_HologramContrast",
    "_HologramLineSpeed", "_HologramLineFrequency", "_HologramLineGap",
    "_HologramMinAlpha", "_HologramDistortionSpeed", "_HologramDistortionDensity",
    "_HologramDistortionScale", "_HologramDistortionOffset",
    "_GlitchDistortionSpeed", "_GlitchDistortionScale", "_GlitchDistortion",
    "_GlitchMaskSpeed", "_GlitchMaskScale", "_GlitchMaskMin", "_GlitchFade",
    "_GlitchBrightness", "_GlitchNoiseSpeed", "_GlitchNoiseScale", "_GlitchHueSpeed",
    "_PixelatePixelDensity", "_PixelatePixelsPerUnit", "_PixelateFade",
    "_Saturation", "_Brightness",
]
wanted = [
    "UI_AddColor_White", "UI_AddColor_MenuButtonsBorder", "UI_AddColor_YellowWin",
    "UI_AddColor_LeagueIcon", "UI_AddColor_UIGrid", "UI_AddColor_PlayButtonStatic",
    "UI_AddColor_UnlockCosmeticPostGame", "UI_AddColor_UnlockEmotePostGame",
    "UI_AddColor_UnlockUnitPostGame_Bright", "UI_AddColor_PlayButtonPulse",
    "UI_AddColor_UnlockUnitPostGame", "UI_AddColor_UnlockIconReward",
    "UI_AddColor_MenuButtonsBg", "UI_AddColor_ButtonCorners",
]
for name in wanted:
    mat = fam.get(name)
    if not mat:
        print("MANQUANT", name)
        continue
    print("=====", name)
    values = mat.get("values") or {}
    for key in keys:
        if key in values:
            print("  %-32s %s" % (key, values[key]))
