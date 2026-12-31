"""Extrait les litteraux CLI de `global-metadata.dat` (preuve pour RGame/11).

Usage : python -u _replay_cli_strings.py
"""
import re

P = (r"E:\Battle Aces (Beta)\default\Battle Aces_Data"
     r"\il2cpp_data\Metadata\global-metadata.dat")

WANT = [b"-replay", b"replayFiles", b"ReplayFiles", b"ReplaySmokeTest",
        b"ReplayStartFrame", b"ReplayEndFrame", b"replay"]


def strings_near(b, pos, before=120, after=200):
    chunk = b[max(0, pos - before):pos + after]
    out = []
    for m in re.finditer(rb"[\x20-\x7e]{3,}", chunk):
        out.append(m.group(0).decode("ascii"))
    return out


def main():
    b = open(P, "rb").read()
    seen = set()
    for w in WANT:
        start = 0
        while True:
            i = b.find(w, start)
            if i < 0:
                break
            start = i + 1
            key = (w, i)
            if key in seen:
                continue
            seen.add(key)
            print("=" * 70)
            print("%r @ %d" % (w.decode(), i))
            for s in strings_near(b, i):
                print("   ", s)


if __name__ == "__main__":
    main()