import re
from pathlib import Path

root = Path(r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets")
guids = {
    "86f2a700d9e401f4eb97e43f5e04deb8": [],
    "176aff3f8aa67e64ebfb2dcbb9209e11": [],
    "2402c73be7ff26842a7a207e919cc2a4": [],
}

for p in root.rglob("*.prefab"):
    t = p.read_text(encoding="utf-8-sig", errors="replace")
    for g in guids:
        if g not in t:
            continue
        for m in re.finditer(g, t):
            start = t.rfind("--- !u!1 &", 0, m.start())
            name = "?"
            if start >= 0:
                block = t[start:start + 500]
                nm = re.search(r"^  m_Name: (.*)$", block, re.M)
                if nm:
                    name = nm.group(1)
            # find the component block start before reference
            cstart = t.rfind("--- !u!", 0, m.start())
            comp = t[cstart:cstart + 400].splitlines()[0] if cstart >= 0 else "?"
            guids[g].append((p.name, name, comp))

for g, rows in guids.items():
    print("==", g, len(rows))
    seen = set()
    for row in rows:
        if row in seen:
            continue
        seen.add(row)
        print("  ", row)
