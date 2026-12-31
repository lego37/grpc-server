"""Table des unites de graphe Visual Scripting (LOT-05).

Selectionne les types dont la classe derive de ``Unit`` ou ``WaitUnit`` et
liste leurs ports (ValueInput/ValueOutput/ControlInput/ControlOutput) + la
presence d'``Await``.

Usage :
    python -u _objectives_units.py > _objectives_units.md
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_objectives_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

RX_BASE = re.compile(
    r"^\s*(?:public|internal)?\s*(?:sealed\s+|abstract\s+|partial\s+)*"
    r"class\s+(\w+)\s*:\s*([\w<>,\. ]+)", re.M)
RX_PORT = re.compile(
    r"(ValueInput|ValueOutput|ControlInput|ControlOutput)\s+<(\w+)>k__BackingField;\s*"
    r"//Field offset:\s*(0x[0-9A-Fa-f]+)")

rows = []
for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) < 3:
        continue
    name, kind, rel = parts
    if kind != "class":
        continue
    text = open(os.path.join(DIFF, rel), encoding="utf-8-sig",
                errors="replace").read()
    m = RX_BASE.search(text)
    if not m:
        continue
    name2, bases = m.group(1), m.group(2)
    if name2 != name:
        continue
    base = bases.split(",")[0].strip()
    if base not in ("Unit", "WaitUnit"):
        continue
    ports = ["%s %s@%d" % (t, n, int(o, 16)) for t, n, o in RX_PORT.findall(text)]
    await_ = "Await" in text
    rows.append((name, base, ports, await_))

print("| Unite | Base | Ports (offset) | Await |")
print("|---|---|---|---|")
for name, base, ports, await_ in rows:
    print("| `%s` | `%s` | %s | %s |" % (
        name, base, " ; ".join(ports) if ports else "—",
        "oui" if await_ else "non"))
print("\n<!-- %d unites -->" % len(rows))