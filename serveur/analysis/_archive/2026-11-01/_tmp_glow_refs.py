"""Dump de l'entree UI_Glow_Menus de l'inventaire visuel."""
import json
import os

ROOT = os.path.dirname(os.path.abspath(__file__))
d = json.load(open(os.path.join(ROOT, "_ui_visual_inventory.json"), encoding="utf-8"))
for item in d["materials"]["items"]:
    if item.get("shader") == "UI/Glow" or "Glow" in (item.get("name") or ""):
        print(json.dumps(item, ensure_ascii=False, indent=1))
