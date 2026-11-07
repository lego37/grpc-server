"""Decouverte des types d'animation (LOT-06).

Scanne DiffableCs (assemblies RGame*) et liste les types dont le nom contient un
mot-cle animation, dans le namespace ``Uncapped``.
"""
import collections
import os
import re

DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"
RX_NS = re.compile(r"^\s*namespace\s+([A-Za-z0-9_.`]+)", re.M)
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
for directory in os.listdir(DIFF):
    if not directory.startswith("RGame"):
        continue
    root = os.path.join(DIFF, directory)
    for dirpath, _dn, files in os.walk(root):
        for name in files:
            if not name.endswith(".cs"):
                continue
            path = os.path.join(dirpath, name)
            text = open(path, encoding="utf-8-sig", errors="replace").read()
            m = RX_NS.search(text)
            ns = m.group(1) if m else "(global)"
            if ns != "Uncapped":
                continue
            for tm in RX_TYPE.finditer(text):
                if RX_NAME.search(tm.group(2)):
                    rows.append((tm.group(2), tm.group(1),
                                 os.path.relpath(path, DIFF)))

rows.sort()
for t, k, p in rows:
    print("%-46s %-9s %s" % (t, k, p))
print("TOTAL", len(rows))