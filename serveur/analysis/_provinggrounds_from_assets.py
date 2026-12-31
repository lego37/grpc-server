# -*- coding: utf-8 -*-
"""Extrait la piste Proving Grounds reelle (assets retail).

Source (export `ripped_2022_3_40f1` = build `37822`) :

    ProgressionTable.asset   id 1 -> GUID 10d3cfb62b2e9f543aeaa62d26d4344d
    ProvingGroundsDefinition.asset  6 paliers (reward + seuil)

Chaque palier porte :
  - `_reward._rewardType` : 0 = ENTITLEMENT, 1 = FEATURE_UNLOCK
  - entitlement : `_reward._items[0]._id._id`
  - feature     : `_reward._features[0]._feature`
  - critere     : `_criteria._criteria[0]._stat._statType` + `._value`

Sortie : `_provinggrounds_real.json` (a cote de ce script).

Usage :
    python -u _provinggrounds_from_assets.py [--export DOSSIER] [--out FILE]
"""
import json
import os
import re
import sys

DEFAULT_EXPORT = (r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1"
                  r"\ExportedProject\Assets")
HERE = os.path.dirname(os.path.abspath(__file__))
DEFAULT_OUT = os.path.join(HERE, "_provinggrounds_real.json")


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
        iid = int(head.group(1))
        reward_type = re.search(r"_rewardType:\s*(-?\d+)", block)
        ent = re.search(r"-\s*_id:\s*\n\s*_id:\s*(-?\d+)", block)
        feature = re.search(r"_feature:\s*(-?\d+)", block)
        stat = re.search(r"_statType:\s*(-?\d+)", block)
        value = re.search(r"_value:\s*(-?\d+)", block)
        items.append({
            "id": iid,
            "reward_type": int(reward_type.group(1)) if reward_type else 0,
            "entitlement": int(ent.group(1)) if ent else 0,
            "feature": int(feature.group(1)) if feature else 0,
            "stat_type": int(stat.group(1)) if stat else 0,
            "required_progress": int(value.group(1)) if value else 0,
        })
    return items


def main():
    export = DEFAULT_EXPORT
    if "--export" in sys.argv:
        export = sys.argv[sys.argv.index("--export") + 1]
    out = DEFAULT_OUT
    if "--out" in sys.argv:
        out = sys.argv[sys.argv.index("--out") + 1]

    text = read(export, "ProvingGroundsDefinition.asset")
    items = parse_items(text)
    doc = {
        "_source": "%s : ProvingGroundsDefinition (ProgressionTable id 1)"
                   % export,
        "progression_id": 1,
        "items": items,
    }
    with open(out, "w", encoding="utf-8", newline="\n") as f:
        json.dump(doc, f, indent=1, ensure_ascii=False)
        f.write("\n")
    print("wrote %s : %d palier(s), max seuil %d"
          % (out, len(items),
             max([i["required_progress"] for i in items] or [0])))
    for i in items:
        print("  id=%-2d reward_type=%d ent=%-3d feature=%-2d stat=%d seuil=%d"
              % (i["id"], i["reward_type"], i["entitlement"], i["feature"],
                 i["stat_type"], i["required_progress"]))
    return 0


if __name__ == "__main__":
    sys.exit(main())