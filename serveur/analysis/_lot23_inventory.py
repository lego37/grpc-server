"""Inventaire des types `Uncapped` non couverts par les lots 1-22 (LOT-23).

Entree : liste produite par `_audit_doc_coverage.py --missing Uncapped`
(`_cov_missing_u8.txt`).

Pour chaque type :
  - assembly + fichier source du stub ;
  - declaration (kind, base, interfaces) ;
  - membres (champs avec offset, methodes avec signature) extraits du stub ;
  - presence dans `il2cpp.json` (group) et nombre de references dans les
    sources de jeu (hors son propre fichier).

Sortie : `_lot23_inventory.json` + un TSV recapitulatif.
"""
import json
import os
import re

DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"
HERE = os.path.dirname(os.path.abspath(__file__))
MISSING = os.path.join(HERE, "_cov_missing_u8.txt")
JSON = r"E:\Battle Aces (Beta)\work\serveur\Il2CppInspector_output\il2cpp.json"

RX_DECL = re.compile(
    r"^\s*(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+|unsafe\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)")

RX_FIELD = re.compile(r"^\s*(?:public|internal|private|protected)?\s*"
                      r"(?:static\s+|readonly\s+|const\s+)*"
                      r"([A-Za-z0-9_<>\[\],.` ?]+?)\s+([A-Za-z0-9_]+);\s*//Field offset: (0x[0-9A-Fa-f]+)")
RX_METHOD = re.compile(r"^\s*(?:public|private|protected|internal)?\s*"
                       r"(?:static\s+|virtual\s+|override\s+|abstract\s+|sealed\s+|new\s+|extern\s+)*"
                       r"([A-Za-z0-9_<>\[\],.` ?]+?)\s+([A-Za-z0-9_<>`]+)\((.*?)\)")


def load_missing():
    out = []
    for line in open(MISSING, encoding="utf-8"):
        m = re.match(r"\s+(class|struct|interface|enum)\s+(\S+)\s+(.+)$", line.rstrip())
        if m:
            kind, name, path = m.groups()
            out.append((kind, name, path.replace("\\", "/")))
    return out


def game_text_index(names):
    """Retourne {nom: set(fichiers de jeu qui citent le nom)}."""
    idx = {n: set() for n in names}
    rx = {n: re.compile(r"\b%s\b" % re.escape(n)) for n in names}
    for base in sorted(os.listdir(DIFF)):
        if not (base.startswith("RGame") or base.startswith("Assembly-CSharp")):
            continue
        for dp, dn, fn in os.walk(os.path.join(DIFF, base)):
            for f in fn:
                if not f.endswith(".cs"):
                    continue
                p = os.path.join(dp, f)
                rel = os.path.relpath(p, DIFF).replace("\\", "/")
                try:
                    txt = open(p, encoding="utf-8-sig", errors="replace").read()
                except OSError:
                    continue
                for n, r in rx.items():
                    if r.search(txt):
                        idx[n].add(rel)
    return idx


def groups_index():
    g = {}
    for line in open(JSON, encoding="utf-8"):
        if '"group":' in line:
            v = line.split('":', 1)[1].strip().rstrip(",").strip('"')
            if "/" in v:
                g.setdefault(v.split("/")[-1].split("+")[0].split("`")[0], set()).add(v)
    return g


def extract_type_block(txt, name):
    """Extrait la declaration + les membres d'un type dans un stub."""
    lines = txt.splitlines()
    start = None
    for i, l in enumerate(lines):
        m = RX_DECL.match(l)
        if m and m.group(2) == name:
            start = i
            break
    if start is None:
        return None
    # profondeur d'accolades
    depth = 0
    opened = False
    out = []
    for l in lines[start:]:
        out.append(l.rstrip())
        depth += l.count("{") - l.count("}")
        if "{" in l:
            opened = True
        if opened and depth <= 0:
            break
    return "\n".join(out)


def main():
    missing = load_missing()
    decls = game_text_index({n for _k, n, _p in missing})
    groups = groups_index()
    res = []
    for kind, name, path in missing:
        full = os.path.join(DIFF, path.replace("/", os.sep))
        txt = ""
        if os.path.exists(full):
            txt = open(full, encoding="utf-8-sig", errors="replace").read()
        block = extract_type_block(txt, name) if txt else None
        decl = ""
        if block:
            decl = block.splitlines()[0].strip()
        fields = []
        methods = []
        if block:
            for l in block.splitlines():
                mf = RX_FIELD.match(l)
                if mf:
                    fields.append({"type": mf.group(1).strip(), "name": mf.group(2),
                                   "offset": mf.group(3)})
                    continue
                mm = RX_METHOD.match(l)
                if mm and not l.strip().startswith(("return", "if", "for", "while")):
                    methods.append(mm.group(0).strip())
        refs = sorted((decls.get(name) or set()) - {path})
        res.append({
            "kind": kind, "name": name, "path": path,
            "decl": decl, "fields": fields, "methods": methods,
            "refs": refs, "ref_count": len(refs),
            "groups": sorted(groups.get(name, [])),
        })

    res.sort(key=lambda r: (r["path"], r["name"]))
    with open(os.path.join(HERE, "_lot23_inventory.json"), "w", encoding="utf-8") as f:
        json.dump(res, f, indent=1, ensure_ascii=False)

    for r in res:
        print("%s\t%s\t%s\t%d\t%d\t%d\t%d" % (
            r["kind"], r["name"], r["path"], len(r["fields"]),
            len(r["methods"]), r["ref_count"], len(r["groups"])))
    print("--- %d types ---" % len(res))


if __name__ == "__main__":
    main()