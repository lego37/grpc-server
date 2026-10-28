#!/usr/bin/env python3
"""Inspecte la hierarchie d'un prefab ou d'une scene Unity (YAML AssetRipper).

Usage :
    python unity_prefab_tree.py <fichier.prefab|.unity> [options]

Options :
    --depth N          profondeur maximale (defaut 4)
    --name TEXTE       ne garde que les noeuds dont le nom contient TEXTE
    --active           n'affiche que les objets actifs (activeSelf)
    --all              affiche aussi les noeuds inactifs marques [off]
    --rect             affiche la position/taille des RectTransform
    --components       affiche les composants (type YAML + script)
    --json             sortie JSON (hierarchie complete)

Le script ne modifie rien. Il sert a comprendre les prefabs exportes par
AssetRipper avant d'ecrire un controleur Unity : les composants du jeu
(Doozy/Uncapped) ont des corps de methode vides dans le Level2, donc la
navigation doit etre recablee a la main.
"""
from __future__ import annotations

import argparse
import json
import re
import sys
from dataclasses import dataclass, field
from pathlib import Path

DOC_RE = re.compile(r"^--- !u!(\d+) &(\d+)(?: stripped)?\s*$")


@dataclass
class Obj:
    class_id: str
    file_id: str
    fields: dict[str, str] = field(default_factory=dict)
    raw: str = ""

    @property
    def name(self) -> str:
        value = self.fields.get("m_Name", "")
        return value.strip().strip("'\"")


class UnityYaml:
    def __init__(self, path: Path):
        self.path = path
        self.objects: dict[str, Obj] = {}
        self._parse()

    def _parse(self) -> None:
        text = self.path.read_text(encoding="utf-8", errors="replace")
        current: Obj | None = None
        lines: list[str] = []
        for line in text.splitlines():
            match = DOC_RE.match(line)
            if match:
                if current is not None:
                    current.raw = "\n".join(lines)
                    self.objects[current.file_id] = current
                current = Obj(class_id=match.group(1), file_id=match.group(2))
                lines = []
                continue
            if current is None:
                continue
            lines.append(line)
            if not line.startswith(" "):
                continue
            key, sep, value = line.strip().partition(": ")
            if sep and key not in current.fields:
                current.fields[key] = value
        if current is not None:
            current.raw = "\n".join(lines)
            self.objects[current.file_id] = current

    def by_class(self, class_id: str) -> list[Obj]:
        return [o for o in self.objects.values() if o.class_id == class_id]

    def ref(self, value: str) -> str | None:
        match = re.search(r"fileID:\s*(-?\d+)", value or "")
        if not match:
            return None
        file_id = match.group(1)
        return None if file_id == "0" else file_id


# Types YAML Unity utiles (classID).
CLASS_NAMES = {
    "1": "GameObject",
    "4": "Transform",
    "224": "RectTransform",
    "222": "CanvasRenderer",
    "223": "Canvas",
    "114": "MonoBehaviour",
    "225": "CanvasGroup",
    "226": "CanvasGroup?",
    "1001": "PrefabInstance",
    "20": "Camera",
    "81": "AudioListener",
    "108": "Light",
    "135": "SphereCollider",
    "65": "BoxCollider",
    "33": "MeshFilter",
    "23": "MeshRenderer",
    "212": "SpriteRenderer",
    "95": "Animator",
    "111": "Animation",
    "82": "AudioSource",
    "198": "ParticleSystem",
    "199": "ParticleSystemRenderer",
}


def load(path: Path) -> UnityYaml:
    return UnityYaml(path)


def component_label(obj: Obj) -> str:
    base = CLASS_NAMES.get(obj.class_id, f"!u!{obj.class_id}")
    if obj.class_id == "114":
        script = obj.fields.get("m_Script", "")
        guid = re.search(r"guid:\s*([0-9a-f]+)", script)
        base += f" script={guid.group(1) if guid else '?'}"
        # Les noms de champs serialises aident a identifier le type reel.
        keys = [k for k in obj.fields if not k.startswith("m_")]
        if keys:
            base += " fields=" + ",".join(keys[:6])
    return base


def index_components(uy: UnityYaml) -> dict[str, list[Obj]]:
    """GameObject fileID -> composants (hors Transform)."""
    result: dict[str, list[Obj]] = {}
    for obj in uy.objects.values():
        if obj.class_id in ("1", "4", "224", "1001"):
            continue
        go_ref = uy.ref(obj.fields.get("m_GameObject", ""))
        if go_ref:
            result.setdefault(go_ref, []).append(obj)
    return result


def index_children(uy: UnityYaml) -> dict[str, list[str]]:
    result: dict[str, list[str]] = {}
    for obj in uy.objects.values():
        if obj.class_id not in ("4", "224"):
            continue
        parent = uy.ref(obj.fields.get("m_Father", ""))
        if parent:
            result.setdefault(parent, []).append(obj.file_id)
    # L'ordre des enfants est donne par m_Children du parent ; on garde l'ordre
    # du document a defaut (AssetRipper l'ecrit deja dans l'ordre).
    return result


def transform_of(uy: UnityYaml) -> dict[str, Obj]:
    result: dict[str, Obj] = {}
    for obj in uy.objects.values():
        if obj.class_id in ("4", "224"):
            go_ref = uy.ref(obj.fields.get("m_GameObject", ""))
            if go_ref:
                result[go_ref] = obj
    return result


def build_tree(uy: UnityYaml) -> tuple[list[str], dict[str, list[str]]]:
    transforms = transform_of(uy)  # GameObject fileID -> transform
    transform_owner: dict[str, str] = {}  # transform fileID -> GameObject fileID
    for go_id, tr in transforms.items():
        transform_owner[tr.file_id] = go_id
    children_map: dict[str, list[str]] = {}
    roots: list[str] = []
    for go_id, tr in transforms.items():
        parent = uy.ref(tr.fields.get("m_Father", ""))
        if parent is None:
            roots.append(go_id)
        else:
            parent_go = transform_owner.get(parent)
            if parent_go:
                children_map.setdefault(parent_go, []).append(go_id)

    def order(go_id: str) -> int:
        tr = transforms.get(go_id)
        if not tr:
            return 0
        # m_Children est la source de verite; on l'utilise via un tri global.
        return int(tr.file_id)

    for key in children_map:
        children_map[key].sort(key=order)
    roots.sort(key=order)
    return roots, children_map


def rect_info(tr: Obj) -> str:
    if tr.class_id != "224":
        return ""
    def field(name: str) -> str:
        return tr.fields.get(name, "").strip()
    size = tr.fields.get("m_SizeDelta", "").strip()
    pos = tr.fields.get("m_AnchoredPosition", "").strip()
    scale = tr.fields.get("m_LocalScale", "").strip()
    return f" pos={pos} size={size} scale={scale}"


def dump(uy: UnityYaml, max_depth: int, name_filter: str, active_only: bool,
         show_rect: bool, show_components: bool, show_all: bool,
         under: str = "") -> None:
    transforms = transform_of(uy)
    comps = index_components(uy)
    roots, children = build_tree(uy)

    def visit(go_id: str, depth: int) -> None:
        go = uy.objects.get(go_id)
        if go is None:
            return
        tr = transforms.get(go_id)
        active = go.fields.get("m_IsActive", "1").strip() != "0"
        name = go.name
        match = (not name_filter) or (name_filter.lower() in name.lower())
        if not active_only or active:
            if match:
                marker = "  " * depth if depth else ""
                state = "" if active else " [off]"
                rect = rect_info(tr) if (show_rect and tr) else ""
                print(f"{marker}{name}{state}{rect}")
                if show_components and depth < max_depth:
                    for comp in comps.get(go_id, []):
                        print(f"{marker}  · {component_label(comp)}")
        if depth < max_depth:
            for child_id in children.get(go_id, []):
                child_go = uy.objects.get(child_id)
                if child_go is None:
                    continue
                child_active = child_go.fields.get("m_IsActive", "1").strip() != "0"
                if active_only and not child_active:
                    continue
                if show_all or active or match:
                    visit(child_id, depth + 1)

    starts = roots
    if under:
        matches: list[str] = []
        def find(go_id: str) -> None:
            go = uy.objects.get(go_id)
            if go is not None and under.lower() in go.name.lower():
                matches.append(go_id)
                return
            for child_id in children.get(go_id, []):
                find(child_id)
        for root in roots:
            find(root)
        starts = matches or roots

    for root in starts:
        visit(root, 0)


def dump_json(uy: UnityYaml) -> dict:
    transforms = transform_of(uy)
    comps = index_components(uy)
    roots, children = build_tree(uy)

    def node(go_id: str) -> dict:
        go = uy.objects[go_id]
        tr = transforms.get(go_id)
        return {
            "name": go.name,
            "active": go.fields.get("m_IsActive", "1").strip() != "0",
            "rect": {
                "size": tr.fields.get("m_SizeDelta", "").strip(),
                "pos": tr.fields.get("m_AnchoredPosition", "").strip(),
            } if tr and tr.class_id == "224" else None,
            "components": [component_label(c) for c in comps.get(go_id, [])],
            "children": [node(c) for c in children.get(go_id, [])],
        }

    return {"file": str(uy.path), "roots": [node(r) for r in roots]}


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("file")
    parser.add_argument("--depth", type=int, default=4)
    parser.add_argument("--name", default="")
    parser.add_argument("--active", action="store_true")
    parser.add_argument("--all", action="store_true")
    parser.add_argument("--rect", action="store_true")
    parser.add_argument("--components", action="store_true")
    parser.add_argument("--json", action="store_true")
    parser.add_argument("--under", default="",
                        help="n'affiche que le sous-arbre du premier noeud dont le nom contient cette chaine")
    args = parser.parse_args()

    path = Path(args.file)
    if not path.is_file():
        print(f"fichier introuvable : {path}", file=sys.stderr)
        return 2
    uy = load(path)
    if args.json:
        print(json.dumps(dump_json(uy), indent=2, ensure_ascii=False))
    else:
        dump(uy, args.depth, args.name, args.active, args.rect, args.components,
             args.all, args.under)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
