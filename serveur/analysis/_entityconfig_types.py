"""Découverte LOT-08 : EntityConfig, valeurs, prédicats, tables, définitions.

Scanne un ensemble explicite de fichiers (pas de namespace dédié : les types
sont dans ``Uncapped`` et ``Uncapped.GamePb``) et liste les types *de premier
niveau* (indentation 0), sans les classes générées par le compilateur.
"""
import os
import re

DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"
OUT_DIR = os.path.dirname(os.path.abspath(__file__))

GLOBS = [
    "RGame/Uncapped/EntityConfig*.cs",
    "RGame/Uncapped/IEntityConfig*.cs",
    "RGame/Uncapped/IntegerElement`2.cs",
    "RGame/Uncapped/IntTable`2.cs",
    "RGame/Uncapped/IntKey`1.cs",
    "RGame/Uncapped/IIntegerElement.cs",
    "RGame/Uncapped/IIntKey.cs",
    "RGame/Uncapped/IIntTable.cs",
    "RGame/Uncapped/IntKeyConsts.cs",
    "RGame/Uncapped/IntKeyTypeSelectorAttribute.cs",
    "RGame/Uncapped/IntKeyValueDropdownSourceAttribute.cs",
    "RGame/Uncapped/LabelFilter*.cs",
    "RGame/Uncapped/IGenericLabelFilter.cs",
    "RGame/Uncapped/GenericLabelFilter`1.cs",
    "RGame/Uncapped/PresentationLabelFilter.cs",
    "RGame/Uncapped/UnitTypeLabelFilter.cs",
    "RGame/Uncapped/CosmeticSlotLabelFilter.cs",
    "RGame/Uncapped/EventCollectionLabelFilter.cs",
    "RGame/Uncapped/GlobalConfig*.cs",
    "RGame/Uncapped/ClientGlobalConfigDefinition.cs",
    "RGame/Uncapped/GameDataConverter.cs",
    "RGame/Uncapped/BaseToProto`2.cs",
    "RGame/Uncapped/OverrideToProto`2.cs",
    "RGame/Uncapped/IToProtoConverter.cs",
    "RGame/Uncapped/*ToProto.cs",
    "RGame.Generated/GamePb/EntityConfig.cs",
    "RGame.Generated/GamePb/GlobalConfig.cs",
    "RGame.Generated/GamePb/LabelFilter.cs",
    "RGame.Generated/GamePb/UnitConfig.cs",
]

DEFINITIONS = [
    "FreeUnitRotationDefinition.cs",
    "FreeUnitRotationManagementConfigDefinition.cs",
    "AttackModifierDefinition.cs",
    "DeckRecommendationDefinition.cs",
    "DailyLoginRewardTrackDefinition.cs",
    "DailyLoginRewardItemDefinition.cs",
    "DailyQuestsDefinition.cs",
    "DailyQuestsManagementConfigDefinition.cs",
    "WeeklyQuestsDefinition.cs",
    "WeeklyQuestsManagementConfigDefinition.cs",
    "QuestDefinition.cs",
    "SeasonDefinition.cs",
    "SeasonManagementConfigDefinition.cs",
    "ProgressionDefinition.cs",
    "ProgressionManagementConfigDefinition.cs",
    "ProgressionRewardItemDefinition.cs",
    "BattlePassDefinition.cs",
    "BattlePassProgressionDefinition.cs",
    "BundleDefinition.cs",
    "EntitlementDefinition.cs",
    "CosmeticDefinition.cs",
    "KeyboardTranslationDefinition.cs",
    "ServiceDataConfigDefinition.cs",
    "ServiceGeneralSettingsDefinition.cs",
    "ABTestingBotConfigDefinition.cs",
    "MatchmakingRegionManagementConfigDefinition.cs",
    "RestrictedRegionManagementConfigDefinition.cs",
    "SocialLinkConfigDefinition.cs",
    "SocialLinkRewardItemDefinition.cs",
    "SurveyConfigDefinition.cs",
    "SurveyEnvironmentConfigDefinition.cs",
    "SurveyManagementConfigDefinition.cs",
]
GLOBS += ["RGame/Uncapped/" + name for name in DEFINITIONS]

RX_NS = re.compile(r"^\s*namespace\s+([A-Za-z0-9_.`]+)", re.M)
RX_TYPE = re.compile(
    r"^(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)


def expand(glob):
    path = os.path.join(DIFF, glob)
    if "*" not in glob:
        return [path]
    import fnmatch
    folder = os.path.dirname(path)
    base = os.path.basename(path)
    return sorted(os.path.join(folder, n) for n in os.listdir(folder)
                  if fnmatch.fnmatch(n, base))


rows = []
seen = set()
files = []
for glob in GLOBS:
    for path in expand(glob):
        if not os.path.exists(path) or path in seen:
            continue
        seen.add(path)
        text = open(path, encoding="utf-8-sig", errors="replace").read()
        m = RX_NS.search(text)
        ns = m.group(1) if m else "(global)"
        rel = os.path.relpath(path, DIFF)
        found = False
        for tm in RX_TYPE.finditer(text):
            name = tm.group(2)
            if name.startswith("<"):
                continue
            rows.append((name, tm.group(1), ns, rel))
            found = True
        if found:
            files.append(rel)

rows.sort(key=lambda r: (r[3], r[0]))
with open(os.path.join(OUT_DIR, "_entityconfig_types.txt"), "w",
          encoding="utf-8", newline="\n") as fh:
    for name, kind, ns, rel in rows:
        fh.write("%s\t%s\t%s\n" % (name, kind, rel))

print("files:", len(files))
print("types:", len(rows))
for name, kind, ns, rel in rows:
    print("%-46s %-9s %-22s %s" % (name, kind, ns, rel))