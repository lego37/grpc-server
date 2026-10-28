import re
from pathlib import Path

ASSETS = Path(r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets")
TEXT_RE = re.compile(r"^\s*m_text:\s*(.*?)\s*$", re.MULTILINE)


def dump(path: Path):
    text = path.read_text(encoding="utf-8-sig", errors="replace")
    values = []
    for raw in TEXT_RE.findall(text):
        raw = raw.strip()
        if len(raw) >= 2 and raw[0] == "'" and raw[-1] == "'":
            raw = raw[1:-1].replace("''", "'")
        values.append(raw)
    placeholders = [v for v in values if v.upper().startswith("[PH]")]
    others = [v for v in values if not v.upper().startswith("[PH]") and v.strip()]
    print(f"== {path.name}: textes={len(values)} placeholders={len(placeholders)} autres={len(others)}")
    seen = set()
    for v in placeholders:
        if v in seen:
            continue
        seen.add(v)
        print("  PH  " + repr(v))
    seen_other = set()
    for v in others:
        if v in seen_other:
            continue
        seen_other.add(v)
        print("  TXT " + repr(v))


for name in ["MainMenu.prefab", "UIInGameContent.prefab"]:
    dump(ASSETS / name)
