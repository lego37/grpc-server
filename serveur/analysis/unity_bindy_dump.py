#!/usr/bin/env python3
"""Dump des liaisons Bindy d'un prefab Unity (YAML AssetRipper).

Un composant de ViewModel contient `_bindings` : chaque entree relie une
propriete source (VariableName) a un ou plusieurs composants cibles et a
leurs proprietes (VariableName), avec un transformer optionnel.

Usage :
    python unity_bindy_dump.py <prefab> [--path TEXTE] [--json]

Le script ne modifie rien.
"""
from __future__ import annotations

import argparse
import json
import re
import sys
from pathlib import Path

DOC_RE = re.compile(r"^--- !u!(\d+) &(\d+)(?: stripped)?\s*$", re.M)
SCRIPT_RE = re.compile(r"m_Script: \{fileID: (-?\d+), guid: ([0-9a-f]+)")
GO_RE = re.compile(r"m_GameObject: \{fileID: (\d+)\}")
TARGET_RE = re.compile(r"Target: \{fileID: (-?\d+)\}")
VAR_RE = re.compile(r"VariableName: (.*)")
TRANSFORMER_RE = re.compile(r"Transformer: \{fileID: (-?\d+)\}")


def load(path: Path):
    text = path.read_text(encoding="utf-8", errors="replace")
    docs = list(DOC_RE.finditer(text))
    objs: dict[str, dict] = {}
    for i, m in enumerate(docs):
        cls, oid = int(m.group(1)), m.group(2)
        start = m.end()
        end = docs[i + 1].start() if i + 1 < len(docs) else len(text)
        objs[oid] = {"class": cls, "body": text[start:end]}
    return objs


def build(path: Path):
    objs = load(path)
    gos: dict[str, str] = {}
    for oid, obj in objs.items():
        if obj["class"] == 1:
            m = re.search(r"m_Name: (.*)", obj["body"])
            gos[oid] = m.group(1).strip() if m else "?"
    # component fileID -> go/fileID/script
    comps: dict[str, dict] = {}
    for oid, obj in objs.items():
        go = GO_RE.search(obj["body"])
        if not go:
            continue
        script = SCRIPT_RE.search(obj["body"])
        comps[oid] = {
            "id": oid,
            "class": obj["class"],
            "go": go.group(1),
            "go_name": gos.get(go.group(1), "?"),
            "script": script.group(1) if script else None,
        }
    return objs, gos, comps


def parse_bindings(body: str) -> list[dict]:
    """Parse le bloc `_bindings` d'un ViewModel.

    Le YAML est regulier : les entrees commencent par `- _source:` a une
    indentation fixe, puis `_targets:` et une ou plusieurs cibles.
    """
    m = re.search(r"^  _bindings:\s*$", body, re.M)
    if not m:
        return []
    block = body[m.end():]
    # stop at next top-level field (2 spaces)
    stop = re.search(r"^  [A-Za-z_]", block, re.M)
    if stop:
        block = block[: stop.start()]
    entries = re.split(r"^    - _source:\s*$", block, flags=re.M)[1:]
    out: list[dict] = []
    for entry in entries:
        src_target = TARGET_RE.search(entry)
        src_var = VAR_RE.search(entry)
        # cut at _targets (indentation variable selon l'export)
        tsplit = re.split(r"^\s+_targets:\s*$", entry, maxsplit=1, flags=re.M)
        src_part = tsplit[0]
        tgt_part = tsplit[1] if len(tsplit) > 1 else ""
        src_target = TARGET_RE.search(src_part)
        src_var = VAR_RE.search(src_part)
        src_trans = TRANSFORMER_RE.search(src_part)
        targets: list[dict] = []
        for t in re.split(r"^\s+- ConnectionType:", tgt_part, flags=re.M)[1:]:
            tt = TARGET_RE.search(t)
            tv = VAR_RE.search(t)
            tr = TRANSFORMER_RE.search(t)
            if tt:
                targets.append(
                    {
                        "target": tt.group(1),
                        "variable": tv.group(1).strip() if tv else None,
                        "transformer": tr.group(1) if tr else None,
                    }
                )
        out.append(
            {
                "source_target": src_target.group(1) if src_target else None,
                "source_variable": src_var.group(1).strip() if src_var else None,
                "source_transformer": src_trans.group(1) if src_trans else None,
                "targets": targets,
            }
        )
    return out


def main() -> int:
    ap = argparse.ArgumentParser()
    ap.add_argument("file")
    ap.add_argument("--path", default=None)
    ap.add_argument("--json", action="store_true")
    args = ap.parse_args()
    path = Path(args.file)
    if not path.is_file():
        print(f"introuvable: {path}", file=sys.stderr)
        return 2
    objs, gos, comps = build(path)
    rows: list[dict] = []
    for oid, obj in objs.items():
        if obj["class"] != 114:
            continue
        bindings = parse_bindings(obj["body"])
        if not bindings:
            continue
        comp = comps.get(oid, {})
        row = {
            "component": oid,
            "go": comp.get("go_name", "?"),
            "script": comp.get("script"),
            "bindings": [],
        }
        for b in bindings:
            targets = []
            for t in b["targets"]:
                tc = comps.get(t["target"], {})
                targets.append(
                    {
                        "component": t["target"],
                        "go": tc.get("go_name") or gos.get(t["target"], "?"),
                        "class": tc.get("class"),
                        "script": tc.get("script"),
                        "variable": t["variable"],
                        "transformer": t["transformer"],
                    }
                )
            row["bindings"].append(
                {
                    "source_variable": b["source_variable"],
                    "source_transformer": b["source_transformer"],
                    "targets": targets,
                }
            )
        rows.append(row)
    if args.path:
        needle = args.path.lower()
        rows = [r for r in rows if needle in r["go"].lower()]
    if args.json:
        print(json.dumps(rows, indent=1))
        return 0
    for r in rows:
        print(f"== {r['go']}  script={r['script']}  component={r['component']}")
        for b in r["bindings"]:
            print(f"  {b['source_variable']} ->")
            for t in b["targets"]:
                print(
                    f"    {t['go']} (script={t['script']}, comp={t['component']})"
                    f".{t['variable']}  transformer={t['transformer']}"
                )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
