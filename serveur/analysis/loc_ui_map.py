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


# Libelles du navigateur de replays, crees par l'application et adresses par
# cle stable `@App/Replay...`. Ils ne viennent pas des tables retail (le jeu
# n'expose pas d'ecran de selection de replay) ; les 16 traductions sont donc
# ecrites ici. Les cles sont emises pour toutes les langues, y compris le
# francais, afin que le changement de langue soit rejouable.
REPLAY_LABELS: dict[str, dict[str, str]] = {
    "@App/ReplayBrowserTitle": {
        "fr-FR": "REDIFFUSIONS", "en-US": "REPLAYS", "de-DE": "WIEDERHOLUNGEN",
        "es-419": "REPETICIONES", "es-ES": "REPETICIONES", "it-IT": "REPLAY",
        "ja-JP": "リプレイ", "ko-KR": "리플레이", "nl-BE": "HERHALINGEN",
        "pl-PL": "POWTÓRKI", "pt-BR": "REPLAYS", "pt-PT": "REPLAYS",
        "ru-RU": "ПОВТОРЫ", "sv-SE": "REPLAYER", "zh-CN": "回放",
        "zh-HK": "重播",
    },
    "@App/ReplayBrowserSubtitle": {
        "fr-FR": "Revivez vos parties enregistrées",
        "en-US": "Watch your recorded matches",
        "de-DE": "Sieh dir deine aufgezeichneten Partien an",
        "es-419": "Revive tus partidas grabadas",
        "es-ES": "Revive tus partidas grabadas",
        "it-IT": "Rivedi le tue partite registrate",
        "ja-JP": "録画した試合を再生",
        "ko-KR": "녹화된 경기를 다시 보세요",
        "nl-BE": "Bekijk je opgenomen partijen",
        "pl-PL": "Obejrzyj zapisane mecze",
        "pt-BR": "Reviva suas partidas gravadas",
        "pt-PT": "Reveja as suas partidas gravadas",
        "ru-RU": "Смотрите записанные матчи",
        "sv-SE": "Se dina inspelade matcher",
        "zh-CN": "重温你录制的对局",
        "zh-HK": "重溫你錄製的對局",
    },
    "@App/ReplayListTitle": {
        "fr-FR": "PARTIES ENREGISTRÉES", "en-US": "RECORDED MATCHES",
        "de-DE": "AUFGEZEICHNETE PARTIEN", "es-419": "PARTIDAS GRABADAS",
        "es-ES": "PARTIDAS GRABADAS", "it-IT": "PARTITE REGISTRATE",
        "ja-JP": "録画した試合", "ko-KR": "녹화된 경기",
        "nl-BE": "OPGENOMEN PARTIJEN", "pl-PL": "ZAPISANE MECZE",
        "pt-BR": "PARTIDAS GRAVADAS", "pt-PT": "PARTIDAS GRAVADAS",
        "ru-RU": "ЗАПИСАННЫЕ МАТЧИ", "sv-SE": "INSPELADE MATCHER",
        "zh-CN": "已录制对局", "zh-HK": "已錄製對局",
    },
    "@App/ReplayListCount": {
        "fr-FR": "{0} rediffusions", "en-US": "{0} replays",
        "de-DE": "{0} Wiederholungen", "es-419": "{0} repeticiones",
        "es-ES": "{0} repeticiones", "it-IT": "{0} replay",
        "ja-JP": "リプレイ {0} 件", "ko-KR": "리플레이 {0}개",
        "nl-BE": "{0} herhalingen", "pl-PL": "Powtórki: {0}",
        "pt-BR": "{0} replays", "pt-PT": "{0} replays",
        "ru-RU": "Повторы: {0}", "sv-SE": "{0} replays",
        "zh-CN": "{0} 个回放", "zh-HK": "{0} 個重播",
    },
    "@App/ReplaySelectHint": {
        "fr-FR": "Sélectionnez une rediffusion pour l'aperçu",
        "en-US": "Select a replay to preview it",
        "de-DE": "Wähle eine Wiederholung für die Vorschau",
        "es-419": "Selecciona una repetición para verla",
        "es-ES": "Selecciona una repetición para verla",
        "it-IT": "Seleziona un replay per l'anteprima",
        "ja-JP": "リプレイを選択してプレビュー",
        "ko-KR": "리플레이를 선택하여 미리 보기",
        "nl-BE": "Selecteer een herhaling voor een voorbeeld",
        "pl-PL": "Wybierz powtórkę, aby zobaczyć podgląd",
        "pt-BR": "Selecione um replay para visualizar",
        "pt-PT": "Selecione um replay para pré-visualizar",
        "ru-RU": "Выберите повтор для предпросмотра",
        "sv-SE": "Välj en replay för förhandsvisning",
        "zh-CN": "选择一个回放进行预览",
        "zh-HK": "選擇一個重播進行預覽",
    },
    "@App/ReplayPreviewTitle": {
        "fr-FR": "APERÇU DE LA PARTIE", "en-US": "MATCH PREVIEW",
        "de-DE": "PARTIEVORSCHAU", "es-419": "VISTA PREVIA DE LA PARTIDA",
        "es-ES": "VISTA PREVIA DE LA PARTIDA", "it-IT": "ANTEPRIMA PARTITA",
        "ja-JP": "試合プレビュー", "ko-KR": "경기 미리 보기",
        "nl-BE": "PARTIJVOORBEELD", "pl-PL": "PODGLĄD MECZU",
        "pt-BR": "PRÉVIA DA PARTIDA", "pt-PT": "PRÉ-VISUALIZAÇÃO DA PARTIDA",
        "ru-RU": "ПРЕДПРОСМОТР МАТЧА", "sv-SE": "MATCHFÖRHANDSVISNING",
        "zh-CN": "对局预览", "zh-HK": "對局預覽",
    },
    "@App/ReplayRecorded": {
        "fr-FR": "PARTIE ENREGISTRÉE", "en-US": "RECORDED MATCH",
        "de-DE": "AUFGEZEICHNETE PARTIE", "es-419": "PARTIDA GRABADA",
        "es-ES": "PARTIDA GRABADA", "it-IT": "PARTITA REGISTRATA",
        "ja-JP": "録画した試合", "ko-KR": "녹화된 경기",
        "nl-BE": "OPGENOMEN PARTIJ", "pl-PL": "ZAPISANY MECZ",
        "pt-BR": "PARTIDA GRAVADA", "pt-PT": "PARTIDA GRAVADA",
        "ru-RU": "ЗАПИСАННЫЙ МАТЧ", "sv-SE": "INSPELAD MATCH",
        "zh-CN": "已录制对局", "zh-HK": "已錄製對局",
    },
    "@App/ReplayPlayerTitle": {
        "fr-FR": "REPLAY  —  {0} vs {1}", "en-US": "REPLAY  —  {0} vs {1}",
        "de-DE": "REPLAY  —  {0} vs {1}", "es-419": "REPLAY  —  {0} vs {1}",
        "es-ES": "REPLAY  —  {0} vs {1}", "it-IT": "REPLAY  —  {0} vs {1}",
        "ja-JP": "REPLAY  —  {0} vs {1}", "ko-KR": "REPLAY  —  {0} vs {1}",
        "nl-BE": "REPLAY  —  {0} vs {1}", "pl-PL": "REPLAY  —  {0} vs {1}",
        "pt-BR": "REPLAY  —  {0} vs {1}", "pt-PT": "REPLAY  —  {0} vs {1}",
        "ru-RU": "REPLAY  —  {0} vs {1}", "sv-SE": "REPLAY  —  {0} vs {1}",
        "zh-CN": "REPLAY  —  {0} vs {1}", "zh-HK": "REPLAY  —  {0} vs {1}",
    },
    "@App/ReplayPlayerTitleSolo": {
        "fr-FR": "REPLAY", "en-US": "REPLAY", "de-DE": "REPLAY",
        "es-419": "REPLAY", "es-ES": "REPLAY", "it-IT": "REPLAY",
        "ja-JP": "REPLAY", "ko-KR": "REPLAY", "nl-BE": "REPLAY",
        "pl-PL": "REPLAY", "pt-BR": "REPLAY", "pt-PT": "REPLAY",
        "ru-RU": "REPLAY", "sv-SE": "REPLAY", "zh-CN": "REPLAY",
        "zh-HK": "REPLAY",
    },
    "@App/ReplayPlayerSubtitle": {
        "fr-FR": "{0}  ·  {1}  ·  {2} HZ", "en-US": "{0}  ·  {1}  ·  {2} HZ",
        "de-DE": "{0}  ·  {1}  ·  {2} HZ", "es-419": "{0}  ·  {1}  ·  {2} HZ",
        "es-ES": "{0}  ·  {1}  ·  {2} HZ", "it-IT": "{0}  ·  {1}  ·  {2} HZ",
        "ja-JP": "{0}  ·  {1}  ·  {2} HZ", "ko-KR": "{0}  ·  {1}  ·  {2} HZ",
        "nl-BE": "{0}  ·  {1}  ·  {2} HZ", "pl-PL": "{0}  ·  {1}  ·  {2} HZ",
        "pt-BR": "{0}  ·  {1}  ·  {2} HZ", "pt-PT": "{0}  ·  {1}  ·  {2} HZ",
        "ru-RU": "{0}  ·  {1}  ·  {2} HZ", "sv-SE": "{0}  ·  {1}  ·  {2} HZ",
        "zh-CN": "{0}  ·  {1}  ·  {2} HZ", "zh-HK": "{0}  ·  {1}  ·  {2} HZ",
    },
    "@App/ReplayUnknownMap": {
        "fr-FR": "CARTE INCONNUE", "en-US": "UNKNOWN MAP",
        "de-DE": "UNBEKANNTE KARTE", "es-419": "MAPA DESCONOCIDO",
        "es-ES": "MAPA DESCONOCIDO", "it-IT": "MAPPA SCONOSCIUTA",
        "ja-JP": "不明なマップ", "ko-KR": "알 수 없는 지도",
        "nl-BE": "ONBEKENDE KAART", "pl-PL": "NIEZNANA MAPA",
        "pt-BR": "MAPA DESCONHECIDO", "pt-PT": "MAPA DESCONHECIDO",
        "ru-RU": "НЕИЗВЕСТНАЯ КАРТА", "sv-SE": "OKÄND KARTA",
        "zh-CN": "未知地图", "zh-HK": "未知地圖",
    },
    "@App/ReplayPlay": {
        "fr-FR": "LECTURE", "en-US": "PLAY", "de-DE": "WIEDERGABE",
        "es-419": "REPRODUCIR", "es-ES": "REPRODUCIR", "it-IT": "RIPRODUCI",
        "ja-JP": "再生", "ko-KR": "재생", "nl-BE": "AFSPELEN",
        "pl-PL": "ODTWÓRZ", "pt-BR": "REPRODUZIR", "pt-PT": "REPRODUZIR",
        "ru-RU": "ВОСПРОИЗВЕСТИ", "sv-SE": "SPELA UPP",
        "zh-CN": "播放", "zh-HK": "播放",
    },
    "@App/ReplayPause": {
        "fr-FR": "PAUSE", "en-US": "PAUSE", "de-DE": "PAUSE",
        "es-419": "PAUSA", "es-ES": "PAUSA", "it-IT": "PAUSA",
        "ja-JP": "一時停止", "ko-KR": "일시 정지", "nl-BE": "PAUZE",
        "pl-PL": "PAUZA", "pt-BR": "PAUSAR", "pt-PT": "PAUSA",
        "ru-RU": "ПАУЗА", "sv-SE": "PAUS",
        "zh-CN": "暂停", "zh-HK": "暫停",
    },
    "@App/ReplayRestart": {
        "fr-FR": "RECOMMENCER", "en-US": "RESTART", "de-DE": "NEUSTART",
        "es-419": "REINICIAR", "es-ES": "REINICIAR", "it-IT": "RIAVVIA",
        "ja-JP": "最初から", "ko-KR": "다시 시작", "nl-BE": "OPNIEUW",
        "pl-PL": "RESTART", "pt-BR": "REINICIAR", "pt-PT": "REINICIAR",
        "ru-RU": "ЗАНОВО", "sv-SE": "BÖRJA OM",
        "zh-CN": "重新开始", "zh-HK": "重新開始",
    },
    "@App/ReplaySpeed": {
        "fr-FR": "VITESSE", "en-US": "SPEED", "de-DE": "GESCHWINDIGKEIT",
        "es-419": "VELOCIDAD", "es-ES": "VELOCIDAD", "it-IT": "VELOCITÀ",
        "ja-JP": "速度", "ko-KR": "속도", "nl-BE": "SNELHEID",
        "pl-PL": "PRĘDKOŚĆ", "pt-BR": "VELOCIDADE", "pt-PT": "VELOCIDADE",
        "ru-RU": "СКОРОСТЬ", "sv-SE": "HASTIGHET",
        "zh-CN": "速度", "zh-HK": "速度",
    },
    "@App/ReplayStats": {
        "fr-FR": "STATISTIQUES", "en-US": "STATISTICS", "de-DE": "STATISTIK",
        "es-419": "ESTADÍSTICAS", "es-ES": "ESTADÍSTICAS",
        "it-IT": "STATISTICHE", "ja-JP": "統計", "ko-KR": "통계",
        "nl-BE": "STATISTIEKEN", "pl-PL": "STATYSTYKI",
        "pt-BR": "ESTATÍSTICAS", "pt-PT": "ESTATÍSTICAS",
        "ru-RU": "СТАТИСТИКА", "sv-SE": "STATISTIK",
        "zh-CN": "统计", "zh-HK": "統計",
    },
    "@App/ReplayPlayersTitle": {
        "fr-FR": "JOUEURS ET DECKS", "en-US": "PLAYERS AND DECKS",
        "de-DE": "SPIELER UND DECKS", "es-419": "JUGADORES Y MAZOS",
        "es-ES": "JUGADORES Y MAZOS", "it-IT": "GIOCATORI E MAZZI",
        "ja-JP": "プレイヤーとデッキ", "ko-KR": "플레이어 및 덱",
        "nl-BE": "SPELERS EN DECKS", "pl-PL": "GRACZE I TALIE",
        "pt-BR": "JOGADORES E DECKS", "pt-PT": "JOGADORES E DECKS",
        "ru-RU": "ИГРОКИ И КОЛОДЫ", "sv-SE": "SPELARE OCH DECKAR",
        "zh-CN": "玩家与卡组", "zh-HK": "玩家與牌組",
    },
    "@App/ReplaySolo": {
        "fr-FR": "VOIR EN SOLO", "en-US": "WATCH SOLO",
        "de-DE": "ALLEIN ANSEHEN", "es-419": "VER EN SOLITARIO",
        "es-ES": "VER EN SOLITARIO", "it-IT": "GUARDA IN SOLO",
        "ja-JP": "ソロで視聴", "ko-KR": "혼자 보기",
        "nl-BE": "SOLO BEKIJKEN", "pl-PL": "OGLĄDAJ SAM",
        "pt-BR": "ASSISTIR SOZINHO", "pt-PT": "VER A SOLO",
        "ru-RU": "СМОТРЕТЬ В ОДИНОЧКУ", "sv-SE": "TITTA SJÄLV",
        "zh-CN": "单人观看", "zh-HK": "單人觀看",
    },
    "@App/ReplayWithOthers": {
        "fr-FR": "VOIR AVEC D'AUTRES", "en-US": "WATCH WITH OTHERS",
        "de-DE": "MIT ANDEREN ANSEHEN", "es-419": "VER CON OTROS",
        "es-ES": "VER CON OTROS", "it-IT": "GUARDA CON ALTRI",
        "ja-JP": "他のプレイヤーと視聴", "ko-KR": "다른 사람과 보기",
        "nl-BE": "MET ANDEREN BEKIJKEN", "pl-PL": "OGLĄDAJ Z INNYMI",
        "pt-BR": "ASSISTIR COM OUTROS", "pt-PT": "VER COM OUTROS",
        "ru-RU": "СМОТРЕТЬ С ДРУГИМИ", "sv-SE": "TITTA MED ANDRA",
        "zh-CN": "与他人一起观看", "zh-HK": "與他人一起觀看",
    },
    "@App/ReplayOffline": {
        "fr-FR": "Indisponible hors ligne", "en-US": "Unavailable offline",
        "de-DE": "Offline nicht verfügbar", "es-419": "No disponible sin conexión",
        "es-ES": "No disponible sin conexión", "it-IT": "Non disponibile offline",
        "ja-JP": "オフラインでは利用できません", "ko-KR": "오프라인에서는 사용할 수 없음",
        "nl-BE": "Niet beschikbaar offline", "pl-PL": "Niedostępne offline",
        "pt-BR": "Indisponível offline", "pt-PT": "Indisponível offline",
        "ru-RU": "Недоступно офлайн", "sv-SE": "Inte tillgängligt offline",
        "zh-CN": "离线时不可用", "zh-HK": "離線時不可用",
    },
    "@App/ReplayMoreOptions": {
        "fr-FR": "PLUS D'OPTIONS", "en-US": "MORE OPTIONS",
        "de-DE": "WEITERE OPTIONEN", "es-419": "MÁS OPCIONES",
        "es-ES": "MÁS OPCIONES", "it-IT": "ALTRE OPZIONI",
        "ja-JP": "その他のオプション", "ko-KR": "추가 옵션",
        "nl-BE": "MEER OPTIES", "pl-PL": "WIĘCEJ OPCJI",
        "pt-BR": "MAIS OPÇÕES", "pt-PT": "MAIS OPÇÕES",
        "ru-RU": "ДРУГИЕ ОПЦИИ", "sv-SE": "FLER ALTERNATIV",
        "zh-CN": "更多选项", "zh-HK": "更多選項",
    },
    "@App/ReplayNoReplays": {
        "fr-FR": "Aucune rediffusion disponible",
        "en-US": "No replay available", "de-DE": "Keine Wiederholung verfügbar",
        "es-419": "No hay repeticiones disponibles",
        "es-ES": "No hay repeticiones disponibles",
        "it-IT": "Nessun replay disponibile",
        "ja-JP": "利用できるリプレイがありません",
        "ko-KR": "사용 가능한 리플레이가 없습니다",
        "nl-BE": "Geen herhaling beschikbaar", "pl-PL": "Brak dostępnych powtórek",
        "pt-BR": "Nenhum replay disponível", "pt-PT": "Nenhum replay disponível",
        "ru-RU": "Нет доступных повторов", "sv-SE": "Ingen replay tillgänglig",
        "zh-CN": "没有可用的回放", "zh-HK": "沒有可用的重播",
    },
    "@App/ReplayTeam": {
        "fr-FR": "ÉQUIPE {0}", "en-US": "TEAM {0}", "de-DE": "TEAM {0}",
        "es-419": "EQUIPO {0}", "es-ES": "EQUIPO {0}", "it-IT": "SQUADRA {0}",
        "ja-JP": "チーム {0}", "ko-KR": "팀 {0}", "nl-BE": "TEAM {0}",
        "pl-PL": "DRUŻYNA {0}", "pt-BR": "EQUIPE {0}", "pt-PT": "EQUIPA {0}",
        "ru-RU": "КОМАНДА {0}", "sv-SE": "LAG {0}",
        "zh-CN": "队伍 {0}", "zh-HK": "隊伍 {0}",
    },
    "@App/ReplayLocalPlayer": {
        "fr-FR": "VOUS", "en-US": "YOU", "de-DE": "DU",
        "es-419": "TÚ", "es-ES": "TÚ", "it-IT": "TU",
        "ja-JP": "あなた", "ko-KR": "나", "nl-BE": "JIJ",
        "pl-PL": "TY", "pt-BR": "VOCÊ", "pt-PT": "VOCÊ",
        "ru-RU": "ВЫ", "sv-SE": "DU",
        "zh-CN": "你", "zh-HK": "你",
    },
    "@App/ReplayDeck": {
        "fr-FR": "DECK", "en-US": "DECK", "de-DE": "DECK",
        "es-419": "MAZO", "es-ES": "MAZO", "it-IT": "MAZZO",
        "ja-JP": "デッキ", "ko-KR": "덱", "nl-BE": "DECK",
        "pl-PL": "TALIA", "pt-BR": "DECK", "pt-PT": "DECK",
        "ru-RU": "КОЛОДА", "sv-SE": "DECK",
        "zh-CN": "卡组", "zh-HK": "牌組",
    },
    "@App/ReplayDuration": {
        "fr-FR": "DURÉE", "en-US": "DURATION", "de-DE": "DAUER",
        "es-419": "DURACIÓN", "es-ES": "DURACIÓN", "it-IT": "DURATA",
        "ja-JP": "再生時間", "ko-KR": "경기 시간", "nl-BE": "DUUR",
        "pl-PL": "CZAS TRWANIA", "pt-BR": "DURAÇÃO", "pt-PT": "DURAÇÃO",
        "ru-RU": "ДЛИТЕЛЬНОСТЬ", "sv-SE": "LÄNGD",
        "zh-CN": "时长", "zh-HK": "時長",
    },
    "@App/ReplayMap": {
        "fr-FR": "CARTE", "en-US": "MAP", "de-DE": "KARTE",
        "es-419": "MAPA", "es-ES": "MAPA", "it-IT": "MAPPA",
        "ja-JP": "マップ", "ko-KR": "지도", "nl-BE": "KAART",
        "pl-PL": "MAPA", "pt-BR": "MAPA", "pt-PT": "MAPA",
        "ru-RU": "КАРТА", "sv-SE": "KARTA",
        "zh-CN": "地图", "zh-HK": "地圖",
    },
    "@App/ReplayDate": {
        "fr-FR": "DATE", "en-US": "DATE", "de-DE": "DATUM",
        "es-419": "FECHA", "es-ES": "FECHA", "it-IT": "DATA",
        "ja-JP": "日付", "ko-KR": "날짜", "nl-BE": "DATUM",
        "pl-PL": "DATA", "pt-BR": "DATA", "pt-PT": "DATA",
        "ru-RU": "ДАТА", "sv-SE": "DATUM",
        "zh-CN": "日期", "zh-HK": "日期",
    },
    "@App/ReplayBuild": {
        "fr-FR": "VERSION", "en-US": "BUILD", "de-DE": "VERSION",
        "es-419": "VERSIÓN", "es-ES": "VERSIÓN", "it-IT": "VERSIONE",
        "ja-JP": "ビルド", "ko-KR": "빌드", "nl-BE": "VERSIE",
        "pl-PL": "WERSJA", "pt-BR": "VERSÃO", "pt-PT": "VERSÃO",
        "ru-RU": "СБОРКА", "sv-SE": "BYGGD",
        "zh-CN": "版本", "zh-HK": "版本",
    },
    "@App/ReplayUnitsDeployed": {
        "fr-FR": "UNITÉS DÉPLOYÉES", "en-US": "UNITS DEPLOYED",
        "de-DE": "EINGESETZTE EINHEITEN", "es-419": "UNIDADES DESPLEGADAS",
        "es-ES": "UNIDADES DESPLEGADAS", "it-IT": "UNITÀ SCHIERATE",
        "ja-JP": "展開ユニット", "ko-KR": "배치한 유닛",
        "nl-BE": "INGEZETTE EENHEDEN", "pl-PL": "ROZMIESZCZONE JEDNOSTKI",
        "pt-BR": "UNIDADES POSICIONADAS", "pt-PT": "UNIDADES COLOCADAS",
        "ru-RU": "РАЗВЁРНУТЫЕ ЮНИТЫ", "sv-SE": "UTPLACERADE ENHETER",
        "zh-CN": "部署单位", "zh-HK": "部署單位",
    },
    "@App/ReplayOrders": {
        "fr-FR": "ORDRES", "en-US": "ORDERS", "de-DE": "BEFEHLE",
        "es-419": "ÓRDENES", "es-ES": "ÓRDENES", "it-IT": "ORDINI",
        "ja-JP": "命令数", "ko-KR": "명령", "nl-BE": "OPDRACHTEN",
        "pl-PL": "ROZKAZY", "pt-BR": "ORDENS", "pt-PT": "ORDENS",
        "ru-RU": "ПРИКАЗЫ", "sv-SE": "ORDER",
        "zh-CN": "指令", "zh-HK": "指令",
    },
    "@App/ReplayApm": {
        "fr-FR": "APM", "en-US": "APM", "de-DE": "APM",
        "es-419": "APM", "es-ES": "APM", "it-IT": "APM",
        "ja-JP": "APM", "ko-KR": "APM", "nl-BE": "APM",
        "pl-PL": "APM", "pt-BR": "APM", "pt-PT": "APM",
        "ru-RU": "APM", "sv-SE": "APM",
        "zh-CN": "APM", "zh-HK": "APM",
    },
    "@App/ReplayNoStats": {
        "fr-FR": "Les statistiques détaillées de l'adversaire ne sont pas enregistrées dans cette rediffusion.",
        "en-US": "Detailed opponent statistics are not recorded in this replay.",
        "de-DE": "Detaillierte Gegnerstatistiken werden in dieser Wiederholung nicht aufgezeichnet.",
        "es-419": "Las estadísticas detalladas del rival no se graban en esta repetición.",
        "es-ES": "Las estadísticas detalladas del rival no se graban en esta repetición.",
        "it-IT": "Le statistiche dettagliate dell'avversario non vengono registrate in questo replay.",
        "ja-JP": "このリプレイには相手の詳細な統計は記録されていません。",
        "ko-KR": "이 리플레이에는 상대의 상세 통계가 기록되지 않습니다.",
        "nl-BE": "Gedetailleerde tegenstanderstatistieken worden niet opgenomen in deze herhaling.",
        "pl-PL": "Szczegółowe statystyki przeciwnika nie są zapisywane w tej powtórce.",
        "pt-BR": "As estatísticas detalhadas do adversário não são gravadas neste replay.",
        "pt-PT": "As estatísticas detalhadas do adversário não são gravadas neste replay.",
        "ru-RU": "Подробная статистика соперника не записывается в этом повторе.",
        "sv-SE": "Detaljerad motståndarstatistik spelas inte in i denna replay.",
        "zh-CN": "此回放未记录对手的详细统计。",
        "zh-HK": "此重播未記錄對手的詳細統計。",
    },
    "@App/ReplayReload": {
        "fr-FR": "RECHARGER LA LISTE", "en-US": "RELOAD LIST",
        "de-DE": "LISTE NEU LADEN", "es-419": "RECARGAR LISTA",
        "es-ES": "RECARGAR LISTA", "it-IT": "RICARICA ELENCO",
        "ja-JP": "リストを再読み込み", "ko-KR": "목록 새로고침",
        "nl-BE": "LIJST HERLADEN", "pl-PL": "ODŚWIEŻ LISTĘ",
        "pt-BR": "RECARREGAR LISTA", "pt-PT": "RECARREGAR LISTA",
        "ru-RU": "ОБНОВИТЬ СПИСОК", "sv-SE": "LADDA OM LISTAN",
        "zh-CN": "重新加载列表", "zh-HK": "重新載入清單",
    },
    "@App/ReplayOpenFolder": {
        "fr-FR": "OUVRIR LE DOSSIER", "en-US": "OPEN REPLAY FOLDER",
        "de-DE": "REPLAY-ORDNER ÖFFNEN", "es-419": "ABRIR CARPETA DE REPETICIONES",
        "es-ES": "ABRIR CARPETA DE REPETICIONES", "it-IT": "APRI CARTELLA REPLAY",
        "ja-JP": "リプレイフォルダーを開く", "ko-KR": "리플레이 폴더 열기",
        "nl-BE": "HERHALINGSMAP OPENEN", "pl-PL": "OTWÓRZ FOLDER POWTÓREK",
        "pt-BR": "ABRIR PASTA DE REPLAYS", "pt-PT": "ABRIR PASTA DE REPLAYS",
        "ru-RU": "ОТКРЫТЬ ПАПКУ ПОВТОРОВ", "sv-SE": "ÖPPNA REPLAYMAPP",
        "zh-CN": "打开回放文件夹", "zh-HK": "開啟重播資料夾",
    },
    "@App/ReplayClose": {
        "fr-FR": "FERMER", "en-US": "CLOSE", "de-DE": "SCHLIESSEN",
        "es-419": "CERRAR", "es-ES": "CERRAR", "it-IT": "CHIUDI",
        "ja-JP": "閉じる", "ko-KR": "닫기", "nl-BE": "SLUITEN",
        "pl-PL": "ZAMKNIJ", "pt-BR": "FECHAR", "pt-PT": "FECHAR",
        "ru-RU": "ЗАКРЫТЬ", "sv-SE": "STÄNG",
        "zh-CN": "关闭", "zh-HK": "關閉",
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
    # Dialogues de confirmation de l'application (`Common_SimpleDialog`).
    "@GlobalUI/Confirm": (("GlobalUI", "Confirm", ()),),
    "@GlobalUI/Cancel": (("GlobalUI", "Cancel", ()),),
    "@GlobalUI/Close": (("GlobalUI", "Close", ()),),
    "@GlobalUI/Save": (("GlobalUI", "Save", ()),),
    "@GlobalUI/Load": (("GlobalUI", "Load", ()),),
    "@GlobalUI/AreYouSure": (("GlobalUI", "AreYouSure", ()),),
    "@GlobalUI/BtnOk": (("GlobalUI", "Btn/Ok", ()),),
    "@GlobalUI/BtnYes": (("GlobalUI", "Btn/Yes", ()),),
    "@GlobalUI/BtnNo": (("GlobalUI", "Btn/No", ()),),
    # Boutons d'ecrans ouverts par un dialogue.
    "@Shop/BtnOpen": (("Shop", "BtnOpen", ()),),
    "@Shop/Claim": (("Shop", "Claim", ()),),
    "@Shop/EncryptedPackage": (("Shop", "EncryptedPackage", ()),),
    "@Shop/Bundles": (("Shop", "Bundles", ()),),
    "@Shop/BestDeal": (("Shop", "BestDeal", ()),),
    "@Shop/BonusHCTitle": (("Shop", "BonusHCTitle", ()),),
    "@Battlepass/PurchaseLevels": (("Battlepass", "PurchaseLevels", ()),),
    "@Battlepass/LevelValue:1": (("Battlepass", "LevelValue", (1,)),),
    "@Battlepass/LevelValue:2": (("Battlepass", "LevelValue", (2,)),),
    "@Battlepass/LevelValue:3": (("Battlepass", "LevelValue", (3,)),),
    "@Battlepass/LevelValue:4": (("Battlepass", "LevelValue", (4,)),),
    "@FriendsList/ViewProfile": (("FriendsList", "ViewProfile", ()),),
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

    # Libelles crees par l'application (navigateur de replays), adresses par
    # cle stable et toujours emis pour toutes les langues.
    for source, values in REPLAY_LABELS.items():
        text = values.get(locale)
        if text is not None:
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
