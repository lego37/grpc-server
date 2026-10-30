#!/usr/bin/env python3
"""Rapproche les scripts d'un prefab des classes C# par champs serialises.

Les exports AssetRipper ne donnent que `m_Script: {fileID: ...}`. Les noms de
classes sont dans `DiffableCs`. Pour un composant donne, on compare les champs
serialises presents dans le YAML (`_bindings`, `_purchaseVMs`, ...) aux champs
`[SerializeField]` des classes. Le meilleur recouvrement donne le nom probable.

Usage :
    python _map_dialog_scripts.py --assets "<projet>\\Assets" --cs "<DiffableCs>"
    python _map_dialog_scripts.py --assets ... --prefab Shop_HCPurchaseDialog.prefab
"""

from __future__ import annotations

import argparse
import json
import re
from pathlib import Path

DOC_RE = re.compile(r"^--- !u!(\d+) &(\d+)(?: stripped)?\s*$", re.M)
FIELD_RE = re.compile(
    r"\[SerializeField\]\s*\n\s*(?:private|protected|public)\s+"
    r"[\w<>.,`\[\] ]+\s+(\w+)\s*;", re.M)
CLASS_RE = re.compile(r"^public\s+(?:sealed\s+)?class\s+(\w+)", re.M)
SCRIPT_RE = re.compile(r"m_Script: \{fileID: (-?\d+)")
GO_RE = re.compile(r"m_GameObject: \{fileID: (\d+)\}")
YAML_FIELD_RE = re.compile(r"^  ([A-Za-z_]\w*):", re.M)
NAME_RE = re.compile(r"^  m_Name: ?(.*)$", re.M)


def load_classes(cs_root: Path) -> dict[str, set[str]]:
    classes: dict[str, set[str]] = {}
    for path in cs_root.rglob("*.cs"):
        text = path.read_text(encoding="utf-8", errors="replace")
        matches = list(CLASS_RE.finditer(text))
        for index, match in enumerate(matches):
            end = matches[index + 1].start() if index + 1 < len(matches) else len(text)
            body = text[match.end():end]
            fields = set(FIELD_RE.findall(body))
            if fields:
                classes[match.group(1)] = fields
    return classes


def split_docs(text: str) -> dict[str, dict]:
    marks = list(DOC_RE.finditer(text))
    objs = {}
    for index, mark in enumerate(marks):
        start = mark.end()
        end = marks[index + 1].start() if index + 1 < len(marks) else len(text)
        objs[mark.group(2)] = {"class": int(mark.group(1)),
                               "body": text[start:end]}
    return objs


def map_prefab(path: Path, classes: dict[str, set[str]]) -> list[dict]:
    text = path.read_text(encoding="utf-8", errors="replace")
    objs = split_docs(text)
    gos = {}
    for oid, obj in objs.items():
        if obj["class"] == 1:
            name = NAME_RE.search(obj["body"])
            gos[oid] = name.group(1).strip() if name else "?"
    rows = []
    for oid, obj in objs.items():
        if obj["class"] != 114:
            continue
        script = SCRIPT_RE.search(obj["body"])
        if not script:
            continue
        fields = set(YAML_FIELD_RE.findall(obj["body"]))
        fields = {field for field in fields if not field.startswith("m_")}
        candidates = []
        for name, class_fields in classes.items():
            common = fields & class_fields
            if not common:
                continue
            score = len(common) - 0.5 * len(class_fields - fields)
            candidates.append((score, len(common), len(class_fields), name))
        candidates.sort(reverse=True)
        go_id = GO_RE.search(obj["body"])
        rows.append({
            "component": oid,
            "go": gos.get(go_id.group(1), "?") if go_id else "?",
            "script": script.group(1),
            "fields": sorted(fields),
            "classes": [
                {"class": name, "score": round(score, 1), "common": common,
                 "class_fields": total}
                for score, common, total, name in candidates[:3]
            ],
        })
    return rows


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets", required=True)
    parser.add_argument("--cs", required=True)
    parser.add_argument("--prefab", default="")
    parser.add_argument("--json", default="")
    args = parser.parse_args()

    classes = load_classes(Path(args.cs))
    assets = Path(args.assets)
    if args.prefab:
        paths = [assets / args.prefab]
    else:
        paths = sorted(assets.glob("*Dialog*.prefab")) + sorted(
            assets.glob("*Reward*.prefab")) + sorted(assets.glob("*LootBox*.prefab"))
        paths = list(dict.fromkeys(paths))

    out = {}
    for path in paths:
        if not path.is_file():
            print(f"introuvable : {path}")
            continue
        print(f"== {path.name}")
        rows = map_prefab(path, classes)
        out[path.name] = rows
        for row in rows:
            best = row["classes"][0] if row["classes"] else None
            label = (f"{best['class']} (score {best['score']})" if best
                     else "?")
            print(f"  {row['script']:>12} {row['go'][:44]:44} {label}")
            if best and len(row["classes"]) > 1:
                others = ", ".join(item["class"] for item in row["classes"][1:])
                print(f"  {'':>12} {'':44} autres : {others}")

    if args.json:
        target = Path(args.json)
        target.write_text(json.dumps(out, ensure_ascii=False, indent=1),
                          encoding="utf-8")
        print(f"ecrit : {target} ({target.stat().st_size} octets)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
