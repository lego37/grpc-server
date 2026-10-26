#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Affiche un ou plusieurs objectifs FTUE avec leurs conditions RESOLUES.

Les ObjectDefinition du bundle FTUE stockent leurs conditions et metadonnees
comme des references [SerializeReference] : le champ Conditions ne contient que
des {rid}, et le vrai contenu (classe + champs) est dans references.RefIds.

Usage :
    python insp_objective.py                       # liste tous les noms
    python insp_objective.py <motif> [<motif> ...] # affiche les objectifs
                                                   # dont le nom contient un motif
    python insp_objective.py --all                 # tout afficher (verbeux)

Options :
    --raw       affiche aussi le JSON brut de l'objectif
    --bundle P  autre bundle (defaut : bundle FTUE 22afcd...)
"""
import argparse
import json
import os
import sys

import UnityPy

DEFAULT_BUNDLE = (r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data"
                  r"\StreamingAssets\aa\StandaloneWindows64"
                  r"\22afcd27e427dc74c718d35a50f695e4.bundle")
# bundle des 136 ObjectDefinition (les definitions ne sont pas dans le meme
# bundle que FTUEGame / GameModeConfig)
OBJECTIVES_BUNDLE = (r"E:\Battle Aces (Beta)\Battle Aces (Beta)\Battle Aces_Data"
                     r"\StreamingAssets\aa\StandaloneWindows64"
                     r"\dcdf94ddb3d497da5d019d2532d55e07.bundle")
OBJECT_SCRIPT = -2518010729885221238


def load_objectives(bundle):
    env = UnityPy.load(bundle)
    objs = {}
    for o in env.objects:
        if o.type.name != "MonoBehaviour":
            continue
        try:
            t = o.read_typetree()
        except Exception:
            continue
        if (t.get("m_Script") or {}).get("m_PathID") != OBJECT_SCRIPT:
            continue
        objs[o.path_id] = t
    return objs


def refs_of(t):
    out = {}
    for r in (t.get("references") or {}).get("RefIds", []):
        out[r.get("rid")] = r
    return out


def resolve_refs(t, items, by=None, depth=0):
    """remplace une liste de {rid} par le contenu des references"""
    by = by if by is not None else refs_of(t)
    out = []
    for item in items or []:
        r = by.get(item.get("rid"))
        if r is None:
            out.append({"class": "<introuvable>", "data": {"rid": item.get("rid")}})
            continue
        data = dict(r.get("data") or {})
        # les metadonnees "executables" sont elles-memes des listes de refs
        for key in ("ExecutableMetaList",):
            if key in data and depth < 3:
                data[key] = resolve_refs(t, data[key], by, depth + 1)
        out.append({
            "class": (r.get("type") or {}).get("class"),
            "data": data,
        })
    return out


def resolve(t, arr):
    """remplace une liste de {rid} par le contenu des references"""
    return resolve_refs(t, t.get(arr))


def obj_name(objs, pid):
    if not pid:
        return None
    return objs.get(pid, {}).get("m_Name")


def show(t, objs, raw=False):
    print("=" * 78)
    print("%s  (path_id=%s)" % (t.get("m_Name"), t.get("_path_id", "?")))
    dep = (t.get("Dependency") or {}).get("m_PathID")
    skip = (t.get("SkipIfObjectiveComplete") or {}).get("m_PathID")
    print("  Dependency              : %s (%s)" % (dep, obj_name(objs, dep)))
    print("  SkipIfObjectiveComplete : %s (%s)" % (skip, obj_name(objs, skip)))
    print("  CleanUpTaskHistory_OnEnter = %s ; ShouldShowPointer = %s" % (
        t.get("CleanUpTaskHistory_OnEnter"), t.get("ShouldShowPointer")))
    print("  Conditions :")
    for c in resolve(t, "Conditions"):
        print("    - %s" % c["class"])
        for k, v in (c["data"] or {}).items():
            if k in ("m_ObjectHideFlags",):
                continue
            print("        %-28s = %s" % (k, json.dumps(v, ensure_ascii=False)))
    print("  MetaDataArray :")
    for m in resolve(t, "MetaDataArray"):
        print("    - %s %s" % (m["class"], json.dumps(
            m["data"], ensure_ascii=False)))
    if raw:
        print(json.dumps(t, indent=1, ensure_ascii=False))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("patterns", nargs="*")
    ap.add_argument("--all", action="store_true")
    ap.add_argument("--raw", action="store_true")
    ap.add_argument("--bundle", default=OBJECTIVES_BUNDLE)
    a = ap.parse_args()

    objs = load_objectives(a.bundle)
    if not objs:
        print("aucun ObjectDefinition dans %s" % a.bundle)
        return 1
    names = sorted((t.get("m_Name") or "?") for t in objs.values())
    if not a.patterns and not a.all:
        print("%d objectifs :" % len(names))
        for n in names:
            print("  %s" % n)
        return 0
    for pid, t in sorted(objs.items(), key=lambda kv: kv[1].get("m_Name") or ""):
        name = t.get("m_Name") or "?"
        if a.all or any(p.lower() in name.lower() for p in a.patterns):
            t = dict(t)
            t["_path_id"] = pid
            show(t, objs, raw=a.raw)
    return 0


if __name__ == "__main__":
    sys.exit(main())
