"""Diff textuel : GameConfig servie (pipeline reel) vs GameConfig locale du client."""
import os
import sys
import difflib

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from google.protobuf import text_format
import replay_dec as rd

HERE = os.path.dirname(os.path.abspath(__file__))

MODE = 3
BUILD = "37822"
API = 32


def as_text(m):
    return text_format.MessageToString(m, as_utf8=True, indent=0).splitlines()


def main():
    which = sys.argv[1] if len(sys.argv) > 1 else "client_game_config_2.pb"
    rep = rd.load_replay(rd.newest_replay(min_frames=1000))
    served = rd.build_game_data(rep.game_data, mode=MODE, client_build=BUILD, api_major=API).game_config
    cli = rd.mk("game_pb.GameConfig")
    cli.ParseFromString(open(os.path.join(HERE, which), "rb").read())

    print("=== listes : comptage ===")
    for f in served.DESCRIPTOR.fields:
        if not f.is_repeated:
            continue
        print("  %-26s servi=%-5d client=%-5d  %s"
              % (f.name, len(getattr(served, f.name)), len(getattr(cli, f.name)),
                 "OK" if len(getattr(served, f.name)) == len(getattr(cli, f.name)) else "<<< ECART"))

    a, b = as_text(served), as_text(cli)
    print("")
    print("=== lignes : servi=%d client=%d ===" % (len(a), len(b)))
    sm = difflib.SequenceMatcher(None, a, b, autojunk=False)
    n = 0
    for tag, i1, i2, j1, j2 in sm.get_opcodes():
        if tag == "equal":
            continue
        n += 1
        if n > 40:
            continue
        print("  --- %s (servi %d..%d | client %d..%d)" % (tag, i1, i2, j1, j2))
        for L in a[i1:i2][:12]:
            print("    - %s" % L)
        for L in b[j1:j2][:12]:
            print("    + %s" % L)
    print("  (total blocs differents : %d)" % n)


if __name__ == "__main__":
    main()
