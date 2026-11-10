# -*- coding: utf-8 -*-
"""Extrait le battle pass reel (Warpath) des assets retail.

Sources (export `ripped_2022_3_40f1` = build `37822`) :

    SeasonOneDefinition.asset                free/paid progression ids, entitlement
    ProgressionTable.asset                   id -> GUID de ProgressionDefinition
    CBT2FreeBattlePassDefinition.asset       paliers gratuits (reward + seuil XP)
    CBT2PaidBattlePassDefinition.asset       paliers payants

Chaque palier porte `_reward._items[0]._id._id` (entitlement) et
`_criteria._criteria[0]._value` (seuil d'XP, stat 2 = TOTAL_XP_EARNED).

Sortie : `_battlepass_real.json` (a cote de ce script).

Usage :
    python -u _battlepass_from_assets.py [--export DOSSIER] [--out FILE]
"""
import json
import os
import re
import sys

DEFAULT_EXPORT = (r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1"
                  r"\ExportedProject\Assets")
HERE = os.path.dirname(os.path.abspath(__file__))
DEFAULT_OUT = os.path.join(HERE, "_battlepass_real.json")


def read(export, name):
    path = os.path.join(export, name)
    with open(path, encoding="utf-8", errors="replace") as f:
        return f.read()


def parse_season(text):
    free = re.search(r"_freeBattlePass:\s*\n\s*_id:\s*(\d+)", text)
    paid = re.search(r"_paidBattlePass:\s*\n\s*_id:\s*(\d+)", text)
    ent = re.search(r"_paidBattlePassEntitlement:\s*\n\s*_id:\s*(-?\d+)", text)
    return (int(free.group(1)) if free else 0,
            int(paid.group(1)) if paid else 0,
            int(ent.group(1)) if ent else 0)


def parse_track(text):
    """Liste des paliers : {id, entitlements, required_progress}."""
    items = []
    blocks = re.split(r"\n  - _id:", text)
    for block in blocks[1:]:
        head = re.match(r"\s*(\d+)", block)
        if not head:
            continue
        iid = int(head.group(1))
        ents = [int(x) for x in re.findall(
            r"-\s*_id:\s*\n\s*_id:\s*(-?\d+)", block)]
        val = re.search(r"_value:\s*(-?\d+)", block)
        items.append({
            "id": iid,
            "entitlements": [e for e in ents if e != 0],
            "required_progress": int(val.group(1)) if val else 0,
        })
    return items


def main():
    export = DEFAULT_EXPORT
    if "--export" in sys.argv:
        export = sys.argv[sys.argv.index("--export") + 1]
    out = DEFAULT_OUT
    if "--out" in sys.argv:
        out = sys.argv[sys.argv.index("--out") + 1]

    free_id, paid_id, ent_id = parse_season(
        read(export, "SeasonOneDefinition.asset"))
    free = parse_track(read(export, "CBT2FreeBattlePassDefinition.asset"))
    paid = parse_track(read(export, "CBT2PaidBattlePassDefinition.asset"))

    doc = {
        "_source": ("%s : SeasonOneDefinition + CBT2{Free,Paid}"
                    "BattlePassDefinition" % export),
        "season_id": 1,
        "free_progression_id": free_id,
        "paid_progression_id": paid_id,
        "paid_entitlement_id": ent_id,
        "free": free,
        "paid": paid,
    }
    with open(out, "w", encoding="utf-8", newline="\n") as f:
        json.dump(doc, f, indent=1, ensure_ascii=False)
        f.write("\n")
    print("wrote %s : free %d palier(s) (id %d), paid %d (id %d), "
          "entitlement %d" % (out, len(free), free_id, len(paid), paid_id,
                              ent_id))
    return 0


if __name__ == "__main__":
    sys.exit(main())