"""Dump des valeurs Additive SSU."""
import json
import os

ROOT = os.path.dirname(os.path.abspath(__file__))
d = json.load(open(os.path.join(ROOT, "_ui_material_values.json"), encoding="utf-8"))
fam = d["families"]["Sprite Shaders Ultimate/Additive SSU"]["materials"]
keys = [
    "_Color", "_AddColorColor", "_AddColorFade", "_AddColorContrast",
    "_PingPongGlowFrom", "_PingPongGlowTo", "_PingPongGlowFrequency",
    "_PingPongGlowFade", "_PingPongGlowContrast",
    "_SineScaleFrequency", "_SineScaleFactor",
]
for name, mat in fam.items():
    print("==", name)
    for key in keys:
        if key in mat["values"]:
            print("  %-28s %s" % (key, mat["values"][key]))
