"""Table Markdown des 131 types LOT-11.

Usage :
    python -u _cond_table.py
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))
TYPES = os.path.join(HERE, "_cond_types.txt")
DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"

RX_FIELD = re.compile(
    r"^\t(?:public|private|protected|internal)\s+(?:static\s+|readonly\s+|const\s+)*"
    r"([\w<>\[\],\.` ]+?)\s+([\w<>`]+);\s*//Field offset:\s*(0x[0-9A-Fa-f]+)")

CONTRACT = {
    "IEvaluateContext", "IEvaluateContextConditional", "ICondition", "Condition",
    "LogicOperator", "LogicOperatorUtil", "IEventRequirement",
    "IEventRequirementMonitor", "IStateRequirement", "ILabelRequirement",
    "IStreakRequirement", "IUnitStreakRequirement", "ITargetRequirement",
    "IGenericLabelFilter", "IStreakTarget", "ICastableCondition",
    "IAudioStateCondition", "IMenuUIStateCondition", "IQuestFilter",
}
ECON = {"FundCondition", "SupplyCondition", "SupplyPercentageCondition",
        "ResourceBuildingDestroyed", "ResourceBuildingExhausted",
        "ResourceBuildingIsBuilt", "ResourceBuildingOwned"}
TIME_TECH = {"GameTimeCondition", "GameModeCondition", "WaitTimeCondition",
             "AnyTechUpCondition", "TechUpCondition", "TechUpStartedCondition",
             "TriggerAfterTimeCondition"}
COMBAT = {"AllUnitsIdleCondition", "AllUnitsKilledCondition",
          "ArmySizeBelowThreshold", "TotalOfUnitTypeInPlay",
          "TotalUnitTypeProduced", "TwoUnitTypesProduced", "UnitTypeKilled",
          "UnitTypeOwnedConsiftion", "UnitTypeProduced", "UnitTypeSelected",
          "UnitCountInRegionEqualsCondition", "UnitTypeInDeckCondition",
          "AbilityUsageCountCondition", "FromAbilityCondition",
          "ArmyAllianceCondition", "ArmyColorCondition"}
STATE = {"InStateCondition", "ExitStateCondition", "NotCondition",
         "GroupCondition", "SelfLabelCondition", "TargetLabelCondition",
         "TargetUnitTypeCondition"}
UI_TUTO = {"ActivateAbilityCondition", "CameraMoveCondition", "CameraOnLocation",
           "CastAbilityCondition", "CastAbilityNearLatestUnitCondition",
           "CastAbilityOnMapCondition", "CommandPanelStateCondition",
           "CoreButtonPressCondition", "HighlightLocation",
           "MainMenuTutorialCompletedCondition", "MouseoverIntelligenceBarUnit",
           "ObjectiveCondition", "ProvingGroundsCompletionCondition",
           "ProvingGroundsProgressionCondition", "SetRallyPointCondition",
           "ShowIntelligenceBar", "TimedHighlightCondition",
           "TutorialCompleteCondition", "WaitIntelligenceBarRelease"}
REQUIREMENTS = {"RequirementList", "RequirementContextData",
                "MonitorRequirementContextData", "EventRequirementConditional",
                "EventRequirementElement", "EventRequirementTable",
                "EventRequirementDataElement", "EventRequirementDataTable",
                "EventTriggerRequirementCache", "EventTriggerLabelSetIDContextData",
                "ArmyColorChangedRequirement", "AssetCreationRequirement",
                "HitEventRequirement", "InteractionEventRequirement",
                "FromToStateRequirement", "ToStateRequirement",
                "StateLabelRequirement", "BoomStreakStateRequirement",
                "LabelFilterPrereq", "AlertEventRequirementElement",
                "AlertEventRequirementTable", "Prerequisite", "TechRequirement",
                "TooltipRequirement", "EntityStatePrereq"}
LABELS = {"EntityLabel", "EntityLabelTable", "PresentationLabel",
          "PresentationLabelTable", "PresentationLabelFilter",
          "PresentationLabelCacheUpdateEventArgs", "TransformLabel",
          "TransformLabelTable", "TransformLabelComponent", "CosmeticSlotLabel",
          "CosmeticSlotLabelTable", "CosmeticSlotLabelFilter",
          "EventCollectionLabel", "EventCollectionLabelTable",
          "EventCollectionLabelFilter", "MenuUIStateLabel", "MenuUIStateTable",
          "LabelFilter", "GenericLabelFilter", "UnitTypeLabelFilter",
          "CallbackEventLabel", "IntStreakTarget", "StreakData", "MenuUIState",
          "PresentationLabelCache", "SimPresentationLabelType"}
QUESTS = {"QuestFilterManager", "QuestFilterType", "ActiveQuestsFilter",
          "AllQuestsFilter", "CompletedQuestsFilter", "CurrentQuestsFilter"}
SECTOR = {"DirectionalSectorPriorityFilterType", "DirectionalSectorPriorityFilterTable",
          "SectorFilterAndAbilitiesOr"}


def family(name, kind):
    if name in CONTRACT:
        return "Contrat"
    if name in ECON:
        return "Conditions economie"
    if name in TIME_TECH:
        return "Conditions temps/tech"
    if name in COMBAT:
        return "Conditions combat/unites"
    if name in STATE:
        return "Conditions etat/label"
    if name in UI_TUTO:
        return "Conditions UI/tutoriel"
    if name in REQUIREMENTS:
        return "Exigences"
    if name in LABELS:
        return "Labels et caches"
    if name in QUESTS:
        return "Filtres de quete"
    if name in SECTOR:
        return "Filtres de secteur"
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
out = os.path.join(HERE, "_cond_table.md")
open(out, "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
print(len(rows), "rows ->", out)
