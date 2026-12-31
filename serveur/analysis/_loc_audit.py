#!/usr/bin/env python3
"""Audite les tables de localisation exportees sans les charger dans Unity.

Le script ne remplace pas `loc_export.py` : il verifie la coherence des
fichiers `Shared Data` et des locales avant l'export. Il signale :

  - les collections dont le dossier ne porte pas le nom de la table ;
  - les `m_Id` et `m_Key` dupliques ;
  - les entrees de locale dont l'`m_Id` n'existe pas dans le `Shared Data` ;
  - les cles sans traduction et les traductions vides.

Usage :
    python _loc_audit.py --assets "<projet>\\Assets"
    python _loc_audit.py --assets ... --table EditDeck --table Shop
    python _loc_audit.py --assets ... --json _loc_audit.json
"""

from __future__ import annotations

import argparse
import json
import re
from collections import Counter
from pathlib import Path

from loc_export import parse_locale, parse_shared


LOCALE_SUFFIX_RE = re.compile(r"^(.+)_([a-z]{2}-[A-Za-z0-9]{2,3}(?:-[A-Z]{2})?)\.asset$")


def audit_table(shared: Path) -> dict:
    name, entries = parse_shared(shared)
    text = shared.read_text(encoding="utf-8-sig", errors="replace")
    raw_ids = [int(value) for value in
               re.findall(r"^  - m_Id:\s*(\d+)\s*$", text, re.MULTILINE)]
    prefix = shared.stem[: -len(" Shared Data")]
    locale_files = []
    for path in sorted(shared.parent.glob("*.asset")):
        if path == shared or not path.stem.startswith(prefix + "_"):
            continue
        match = LOCALE_SUFFIX_RE.match(path.name)
        if match:
            locale_files.append(path)

    keys = list(entries.values())
    duplicate_keys = sorted(key for key, count in Counter(keys).items() if count > 1)
    duplicate_ids = sorted(entry_id for entry_id, count in Counter(raw_ids).items()
                           if count > 1)

    locale_rows = []
    orphan_total = 0
    empty_total = 0
    missing_total = 0
    for path in locale_files:
        locale, data = parse_locale(path)
        orphans = sorted(set(data) - set(entries))
        missing = sorted(set(entries) - set(data))
        empty = sorted(entry_id for entry_id, text in data.items() if text == "")
        orphan_total += len(orphans)
        empty_total += len(empty)
        missing_total += len(missing)
        locale_rows.append({
            "locale": locale,
            "entries": len(data),
            "orphans": len(orphans),
            "missing": len(missing),
            "empty": len(empty),
            "orphan_examples": orphans[:3],
        })

    return {
        "table": name,
        "folder": shared.parent.name,
        "shared": shared.name,
        "ids": len(entries),
        "raw_ids": len(raw_ids),
        "keys": len(set(keys)),
        "duplicate_keys": duplicate_keys,
        "duplicate_ids": duplicate_ids,
        "locales": len(locale_files),
        "locale_entries": sum(row["entries"] for row in locale_rows),
        "orphan_entries": orphan_total,
        "missing_entries": missing_total,
        "empty_entries": empty_total,
        "locale_rows": locale_rows,
    }


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", required=True)
    parser.add_argument("--table", action="append", default=[],
                        help="collection a auditer (repetable, insensible a la casse)")
    parser.add_argument("--json", default="",
                        help="ecrit le rapport complet dans ce fichier")
    args = parser.parse_args()

    root = Path(args.assets) / "RGame" / "Localization"
    if not root.is_dir():
        print(f"dossier introuvable : {root}")
        return 2

    shared_files = sorted(root.rglob("* Shared Data.asset"))
    audits = [audit_table(path) for path in shared_files]

    if args.table:
        wanted = {name.lower() for name in args.table}
        selected = [row for row in audits if row["table"].lower() in wanted]
        unknown = sorted(name for name in args.table
                         if name.lower() not in {row["table"].lower() for row in audits})
        if unknown:
            print(f"collections inconnues : {', '.join(unknown)}")
            print(f"disponibles : {', '.join(sorted(row['table'] for row in audits))}")
            return 2
        audits = selected

    print(f"{'table':28} {'ids':>4} {'raw':>4} {'keys':>4} {'loc':>4} "
          f"{'entries':>7} {'orph':>4} {'miss':>4} {'empty':>5}  dossier")
    for row in sorted(audits, key=lambda item: item["table"]):
        print(f"{row['table']:28} {row['ids']:>4} {row['raw_ids']:>4} "
              f"{row['keys']:>4} {row['locales']:>4} {row['locale_entries']:>7} "
              f"{row['orphan_entries']:>4} {row['missing_entries']:>4} "
              f"{row['empty_entries']:>5}  {row['folder']}")

    print()
    for row in sorted(audits, key=lambda item: item["table"]):
        if row["duplicate_keys"] or row["duplicate_ids"]:
            print(f"{row['table']} : cles dupliquees={row['duplicate_keys']} "
                  f"ids dupliques={row['duplicate_ids']}")
        if row["orphan_entries"]:
            examples = [example for locale_row in row["locale_rows"]
                        for example in locale_row["orphan_examples"]]
            print(f"{row['table']} : {row['orphan_entries']} entrees orphelines "
                  f"(ex. {examples[:5]})")

    totals = {
        "tables": len(audits),
        "ids": sum(row["ids"] for row in audits),
        "raw_ids": sum(row["raw_ids"] for row in audits),
        "keys": sum(row["keys"] for row in audits),
        "locale_entries": sum(row["locale_entries"] for row in audits),
        "orphan_entries": sum(row["orphan_entries"] for row in audits),
        "missing_entries": sum(row["missing_entries"] for row in audits),
        "empty_entries": sum(row["empty_entries"] for row in audits),
    }
    print()
    print("total : " + ", ".join(f"{key}={value}" for key, value in totals.items()))

    if args.json:
        out = Path(args.json)
        out.parent.mkdir(parents=True, exist_ok=True)
        payload = {"totals": totals, "tables": audits}
        out.write_text(json.dumps(payload, ensure_ascii=False, indent=1),
                       encoding="utf-8")
        print(f"ecrit : {out} ({out.stat().st_size} octets)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
