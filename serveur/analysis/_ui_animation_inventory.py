#!/usr/bin/env python
"""Inventorie les animations et transitions des prefabs UI retail.

Les prefabs exportes par AssetRipper sont du YAML. Les 131 prefabs de
``UIPrefabTable`` contiennent :

  * des ``CanvasGroup`` (classe 225) dont l'alpha serialise est l'etat de
    repos, pas l'etat final ;
  * des composants ``Doozy.Runtime.Reactor.Animators.UIAnimator`` (script
    fileID 1908799270, GUID 4e759da709754c0311d5c0d3717a2ea4) qui portent les
    transitions Move / Rotate / Scale / Fade ;
  * un ``Animator`` (classe 95) sans controleur, sauf ``UIInGameContent``
    (1 controleur) ;
  * aucune ``Animation`` (classe 111) ; un seul ``PlayableDirector``
    (classe 320, ``UIInGameContent`` = ``IntroDirector``).

Sortie : ``_ui_animation_inventory.json``

Le script ne suppose aucun nom de fichier : il resout le basename de l'adresse
``UIPrefabTable`` vers le prefab exporte, puis analyse le YAML par blocs
``--- !u!<classe> &<fileID>``.
"""
from __future__ import annotations

import collections
import glob
import json
import os
import re
import time

ROOT = os.path.dirname(os.path.abspath(__file__))
ASSETS = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets"

UI_ANIMATOR_FILEID = "1908799270"
CATEGORIES = ("Move", "Rotate", "Scale", "Fade")
DOC_RE = re.compile(r"^--- !u!(\d+) &(-?\d+)\s*$", re.M)
COMPONENT_RE = re.compile(r"component: \{fileID: (-?\d+)\}")
REF_RE = re.compile(r"\{fileID: (-?\d+)(?:, guid: ([0-9a-f]+), type: \d+)?\}")


def read(path):
    with open(path, encoding="utf-8", errors="replace") as f:
        return f.read()


def split_docs(text):
    """Retourne [(classe, fileID, corps)]."""
    out = []
    matches = list(DOC_RE.finditer(text))
    for i, m in enumerate(matches):
        start = m.end()
        end = matches[i + 1].start() if i + 1 < len(matches) else len(text)
        out.append((m.group(1), m.group(2), text[start:end]))
    return out


def go_names(docs):
    names = {}
    for cls, fid, body in docs:
        if cls != "1":
            continue
        m = re.search(r"^  m_Name: (.*)$", body, re.M)
        names[fid] = m.group(1).strip() if m else ""
    return names


def component_owner(docs):
    """fileID de composant -> fileID de GameObject."""
    owner = {}
    for cls, fid, body in docs:
        if cls in ("1", "4", "224", "225", "95", "114"):
            m = re.search(r"^  m_GameObject: \{fileID: (-?\d+)\}", body, re.M)
            if m:
                owner[fid] = m.group(1)
    return owner


def transform_parents(docs):
    parent = {}
    for cls, fid, body in docs:
        if cls not in ("4", "224"):
            continue
        m = re.search(r"^  m_Father: \{fileID: (-?\d+)\}", body, re.M)
        if m and m.group(1) != "0":
            parent[fid] = m.group(1)
    return parent


def go_path(go, names, go_transform, parent, tform_owner):
    parts = []
    t = go_transform.get(go)
    seen = set()
    while t and t not in seen:
        seen.add(t)
        gid = tform_owner.get(t)
        if gid in names:
            parts.append(names[gid])
        t = parent.get(t)
    parts.reverse()
    return "/".join(parts)


def int_field(body, key, default=None):
    m = re.search(r"^ +%s: (-?\d+)\s*$" % re.escape(key), body, re.M)
    return int(m.group(1)) if m else default


def float_field(body, key, default=None):
    m = re.search(r"^ +%s: (-?[0-9.]+(?:[eE][-+]?\d+)?)\s*$" % re.escape(key), body, re.M)
    return float(m.group(1)) if m else default


def vec_field(body, key):
    m = re.search(r"^ +%s: \{x: (-?[0-9.eE+-]+), y: (-?[0-9.eE+-]+), z: (-?[0-9.eE+-]+)\}" % re.escape(key), body, re.M)
    if not m:
        return None
    return [round(float(m.group(i)), 5) for i in (1, 2, 3)]


def category_block(anim_body, name):
    """Extrait le bloc d'une categorie (Move, Rotate, Scale, Fade)."""
    m = re.search(r"^    %s:\s*$" % name, anim_body, re.M)
    if not m:
        return None
    rest = anim_body[m.end():]
    nxt = re.search(r"^    [A-Za-z][A-Za-z0-9_]*:\s*$", rest, re.M)
    return rest[: nxt.start()] if nxt else rest


def parse_ui_animator(body):
    m = re.search(r"^  Animation:\s*$", body, re.M)
    if not m:
        return None
    anim = body[m.end():]
    # Le bloc Animation se termine au prochain champ de premier niveau.
    nxt = re.search(r"^  [A-Za-z][A-Za-z0-9_]*:", anim, re.M)
    if nxt:
        anim = anim[: nxt.start()]
    rec = {
        "animator_name": (
            re.search(r"^  AnimatorName: *(.*)$", body, re.M).group(1).strip()
            if re.search(r"^  AnimatorName:", body, re.M)
            else ""
        ),
        "on_start_behaviour": int_field(body, "OnStartBehaviour"),
        "on_enable_behaviour": int_field(body, "OnEnableBehaviour"),
        "animation_type": int_field(anim, "AnimationType"),
        "categories": {},
    }
    for cat in CATEGORIES:
        block = category_block(anim, cat)
        if block is None:
            continue
        entry = {
            "enabled": int_field(block, "Enabled", 0),
            "duration": float_field(block, "Duration"),
            "start_delay": float_field(block, "StartDelay"),
            "ease": int_field(block, "Ease"),
            "ease_mode": int_field(block, "EaseMode", 0),
            "loops": int_field(block, "Loops"),
            "loop_delay": float_field(block, "LoopDelay"),
            "play_mode": int_field(block, "PlayMode", 0),
            "from_reference_value": int_field(block, "FromReferenceValue", 0),
            "to_reference_value": int_field(block, "ToReferenceValue", 0),
            "use_random_start_delay": int_field(block, "UseRandomStartDelay", 0),
            "use_random_duration": int_field(block, "UseRandomDuration", 0),
            "use_random_loops": int_field(block, "UseRandomLoops", 0),
            "use_random_loop_delay": int_field(block, "UseRandomLoopDelay", 0),
        }
        if cat == "Move":
            entry["from_direction"] = int_field(block, "FromDirection", 0)
            entry["to_direction"] = int_field(block, "ToDirection", 0)
            entry["start_value"] = vec_field(block, "StartPosition")
        elif cat == "Rotate":
            entry["start_value"] = vec_field(block, "StartRotation")
        elif cat == "Scale":
            entry["start_value"] = vec_field(block, "StartScale")
        elif cat == "Fade":
            entry["start_value"] = float_field(block, "StartAlpha")
        for key in ("FromValue", "ToValue", "FromCustomValue", "ToCustomValue", "FromOffset", "ToOffset"):
            if cat == "Fade":
                v = float_field(block, key)
            else:
                v = vec_field(block, key)
            if v is not None:
                entry[key] = v
        rec["categories"][cat] = entry
    return rec


def main():
    t0 = time.time()
    table = json.load(open(os.path.join(ROOT, "_uiprefab_table.json"), encoding="utf-8"))
    prefab_files = {}
    for p in glob.glob(os.path.join(ASSETS, "*.prefab")):
        prefab_files[os.path.splitext(os.path.basename(p))[0]] = p

    out = {
        "generated": time.strftime("%Y-%m-%dT%H:%M:%S"),
        "source": ASSETS,
        "method": (
            "Analyse YAML des prefabs de UIPrefabTable. UIAnimator identifie par "
            "m_Script.fileID 1908799270 "
            "(Doozy.Runtime.Reactor.Animators.UIAnimator)."
        ),
        "ui_animator_script": {
            "file_id": UI_ANIMATOR_FILEID,
            "guid": "4e759da709754c0311d5c0d3717a2ea4",
        },
        "prefab_count": len(table),
        "missing_prefabs": [],
        "totals": collections.Counter(),
        "category_counts": {c: collections.Counter() for c in CATEGORIES},
        "duration_histograms": {c: collections.Counter() for c in CATEGORIES},
        "ease_histograms": {c: collections.Counter() for c in CATEGORIES},
        "start_behaviour_histogram": collections.Counter(),
        "on_enable_behaviour_histogram": collections.Counter(),
        "animation_type_histogram": collections.Counter(),
        "reference_histograms": {c: collections.Counter() for c in CATEGORIES},
        "direction_histograms": {c: collections.Counter() for c in CATEGORIES},
        "play_mode_histograms": {c: collections.Counter() for c in CATEGORIES},
        "ease_mode_histograms": {c: collections.Counter() for c in CATEGORIES},
        "loop_histograms": {c: collections.Counter() for c in CATEGORIES},
        "start_delay_histograms": {c: collections.Counter() for c in CATEGORIES},
        "random_mode_histograms": {c: collections.Counter() for c in CATEGORIES},
        "start_value_histograms": {c: collections.Counter() for c in CATEGORIES},
        "preset_histograms": {c: collections.Counter() for c in CATEGORIES},
        "prefabs": {},
    }

    for pid, item in sorted(table.items(), key=lambda kv: int(kv[0])):
        addr = item.get("addr") or ""
        base = os.path.splitext(os.path.basename(addr))[0]
        path = prefab_files.get(base)
        if not path:
            out["missing_prefabs"].append({"id": pid, "addr": addr, "base": base})
            continue
        text = read(path)
        docs = split_docs(text)
        names = go_names(docs)
        owner = component_owner(docs)
        parents = transform_parents(docs)
        tform_owner = {}
        go_transform = {}
        for cls, fid, body in docs:
            if cls in ("4", "224"):
                gid = owner.get(fid)
                if gid:
                    tform_owner[fid] = gid
                    go_transform[gid] = fid

        cls_counts = collections.Counter(c for c, _, _ in docs)
        rec = {
            "id": int(pid),
            "type": item.get("type"),
            "addr": addr,
            "file": os.path.basename(path),
            "file_size": os.path.getsize(path),
            "classes": {k: v for k, v in sorted(cls_counts.items())},
            "animators": cls_counts.get("95", 0),
            "animator_with_controller": len(re.findall(r"m_Controller: \{fileID: (?!0\})", text)),
            "animation_components": cls_counts.get("111", 0),
            "playable_directors": cls_counts.get("320", 0),
            "canvas_groups": cls_counts.get("225", 0),
            "canvas_group_alphas": {},
            "ui_animators": 0,
            "categories": {},
            "samples": [],
        }
        out["totals"]["animators"] += rec["animators"]
        out["totals"]["animator_with_controller"] += rec["animator_with_controller"]
        out["totals"]["animation_components"] += rec["animation_components"]
        out["totals"]["playable_directors"] += rec["playable_directors"]
        out["totals"]["canvas_groups"] += rec["canvas_groups"]
        for cls, fid, body in docs:
            if cls == "225":
                a = float_field(body, "m_Alpha")
                key = str(round(a, 4)) if a is not None else "?"
                rec["canvas_group_alphas"][key] = rec["canvas_group_alphas"].get(key, 0) + 1

        for cls, fid, body in docs:
            if cls != "114":
                continue
            m = re.search(r"m_Script: \{fileID: (-?\d+)", body)
            if not m or m.group(1) != UI_ANIMATOR_FILEID:
                continue
            parsed = parse_ui_animator(body)
            if not parsed:
                continue
            rec["ui_animators"] += 1
            out["totals"]["ui_animators"] += 1
            out["start_behaviour_histogram"][str(parsed["on_start_behaviour"])] += 1
            out["on_enable_behaviour_histogram"][str(parsed["on_enable_behaviour"])] += 1
            out["animation_type_histogram"][str(parsed["animation_type"])] += 1
            go = owner.get(fid)
            gpath = go_path(go, names, go_transform, parents, tform_owner) if go else ""
            enabled_any = False
            for cat, entry in parsed["categories"].items():
                if entry["enabled"]:
                    enabled_any = True
                    out["category_counts"][cat]["enabled"] += 1
                    d = entry.get("duration")
                    out["duration_histograms"][cat][str(round(d, 3)) if d is not None else "?"] += 1
                    out["ease_histograms"][cat][str(entry.get("ease"))] += 1
                    out["reference_histograms"][cat][
                        "%s->%s" % (entry.get("from_reference_value"), entry.get("to_reference_value"))
                    ] += 1
                    out["direction_histograms"][cat][
                        "%s->%s" % (entry.get("from_direction"), entry.get("to_direction"))
                    ] += 1
                    out["play_mode_histograms"][cat][str(entry.get("play_mode"))] += 1
                    out["ease_mode_histograms"][cat][str(entry.get("ease_mode"))] += 1
                    out["loop_histograms"][cat][str(entry.get("loops"))] += 1
                    out["start_delay_histograms"][cat][str(round(entry.get("start_delay") or 0.0, 4))] += 1
                    out["random_mode_histograms"][cat][
                        "%s/%s/%s/%s"
                        % (
                            entry.get("use_random_start_delay"),
                            entry.get("use_random_duration"),
                            entry.get("use_random_loops"),
                            entry.get("use_random_loop_delay"),
                        )
                    ] += 1
                    out["start_value_histograms"][cat][str(entry.get("start_value"))] += 1
                    preset = (
                        round(d, 4) if d is not None else None,
                        entry.get("ease"),
                        entry.get("ease_mode"),
                        entry.get("play_mode"),
                        entry.get("from_reference_value"),
                        entry.get("to_reference_value"),
                        str(entry.get("FromValue")),
                        str(entry.get("ToValue")),
                        str(entry.get("FromOffset")),
                        str(entry.get("ToOffset")),
                        entry.get("from_direction"),
                        entry.get("to_direction"),
                        round(entry.get("start_delay") or 0.0, 4),
                        entry.get("loops"),
                        round(entry.get("loop_delay") or 0.0, 4),
                    )
                    out["preset_histograms"][cat][str(preset)] += 1
                    bucket = rec["categories"].setdefault(cat, {"enabled": 0, "durations": collections.Counter()})
                    bucket["enabled"] += 1
                    bucket["durations"][str(round(d, 3)) if d is not None else "?"] += 1
                out["category_counts"][cat]["present"] += 1
            if enabled_any and len(rec["samples"]) < 20:
                rec["samples"].append({"path": gpath, "go": names.get(go, ""), **parsed})

        for cat in CATEGORIES:
            if cat in rec["categories"]:
                rec["categories"][cat]["durations"] = dict(rec["categories"][cat]["durations"])
        out["prefabs"][base] = rec
        print(
            "%-52s anims=%3d groups=%3d ui_anim=%3d" % (base[:52], rec["animators"], rec["canvas_groups"], rec["ui_animators"]),
            flush=True,
        )

    # Conversion des Counter en dicts simples.
    out["totals"] = dict(out["totals"])
    out["category_counts"] = {k: dict(v) for k, v in out["category_counts"].items()}
    out["duration_histograms"] = {
        k: dict(sorted(v.items(), key=lambda kv: (kv[0] == "?", kv[0]))) for k, v in out["duration_histograms"].items()
    }
    out["ease_histograms"] = {k: dict(v) for k, v in out["ease_histograms"].items()}
    out["start_behaviour_histogram"] = dict(out["start_behaviour_histogram"])
    out["on_enable_behaviour_histogram"] = dict(out["on_enable_behaviour_histogram"])
    out["animation_type_histogram"] = dict(out["animation_type_histogram"])
    for key in (
        "reference_histograms",
        "direction_histograms",
        "play_mode_histograms",
        "ease_mode_histograms",
        "loop_histograms",
        "start_delay_histograms",
        "random_mode_histograms",
        "start_value_histograms",
    ):
        out[key] = {k: dict(v) for k, v in out[key].items()}
    out["preset_histograms"] = {
        k: dict(v.most_common(80)) for k, v in out["preset_histograms"].items()
    }

    path = os.path.join(ROOT, "_ui_animation_inventory.json")
    with open(path, "w", encoding="utf-8") as f:
        json.dump(out, f, ensure_ascii=False, indent=1)
    print("wrote", path, os.path.getsize(path), "bytes in", round(time.time() - t0, 1), "s")
    print("totals", out["totals"])
    print("categories", out["category_counts"])


if __name__ == "__main__":
    main()
