"""Fige la liste LOT-06 (animation) : types ``Uncapped`` de l'assembly ``RGame``.

Scan de ``DiffableCs/RGame/Uncapped/`` (hors sous-namespaces UI/Systems) dont le
nom contient un mot-cle animation.

Sortie : ``_anim_types.txt`` (nom<TAB>genre<TAB>fichier).
"""
import os
import re

DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"
ROOT = os.path.join(DIFF, "RGame", "Uncapped")
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "_anim_types.txt")

RX_TYPE = re.compile(
    r"^\s*(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)
RX_NAME = re.compile(r"Animation|Animancer|Clip|Timeline|TriggerEvent|"
                     r"AnimatorParameter|AnimAttack|SoundClip|AudioContainerPlayable|"
                     r"OneOff|EventClipIndex|SyncAnimation|MixerClip|"
                     r"CullAnimation|VFXAnimation|CommonAnimation|UnitAnimation|"
                     r"EventOwnerAnimation|IAnimation|IClipConfig|IEventOwnerAnimation")

rows = []
for dirpath, dirnames, files in os.walk(ROOT):
    dirnames[:] = [d for d in dirnames if d not in ("UI", "Systems", "Signals")]
    for name in files:
        if not name.endswith(".cs"):
            continue
        path = os.path.join(dirpath, name)
        text = open(path, encoding="utf-8-sig", errors="replace").read()
        for tm in RX_TYPE.finditer(text):
            if RX_NAME.search(tm.group(2)):
                rows.append((tm.group(2), tm.group(1),
                             os.path.relpath(path, DIFF)))

rows.sort()
with open(OUT, "w", encoding="utf-8", newline="\n") as fh:
    for t, k, p in rows:
        fh.write("%s\t%s\t%s\n" % (t, k, p))
print(len(rows), "types ->", OUT)
for t, k, p in rows:
    print("%-46s %-9s %s" % (t, k, p))