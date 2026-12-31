import json
import sys

path = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0_level2_u6\Assets\App\Resources\Localization\localization.json"
data = json.load(open(path, encoding="utf-8"))
needles = ["QUIT", "Options", "Loadout", "Cosmetics", "Friends", "SHOP", "Custom Game",
           "Game Title", "Closed Beta", "Collection", "Daily Quests", "Uncapped TV",
           "Watching Now", "Progress", "Season", "Level", "Play", "Practice"]
found = 0
for table, tb in data["tables"].items():
    for key, values in tb["keys"].items():
        en = (values or {}).get("en-US", "")
        for needle in needles:
            if en.strip().lower() == needle.lower():
                fr = (values or {}).get("fr-FR", "")
                print(f"{table:16s} {key:28s} en={en!r:26s} fr={fr!r}")
                found += 1
                break
print(f"trouves={found}")
