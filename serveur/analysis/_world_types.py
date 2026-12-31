"""Fige la liste LOT-13 (Map, camera et entrees).

Prend les types des familles Map*/Camera*/Input*/Cursor*/Minimap*/Pointer*
encore absents de la documentation hors LEDGER.

Sortie : _world_types.txt
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(HERE))
DIFFABLE = os.path.join(REPO, "DiffableCs")
DOCS = os.path.join(REPO, "Documentation")

RX_NS = re.compile(r"^\s*namespace\s+([A-Za-z0-9_.`]+)", re.M)
RX_TYPE = re.compile(
    r"^\s*(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)

PAT = re.compile(
    r"^(Map|Camera|CameraShake|Input|InputAction|InputActionBinding|Cursor|Pointer|"
    r"Minimap|SignalInput|BindButton|PanState|TimeMarker|PresentationEventMarker|"
    r"WorldMarker|SelectionBox|RallyPoint)")

# Types explicitement cites par la roadmap mais deja documentes ailleurs.
INCLUDE_EXTRA = {"ColliderFilter", "ColliderFilterComponent"}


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
            rel = os.path.relpath(path, DIFFABLE)
            for tm in RX_TYPE.finditer(text):
                nm = tm.group(2)
                if nm in doc and nm not in INCLUDE_EXTRA:
                    continue
                if nm.startswith("<"):
                    continue
                if PAT.match(nm) or nm in INCLUDE_EXTRA:
                    rows.append((nm, tm.group(1), rel))

seen = set()
out = []
for r in sorted(rows):
    if r[0] in seen:
        continue
    seen.add(r[0])
    out.append(r)

with open(os.path.join(HERE, "_world_types.txt"), "w", encoding="utf-8",
          newline="\n") as fh:
    for name, kind, rel in out:
        fh.write("%s\t%s\t%s\n" % (name, kind, rel))

print(len(out), "types ->", os.path.join(HERE, "_world_types.txt"))
for name, kind, rel in out:
    print("%-40s %-9s %s" % (name, kind, rel))
