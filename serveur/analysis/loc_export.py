#!/usr/bin/env python3
"""Exporte les tables de localisation Unity (paquet com.unity.localization) en JSON.

Contexte
--------
Le projet Unity exporte par AssetRipper contient les tables de localisation
sous `Assets/RGame/Localization/<Collection>/` :
  - `<Nom> Shared Data.asset` : m_TableCollectionName + m_Entries (m_Id, m_Key)
  - `<Nom>_<locale>.asset`     : m_LocaleId + m_TableData (m_Id, m_Localized)

Le paquet `com.unity.localization` n'est pas installe dans le projet : les
scripts StringTable sont donc manquants et Unity ne peut pas charger ces
assets. Ce script lit le YAML directement et produit un JSON exploitable a
l'execution par un composant de localisation maison.

Le JSON produit a la forme :
{
  "tables": {
    "Menu": {
      "keys": { "GameTitle": { "en-US": "...", "fr-FR": "..." } },
      "source": "Menu Shared Data"
    }
  },
  "locales": ["en-US", "fr-FR", ...],
  "generated": "..."
}

Usage :
    python loc_export.py --assets "<projet>\\Assets" --out localization.json
    python loc_export.py --assets ... --report      # statistiques seulement
    python loc_export.py --assets ... --list-tables # noms des collections
    python loc_export.py --assets ... --table OptionsMenu --out options.json
"""

from __future__ import annotations

import argparse
import datetime
import json
import re
from pathlib import Path

GUID_RE = re.compile(r"^guid:\s*([0-9a-f]{32})", re.MULTILINE)
TABLE_NAME_RE = re.compile(r"^\s*m_TableCollectionName:\s*(.+?)\s*$", re.MULTILINE)
LOCALE_RE = re.compile(r"^\s*m_Code:\s*([A-Za-z0-9_-]+)\s*$", re.MULTILINE)
ENTRY_ID_RE = re.compile(r"^  - m_Id:\s*(\d+)\s*$")
KEY_RE = re.compile(r"^    m_Key:\s*(.*?)\s*$")
LOCALIZED_RE = re.compile(r"^    m_Localized:\s*(.*?)\s*$")


def unquote(value: str) -> str:
    value = value.strip()
    if len(value) >= 2 and value[0] == "'" and value[-1] == "'":
        return value[1:-1].replace("''", "'")
    if len(value) >= 2 and value[0] == '"' and value[-1] == '"':
        return value[1:-1].replace('\\"', '"').replace("\\n", "\n")
    return value


def parse_shared(path: Path) -> tuple[str, dict[int, str]]:
    text = path.read_text(encoding="utf-8-sig", errors="replace")
    match = TABLE_NAME_RE.search(text)
    name = unquote(match.group(1)) if match else path.stem.replace(" Shared Data", "")
    entries: dict[int, str] = {}
    current: int | None = None
    for line in text.splitlines():
        id_match = ENTRY_ID_RE.match(line)
        if id_match:
            current = int(id_match.group(1))
            continue
        key_match = KEY_RE.match(line)
        if key_match and current is not None:
            entries[current] = unquote(key_match.group(1))
    return name, entries


def parse_locale(path: Path) -> tuple[str, dict[int, str]]:
    text = path.read_text(encoding="utf-8-sig", errors="replace")
    codes = LOCALE_RE.findall(text)
    locale = codes[0] if codes else path.stem.rsplit("_", 1)[-1]
    data: dict[int, str] = {}
    current: int | None = None
    for line in text.splitlines():
        id_match = ENTRY_ID_RE.match(line)
        if id_match:
            current = int(id_match.group(1))
            continue
        localized = LOCALIZED_RE.match(line)
        if localized and current is not None:
            data[current] = unquote(localized.group(1))
    return locale, data


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", required=True)
    parser.add_argument("--out", default="")
    parser.add_argument("--report", action="store_true")
    parser.add_argument("--table", action="append", default=[],
                        help="collection a exporter (repetable, insensible a la casse)")
    parser.add_argument("--list-tables", action="store_true",
                        help="affiche les noms de collections et quitte")
    args = parser.parse_args()

    root = Path(args.assets) / "RGame" / "Localization"
    if not root.is_dir():
        print(f"dossier introuvable : {root}")
        return 2

    tables: dict[str, dict] = {}
    locales: set[str] = set()
    missing: list[str] = []

    for shared in sorted(root.rglob("* Shared Data.asset")):
        name, entries = parse_shared(shared)
        table = {"keys": {}, "source": shared.stem}
        folder = shared.parent
        # Les fichiers de locale sont dans le meme dossier, prefixe du nom de table.
        prefix = shared.stem[: -len(" Shared Data")]
        for locale_file in sorted(folder.glob("*.asset")):
            if locale_file == shared:
                continue
            if not locale_file.stem.startswith(prefix + "_"):
                continue
            locale, data = parse_locale(locale_file)
            locales.add(locale)
            for entry_id, text in data.items():
                key = entries.get(entry_id)
                if key is None:
                    missing.append(f"{prefix}:{entry_id} ({locale})")
                    continue
                table["keys"].setdefault(key, {})[locale] = text
        # Les cles sans aucune traduction restent visibles avec une chaine vide.
        for entry_id, key in entries.items():
            table["keys"].setdefault(key, {})
        tables[name] = table

    if args.list_tables:
        for name in sorted(tables):
            print(name)
        return 0

    if args.table:
        available = {name.lower(): name for name in tables}
        unknown = [name for name in args.table if name.lower() not in available]
        if unknown:
            print(f"collections inconnues : {', '.join(unknown)}")
            print(f"disponibles : {', '.join(sorted(tables))}")
            return 2
        wanted = {available[name.lower()] for name in args.table}
        tables = {name: table for name, table in tables.items() if name in wanted}

    payload = {
        "tables": tables,
        "locales": sorted(locales),
        "generated": datetime.datetime.now().isoformat(timespec="seconds"),
    }

    total_keys = sum(len(t["keys"]) for t in tables.values())
    print(f"tables : {len(tables)}")
    for name, table in sorted(tables.items()):
        filled = sum(1 for v in table["keys"].values() if v)
        print(f"  {name:28s} cles={len(table['keys']):4d} traduites={filled:4d}")
    print(f"total cles : {total_keys}")
    print(f"locales : {', '.join(sorted(locales))}")
    if args.table:
        missing = [item for item in missing
                   if any(item.startswith(name + ":") for name in tables)]
    if missing:
        print(f"entrees sans cle : {len(missing)} (ex. {missing[:5]})")

    if args.out and not args.report:
        out = Path(args.out)
        out.parent.mkdir(parents=True, exist_ok=True)
        out.write_text(json.dumps(payload, ensure_ascii=False, indent=1), encoding="utf-8")
        print(f"ecrit : {out} ({out.stat().st_size} octets)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
