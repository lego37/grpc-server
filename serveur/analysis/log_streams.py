"""Analyse la concurrence des flux gRPC dans front_emu.log.

Le serveur Python utilise un ThreadPoolExecutor de 8 threads par defaut et
chaque flux bidi (FrontConnection, DiscoveryConnection, GameConnection) occupe
un thread tant qu'il est ouvert. Ce script reconstruit le nombre de flux
simultanes a partir des lignes "=== ... ouverte / fermee" et signale les
periodes ou la limite est atteinte.

Le journal contient plusieurs executions du serveur : passer --start-line avec
le numero de la derniere ligne "FrontEmu ecoute sur" pour ne compter que la
session courante (sinon les flux laisses ouverts par un arret precedent
faussent le total).

Usage :
    python log_streams.py [front_emu.log] [--start-line N] [--limit 8]
"""
import argparse
import re
from collections import Counter

EVENTS = (
    ("FrontConnection ouverte", "front", +1),
    ("FrontConnection fermee", "front", -1),
    ("DiscoveryConnection ouverte", "discovery", +1),
    ("DiscoveryConnection fermee", "discovery", -1),
    ("GameConnection ouverte", "game", +1),
    ("GameConnection fermee", "game", -1),
)

LINE_RE = re.compile(r"^\[(\d\d):(\d\d):(\d\d)\]\s+(.*)$")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("path", nargs="?", default="front_emu.log")
    ap.add_argument("--start-line", type=int, default=1,
                    help="premiere ligne a analyser (1 = debut du fichier)")
    ap.add_argument("--limit", type=int, default=8,
                    help="seuil d'alerte (workers du serveur)")
    args = ap.parse_args()

    active = Counter()
    max_active = 0
    max_line = None
    over = []
    counts = Counter()
    with open(args.path, "r", encoding="utf-8", errors="replace") as fh:
        for lineno, line in enumerate(fh, 1):
            if lineno < args.start_line:
                continue
            m = LINE_RE.match(line)
            if not m:
                continue
            hh, mm, ss, rest = m.groups()
            sec = int(hh) * 3600 + int(mm) * 60 + int(ss)
            for needle, kind, delta in EVENTS:
                if needle in rest:
                    active[kind] += delta
                    counts[kind] += 1
                    break
            else:
                continue
            total = sum(active.values())
            if total > max_active:
                max_active = total
                max_line = (lineno, line.strip(), dict(active))
            if total >= args.limit:
                over.append((lineno, sec, total, dict(active), rest.strip()))

    print("analyse a partir de la ligne", args.start_line)
    print("evenements :", dict(counts))
    print("flux maximum simultane :", max_active)
    if max_line:
        print("  ligne", max_line[0], max_line[1])
        print("  detail", max_line[2])
    print("evenements >= %d flux : %d" % (args.limit, len(over)))
    for lineno, sec, total, detail, rest in over[:40]:
        print("  L%-8d %02d:%02d:%02d total=%d %s | %s" % (
            lineno, sec // 3600, sec % 3600 // 60, sec % 60, total,
            detail, rest))
    if len(over) > 40:
        print("  ... %d de plus" % (len(over) - 40))
    print("solde ouvert - ferme :", dict(active))


if __name__ == "__main__":
    main()
