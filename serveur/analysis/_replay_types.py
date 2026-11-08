"""Fige la liste LOT-16 (replay et spectateur).

Types encore absents de la documentation (le reste du replay est deja couvert
par HDRP/10 et RGame/09).

Sortie : _replay_types.txt
"""
import os

HERE = os.path.dirname(os.path.abspath(__file__))

# (nom, genre, chemin relatif a DiffableCs)
TYPES = [
    ("SpectatorPlaybackScalar", "class", "RGame/Uncapped/SpectatorPlaybackScalar.cs"),
    ("UIObserverContent", "class", "RGame/Uncapped/UIObserverContent.cs"),
    ("SpectatedPlayerOption", "class", "RGame/Uncapped/UIInGameReplayController.cs"),
]

with open(os.path.join(HERE, "_replay_types.txt"), "w", encoding="utf-8",
          newline="\n") as fh:
    for name, kind, rel in TYPES:
        fh.write("%s\t%s\t%s\n" % (name, kind, rel))

print(len(TYPES), "types ->", os.path.join(HERE, "_replay_types.txt"))