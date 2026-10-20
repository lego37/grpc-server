import re, sys, os
P = r"E:\Battle Aces (Beta)\work\serveur\analysis\proto"

def blocks(path, names):
    txt = open(path, encoding="utf-8").read().splitlines()
    want = set(names)
    out, cur, keep = [], None, False
    for ln in txt:
        m = re.match(r"^(message|enum|service)\s+(\w+)", ln)
        if m:
            if cur and keep:
                out.append((cur, keep_lines))
            cur, keep, keep_lines = m.group(2), m.group(2) in want, []
        if cur is not None:
            keep_lines.append(ln)
    if cur and keep:
        out.append((cur, keep_lines))
    return out

if __name__ == "__main__":
    path = os.path.join(P, sys.argv[1] + ".recovered.proto")
    for name, lines in blocks(path, sys.argv[2:]):
        print("\n".join(lines))
        print()
