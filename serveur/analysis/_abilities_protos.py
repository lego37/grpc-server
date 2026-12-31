"""Extrait les messages protobuf GamePb lies aux capacites/combat.

Sortie : nom du message, champs (nom, numero, type C#), pour les fichiers
GamePb dont le nom contient un mot-cle capacite/combat.

Usage :
    python -u _abilities_protos.py > _abilities_protos.txt
"""
import glob
import os
import re

SRC = r"E:\Battle Aces (Beta)\work\DiffableCs\RGame.Generated\GamePb"
RX_KEY = re.compile(r"([A-Za-z0-9_]+)FieldNumber\s*=\s*(\d+)")
RX_FIELD = re.compile(
    r"^\s*(private|public|protected|internal)\s+([A-Za-z0-9_<>.\[\], `]+?)\s+"
    r"([A-Za-z0-9_]+)_\s*;")

KEYS = ("Ability", "StatusEffect", "Attack", "Action", "Worker", "Upgrade",
        "Despawn", "EnterTarget", "ExitTarget", "LoadTarget", "Unload",
        "Move", "Patrol", "RallyPoint", "SelfDestruct", "PlaceUnit",
        "SpawnWorker", "Setup", "Target", "Projectile", "Modifier", "Charges",
        "ResourceCost", "Prerequisite")

files = []
for path in sorted(glob.glob(os.path.join(SRC, "*.cs"))):
    base = os.path.basename(path)[:-3]
    if any(k in base for k in KEYS):
        files.append((base, path))

print("// %d messages GamePb" % len(files))
for base, path in files:
    text = open(path, encoding="utf-8-sig", errors="replace").read()
    keys = {k: n for k, n in RX_KEY.findall(text)}
    print("===== %s =====" % base)
    for raw in text.splitlines():
        s = raw.strip()
        if "FieldNumber = " in s:
            print("  N " + s)
        m = RX_FIELD.match(raw)
        if m:
            print("  F %s %s" % (m.group(2).strip(), m.group(3)))
    # enums
    for m in re.finditer(r"public enum (\w+)\s*\{([^}]*)\}", text, re.S):
        print("  E %s %s" % (m.group(1), " ".join(m.group(2).split())))
    print()