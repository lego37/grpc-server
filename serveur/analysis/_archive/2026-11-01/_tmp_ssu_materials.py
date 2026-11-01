"""Associe chaque materiau SSU a sa variante de parameter blob (usage interne)."""
import json
import os

ROOT = os.path.dirname(os.path.abspath(__file__))
pb = json.load(open(os.path.join(ROOT, "_ui_ssu_param_blobs.json"), encoding="utf-8"))
mv = json.load(open(os.path.join(ROOT, "_ui_material_values.json"), encoding="utf-8"))
vis = json.load(open(os.path.join(ROOT, "_ui_visual_inventory.json"), encoding="utf-8"))
refs = {}
for item in vis["materials"].get("items", []):
    name = item.get("name")
    if name:
        refs[name.replace(".mat", "")] = item.get("refs", 0)


def features(keywords):
    return tuple(
        sorted(
            k
            for k in keywords
            if k.startswith("_ENABLE")
            or k.startswith("_ADDCOLOR")
            or k.startswith("_SINE")
            or k == "ETC1_EXTERNAL_ALPHA"
            or k == "PIXELSNAP_ON"
        )
    )


combos = {}
for sh, rec in pb["shaders"].items():
    for group in rec["stages"].get("pixel", []):
        for sub in group["subprograms"]:
            key = features(sub["keywords"])
            combos.setdefault((sh, key), sub["blob_index"])

for sh in ("Sprite Shaders Ultimate/GUI SSU", "Sprite Shaders Ultimate/Additive SSU"):
    fam = mv["families"][sh]
    print("=====", sh)
    for name, mat in sorted(fam["materials"].items()):
        key = features(mat["keywords"])
        blob = combos.get((sh, key))
        if blob is None:
            # Les mots-cles de materiau peuvent omettre les toggles de contraste.
            close = [
                (len(set(key) - set(combo_key)), combo_key, combo_blob)
                for (combo_sh, combo_key), combo_blob in combos.items()
                if combo_sh == sh
            ]
            close.sort()
            blob = close[0][2] if close and close[0][0] <= 2 else None
        v = mat["values"]
        print(
            "%-42s refs=%-3s blob=%-3s %s"
            % (name, refs.get(name, 0), blob, ",".join(key))
        )
