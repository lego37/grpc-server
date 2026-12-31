"""Verifie que les entitlements de la boutique mock sont tous servis.

`MockShopData.asset` (export 2026) est le catalogue de la boutique de ce build :
`Featured`, `DailyDeals`, `Bundles` = listes d'`IntKey<Entitlement>`. Ce sont des
entrees **mock** : les "bundles" sont des ids d'unites/cosmetiques, pas des
itemdefs `type=bundle`.

Usage : python -u _shop_entitlements_check.py
"""
import os
import re
import sys

A = os.path.dirname(os.path.abspath(__file__))
ASSET = (r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject"
         r"\Assets\MockShopData.asset")
INV = os.path.join(A, "_steam_inventory.txt")


def parse_mock(path=ASSET):
    text = open(path, encoding="utf-8", errors="replace").read()
    out = {}
    for name in ("Featured", "DailyDeals", "Bundles"):
        m = re.search(r"<%s>k__BackingField:\s*\n((?:\s*-\s*_id:\s*-?\d+\s*\n?)+)"
                      % name, text)
        ids = []
        if m:
            ids = [int(x) for x in re.findall(r"_id:\s*(-?\d+)", m.group(1))]
        out[name] = ids
    return out


def parse_inventory(path=INV):
    defs = {}
    items = {}
    for line in open(path, encoding="utf-8"):
        if line.startswith("def "):
            p = line.split()
            defs[int(p[1])] = dict(kv.split("=", 1) for kv in p[2:]
                                   if kv.count("=") == 1)
        elif line.startswith("item "):
            p = line.split()
            items[int(p[1])] = int(p[2])
    return defs, items


def main():
    mock = parse_mock()
    try:
        defs, items = parse_inventory()
    except OSError:
        sys.exit("inventaire absent: %s" % INV)

    print("# MockShopData.asset -> %d defs servis" % len(defs))
    total = 0
    missing = 0
    owned_count = 0
    for group, ids in mock.items():
        print("\n## %s (%d)" % (group, len(ids)))
        for ent in ids:
            total += 1
            d = defs.get(ent)
            owned = items.get(ent, 0) > 0
            kind = (d or {}).get("type", "-")
            tags = (d or {}).get("tags", "-")
            name = (d or {}).get("name", "-")
            ok = d is not None
            if ok:
                owned_count += 1 if owned else 0
            else:
                missing += 1
            print("  %-4d %-6s %-10s %-32s %s"
                  % (ent, "DEF" if d else "ABSENT", tags, name,
                     "possedee" if owned else "non possedee"))
    print("\n# %d/%d entrees resolvables (%d manquante(s)) ; %d possedee(s)"
          % (total - missing, total, missing, owned_count))
    # Un bundle retail serait `type=bundle` : il n'y en a aucun.
    bundles = [k for k, v in defs.items() if v.get("type") == "bundle"]
    generators = [k for k, v in defs.items() if v.get("type") == "generator"]
    print("# itemdefs type=bundle : %d ; type=generator : %d"
          % (len(bundles), len(generators)))
    return 0 if missing == 0 else 1


if __name__ == "__main__":
    sys.exit(main())