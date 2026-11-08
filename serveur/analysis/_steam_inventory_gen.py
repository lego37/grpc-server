"""Genere `steam_inventory.txt` pour le proxy Steam (LOT-22/steam).

Source : `_ent_cosmetics.tsv` (CosmeticDefinition -> EntitlementKey, export
2026, valeurs revérifiées dans les bundles retail) + un jeu d'entitlements de
monnaie.

Format (lu par `relay/shim/src/proxy.c`) :

    # battle-aces-steam-inventory 1
    def <itemdefid> type=item rarity=<0..3> tags=<liste> price_category=none
    item <itemdefid> <quantite>

Usage : python -u _steam_inventory_gen.py > steam_inventory.txt
"""
import os
import re
import sys

A = os.path.dirname(os.path.abspath(__file__))
TSV = os.path.join(A, "_ent_cosmetics.tsv")
YAML_ROOT = (r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject"
             r"\Assets\RGame\ScriptableObject\CosmeticDefinitions")

# entite -> libelle de tag (informatif ; le jeu lit "tags")
TAG = {
    1: "army_color",
    2: "portrait",
    6: "announcer_ingame",
    12: "announcer_menu",
    74: "hq_skin",
    77: "banner",
    78: "emote",
    79: "fatality",
    80: "spray",
    83: "worker_skin",
    42: "army_color",
}


def rarity_of(dev_name):
    """Lit `ExplicitRarity` dans l'export 2026 (fallback 1)."""
    for dirpath, _dn, fn in os.walk(YAML_ROOT):
        for f in fn:
            if not f.endswith(".asset"):
                continue
            p = os.path.join(dirpath, f)
            t = open(p, encoding="utf-8", errors="replace").read()
            m = re.search(r"_devName:\s*(.*)", t)
            if m and m.group(1).strip() == dev_name:
                r = re.search(r"<ExplicitRarity>k__BackingField:\s*(-?\d+)", t)
                return int(r.group(1)) if r else 1
    return 1


def main():
    rows = []
    for l in open(TSV, encoding="utf-8"):
        if l.startswith("#"):
            continue
        p = l.rstrip().split("\t")
        if len(p) != 4:
            continue
        path, dev, label, ent = p
        if ent in ("None", "0"):
            continue
        rows.append((int(ent), dev or os.path.basename(path), int(label), path))

    print("# battle-aces-steam-inventory 1")
    print("# CosmeticDefinition.EntitlementKey (74) -> itemdefs + items")
    seen = set()
    for ent, dev, label, path in sorted(rows):
        if ent in seen:
            continue
        seen.add(ent)
        tag = TAG.get(label, "cosmetic")
        rar = rarity_of(dev) if dev else 1
        if rar < 0 or rar > 3:
            rar = 1
        print("def %d type=item rarity=%d tags=%s price_category=none name=%s"
              % (ent, rar, tag, dev))
        print("item %d 1" % ent)
    print("# %d itemdef(s)" % len(seen))


if __name__ == "__main__":
    main()