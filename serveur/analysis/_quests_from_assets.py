# -*- coding: utf-8 -*-
"""Extrait les quetes reelles (assets retail).

Sources (export `ripped_2022_3_40f1` = build `37822`) :

    QuestTable.asset                         id -> GUID de QuestDefinition
    <QuestDefinition>.asset                  _queueType, _rewards, _criteria
    DailyQuestsManagementConfigDefinition.asset  planning journalier (heure + AB)

Une quete porte :
  - `_queueType` : GameMode (0 = aucun / tout mode) ;
  - `_rewards[]` : each `_rewardType` (0=ENTITLEMENT, 1=FEATURE_UNLOCK,
    2=STAT) + `_items[]._id._id` / `_features[]._feature` /
    `_stats[]._statSource._stat._statType` + `_value` ;
  - `_criteria._criteria[]` : `_stat._statType`, `_operator`, `_value`.

Sortie :
  `_quests_real.json`            {id: {...}}
  `_dailyquests_schedule.json`   [{start, groups:[[ids], ...]}]

Usage :
    python -u _quests_from_assets.py [--export DOSSIER]
"""
import json
import os
import re
import sys

DEFAULT_EXPORT = (r"E:\Battle Aces (Beta)\unity\ripped_2022_3_40f1"
                  r"\ExportedProject\Assets")
HERE = os.path.dirname(os.path.abspath(__file__))


def read(path):
    with open(path, encoding="utf-8", errors="replace") as f:
        return f.read()


def guid_index(export):
    """{guid: chemin .asset} construit en une passe sur les .meta."""
    out = {}
    for dirpath, _dn, files in os.walk(export):
        for name in files:
            if not name.endswith(".meta"):
                continue
            p = os.path.join(dirpath, name)
            try:
                t = read(p)
            except OSError:
                continue
            m = re.search(r"guid:\s*([0-9a-f]{32})", t)
            if m:
                out[m.group(1)] = p[:-5]
    return out


def parse_quest_table(text):
    rows = []
    for block in re.split(r"\n  - _id:", text)[1:]:
        m = re.match(r"\s*(\d+)\s*\n\s*_definition:\s*\{[^}]*guid:\s*([0-9a-f]{32})",
                     block)
        if m:
            rows.append((int(m.group(1)), m.group(2)))
    return rows


def parse_quest(text):
    queue = re.search(r"_queueType:\s*(-?\d+)", text)
    rewards = []
    rewards_block = re.search(r"_rewards:[ \t]*\n(.*?)\n  _criteria:", text,
                              re.S)
    body = rewards_block.group(1) if rewards_block else ""
    for rb in re.split(r"\n  - _rewardType:", "\n" + body)[1:]:
        rt = re.match(r"\s*(\d+)", rb)
        ent = re.search(r"-\s*_id:\s*\n\s*_id:\s*(-?\d+)", rb)
        feat = re.search(r"_feature:\s*(-?\d+)", rb)
        stat = re.search(r"_statType:\s*(-?\d+)", rb)
        val = re.search(r"_value:\s*(-?\d+)", rb)
        rewards.append({
            "reward_type": int(rt.group(1)) if rt else 0,
            "entitlement": int(ent.group(1)) if ent else 0,
            "feature": int(feat.group(1)) if feat else 0,
            "stat_type": int(stat.group(1)) if stat else 0,
            "value": int(val.group(1)) if val else 0,
        })
    criteria = []
    crit = re.search(r"_criteria:\s*\n\s*_operator:\s*(-?\d+)\s*\n"
                     r"\s*_criteria:\s*\n(.*)", text, re.S)
    if crit:
        for cb in re.split(r"\n\s*- _stat:", "\n" + crit.group(2))[1:]:
            st = re.search(r"_statType:\s*(-?\d+)", cb)
            op = re.search(r"_operator:\s*(-?\d+)", cb)
            val = re.search(r"_value:\s*(-?\d+)", cb)
            criteria.append({
                "stat_type": int(st.group(1)) if st else 0,
                "operator": int(op.group(1)) if op else 0,
                "value": int(val.group(1)) if val else 0,
            })
    return {
        "queue_type": int(queue.group(1)) if queue else 0,
        "rewards": rewards,
        "criteria": criteria,
    }


def parse_schedule(text):
    out = []
    for eb in re.split(r"\n  - _startTime:", text)[1:]:
        start = re.search(r"_unixTimeSeconds:\s*(-?\d+)", eb)
        groups = []
        for gb in re.split(r"\n      - _elements:", eb)[1:]:
            first = re.search(r"\n        - _id:\s*(-?\d+)", gb)
            if not first:
                groups.append([])
                continue
            ids = [int(x) for x in re.findall(r"\n        - _id:\s*(-?\d+)",
                                              gb)]
            groups.append([i for i in ids if i != 0])
        out.append({"start": int(start.group(1)) if start else 0,
                    "groups": groups})
    return out


def parse_weekly(text):
    """WeeklyQuestsManagementConfigDefinition : {id, start, groups}."""
    out = []
    for eb in re.split(r"\n  - _id:", text)[1:]:
        wid = re.match(r"\s*(\d+)", eb)
        start = re.search(r"_unixTimeSeconds:\s*(-?\d+)", eb)
        groups = []
        for gb in re.split(r"\n      - _elements:", eb)[1:]:
            ids = [int(x) for x in re.findall(r"\n        - _id:\s*(-?\d+)",
                                              gb)]
            groups.append([i for i in ids if i != 0])
        out.append({"id": int(wid.group(1)) if wid else 0,
                    "start": int(start.group(1)) if start else 0,
                    "groups": groups})
    return out


def main():
    export = DEFAULT_EXPORT
    if "--export" in sys.argv:
        export = sys.argv[sys.argv.index("--export") + 1]

    gi = guid_index(export)
    table = parse_quest_table(read(os.path.join(export, "QuestTable.asset")))
    quests = {}
    missing = 0
    for qid, guid in table:
        path = gi.get(guid)
        if not path or not os.path.isfile(path):
            missing += 1
            continue
        try:
            d = parse_quest(read(path))
        except OSError:
            missing += 1
            continue
        d["name"] = os.path.basename(path)[:-6]
        quests[str(qid)] = d

    sched = parse_schedule(read(os.path.join(
        export, "DailyQuestsManagementConfigDefinition.asset")))

    qout = os.path.join(HERE, "_quests_real.json")
    with open(qout, "w", encoding="utf-8", newline="\n") as f:
        json.dump({"_source": "%s : QuestTable + QuestDefinition" % export,
                   "quests": quests}, f, indent=1, ensure_ascii=False)
        f.write("\n")
    sout = os.path.join(HERE, "_dailyquests_schedule.json")
    with open(sout, "w", encoding="utf-8", newline="\n") as f:
        json.dump({"_source": "%s : DailyQuestsManagementConfigDefinition"
                              % export,
                   "schedule": sched}, f, indent=1, ensure_ascii=False)
        f.write("\n")
    wpath = os.path.join(export, "WeeklyQuestsManagementConfigDefinition.asset")
    weekly = parse_weekly(read(wpath)) if os.path.isfile(wpath) else []
    wout = os.path.join(HERE, "_weeklyquests_schedule.json")
    with open(wout, "w", encoding="utf-8", newline="\n") as f:
        json.dump({"_source": "%s : WeeklyQuestsManagementConfigDefinition"
                              % export,
                   "schedule": weekly}, f, indent=1, ensure_ascii=False)
        f.write("\n")
    print("wrote %s : %d quete(s) (%d introuvable(s))" % (qout, len(quests),
                                                          missing))
    print("wrote %s : %d entree(s) de planning" % (sout, len(sched)))
    print("wrote %s : %d semaine(s)" % (wout, len(weekly)))
    return 0


if __name__ == "__main__":
    sys.exit(main())