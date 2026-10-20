"""Liste les replays disponibles avec leur build / carte / date.

Un .rep = GameData complet serialise par la version qui a enregistre la partie.
Le client actuel est build 37822 ; si un replay plus recent existe, c'est une
meilleure source de GameData (moins de derive de schema).
"""
import glob
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import replay_dec as rd

FOLDER = os.path.expanduser(
    r"~\AppData\LocalLow\Uncapped Games\Battle Aces\AutoSaveReplays")


def main():
    rows = []
    for path in sorted(glob.glob(os.path.join(FOLDER, "*.rep"))):
        try:
            rep = rd.load_replay(path)
            gd = rep.game_data
            rows.append((gd.version_build, len(rep.input_actions),
                         gd.map.display_name if gd.HasField("map") else "?",
                         os.path.basename(path),
                         os.path.getmtime(path)))
        except Exception as e:
            rows.append((-1, -1, "ERREUR %s" % e, os.path.basename(path), 0))
    by_build = {}
    for b, nf, mp, name, mt in rows:
        by_build.setdefault(b, []).append(name)
    print("replays : %d" % len(rows))
    print("\n=== builds ===")
    for b in sorted(by_build, reverse=True):
        names = by_build[b]
        print("build %-6s : %3d replay(s)  ex: %s" % (b, len(names), names[0]))
    print("\n=== 5 plus recents (mtime) ===")
    for b, nf, mp, name, mt in sorted(rows, key=lambda r: r[4], reverse=True)[:5]:
        import datetime
        print("build %-6s frames=%-6s carte=%-18s %s  (%s)" % (
            b, nf, mp, name, datetime.datetime.fromtimestamp(mt).strftime("%Y-%m-%d %H:%M")))
    print("\n=== 5 plus anciens ===")
    for b, nf, mp, name, mt in sorted(rows, key=lambda r: r[4])[:5]:
        import datetime
        print("build %-6s frames=%-6s carte=%-18s %s  (%s)" % (
            b, nf, mp, name, datetime.datetime.fromtimestamp(mt).strftime("%Y-%m-%d %H:%M")))


if __name__ == "__main__":
    main()
