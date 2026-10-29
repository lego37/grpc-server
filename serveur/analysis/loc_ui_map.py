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

# Libelles ajoutes par le client reconstruit, absents des tables du jeu.
# Le francais sert de chaine source dans les prefabs.
APP_LABELS: dict[str, dict[str, str]] = {
    # En-tetes de contrats du menu principal.
    "CONTRATS QUOTIDIENS": {
        "fr-FR": "CONTRATS QUOTIDIENS",
        "en-US": "DAILY CONTRACTS",
        "de-DE": "TAGESAUFTRÄGE",
        "es-419": "CONTRATOS DIARIOS",
        "es-ES": "CONTRATOS DIARIOS",
        "it-IT": "CONTRATTI GIORNALIERI",
        "ja-JP": "デイリーコントラクト",
        "ko-KR": "일일 의뢰",
        "nl-BE": "DAGELIJKSE CONTRACTEN",
        "pl-PL": "KONTRAKTY DZIENNE",
        "pt-BR": "CONTRATOS DIÁRIOS",
        "pt-PT": "CONTRATOS DIÁRIOS",
        "ru-RU": "ЕЖЕДНЕВНЫЕ КОНТРАКТЫ",
        "sv-SE": "DAGLIGA KONTRAKT",
        "zh-CN": "每日委托",
        "zh-HK": "每日委託",
    },
    "CONTRATS HEBDOMADAIRES": {
        "fr-FR": "CONTRATS HEBDOMADAIRES",
        "en-US": "SEASONAL CONTRACTS",
        "de-DE": "SAISONALE AUFTRÄGE",
        "es-419": "CONTRATOS DE TEMPORADA",
        "es-ES": "CONTRATOS DE TEMPORADA",
        "it-IT": "CONTRATTI STAGIONALI",
        "ja-JP": "シーズンコントラクト",
        "ko-KR": "시즌 의뢰",
        "nl-BE": "SEIZOENSCONTRACTEN",
        "pl-PL": "KONTRAKTY SEZONOWE",
        "pt-BR": "CONTRATOS DA TEMPORADA",
        "pt-PT": "CONTRATOS DA TEMPORADA",
        "ru-RU": "СЕЗОННЫЕ КОНТРАКТЫ",
        "sv-SE": "SÄSONGSKONTRAKT",
        "zh-CN": "赛季委托",
        "zh-HK": "賽季委託",
    },
    # Onglets de la boutique.
    "PROMOS": {
        "fr-FR": "PROMOS", "en-US": "DEALS", "de-DE": "ANGEBOTE",
        "es-419": "OFERTAS", "es-ES": "OFERTAS", "it-IT": "OFFERTE",
        "ja-JP": "セール", "ko-KR": "할인", "nl-BE": "AANBIEDINGEN",
        "pl-PL": "PROMOCJE", "pt-BR": "PROMOÇÕES", "pt-PT": "PROMOÇÕES",
        "ru-RU": "АКЦИИ", "sv-SE": "ERBJUDANDEN", "zh-CN": "优惠",
        "zh-HK": "優惠",
    },
    "CAISSES": {
        "fr-FR": "CAISSES", "en-US": "CRATES", "de-DE": "KISTEN",
        "es-419": "CAJAS", "es-ES": "CAJAS", "it-IT": "CASSE",
        "ja-JP": "クレート", "ko-KR": "상자", "nl-BE": "KRATTEN",
        "pl-PL": "SKRZYNIE", "pt-BR": "CAIXAS", "pt-PT": "CAIXAS",
        "ru-RU": "ЯЩИКИ", "sv-SE": "LÅDOR", "zh-CN": "补给箱",
        "zh-HK": "補給箱",
    },
    "EN VEDETTE": {
        "fr-FR": "EN VEDETTE", "en-US": "FEATURED", "de-DE": "EMPFOHLEN",
        "es-419": "DESTACADO", "es-ES": "DESTACADO", "it-IT": "IN EVIDENZA",
        "ja-JP": "注目", "ko-KR": "추천", "nl-BE": "UITGELICHT",
        "pl-PL": "WYRÓŻNIONE", "pt-BR": "DESTAQUE", "pt-PT": "DESTAQUE",
        "ru-RU": "ИЗБРАННОЕ", "sv-SE": "UTVALT", "zh-CN": "精选",
        "zh-HK": "精選",
    },
    # Valeurs de demonstration de l'application.
    "3 AMIS": {
        "fr-FR": "3 AMIS", "en-US": "3 FRIENDS", "de-DE": "3 FREUNDE",
        "es-419": "3 AMIGOS", "es-ES": "3 AMIGOS", "it-IT": "3 AMICI",
        "ja-JP": "3人のフレンド", "ko-KR": "친구 3명", "nl-BE": "3 VRIENDEN",
        "pl-PL": "3 ZNAJOMYCH", "pt-BR": "3 AMIGOS", "pt-PT": "3 AMIGOS",
        "ru-RU": "3 ДРУГА", "sv-SE": "3 VÄNNER", "zh-CN": "3 位好友",
        "zh-HK": "3 位好友",
    },
    "2 431 personnes regardent": {
        "fr-FR": "2 431 personnes regardent", "en-US": "2,431 people watching",
        "de-DE": "2.431 Zuschauer", "es-419": "2.431 personas viendo",
        "es-ES": "2.431 personas viendo", "it-IT": "2.431 spettatori",
        "ja-JP": "2,431人が視聴中", "ko-KR": "2,431명 시청 중",
        "nl-BE": "2.431 kijkers", "pl-PL": "2 431 widzów",
        "pt-BR": "2.431 assistindo", "pt-PT": "2.431 a assistir",
        "ru-RU": "2 431 смотрят", "sv-SE": "2 431 tittare",
        "zh-CN": "2,431 人正在观看", "zh-HK": "2,431 人正在觀看",
    },
    "12 480 vues": {
        "fr-FR": "12 480 vues", "en-US": "12,480 views",
        "de-DE": "12.480 Aufrufe", "es-419": "12.480 visualizaciones",
        "es-ES": "12.480 visualizaciones", "it-IT": "12.480 visualizzazioni",
        "ja-JP": "12,480回視聴", "ko-KR": "조회수 12,480회",
        "nl-BE": "12.480 weergaven", "pl-PL": "12 480 wyświetleń",
        "pt-BR": "12.480 visualizações", "pt-PT": "12.480 visualizações",
        "ru-RU": "12 480 просмотров", "sv-SE": "12 480 visningar",
        "zh-CN": "12,480 次观看", "zh-HK": "12,480 次觀看",
    },
    "REGARDER": {
        "fr-FR": "REGARDER", "en-US": "WATCH", "de-DE": "ANSEHEN",
        "es-419": "VER", "es-ES": "VER", "it-IT": "GUARDA",
        "ja-JP": "見る", "ko-KR": "보기", "nl-BE": "KIJKEN",
        "pl-PL": "OGLĄDAJ", "pt-BR": "VER", "pt-PT": "VER",
        "ru-RU": "СМОТРЕТЬ", "sv-SE": "TITTA", "zh-CN": "观看",
        "zh-HK": "觀看",
    },
    "Par défaut": {
        "fr-FR": "Par défaut", "en-US": "Default", "de-DE": "Standard",
        "es-419": "Predeterminado", "es-ES": "Predeterminado",
        "it-IT": "Predefinito", "ja-JP": "デフォルト", "ko-KR": "기본",
        "nl-BE": "Standaard", "pl-PL": "Domyślny", "pt-BR": "Padrão",
        "pt-PT": "Padrão", "ru-RU": "По умолчанию", "sv-SE": "Standard",
        "zh-CN": "默认", "zh-HK": "預設",
    },
    "PROFIL": {
        "fr-FR": "PROFIL", "en-US": "PROFILE", "de-DE": "PROFIL",
        "es-419": "PERFIL", "es-ES": "PERFIL", "it-IT": "PROFILO",
        "ja-JP": "プロフィール", "ko-KR": "프로필", "nl-BE": "PROFIEL",
        "pl-PL": "PROFIL", "pt-BR": "PERFIL", "pt-PT": "PERFIL",
        "ru-RU": "ПРОФИЛЬ", "sv-SE": "PROFIL", "zh-CN": "个人资料",
        "zh-HK": "個人資料",
    },
    "LANGUE": {
        "fr-FR": "LANGUE",
        "en-US": "LANGUAGE",
        "de-DE": "SPRACHE",
        "es-419": "IDIOMA",
        "es-ES": "IDIOMA",
        "it-IT": "LINGUA",
        "ja-JP": "言語",
        "ko-KR": "언어",
        "nl-BE": "TAAL",
        "pl-PL": "JĘZYK",
        "pt-BR": "IDIOMA",
        "pt-PT": "IDIOMA",
        "ru-RU": "ЯЗЫК",
        "sv-SE": "SPRÅK",
        "zh-CN": "语言",
        "zh-HK": "語言",
    },
}


# Libelles applicatifs adresses par cle stable `@Table/Cle`. Contrairement
# aux libelles `[PH]` des prefabs, ils sont emis pour toutes les langues,
# y compris le francais : le client peut ainsi rejouer un changement de
# langue sans dependre du texte affiche.
KEYED_LABELS: dict[str, tuple[tuple[str, str, tuple], ...]] = {
    "@OptionsMenu/Options": (("OptionsMenu", "Options", ()),),
    "@OptionsMenu/General": (("OptionsMenu", "General", ()),),
    "@OptionsMenu/Gameplay": (("OptionsMenu", "Gameplay", ()),),
    "@OptionsMenu/Graphics": (("OptionsMenu", "Graphics", ()),),
    "@OptionsMenu/Sound": (("OptionsMenu", "Sound", ()),),
    "@OptionsMenu/Hotkeys": (("OptionsMenu", "Hotkeys", ()),),
    "@OptionsMenu/Reset to Defaults": (("OptionsMenu", "Reset to Defaults", ()),),
    "@OptionsMenu/Region": (("OptionsMenu", "Region", ()),),
    "@OptionsMenu/Training": (("OptionsMenu", "Training", ()),),
    "@OptionsMenu/Cinematic": (("OptionsMenu", "Cinematic", ()),),
    "@OptionsMenu/WatchCinematic": (("OptionsMenu", "WatchCinematic", ()),),
    "@PlayMain/Play": (("PlayMain", "Play", ()),),
    "@PlayMain/1v1Location": (("PlayMain", "1v1Location", ()),),
    "@PlayMain/Leaderboards": (("PlayMain", "Leaderboards", ()),),
    "@PlayMain/NextReward": (("PlayMain", "NextReward", ()),),
    "@PlayMain/FTUETitle": (("PlayMain", "FTUETitle", ()),),
    "@PlayMain/SeasonNumber:1": (("PlayMain", "SeasonNumber", (1,)),),
    "@Battlepass/LevelValue:4": (("Battlepass", "LevelValue", (4,)),),
    "@Battlepass/Battlepass": (("Battlepass", "Battlepass", ()),),
    "@Battlepass/Battlepass_CBT2_Desc": (("Battlepass", "Battlepass_CBT2_Desc", ()),),
    "@Battlepass/SeasonEndLevelsLabel": (("Battlepass", "SeasonEndLevelsLabel", ()),),
    "@Shop/Shop": (("Shop", "Shop", ()),),
    "@Shop/Collection": (("Shop", "Collection", ()),),
    "@Shop/SeasonEnds:42": (("Shop", "SeasonEnds", (42,)),),
    "@Shop/SeasonItems:1:99": (("Shop", "SeasonItems", (1, 99)),),
    "@Cosmetics/Cosmetics": (("Cosmetics", "Cosmetics", ()),),
    "@Cosmetics/FilterAll": (("Cosmetics", "FilterAll", ()),),
    "@Cosmetics/Avatar": (("Cosmetics", "Avatar", ()),),
    "@Cosmetics/Worker Skin": (("Cosmetics", "Worker Skin", ()),),
    "@Cosmetics/Core Skin": (("Cosmetics", "Core Skin", ()),),
    "@Cosmetics/Expansion Skin": (("Cosmetics", "Expansion Skin", ()),),
    "@Cosmetics/Army Paint": (("Cosmetics", "Army Paint", ()),),
    "@Cosmetics/Fatality": (("Cosmetics", "Fatality", ()),),
    "@Cosmetics/Banner": (("Cosmetics", "Banner", ()),),
    "@Cosmetics/Stickers": (("Cosmetics", "Stickers", ()),),
    "@Cosmetics/Emotes": (("Cosmetics", "Emotes", ()),),
    "@CosmeticItems/Portrait_001": (("CosmeticItems", "Portrait_001", ()),),
    "@CosmeticItems/Portrait_003": (("CosmeticItems", "Portrait_003", ()),),
    "@CosmeticItems/Portrait_005": (("CosmeticItems", "Portrait_005", ()),),
    "@CosmeticItems/Portrait_006": (("CosmeticItems", "Portrait_006", ()),),
    "@CosmeticItems/Portrait_007": (("CosmeticItems", "Portrait_007", ()),),
    "@CosmeticItems/Portrait_013": (("CosmeticItems", "Portrait_013", ()),),
    "@EditDeck/Loadout": (("EditDeck", "Loadout", ()),),
    "@EditDeck/Equip": (("EditDeck", "Equip", ()),),
    "@EditDeck/Equipped": (("EditDeck", "Equipped", ()),),
    "@Shop/CollectionAllUnits": (("Shop", "CollectionAllUnits", ()),),
    "@DeckSlots/Core": (("DeckSlots", "Core", ()),),
    "@DeckSlots/Foundry": (("DeckSlots", "Foundry", ()),),
    "@DeckSlots/Starforge": (("DeckSlots", "Starforge", ()),),
    "@DeckSlots/AdvancedFoundry": (("DeckSlots", "AdvancedFoundry", ()),),
    "@DeckSlots/AdvancedStarforge": (("DeckSlots", "AdvancedStarforge", ()),),
    "@FriendsList/FriendsList": (("FriendsList", "FriendsList", ()),),
    "@FriendsList/StatusOnline": (("FriendsList", "StatusOnline", ()),),
    "@FriendsList/StatusInMenus": (("FriendsList", "StatusInMenus", ()),),
    "@FriendsList/StatusOffline": (("FriendsList", "StatusOffline", ()),),
    "@FriendsList/StatusAway": (("FriendsList", "StatusAway", ()),),
    "@Quests/QuestsTitle": (("Quests", "QuestsTitle", ()),),
    "@Quests/TotalGamesWon": (("Quests", "TotalGamesWon", ()),),
    "@Quests/TotalGamesPlayed": (("Quests", "TotalGamesPlayed", ()),),
    "@Quests/TotalUnitsBuilt": (("Quests", "TotalUnitsBuilt", ()),),
    "@Quests/TotalUnitsKilled": (("Quests", "TotalUnitsKilled", ()),),
    "@PlayerProfile/Stats": (("PlayerProfile", "Stats", ()),),
    "@PlayerProfile/TotalWins": (("PlayerProfile", "TotalWins", ()),),
    "@PlayerProfile/HighestRank": (("PlayerProfile", "HighestRank", ()),),
    "@PlayerProfile/TotalSeasonLevels": (("PlayerProfile", "TotalSeasonLevels", ()),),
    "@PlayerProfile/MostPlayedDeck": (("PlayerProfile", "MostPlayedDeck", ()),),
    "@PlayerProfile/Summary": (("PlayerProfile", "Summary", ()),),
    "@PlayerProfile/MatchHistory": (("PlayerProfile", "MatchHistory", ()),),
    "@PlayerProfile/Ranks": (("PlayerProfile", "Ranks", ()),),
    "@GlobalUI/Back": (("GlobalUI", "Back", ()),),
    "@UncappedTV/ViewMatch": (("UncappedTV", "ViewMatch", ()),),
    "@League/Iron": (("League", "Iron", ()),),
    "@League/Gold": (("League", "Gold", ()),),
    "@League/Bronze": (("League", "Bronze", ()),),
    # Chaines composees.
    "@App/ProfileRating": (("PlayMain", "1v1Location", ()), ("League", "Iron", ())),
    "@App/BackButton": (("GlobalUI", "Back", ()),),
}

# Tables entierement reemises sous un prefixe stable : les noms d'unites
# sont adresses dynamiquement (`@Units/<nom>`), pas listes un a un.
PREFIXED_TABLES: dict[str, str] = {
    "Units": "@Units/",
}

# Separateur utilise entre les fragments d'une chaine composee.
KEYED_SEPARATORS: dict[str, str] = {
    "@App/ProfileRating": "  ·  ",
}

# Prefixe literal (non traduit) devant une chaine composee.
KEY_PREFIXES: dict[str, str] = {
    "@App/BackButton": "<  ",
}

# Corrections ponctuelles de traductions retail incompletes.
KEY_OVERRIDES: dict[str, dict[str, str]] = {
    "@GlobalUI/Back": {"ja-JP": "戻る"},
    "@App/BackButton": {"ja-JP": "<  戻る"},
    "@PlayMain/Play": {"ja-JP": "プレイ"},
}


def resolve(data: dict, table: str, key: str, locale: str, args: tuple) -> str | None:
    if not table:
        return ""
    values = data["tables"].get(table, {}).get("keys", {}).get(key)
    if values is None:
        return None
    text = values.get(locale)
    # La table zh-HK exportee est presque vide : le chinois simplifie reste
    # plus lisible qu'un repli anglais pour les joueurs de Hong Kong.
    if not text and locale == "zh-HK":
        text = values.get("zh-CN")
    if not text:
        text = values.get("en-US")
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
    for source, values in APP_LABELS.items():
        text = values.get(locale)
        if text is not None and text != source:
            entries.append({"from": source, "to": text})

    # Libelles adresses par cle : toujours emis, meme si la traduction est
    # identique a la source francaise, pour que le changement de langue
    # puisse rejouer la meme cle.
    for source, parts in KEYED_LABELS.items():
        fragments = []
        for table, key, part_args in parts:
            fragment = resolve(data, table, key, locale, part_args)
            if fragment is None:
                fragments = []
                break
            fragments.append(fragment)
        if not fragments:
            continue
        text = KEYED_SEPARATORS.get(source, " ").join(fragments)
        text = KEY_PREFIXES.get(source, "") + text
        override = KEY_OVERRIDES.get(source, {}).get(locale)
        if override is not None:
            text = override
        entries.append({"from": source, "to": text})

    # Tables reemises en entier sous un prefixe stable (noms d'unites).
    var = set(entry["from"] for entry in entries)
    for table, prefix in PREFIXED_TABLES.items():
        keys = data["tables"].get(table, {}).get("keys", {})
        for key in keys:
            source = prefix + key
            if source in var:
                continue
            text = resolve(data, table, key, locale, ())
            if text is None:
                continue
            entries.append({"from": source, "to": text})
            var.add(source)

    entries.sort(key=lambda e: e["from"])
    return entries


# suffixe de fichier pour chaque locale presente dans les tables exportees.
LOCALE_SUFFIX = {
    "de-DE": "de",
    "en-US": "en",
    "es-419": "es-419",
    "es-ES": "es-ES",
    "fr-FR": "fr",
    "it-IT": "it",
    "ja-JP": "ja",
    "ko-KR": "ko",
    "nl-BE": "nl",
    "pl-PL": "pl",
    "pt-BR": "pt-BR",
    "pt-PT": "pt-PT",
    "ru-RU": "ru",
    "sv-SE": "sv",
    "zh-CN": "zh-CN",
    "zh-HK": "zh-HK",
}


def locales_in(data: dict) -> list[str]:
    found: set[str] = set()
    for table in data["tables"].values():
        for values in table["keys"].values():
            found.update(values.keys())
    return [locale for locale in LOCALE_SUFFIX if locale in found]


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--loc", required=True)
    parser.add_argument("--out-dir", required=True)
    parser.add_argument("--locale", action="append", default=[],
                        help="locale a generer (repetable, defaut: toutes)")
    args = parser.parse_args()

    data = json.loads(Path(args.loc).read_text(encoding="utf-8"))
    out_dir = Path(args.out_dir)
    out_dir.mkdir(parents=True, exist_ok=True)

    mapping = dict(MENU_MAP)
    mapping.update(LITERAL_MAP)

    available = locales_in(data)
    requested = args.locale or available
    unknown = [locale for locale in requested if locale not in available]
    if unknown:
        print(f"  locales absentes des tables : {', '.join(unknown)}")

    for locale in requested:
        suffix = LOCALE_SUFFIX.get(locale)
        if suffix is None:
            print(f"  locale sans suffixe connu : {locale}")
            continue
        entries = build(data, mapping, locale, suffix)
        payload = {"locale": locale, "entries": entries}
        out = out_dir / f"ui_{suffix}.json"
        out.write_text(json.dumps(payload, ensure_ascii=False, indent=1), encoding="utf-8")
        print(f"{out.name} : {len(entries)} entrees ({out.stat().st_size} octets)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
