import re, json
from pathlib import Path
from collections import Counter, defaultdict

root = Path(r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets")
d = json.load(open("_ui_visual_inventory.json", encoding="utf-8"))
mats = [m for m in d["materials"]["items"] if m["refs"] > 0 and m.get("path")]

sh = {}
for p in root.rglob("*.shader"):
    meta = Path(str(p) + ".meta")
    if not meta.is_file():
        continue
    g = re.search(r"^guid: ([0-9a-f]{32})", meta.read_text(encoding="utf-8-sig", errors="replace"), re.M)
    n = re.search(r'^Shader\s+"([^"]+)"', p.read_text(encoding="utf-8-sig", errors="replace"), re.M)
    if g:
        sh[g.group(1)] = (n.group(1) if n else "?", str(p.relative_to(root)))

cat = {}
for line in Path("_catalog_guid_addr.tsv").read_text(encoding="utf-8", errors="replace").splitlines():
    if "\t" in line:
        g, a = line.split("\t", 1)
        cat[g] = a

by = defaultdict(list)
counts = Counter()
for m in mats:
    p = root / m["path"]
    t = p.read_text(encoding="utf-8-sig", errors="replace")
    g = re.search(r"m_Shader: \{fileID: -?\d+, guid: ([0-9a-f]{32})", t)
    if not g:
        continue
    n, path = sh.get(g.group(1), ("MISSING", g.group(1)))
    counts[n] += 1
    by[n].append((m["refs"], m["name"], cat.get(g.group(1))))

print("UI materials", len(mats))
for n, c in counts.most_common():
    print("==", n, c)
    for refs, name, addr in sorted(by[n], reverse=True)[:8]:
        print("  %4d %-45s %s" % (refs, name, addr or "(shader non addressable)"))

print("--- shader catalog ---")
seen = set()
for m in mats:
    t = (root / m["path"]).read_text(encoding="utf-8-sig", errors="replace")
    g = re.search(r"m_Shader: \{fileID: -?\d+, guid: ([0-9a-f]{32})", t)
    if not g or g.group(1) in seen:
        continue
    seen.add(g.group(1))
    n, path = sh.get(g.group(1), ("MISSING", g.group(1)))
    print(n, "|", path, "|", cat.get(g.group(1), "(non addressable)"))
