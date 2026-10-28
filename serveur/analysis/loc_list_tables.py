import json
from pathlib import Path

ROOT = Path(r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6")
DATA = json.loads((ROOT / "Assets/App/Resources/Localization/localization.json").read_text(encoding="utf-8"))

for table in ["PlayMain", "GameMode", "Shop", "Quests", "Cosmetics", "GlobalUI", "Menu"]:
    print("=" * 30, table)
    for key, values in DATA["tables"][table]["keys"].items():
        en = (values or {}).get("en-US", "")
        fr = (values or {}).get("fr-FR", "")
        if len(en) > 90:
            en = en[:87] + "..."
        if len(fr) > 90:
            fr = fr[:87] + "..."
        print(f"{key:40s} | {en!r:60s} | {fr!r}")
