"""Table Markdown des 57 types LOT-10.

Usage :
    python -u _ai_table.py
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_ai_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

RX_FIELD = re.compile(
    r"^\t(?:public|private|protected|internal)\s+(?:static\s+|readonly\s+|const\s+)*"
    r"([\w<>\[\],\.` ]+?)\s+([\w<>`]+);\s*//Field offset:\s*(0x[0-9A-Fa-f]+)")

RULE_NAMES = {
    "HQRule", "UnitRule", "UnitAbilityRule", "TacticalGroupRule",
    "HQRuleEntries", "TacticalGroupRuleEntries",
    "HQRules", "UnitRules", "UnitAbilityRules", "TacticalGroupRules",
    "AIProfileObject", "AIProfileOrganizer",
    "HQRuleGroup", "HQRuleInlineGroup", "HQRuleSingle",
    "UnitRuleGroup", "UnitRuleSingle", "UnitAbilityRuleGroup",
    "TacticalRuleGroup",
}
RULE_MODEL = {"RuleEntry", "RulesList", "TacticalGroupCrispOutput"}
PROFILE = {"AIProfile", "AIProfileTable", "AIProfileByWeight",
           "AIProfilesByGameMode", "AIProvingGroundsProfile"}
CONFIG = {"AIConfigDefinition", "AIManagementConfigDefinition"}
CHARACTER = {"AICharacter", "AICharacterTable", "AICharacterDefinition"}
DECK = {"AIDeck", "AIDeckPreset", "AIDeckPresetDefinition", "AIDeckPresetTable"}
CHEAT = {"AICheatModifier", "AICheatModifierByDifficultyLevel",
         "AICheatModifierByRating"}
MISC = {"AICosmeticCollection", "AIPlayerNameManagementConfigDefinition"}
TYPES_ENUM = {"AIDifficultyCategory", "AIType", "AIStatus",
              "AIS_EnabledConfig", "AIUnitDataFloat", "AIUnitDataTag", "AIRating"}
RUNTIME = {"AIFuzzyTuning", "AIManager", "AIPlayer", "AIPlayerProcess",
           "AIProgram", "AIFuzzyInfoBuffer"}


def family(name, kind):
    if kind == "interface":
        return "Interface"
    if kind == "enum":
        return "Enum"
    if name in RULE_NAMES:
        return "Règles et organisers"
    if name in RULE_MODEL:
        return "Modèle de règle"
    if name in PROFILE:
        return "Profil"
    if name in CONFIG:
        return "Configuration"
    if name in CHARACTER:
        return "Personnage"
    if name in DECK:
        return "Deck"
    if name in CHEAT:
        return "Triche"
    if name in MISC:
        return "Apparence / noms"
    if name in TYPES_ENUM:
        return "Types et états"
    if name in RUNTIME:
        return "Runtime et lien natif"
    return "Divers"


rows = []
for line in open(TYPES, encoding="utf-8"):
    parts = line.rstrip("\n").split("\t")
    if len(parts) < 3:
        continue
    name, kind, rel = parts
    text = open(os.path.join(DIFF, rel), encoding="utf-8-sig", errors="replace").read()
    fields = []
    for raw in text.splitlines():
        m = RX_FIELD.match(raw)
        if m:
            fields.append("%s:%s@%s" % (m.group(2), m.group(1).strip(), m.group(3)))
    rows.append((name, kind, rel, family(name, kind), fields))

rows.sort(key=lambda r: (r[3], r[0]))
lines = ["| Type | Genre | Famille | Champs (offset) |", "|---|---|---|---|"]
for name, kind, rel, fam, fields in rows:
    ch = " ; ".join(fields) if fields else "\u2014"
    lines.append("| `%s` | %s | %s | %s |" % (name, kind, fam, ch))
out = os.path.join(HERE, "_ai_table.md")
open(out, "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
print(len(rows), "rows ->", out)