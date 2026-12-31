"""Fige la liste LOT-10 (IA managée).

Combine le namespace ``Uncapped.AI`` (22 types) et les types runtime/authoring
`Uncapped` qui chargent ou convertissent ces règles.

Sortie : ``_ai_types.txt``.
"""
import os
import re

DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"
OUT_DIR = os.path.dirname(os.path.abspath(__file__))

RUNTIME = [
    "AIProfile.cs", "AIProfileTable.cs", "AIProfileByWeight.cs",
    "AIProfilesByGameMode.cs", "AIProvingGroundsProfile.cs",
    "AIFuzzyTuning.cs", "AIManagementConfigDefinition.cs",
    "AIConfigDefinition.cs", "AICharacter.cs", "AICharacterTable.cs",
    "AICharacterDefinition.cs", "AIDeck.cs", "AIDeckPreset.cs",
    "AIDeckPresetDefinition.cs", "AIDeckPresetTable.cs",
    "AICheatModifier.cs", "AICheatModifierByDifficultyLevel.cs",
    "AICheatModifierByRating.cs", "AICosmeticCollection.cs",
    "AIPlayerNameManagementConfigDefinition.cs", "AIDifficultyCategory.cs",
    "AIRating.cs", "AIType.cs", "AIStatus.cs", "AIS_EnabledConfig.cs",
    "AIManager.cs", "AIPlayer.cs", "AIPlayerProcess.cs", "AIProgram.cs",
    "AIUnitDataFloat.cs", "AIUnitDataTag.cs", "AIFuzzyInfoBuffer.cs",
    "RuleEntry`1.cs", "RulesList`1.cs", "TacticalGroupCrispOutput.cs",
]

AI_DIR = "RGame/Uncapped/AI"
FILES = [AI_DIR + "/" + n for n in sorted(os.listdir(os.path.join(DIFF, AI_DIR)))
         if n.endswith(".cs")]
FILES += ["RGame/Uncapped/" + n for n in RUNTIME]

RX_TYPE = re.compile(
    r"^(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)

rows = []
for rel in FILES:
    path = os.path.join(DIFF, rel)
    if not os.path.exists(path):
        continue
    text = open(path, encoding="utf-8-sig", errors="replace").read()
    for tm in RX_TYPE.finditer(text):
        if tm.group(2).startswith("<"):
            continue
        rows.append((tm.group(2), tm.group(1), rel))

rows.sort(key=lambda r: (r[0], r[2]))
with open(os.path.join(OUT_DIR, "_ai_types.txt"), "w",
          encoding="utf-8", newline="\n") as fh:
    for name, kind, rel in rows:
        fh.write("%s\t%s\t%s\n" % (name, kind, rel))

print(len(rows), "types ->", os.path.join(OUT_DIR, "_ai_types.txt"))
for name, kind, rel in rows:
    print("%-46s %-9s %s" % (name, kind, rel))