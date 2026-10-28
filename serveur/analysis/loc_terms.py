import json
from pathlib import Path

ROOT = Path(r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6")
DATA = json.loads((ROOT / "Assets/App/Resources/Localization/localization.json").read_text(encoding="utf-8"))
terms = ["loadout", "deck", "collection", "quests", "shop", "store", "leaderboard", "season", "level"]
for table, tb in DATA["tables"].items():
    for key, values in tb["keys"].items():
        en = ((values or {}).get("en-US") or "").strip()
        if not en or len(en) > 60:
            continue
        low = en.lower()
        if any(t in low for t in terms):
            fr = ((values or {}).get("fr-FR") or "").strip()
            print(f"{table:16s} {key:34s} en={en!r:40s} fr={fr!r}")
