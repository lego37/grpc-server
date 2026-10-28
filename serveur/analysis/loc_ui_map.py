#!/usr/bin/env python3
"""Genere les tables de remplacement des libelles `[PH]` de l'UI du jeu.

Les prefabs exportes contiennent des libelles de maquette (`[PH] QUIT`,
`[PH] Options`, ...). Le jeu retail les remplace a l'execution par les chaines
des tables de localisation (`Assets/RGame/Localization`). Ce script :

  1. lit le JSON produit par loc_export.py ;
  2. applique une table de correspondance curatee `[PH] ...` -> Table/Cle ;
  3. ecrit un JSON plat, directement consommable par JsonUtility dans Unity :
         { "entries": [ { "from": "[PH] QUIT", "to": "Quitter" }, ... ] }

Les libelles purement decoratifs ou de debug (`[PH] ------`, `[PH] Error Text`)
sont volontairement laisses tels quels ou vides.

Usage :
    python loc_ui_map.py --loc <localization.json> --out-dir <Assets/App/Resources/Localization>
"""

from __future__ import annotations

import argparse
import json
from pathlib import Path

# placeholder -> (table, cle, arguments de formatage eventuels)
MENU_MAP: dict[str, tuple[str, str, tuple]] = {
    "[PH] Game Title": ("Menu", "GameTitle", ()),
    "[PH] Closed Beta": ("Menu", "ClosedBeta", ()),
    "[PH] QUIT": ("GlobalUI", "Quit", ()),
    "[PH] Options": ("OptionsMenu", "Options", ()),
    "[PH] FTUE": ("PlayMain", "FTUETitle", ()),
    "[PH] Progress: 4/10": ("PlayMain", "FTUEProgress", (4, 10)),
    "[PH] Season 1": ("PlayMain", "SeasonNumber", (1,)),
    "[PH] Level 0": ("Battlepass", "LevelValue", (0,)),
    "[PH] Loadout": ("EditDeck", "Loadout", ()),
    "[PH] Cosmetics": ("Cosmetics", "Cosmetics", ()),
    "[PH] Friends": ("FriendsList", "FriendsList", ()),
    "[PH] SHOP": ("Shop", "Shop", ()),
    "[PH] Acenet": ("Menu", "OSName", ()),
    "[PH] Daily Quests": ("Quests", "QuestsTitle", ()),
    "[PH] Uncapped TV": ("UncappedTV", "UncappedTV", ()),
    "[PH] Collection": ("Shop", "Collection", ()),
    "[PH] Custom Game": ("PlayMain", "CustomGame", ()),
    "[PH] Leaderboard": ("PlayMain", "Leaderboards", ()),
    "[PH] Leadboard": ("PlayMain", "Leaderboards", ()),
    "[PH] 1v1": ("GameMode", "1v1", ()),
    "[PH] Queue Searching...": ("PlayMain", "Searching", ()),
    "[PH] Queue Wait Time": ("PlayMain", "QueueWaitTime", ()),
    "[PH] Location:": ("PlayMain", "LocationFlair", ()),
    # --- OptionsMenu -----------------------------------------------------
    "[PH] Training": ("OptionsMenu", "Training", ()),
    "[PH] Region": ("OptionsMenu", "Region", ()),
    "[PH] Cinematic Trailer": ("OptionsMenu", "Cinematic", ()),
    "[PH] Version Num: 00": ("OptionsMenu", "VersionNum", ("0.1.0",)),
    # --- Cosmetiques -----------------------------------------------------
    "[PH] Closed Beta Exclusive": ("Cosmetics", "ClosedBetaExclusive", ()),
    "[PH] Closed beta exclusive tooltip": ("Cosmetics", "ClosedBetaExclusive", ()),
    # --- Boutique --------------------------------------------------------
    "[PH] Purchase": ("Shop", "Purchase", ()),
    "[PH] Open": ("Shop", "BtnOpen", ()),
    "[PH] Daily Offers": ("Shop", "DailyOffers", ()),
    "[PH] Legendary Chest": ("Shop", "LegendaryLootBox", ()),
    "[PH] Loot box desc text": ("Shop", "LootBoxDescText", ()),
    "[PH] View All": ("Shop", "ViewAll", ()),
    "[PH] BATTLEPASS": ("Battlepass", "Battlepass", ()),
    "[PH] Battlepass": ("Battlepass", "Battlepass", ()),
    "[PH] season description": ("Battlepass", "Battlepass_CBT2_Desc", ()),
    "[PH] 2 v 2": ("GameMode", "2v2", ()),
    "[PH] Season 0": ("Battlepass", "Battlepass_CBT_Season", ()),
    "[PH] Season 0 Items (99)": ("Shop", "SeasonItems", ("0", "99")),
    "[PH] Season ends: 0 days": ("Shop", "SeasonEnds", ("0",)),
    "[PH] Season Ends: 0w 0d 0h": ("Shop", "SeasonEndBattlepassShopText", ("0 sem 0 j 0 h",)),
    "[PH] Store refresh in 00h": ("Shop", "StoreRefresh", ("00 h",)),
    "[PH] Limited Time Deal: 0w 0d 0h": ("Shop", "LimitedTimeDealText", ("0 sem 0 j 0 h",)),
    "[PH] 10 Packages": ("Shop", "NumLootBoxes", ("10",)),
    "[PH] 0/0": ("Shop", "LootboxProgress\n", ("0", "0")),
    "[PH] Empty Text": ("", "", ()),
    "[PH] Error Text": ("", "", ()),
    "[PH] Tip Text": ("", "", ()),
    "[PH] Region Info Text": ("", "", ()),
}

# Libelles deja en clair dans les prefabs mais localisables.
LITERAL_MAP: dict[str, tuple[str, str, tuple]] = {
    "Concede": ("InGame", "Btn/Concede", ()),
    "Quit": ("GlobalUI", "Quit", ()),
    "[Fix This] Missing Item Name": ("Shop", "Item Missing Name", ()),
    "PH Missing String": ("", "", ()),
    "New!": ("Shop", "NewTag", ()),
    "All": ("Cosmetics", "FilterAll", ()),
    "<color=#ff00ffff>[LOC]</color>Empty": ("", "", ()),
    "[LOC]Empty": ("", "", ()),
}


def resolve(data: dict, table: str, key: str, locale: str, args: tuple) -> str | None:
    if not table:
        return ""
    values = data["tables"].get(table, {}).get("keys", {}).get(key)
    if values is None:
        return None
    text = values.get(locale) or values.get("en-US")
    if text is None:
        return None
    for index, value in enumerate(args):
        text = text.replace("{" + str(index) + "}", str(value))
    return text


def build(data: dict, mapping: dict, locale: str, label: str) -> list[dict]:
    entries = []
    for source, (table, key, args) in mapping.items():
        text = resolve(data, table, key, locale, args)
        if text is None:
            print(f"  [{label}] introuvable {table}/{key} pour {source!r}")
            continue
        if text == source:
            continue
        entries.append({"from": source, "to": text})
    entries.sort(key=lambda e: e["from"])
    return entries


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--loc", required=True)
    parser.add_argument("--out-dir", required=True)
    args = parser.parse_args()

    data = json.loads(Path(args.loc).read_text(encoding="utf-8"))
    out_dir = Path(args.out_dir)
    out_dir.mkdir(parents=True, exist_ok=True)

    mapping = dict(MENU_MAP)
    mapping.update(LITERAL_MAP)

    for locale, suffix in (("fr-FR", "fr"), ("en-US", "en")):
        entries = build(data, mapping, locale, suffix)
        payload = {"locale": locale, "entries": entries}
        out = out_dir / f"ui_{suffix}.json"
        out.write_text(json.dumps(payload, ensure_ascii=False, indent=1), encoding="utf-8")
        print(f"{out.name} : {len(entries)} entrees ({out.stat().st_size} octets)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
