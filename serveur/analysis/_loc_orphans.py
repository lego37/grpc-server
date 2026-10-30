#!/usr/bin/env python3
"""Classe les entrees de localisation orphelines d'une collection.

Une entree est orpheline quand son `m_Id` apparait dans une table de locale
mais pas dans le `Shared Data` de la collection. Les IDs sont generes par
`DistributedUIDGenerator` (12 bits de sequence, 10 bits de machine) : ce ne
sont pas des hachages de cle, donc on ne peut pas retrouver le nom d'origine.

Le script ne corrige rien : il produit un rapport qui distingue

- les valeurs qui existent deja sous une cle courante (`duplicate_current`) ;
- les valeurs qui ne correspondent a aucune cle courante (`stale`) ;
- les groupes de valeurs repetees, pour identifier le contenu retire.

Usage :
    python _loc_orphans.py --assets "<projet>\\Assets" --out _loc_orphans.json
    python _loc_orphans.py --assets ... --table Units
"""

from __future__ import annotations

import argparse
import datetime
import json
import re
from collections import Counter
from pathlib import Path

ID_RE = re.compile(r"^  - m_Id:\s*(\d+)\s*$")
KEY_RE = re.compile(r"^    m_Key:\s*(.*?)\s*$")
LOCALIZED_RE = re.compile(r"^    m_Localized:\s*(.*?)\s*$")
TABLE_RE = re.compile(r"^\s*m_TableCollectionName:\s*(.+?)\s*$", re.MULTILINE)


def unquote(value: str) -> str:
    value = value.strip()
    if len(value) >= 2 and value[0] == "'" and value[-1] == "'":
        return value[1:-1].replace("''", "'")
    if len(value) >= 2 and value[0] == '"' and value[-1] == '"':
        return value[1:-1].replace('\\"', '"').replace("\\n", "\n")
    return value


def parse_shared(path: Path) -> tuple[str, dict[int, str]]:
    text = path.read_text(encoding="utf-8-sig", errors="replace")
    match = TABLE_RE.search(text)
    name = unquote(match.group(1)) if match else path.stem.replace(" Shared Data", "")
    entries: dict[int, str] = {}
    current: int | None = None
    for line in text.splitlines():
        id_match = ID_RE.match(line)
        if id_match:
            current = int(id_match.group(1))
            continue
        key_match = KEY_RE.match(line)
        if key_match and current is not None:
            entries[current] = unquote(key_match.group(1))
    return name, entries


def parse_rows(path: Path) -> list[tuple[int, str]]:
    rows: list[tuple[int, str]] = []
    current: int | None = None
    for line in path.read_text(encoding="utf-8-sig", errors="replace").splitlines():
        id_match = ID_RE.match(line)
        if id_match:
            current = int(id_match.group(1))
            continue
        localized = LOCALIZED_RE.match(line)
        if localized and current is not None:
            rows.append((current, unquote(localized.group(1))))
            current = None
    return rows


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", required=True)
    parser.add_argument("--out", default="")
    parser.add_argument("--table", action="append", default=[],
                        help="collection a analyser (repetable, insensible a la casse)")
    args = parser.parse_args()

    root = Path(args.assets) / "RGame" / "Localization"
    if not root.is_dir():
        print(f"dossier introuvable : {root}")
        return 2

    wanted = {name.lower() for name in args.table}
    report: dict[str, dict] = {}
    total_orphans = total_duplicates = total_stale = 0

    for shared in sorted(root.rglob("* Shared Data.asset")):
        table_name, entries = parse_shared(shared)
        if wanted and table_name.lower() not in wanted:
            continue
        en_us = shared.parent / f"{shared.stem[:-len(' Shared Data')]}_en-US.asset"
        if not en_us.is_file():
            continue
        current_by_value: dict[str, list[str]] = {}
        en_rows = dict(parse_rows(en_us))
        for entry_id, key in entries.items():
            value = en_rows.get(entry_id)
            if value is not None:
                current_by_value.setdefault(value.strip(), []).append(key)
        orphan_rows = [(row_id, value) for row_id, value in parse_rows(en_us)
                       if row_id not in entries]
        duplicates = []
        stale = []
        for row_id, value in orphan_rows:
            matches = current_by_value.get(value.strip(), [])
            row = {"id": row_id, "value": value}
            if matches:
                row["current_keys"] = matches
                duplicates.append(row)
            else:
                stale.append(row)
        groups = Counter(value for _, value in orphan_rows)
        report[table_name] = {
            "shared": shared.name,
            "en_us": en_us.name,
            "keys": len(entries),
            "orphan_total": len(orphan_rows),
            "orphan_distinct_values": len(groups),
            "duplicates_total": len(duplicates),
            "stale_total": len(stale),
            "duplicates": duplicates,
            "stale": stale,
            "value_groups": [{"value": value, "count": count}
                             for value, count in groups.most_common()],
        }
        total_orphans += len(orphan_rows)
        total_duplicates += len(duplicates)
        total_stale += len(stale)
        print(f"{table_name:20s} orphelines={len(orphan_rows):3d} "
              f"doublons={len(duplicates):2d} obsoletes={len(stale):3d}")

    payload = {
        "id_generator": "UnityEngine.Localization.Tables.DistributedUIDGenerator",
        "id_note": "IDs generes (sequence 12 bits, machine 10 bits), non inversibles en cle",
        "tables": report,
        "totals": {
            "tables": len(report),
            "orphans": total_orphans,
            "duplicates": total_duplicates,
            "stale": total_stale,
        },
        "generated": datetime.datetime.now().isoformat(timespec="seconds"),
    }

    print(f"total orphelines={total_orphans} doublons={total_duplicates} "
          f"obsoletes={total_stale}")
    if args.out:
        out = Path(args.out)
        out.parent.mkdir(parents=True, exist_ok=True)
        out.write_text(json.dumps(payload, ensure_ascii=False, indent=1),
                       encoding="utf-8")
        print(f"ecrit : {out} ({out.stat().st_size} octets)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
