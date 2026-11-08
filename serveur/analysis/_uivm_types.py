"""Fige la liste LOT-12 (ViewModels et ecrans restants).

Prend tous les types des namespaces ``Uncapped.UI`` et ``Uncapped.UI.DragAndDrop``
qui ne sont pas deja mentionnes dans la documentation hors ``LEDGER/``.

Sortie : _uivm_types.txt (nom<TAB>genre<TAB>chemin relatif a DiffableCs).
"""
import collections
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
DIFFABLE = os.path.join(REPO, "DiffableCs")
DOCS = os.path.join(REPO, "Documentation")

TARGETS = {"Uncapped.UI", "Uncapped.UI.DragAndDrop"}

RX_NS = re.compile(r"^\s*namespace\s+([A-Za-z0-9_.`]+)", re.M)
RX_TYPE = re.compile(
    r"^\s*(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)


def corpus():
    chunks = []
    for dirpath, dirnames, filenames in os.walk(DOCS):
        dirnames[:] = [d for d in dirnames if d != ".git"]
        for name in filenames:
            if not name.endswith(".md"):
                continue
            rel = os.path.relpath(os.path.join(dirpath, name), DOCS).replace("\\", "/")
            if rel.startswith("LEDGER/"):
                continue
            chunks.append(open(os.path.join(dirpath, name), encoding="utf-8",
                               errors="replace").read())
    return "\n".join(chunks)


def in_doc(name, doc):
    return re.search(r"(^|[^A-Za-z0-9_])" + re.escape(name) +
                     r"([^A-Za-z0-9_]|$)", doc) is not None


doc = corpus()
rows = []
for directory in os.listdir(DIFFABLE):
    if not (directory.startswith("RGame") or directory.startswith("Assembly-CSharp")):
        continue
    for dirpath, _dn, filenames in os.walk(os.path.join(DIFFABLE, directory)):
        for name in filenames:
            if not name.endswith(".cs"):
                continue
            path = os.path.join(dirpath, name)
            text = open(path, encoding="utf-8-sig", errors="replace").read()
            m = RX_NS.search(text)
            ns = m.group(1) if m else "(global)"
            if ns not in TARGETS:
                continue
            rel = os.path.relpath(path, DIFFABLE)
            for tm in RX_TYPE.finditer(text):
                if in_doc(tm.group(2), doc):
                    continue
                rows.append((tm.group(2), tm.group(1), rel))
# dedup
seen = set()
out = []
for r in sorted(rows):
    if r[:2] in seen:
        continue
    seen.add(r[:2])
    out.append(r)

with open(os.path.join(HERE, "_uivm_types.txt"), "w", encoding="utf-8",
          newline="\n") as fh:
    for name, kind, rel in out:
        fh.write("%s\t%s\t%s\n" % (name, kind, rel))

print(len(out), "types ->", os.path.join(HERE, "_uivm_types.txt"))
