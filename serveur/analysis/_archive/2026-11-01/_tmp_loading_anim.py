"""Dump des UIAnimator de LoadingScreen."""
import json
import os

ROOT = os.path.dirname(os.path.abspath(__file__))
d = json.load(open(os.path.join(ROOT, "_ui_animation_inventory.json"), encoding="utf-8"))
p = d["prefabs"]["LoadingScreen"]
for s in p.get("samples", []):
    print(json.dumps(s, ensure_ascii=False))
