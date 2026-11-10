# -*- coding: utf-8 -*-
"""Extrait les itemdefs **reels** de Battle Aces depuis le cache Steam local.

Le client Steam met en cache les messages d'inventaire (itemdefs + items
possedes) dans :

    <Steam>\\userdata\\<accountid>\\inventorymsgcache\\*.cachedmsg

pour l'App **2820350** (`RGameConsts.SteamApplicationId`). Ces messages
contiennent `name`, `type`, `tags` (`rarity:<common|rare|epic|legendary>`),
`price_category`, `exchange`, `bundle` — c'est la **source retail serveur**, qui
n'est PAS dans le build (assets/serveur Valve non livres).

Usage :
    python -u _steam_itemdefs_from_cache.py                 # auto (registre Steam)
    python -u _steam_itemdefs_from_cache.py <dossier cache> --out FILE

Sortie par defaut : `_steam_itemdefs_real.json` (a cote de ce script).
"""
import glob
import json
import os
import sys

APPID = 2820350
HERE = os.path.dirname(os.path.abspath(__file__))
DEFAULT_OUT = os.path.join(HERE, "_steam_itemdefs_real.json")


def steam_root():
    try:
        import winreg
        with winreg.OpenKey(winreg.HKEY_CURRENT_USER, r"Software\Valve\Steam") as k:
            return winreg.QueryValueEx(k, "SteamPath")[0]
    except OSError:
        for cand in (r"C:\Program Files (x86)\Steam", r"C:\Program Files\Steam"):
            if os.path.isdir(cand):
                return cand
    return None


def find_cache(explicit=None):
    """Retourne la LISTE des dossiers `inventorymsgcache` connus.

    Le cache le plus recent est sur l'installation Steam utilisee le plus
    recemment (plusieurs installs C:/D: possibles) : on les fusionne tous,
    le plus recent gagnant par itemdef.
    """
    if explicit:
        return [explicit]
    roots = []
    reg = steam_root()
    if reg:
        roots.append(reg)
    for cand in (r"C:\Program Files (x86)\Steam", r"C:\Program Files\Steam",
                 r"D:\Program Files (x86)\Steam", r"D:\Program Files\Steam"):
        if os.path.isdir(cand) and cand not in roots:
            roots.append(cand)
    caches = []
    for root in roots:
        for path in glob.glob(os.path.join(root, "userdata", "*",
                                           "inventorymsgcache")):
            if os.path.isdir(path):
                caches.append(path)
    return caches


def extract(cache_dirs):
    """Fusionne les cachedmsg de plusieurs installs (le plus recent gagne)."""
    decoder = json.JSONDecoder()
    if isinstance(cache_dirs, str):
        cache_dirs = [cache_dirs]
    per_file = []
    for cache_dir in cache_dirs:
        for path in sorted(glob.glob(os.path.join(cache_dir, "*.cachedmsg"))):
            raw = open(path, "rb").read().decode("utf-8", "replace")
            try:
                arr, _ = decoder.raw_decode(raw)
            except ValueError:
                continue
            if not isinstance(arr, list):
                continue
            for entry in arr:
                if str(entry.get("appid")) != str(APPID):
                    continue        # items possedes (pas des itemdefs)
                if "itemdefid" not in entry or "type" not in entry:
                    continue
                per_file.append((os.path.getmtime(path), entry))
    per_file.sort(key=lambda x: x[0])      # ancien -> recent
    items = {}
    for _mtime, entry in per_file:
        iid = str(entry["itemdefid"])
        items[iid] = {k: entry.get(k) for k in (
            "name", "type", "tags", "price_category", "exchange",
            "bundle", "description", "display_type")}
    return items


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    explicit = args[0] if args else None
    out = DEFAULT_OUT
    if "--out" in sys.argv:
        out = sys.argv[sys.argv.index("--out") + 1]
    caches = find_cache(explicit)
    if not caches:
        print("cache introuvable (Steam non installe ?) ; fournir le dossier.")
        return 2
    items = extract(caches)
    if not items:
        print("aucun itemdef pour appid %d dans %s" % (APPID, caches))
        return 1
    doc = {"_source": "Steam userdata inventorymsgcache (app %d)" % APPID,
           "_caches": caches,
           "itemdefs": items}
    with open(out, "w", encoding="utf-8", newline="\n") as f:
        json.dump(doc, f, indent=1, ensure_ascii=False)
        f.write("\n")
    tagged = sum(1 for v in items.values() if v.get("tags"))
    print("wrote %s : %d itemdef(s), %d avec tags" % (out, len(items), tagged))
    return 0


if __name__ == "__main__":
    sys.exit(main())