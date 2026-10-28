import difflib
import json
import re
from pathlib import Path

ROOT = Path(r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6")
DATA = json.loads((ROOT / "Assets/App/Resources/Localization/localization.json").read_text(encoding="utf-8"))
TEXT_RE = re.compile(r"^\s*m_text:\s*(.*?)\s*$", re.MULTILINE)


def placeholders(prefab: str) -> list[str]:
    text = (ROOT / "Assets" / prefab).read_text(encoding="utf-8-sig", errors="replace")
    out, seen = [], set()
    for raw in TEXT_RE.findall(text):
        raw = raw.strip()
        if len(raw) >= 2 and raw[0] == "'" and raw[-1] == "'":
            raw = raw[1:-1].replace("''", "'")
        if raw.upper().startswith("[PH]") and raw not in seen:
            seen.add(raw)
            out.append(raw)
    return out


def clean(ph: str) -> str:
    return re.sub(r"^\[ph\]\s*", "", ph, flags=re.IGNORECASE).strip()


def candidates(term: str):
    term_l = term.lower().strip(" :.!?")
    scored = []
    for table, tb in DATA["tables"].items():
        for key, values in tb["keys"].items():
            en = (values or {}).get("en-US", "")
            if not en:
                continue
            en_l = en.lower().strip(" :.!?")
            ratio = difflib.SequenceMatcher(None, term_l, en_l).ratio()
            if term_l in en_l or en_l in term_l:
                ratio = max(ratio, 0.85)
            if ratio >= 0.62:
                scored.append((ratio, table, key, en, (values or {}).get("fr-FR", "")))
    scored.sort(reverse=True)
    return scored[:4]


for prefab in ["MainMenu.prefab"]:
    print("=" * 100)
    print(prefab)
    for ph in placeholders(prefab):
        term = clean(ph)
        print(f"\n{ph!r}  ->  {term!r}")
        for ratio, table, key, en, fr in candidates(term):
            print(f"   {ratio:.2f} {table}/{key}  en={en!r} fr={fr!r}")
