# Extrait un resume compact de front_emu.log : une ligne par message, sans le
# corps protobuf. Sert a voir la chronologie (menu -> file -> partie -> fin).
#   python analysis/log_timeline.py front_emu.log [debut=06:50] [fin]
import re
import sys

CHEMIN = sys.argv[1]
DEBUT = sys.argv[2] if len(sys.argv) > 2 else ""
FIN = sys.argv[3] if len(sys.argv) > 3 else "99"

PAT = re.compile(r"^\[(\d\d:\d\d:\d\d)\] (<<<|>>>)(\w*) ?(\w*) ?\{? ?(.*)$")


def resume(reste):
    """Garde les champs interessants, coupe les gros blocs."""
    interet = ("game_mode", "region", "queue", "reason", "status", "error",
               "lobby_status", "matchmaking", "player_name", "state")
    bouts = []
    for mot in interet:
        for m in re.finditer(r"\b" + mot + r"\w*: (\"[^\"]*\"|[-\w.]+)", reste):
            bouts.append(m.group(0))
            if len(bouts) > 8:
                break
    return " ".join(bouts)[:220]


for ligne in open(CHEMIN, encoding="utf-8", errors="replace"):
    m = PAT.match(ligne.rstrip("\n"))
    if not m:
        continue
    h, sens, ctx, nom, reste = m.groups()
    if not (DEBUT <= h <= FIN):
        continue
    if not nom:
        nom = reste.split("{")[0].split()[0] if reste else "?"
    if nom in ("frame", "player_input"):
        continue
    print("%s %s %-34s %s" % (h, sens, nom, resume(reste)))
