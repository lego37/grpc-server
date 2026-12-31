#!/usr/bin/env python3
"""Dump des liaisons Bindy des dialogues secondaires (achat, loot box, saisons).

Le script s'appuie sur `_uiprefab_table.json` (id -> classe + adresse) et sur
`unity_bindy_dump.py` (parsing des blocs `_bindings`). Il produit un JSON
unique, prefab par prefab, avec les comptages et les cibles resolues.

Usage :
    python _dump_dialog_bindings.py --assets "<projet>\\Assets"
    python _dump_dialog_bindings.py --assets ... --ids 31,33,35 --out essai.json

Sans `--ids`, la liste couvre les dialogues d'achat, de loot box, de saison,
de recompense et les dialogues communs.
"""

from __future__ import annotations

import argparse
import json
from pathlib import Path

import unity_bindy_dump as ubd

DEFAULT_IDS = [
    31, 33, 35, 36, 37, 38, 39, 41, 43, 44, 45, 70, 71, 74, 75, 88, 89,
    105, 107, 109, 143, 145,
]


def dump_one(assets: Path, entry_id: str, entry: dict) -> dict:
    addr = entry.get("addr") or ""
    name = Path(addr).name
    path = assets / name
    if not path.is_file():
        matches = list(assets.rglob(name))
        path = matches[0] if matches else path
    row = {
        "id": entry_id,
        "class": entry.get("type"),
        "guid": entry.get("guid"),
        "addr": addr,
        "found": path.is_file(),
        "bytes": 0,
        "components": 0,
        "bindings": 0,
        "targets": 0,
        "rows": [],
    }
    if not path.is_file():
        return row

    objs, gos, comps = ubd.build(path)
    rows = []
    for oid, obj in objs.items():
        if obj["class"] != 114:
            continue
        bindings = ubd.parse_bindings(obj["body"])
        if not bindings:
            continue
        comp = comps.get(oid, {})
        binding_rows = []
        for binding in bindings:
            targets = []
            for target in binding["targets"]:
                tc = comps.get(target["target"], {})
                targets.append({
                    "component": target["target"],
                    "go": tc.get("go_name") or gos.get(target["target"], "?"),
                    "class": tc.get("class"),
                    "script": tc.get("script"),
                    "variable": target["variable"],
                    "transformer": target["transformer"],
                })
            binding_rows.append({
                "source_variable": binding["source_variable"],
                "source_transformer": binding["source_transformer"],
                "targets": targets,
            })
        rows.append({
            "component": oid,
            "go": comp.get("go_name", "?"),
            "script": comp.get("script"),
            "bindings": binding_rows,
        })

    row["bytes"] = path.stat().st_size
    row["components"] = len(rows)
    row["bindings"] = sum(len(r["bindings"]) for r in rows)
    row["targets"] = sum(len(b["targets"]) for r in rows for b in r["bindings"])
    row["rows"] = rows
    return row


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", required=True)
    parser.add_argument("--table", default="_uiprefab_table.json")
    parser.add_argument("--ids", default="")
    parser.add_argument("--out", default="_bind_dialogs_full.json")
    args = parser.parse_args()

    assets = Path(args.assets)
    table = json.loads(Path(args.table).read_text(encoding="utf-8"))
    ids = [value.strip() for value in args.ids.split(",") if value.strip()]
    if ids:
        unknown = [value for value in ids if value not in table]
        if unknown:
            print(f"ids inconnus : {', '.join(unknown)}")
            return 2
        ids = ids
    else:
        ids = [str(value) for value in DEFAULT_IDS]

    dump = []
    print(f"{'id':>4} {'class':44} {'comp':>4} {'bind':>5} {'tgt':>5} {'octets':>9}")
    for entry_id in ids:
        row = dump_one(assets, entry_id, table[entry_id])
        dump.append(row)
        print(f"{entry_id:>4} {str(row['class']):44} {row['components']:>4} "
              f"{row['bindings']:>5} {row['targets']:>5} {row['bytes']:>9}")

    totals = {
        "prefabs": len(dump),
        "found": sum(1 for row in dump if row["found"]),
        "components": sum(row["components"] for row in dump),
        "bindings": sum(row["bindings"] for row in dump),
        "targets": sum(row["targets"] for row in dump),
    }
    print()
    print("total : " + ", ".join(f"{key}={value}" for key, value in totals.items()))

    out = Path(args.out)
    payload = {"totals": totals, "prefabs": dump}
    out.write_text(json.dumps(payload, ensure_ascii=False, indent=1),
                   encoding="utf-8")
    print(f"ecrit : {out} ({out.stat().st_size} octets)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
