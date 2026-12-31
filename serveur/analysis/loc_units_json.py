#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Exporte les noms d'unites (icones `UnitPreview_*.png`) vers un JSON plat.

Le catalogue `UnitIconCatalog` (Unity) associe chaque sprite d'unite a son nom
localise. Le projet n'embarque pas Unity Localization : on relit la table
`Units` de `localization.json` deja exportee hors ligne, on ne garde que les
cles qui correspondent a une icone et on ecrit `units_fr.json` / `units_en.json`
au format `{ "entries": [ { "from": ..., "to": ... } ] }` (meme forme que
`ui_fr.json`, lisible par JsonUtility).

Usage :
    python loc_units_json.py
"""
import json
import os

UNITY = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6"
LOC = os.path.join(UNITY, "Assets", "App", "Resources", "Localization")
ICONS = os.path.join(UNITY, "Assets", "RGame", "Content", "UI", "Images", "UnitImages")

# Cles de la table Units qui ne sont pas des noms d'unite.
SUFFIXES = ("_Lore", "_Desc")


def icon_names():
    names = set()
    for entry in os.listdir(ICONS):
        if not entry.startswith("UnitPreview_") or not entry.endswith(".png"):
            continue
        names.add(entry[len("UnitPreview_"):-len(".png")])
    return names


def main():
    with open(os.path.join(LOC, "localization.json"), encoding="utf-8") as handle:
        data = json.load(handle)

    units = data["tables"]["Units"]["keys"]
    icons = icon_names()

    # Les noms de fichiers ne respectent pas toujours la casse des cles
    # (`UnitPreview_Missilebot.png` vs cle `MissileBot`).
    lowered = {key.lower(): value for key, value in units.items()}

    for locale, out in (("fr-FR", "units_fr.json"), ("en-US", "units_en.json")):
        entries = []
        for name in sorted(icons):
            row = units.get(name) or lowered.get(name.lower()) or {}
            value = row.get(locale)
            if not value:
                continue
            entries.append({"from": name, "to": value})
        payload = {"locale": locale.split("-")[0], "entries": entries}
        path = os.path.join(LOC, out)
        with open(path, "w", encoding="utf-8", newline="\n") as handle:
            json.dump(payload, handle, ensure_ascii=False, indent=2)
            handle.write("\n")
        print(out, len(entries), "entrees")

    missing = sorted(icons.difference(units))
    if missing:
        print("sans libelle :", ", ".join(missing))


if __name__ == "__main__":
    main()
