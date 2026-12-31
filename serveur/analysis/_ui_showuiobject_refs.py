#!/usr/bin/env python
"""Localise les ouvertures de prefabs UI (ShowUIObject) dans l'export 2026.

Parcourt prefabs, scenes et assets YAML, cherche les blocs
``_prefabKey:`` / ``_id: N`` (champ `ShowUIObject`, `ShowUIObjectComponent`,
`ShowUIObject<T>`), puis rapporte pour chaque id les fichiers et les scripts
qui l'ouvrent.

Usage :
    python -u _ui_showuiobject_refs.py            # tous les ids
    python -u _ui_showuiobject_refs.py 33 41 75   # ids cibles
    python -u _ui_showuiobject_refs.py --json _ui_showuiobject_refs.json
"""
from __future__ import annotations

import collections
import glob
import json
import os
import re
import sys

ASSETS = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets"
ROOT = os.path.dirname(os.path.abspath(__file__))

DOC_RE = re.compile(r"^--- !u!(\d+) &(-?\d+)[ \t]*$", re.M)
SCRIPT_RE = re.compile(r"m_Script: \{fileID: (-?\d+)(?:, guid: ([0-9a-f]+))?")
KEY_RE = re.compile(
    r"_prefabKey:\s*\n(?:\s*[A-Za-z0-9_]+:.*\n)*?\s*_id: (\d+)"
)
MODEL_RID_RE = re.compile(r"_model:\s*\n\s*rid: (\d+)")
FIELD_RE = re.compile(r"^\s*([A-Za-z0-9_]+):", re.M)


def go_names(docs):
    names = {}
    for cls, fid, body in docs:
        if cls == "1":
            m = re.search(r"m_Name: (.*)", body)
            names[fid] = m.group(1).strip() if m else "?"
    return names


def split(text):
    out = []
    matches = list(DOC_RE.finditer(text))
    for i, m in enumerate(matches):
        start = m.end()
        end = matches[i + 1].start() if i + 1 < len(matches) else len(text)
        out.append((m.group(1), m.group(2), text[start:end]))
    return out


def main():
    args = [a for a in sys.argv[1:]]
    targets = set()
    json_out = None
    while args:
        a = args.pop(0)
        if a == "--json":
            json_out = args.pop(0)
        else:
            targets.add(int(a))

    files = []
    for ext in ("*.prefab", "*.unity", "*.asset"):
        files += glob.glob(os.path.join(ASSETS, ext))

    refs = collections.defaultdict(list)
    for path in files:
        name = os.path.basename(path)
        text = open(path, encoding="utf-8", errors="replace").read()
        if "_prefabKey" not in text:
            continue
        docs = split(text)
        names = go_names(docs)
        for cls, fid, body in docs:
            if cls != "114":
                continue
            for km in KEY_RE.finditer(body):
                key = int(km.group(1))
                if targets and key not in targets:
                    continue
                sm = SCRIPT_RE.search(body)
                gid = re.search(r"m_GameObject: \{fileID: (-?\d+)\}", body)
                rid = MODEL_RID_RE.search(body)
                # champ porteur (le nom de premier niveau juste avant)
                head = body[: km.start()]
                fields = FIELD_RE.findall(head)
                field = fields[-1] if fields else "?"
                refs[key].append(
                    {
                        "file": name,
                        "script_file_id": sm.group(1) if sm else None,
                        "script_guid": sm.group(2) if sm else None,
                        "component_file_id": fid,
                        "game_object": names.get(gid.group(1), gid.group(1)) if gid else None,
                        "field": field,
                        "model_rid": int(rid.group(1)) if rid else None,
                    }
                )

    for key in sorted(refs):
        print(f"### id {key} — {len(refs[key])} ouverture(s)")
        for r in refs[key]:
            print(
                "   {file} :: go={game_object} script={script_file_id} "
                "champ={field} modele_rid={model_rid}".format(**r)
            )
    if not refs:
        print("aucune ouverture trouvee")

    if json_out:
        out = os.path.join(ROOT, json_out)
        with open(out, "w", encoding="utf-8") as f:
            json.dump({str(k): v for k, v in sorted(refs.items())}, f,
                      ensure_ascii=False, indent=1)
        print("wrote", out)


if __name__ == "__main__":
    main()
