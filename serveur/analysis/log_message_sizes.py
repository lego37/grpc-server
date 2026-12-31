"""Mesure la taille des messages echangees dans front_emu.log.

Le journal ecrit chaque message en texte protobuf sur une ligne (ou tronque
avec un marqueur « …[N octets] » pour les messages de partie). Ce script
reconstruit, pour chaque direction, la taille de cette representation texte :

    >>>  serveur -> client
    <<<  client -> serveur

La taille texte est un majorant confortable de la taille binaire sur le fil
(les noms de champs et les espaces disparaissent a l'encodage). Elle suffit
donc a verifier qu'on reste loin des limites gRPC (4 Mo cote client,
64 Mo cote serveur).

Usage :
    python log_message_sizes.py [front_emu.log] [--start-line N]
                                [--top 5] [--limit-bytes 4194304]
"""
import argparse
import re

LINE_RE = re.compile(r"^\[(\d\d):(\d\d):(\d\d)\]\s+(.*)$")
MARK_RE = re.compile(r"…\[(\d+) octets\]\s*$")


def text_size(rest):
    """Taille du texte du message, en tenant compte du marqueur de troncature."""
    m = MARK_RE.search(rest)
    if m:
        return int(m.group(1))
    return len(rest)


def main():
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument("path", nargs="?", default="front_emu.log")
    ap.add_argument("--start-line", type=int, default=1,
                    help="premiere ligne a analyser (1 = debut du fichier)")
    ap.add_argument("--top", type=int, default=5,
                    help="nombre de plus gros messages affiches (defaut 5)")
    ap.add_argument("--limit-bytes", type=int, default=4 * 1024 * 1024,
                    help="limite a comparer, en octets (defaut 4 Mio, "
                         "limite cote client)")
    args = ap.parse_args()

    rows = []
    counts = {"in": 0, "out": 0}
    with open(args.path, "r", encoding="utf-8", errors="replace") as fh:
        for lineno, line in enumerate(fh, 1):
            if lineno < args.start_line:
                continue
            m = LINE_RE.match(line)
            if not m:
                continue
            hh, mm, ss, rest = m.groups()
            if rest.startswith("<<<"):
                direction, body = "in", rest[3:]
                if body.startswith("GAME"):
                    body = body[4:]
            elif rest.startswith(">>>"):
                direction, body = "out", rest[3:]
                if body.startswith("GAME"):
                    body = body[4:]
            else:
                continue
            body = body.strip()
            # Les lignes "frame N du serveur ..." ne sont pas des messages.
            if not body or body.startswith("frame "):
                continue
            counts[direction] += 1
            rows.append((text_size(body), direction, lineno,
                         "%s:%s:%s" % (hh, mm, ss), body[:90]))

    print("analyse a partir de la ligne", args.start_line)
    print("messages : entrant=%d sortant=%d" % (counts["in"], counts["out"]))
    for direction, label in (("in", "entrant (client -> serveur)"),
                             ("out", "sortant (serveur -> client)")):
        subset = [r for r in rows if r[1] == direction]
        if not subset:
            print("%s : aucun message" % label)
            continue
        subset.sort(reverse=True)
        biggest = subset[0]
        print("%s : max=%d octets (ligne %d, %s)"
              % (label, biggest[0], biggest[2], biggest[3]))
        for size, _, lineno, stamp, preview in subset[:args.top]:
            print("   %7d  L%-8d %s  %s" % (size, lineno, stamp, preview))
    if rows:
        overall = max(r[0] for r in rows)
        print("maximum global : %d octets, soit %.2f %% de la limite %d"
              % (overall, 100.0 * overall / args.limit_bytes,
                 args.limit_bytes))
        print("marge : facteur %.0f" % (args.limit_bytes / float(overall)))


if __name__ == "__main__":
    main()
