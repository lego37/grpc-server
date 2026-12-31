# -*- coding: utf-8 -*-
"""Extrait la piste DailyLoginReward reelle (assets retail).

Source (export `ripped_2022_3_40f1` = build `37822`) :

    DailyLoginRewardTrackTable.asset       id 1
    DailyLoginRewardTrackDefinition.asset  7 jours (reward entitlement)

Chaque item porte `_reward._items[0]._id._id` (entitlement) ; il n'y a pas de
critere (le jour est gere cote serveur, pas dans l'asset).

Sortie : `_dailylogin_real.json`.

Usage :
    python -u _dailylogin_from_assets.py [--export DOSSIER] [--out FILE]
"""
import json
import os
import re
import sys

DEFAULT_EXPORT = (r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1"
                  r"\ExportedProject\Assets")
HERE = os.path.dirname(os.path.abspath(__file__))
DEFAULT_OUT = os.path.join(HERE, "_dailylogin_real.json")


def read(export, name):
    with open(os.path.join(export, name), encoding="utf-8",
              errors="replace") as f:
        return f.read()


def parse_items(text):
    items = []
    for block in re.split(r"\n  - _id:", text)[1:]:
        head = re.match(r"\s*(\d+)", block)
        if not head:
            continue
        ent = re.search(r"-\s*_id:\s*\n\s*_id:\s*(-?\d+)", block)
        items.append({
            "id": int(head.group(1)),
            "entitlement": int(ent.group(1)) if ent else 0,
        })
    return items


def main():
    export = DEFAULT_EXPORT
    if "--export" in sys.argv:
        export = sys.argv[sys.argv.index("--export") + 1]
    out = DEFAULT_OUT
    if "--out" in sys.argv:
        out = sys.argv[sys.argv.index("--out") + 1]

    items = parse_items(read(export, "DailyLoginRewardTrackDefinition.asset"))
    doc = {
        "_source": "%s : DailyLoginRewardTrackDefinition (table id 1)"
                   % export,
        "track_id": 1,
        "items": items,
    }
    with open(out, "w", encoding="utf-8", newline="\n") as f:
        json.dump(doc, f, indent=1, ensure_ascii=False)
        f.write("\n")
    print("wrote %s : %d jour(s)" % (out, len(items)))
    for i in items:
        print("  id=%d ent=%d" % (i["id"], i["entitlement"]))
    return 0


if __name__ == "__main__":
    sys.exit(main())