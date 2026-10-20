"""Reconstruit la table touche -> action depuis analysis/actions_strings.txt.

Le dump brut est produit par dump_actions_raw.py (chaines de l'asset
PlayerActions.inputactions, dans l'ordre de serialisation). L'ordre y est :

    <Keyboard>/q            <- chemin de la touche
    Keyboard&Mouse          <- schema de controle
    FirstCoreUnit           <- NOM DE L'ACTION
    a098e786-....           <- guid du binding

On produit une table lisible (action -> touches) + un fichier TSV.

    python parse_inputactions.py            (ecrit keybindings.txt + .tsv)
"""
import re

SRC = r"E:\Battle Aces (Beta)\work\serveur\analysis\actions_strings.txt"
OUT_TXT = r"E:\Battle Aces (Beta)\work\serveur\analysis\keybindings.txt"
OUT_TSV = r"E:\Battle Aces (Beta)\work\serveur\analysis\keybindings.tsv"

GUID = re.compile(r"^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$")

lines = []
with open(SRC, "r", encoding="utf-16", errors="replace") as f:
    for line in f:
        line = line.strip("\n")
        m = re.match(r"^0x([0-9a-f]+) (.*)$", line)
        if m:
            lines.append(m.group(2))

pairs = []
i = 0
while i < len(lines):
    s = lines[i]
    if s.startswith("<") and "/" in s:
        path = s
        scheme = lines[i + 1] if i + 1 < len(lines) else ""
        action = lines[i + 2] if i + 2 < len(lines) else ""
        guid = lines[i + 3] if i + 3 < len(lines) else ""
        if GUID.match(guid):
            pairs.append((action, path, scheme))
            i += 4
            continue
        if GUID.match(action):
            # binding sans nom d'action devant (composite) : on garde le chemin
            pairs.append(("?", path, scheme))
            i += 3
            continue
        i += 1
        continue
    i += 1

by_action = {}
for action, path, scheme in pairs:
    by_action.setdefault(action, []).append((path, scheme))

order = []
for action, _p, _s in pairs:
    if action not in order:
        order.append(action)


def pretty(path):
    p = path
    if p.startswith("<Keyboard>/"):
        return p[len("<Keyboard>/"):]
    if p.startswith("<Mouse>/"):
        return "souris:" + p[len("<Mouse>/"):]
    if p.startswith("<Gamepad>/"):
        return "manette:" + p[len("<Gamepad>/"):]
    return p


with open(OUT_TXT, "w", encoding="utf-8") as f:
    f.write("TOUCHES DU JEU (asset PlayerActions.inputactions, build 37822)\n")
    f.write("=" * 66 + "\n\n")
    for action in order:
        keys = by_action[action]
        txt = ", ".join("%s [%s]" % (pretty(p), s) for p, s in keys)
        f.write("%-34s %s\n" % (action, txt))

with open(OUT_TSV, "w", encoding="utf-8") as f:
    f.write("action\ttouche\tschema\n")
    for action in order:
        for p, s in by_action[action]:
            f.write("%s\t%s\t%s\n" % (action, pretty(p), s))

print("actions :", len(order), "| bindings :", len(pairs))
for action in order:
    print("%-34s %s" % (action, ", ".join(pretty(p) for p, _s in by_action[action])))
