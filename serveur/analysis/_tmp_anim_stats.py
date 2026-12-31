#!/usr/bin/env python
"""Analyse ad hoc des UIAnimator retail (statistiques non agregees par l'inventaire)."""
from __future__ import annotations

import collections
import glob
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import _ui_animation_inventory as inv

ASSETS = inv.ASSETS
TABLE = json.load(open(os.path.join(inv.ROOT, "_uiprefab_table.json"), encoding="utf-8"))
FILES = {os.path.splitext(os.path.basename(p))[0]: p for p in glob.glob(os.path.join(ASSETS, "*.prefab"))}

CATS = ("Move", "Rotate", "Scale", "Fade")

start_beh = collections.Counter()
enable_beh = collections.Counter()
anim_type = collections.Counter()
refs = {c: collections.Counter() for c in CATS}
dirs = {c: collections.Counter() for c in CATS}
playmodes = {c: collections.Counter() for c in CATS}
easemodes = {c: collections.Counter() for c in CATS}
loops = {c: collections.Counter() for c in CATS}
delays = {c: collections.Counter() for c in CATS}
randoms = {c: collections.Counter() for c in CATS}
startvals = {c: collections.Counter() for c in CATS}
presets = {c: collections.Counter() for c in CATS}
per_prefab = {}
records = []


def clean(v):
    if v is None:
        return None
    if isinstance(v, list):
        return tuple(round(x, 4) for x in v)
    return round(v, 4)


for pid, item in sorted(TABLE.items(), key=lambda kv: int(kv[0])):
    base = os.path.splitext(os.path.basename(item.get("addr") or ""))[0]
    path = FILES.get(base)
    if not path:
        continue
    text = inv.read(path)
    docs = inv.split_docs(text)
    names = inv.go_names(docs)
    owner = inv.component_owner(docs)
    parents = inv.transform_parents(docs)
    tform_owner = {}
    go_transform = {}
    for cls, fid, body in docs:
        if cls in ("4", "224"):
            gid = owner.get(fid)
            if gid:
                tform_owner[fid] = gid
                go_transform[gid] = fid
    pcount = collections.Counter()
    for cls, fid, body in docs:
        if cls != "114":
            continue
        m = re.search(r"m_Script: \{fileID: (-?\d+)", body)
        if not m or m.group(1) != inv.UI_ANIMATOR_FILEID:
            continue
        rec = inv.parse_ui_animator(body)
        if not rec:
            continue
        go = owner.get(fid)
        gpath = inv.go_path(go, names, go_transform, parents, tform_owner) if go else ""
        start_beh[str(rec["on_start_behaviour"])] += 1
        enable_beh[str(rec["on_enable_behaviour"])] += 1
        anim_type[str(rec["animation_type"])] += 1
        for cat, entry in rec["categories"].items():
            if not entry.get("enabled"):
                continue
            pcount[cat] += 1
            fr, tr = entry.get("from_reference_value"), entry.get("to_reference_value")
            refs[cat][f"{fr}->{tr}"] += 1
            dirs[cat][f'{entry.get("from_direction")}->{entry.get("to_direction")}'] += 1
            playmodes[cat][str(entry.get("play_mode"))] += 1
            easemodes[cat][str(entry.get("ease_mode"))] += 1
            loops[cat][str(entry.get("loops"))] += 1
            delays[cat][str(clean(entry.get("start_delay")))] += 1
            randoms[cat][
                f'{entry.get("use_random_start_delay")}/{entry.get("use_random_duration")}/'
                f'{entry.get("use_random_loops")}/{entry.get("use_random_loop_delay")}'
            ] += 1
            sv = entry.get("start_value")
            startvals[cat][str(clean(sv))] += 1
            key = (
                clean(entry.get("duration")), entry.get("ease"), entry.get("ease_mode"),
                entry.get("play_mode"), fr, tr,
                clean(entry.get("FromValue")), clean(entry.get("ToValue")),
                clean(entry.get("FromOffset")), clean(entry.get("ToOffset")),
                entry.get("from_direction"), entry.get("to_direction"),
                clean(entry.get("start_delay")), entry.get("loops"), clean(entry.get("loop_delay")),
            )
            presets[cat][key] += 1
            records.append({
                "prefab": base, "path": gpath, "category": cat, "key": key,
                "from_custom": clean(entry.get("FromCustomValue")),
                "to_custom": clean(entry.get("ToCustomValue")),
                "start": clean(sv),
            })
    if pcount:
        per_prefab[base] = dict(pcount)

print("=== behaviours")
print("start", dict(start_beh))
print("enable", dict(enable_beh))
print("animation_type", dict(anim_type))
for cat in CATS:
    print(f"\n=== {cat}")
    print("refs", dict(refs[cat]))
    print("dirs", dict(dirs[cat]))
    print("playmode", dict(playmodes[cat]))
    print("easemode", dict(easemodes[cat]))
    print("loops", dict(loops[cat]))
    print("delays", dict(sorted(delays[cat].items(), key=lambda kv: float(kv[0]))))
    print("randoms", dict(randoms[cat]))
    print("startvals", dict(startvals[cat]))
    print("top presets")
    for k, n in presets[cat].most_common(25):
        print("  %4d  %s" % (n, k))

print("\n=== prefabs with animators (top 40)")
for p, c in sorted(per_prefab.items(), key=lambda kv: -sum(kv[1].values()))[:40]:
    print("%-52s %s" % (p, dict(c)))

json.dump(records, open(os.path.join(inv.ROOT, "_tmp_animator_records.json"), "w", encoding="utf-8"), ensure_ascii=False, indent=1)
print("\nwrote _tmp_animator_records.json", len(records))
