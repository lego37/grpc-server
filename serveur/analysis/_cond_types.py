"""Fige la liste LOT-11 (conditions, exigences et labels).

Sortie : _cond_types.txt  (nom, genre, chemin relatif a DiffableCs)

Portee = namespace ``Uncapped`` + ``Uncapped.Collections``, familles :
contrats de condition, sous-classes de ``Condition``, exigences d'evenement,
exigences d'etat/label/streak, labels + filtres + caches, filtres de quete.
"""
import os
import re

DIFF = r"E:\Battle Aces (Beta)\work\DiffableCs"
HERE = os.path.dirname(os.path.abspath(__file__))

CONTRACT = [
    "RGame/Uncapped/IEvaluateContext.cs",
    "RGame/Uncapped/IEvaluateContextConditional.cs",
    "RGame/Uncapped/ICondition`1.cs",
    "RGame/Uncapped/Condition.cs",
    "RGame/Uncapped/LogicOperator.cs",
    "RGame/Uncapped/LogicOperatorUtil.cs",
    "RGame/Uncapped/IEventRequirement.cs",
    "RGame/Uncapped/IEventRequirementMonitor.cs",
    "RGame/Uncapped/IStateRequirement.cs",
    "RGame/Uncapped/ILabelRequirement.cs",
    "RGame/Uncapped/IStreakRequirement.cs",
    "RGame/Uncapped/IUnitStreakRequirement.cs",
    "RGame/Uncapped/ITargetRequirement.cs",
    "RGame/Uncapped/IGenericLabelFilter.cs",
    "RGame/Uncapped/IStreakTarget.cs",
    "RGame/Uncapped/ICastableCondition.cs",
    "RGame/Uncapped/IAudioStateCondition.cs",
    "RGame/Uncapped/IMenuUIStateCondition.cs",
    "RGame/Uncapped/IQuestFilter.cs",
]

# Sous-classes de Condition (fichiers).
CONDITIONS = [
    "AbilityUsageCountCondition", "ActivateAbilityCondition", "AllUnitsIdleCondition",
    "AllUnitsKilledCondition", "AnyTechUpCondition", "ArmyAllianceCondition",
    "ArmyColorCondition", "ArmySizeBelowThreshold", "CameraMoveCondition",
    "CameraOnLocation", "CastAbilityCondition", "CastAbilityNearLatestUnitCondition",
    "CastAbilityOnMapCondition", "CommandPanelStateCondition", "CoreButtonPressCondition",
    "ExitStateCondition", "FromAbilityCondition", "FundCondition", "GameModeCondition",
    "GameTimeCondition", "GroupCondition", "HighlightLocation", "InStateCondition",
    "MainMenuTutorialCompletedCondition", "MouseoverIntelligenceBarUnit", "NotCondition",
    "ObjectiveCondition", "ProvingGroundsCompletionCondition",
    "ProvingGroundsProgressionCondition", "ResourceBuildingDestroyed",
    "ResourceBuildingExhausted", "ResourceBuildingIsBuilt", "ResourceBuildingOwned",
    "SelfLabelCondition", "SetRallyPointCondition", "ShowIntelligenceBar",
    "SupplyCondition", "SupplyPercentageCondition", "TargetLabelCondition",
    "TargetUnitTypeCondition", "TechUpCondition", "TechUpStartedCondition",
    "TimedHighlightCondition", "TotalOfUnitTypeInPlay", "TotalUnitTypeProduced",
    "TutorialCompleteCondition", "TwoUnitTypesProduced",
    "UnitCountInRegionEqualsCondition", "UnitTypeInDeckCondition", "UnitTypeKilled",
    "UnitTypeOwnedConsiftion", "UnitTypeProduced", "UnitTypeSelected",
    "WaitIntelligenceBarRelease", "WaitTimeCondition",
]

# Exigences d'evenement / d'etat.
REQUIREMENTS = [
    "RequirementList", "RequirementContextData", "MonitorRequirementContextData",
    "EventRequirementConditional", "EventRequirementElement", "EventRequirementTable",
    "EventRequirementDataElement", "EventRequirementDataTable",
    "EventTriggerRequirementCache", "EventTriggerLabelSetIDContextData",
    "ArmyColorChangedRequirement", "AssetCreationRequirement", "HitEventRequirement",
    "InteractionEventRequirement", "FromToStateRequirement", "ToStateRequirement",
    "StateLabelRequirement", "BoomStreakStateRequirement", "LabelFilterPrereq",
    "AlertEventRequirementElement", "AlertEventRequirementTable", "Prerequisite",
    "TechRequirement", "TooltipRequirement", "EntityStatePrereq",
]

# Labels, filtres, caches, streaks.
LABELS = [
    "EntityLabel", "EntityLabelTable", "PresentationLabel", "PresentationLabelTable",
    "PresentationLabelFilter", "PresentationLabelCacheUpdateEventArgs",
    "TransformLabel", "TransformLabelTable", "TransformLabelComponent",
    "CosmeticSlotLabel", "CosmeticSlotLabelTable", "CosmeticSlotLabelFilter",
    "EventCollectionLabel", "EventCollectionLabelTable", "EventCollectionLabelFilter",
    "MenuUIStateLabel", "MenuUIStateTable", "LabelFilter", "GenericLabelFilter`1",
    "UnitTypeLabelFilter", "CallbackEventLabel", "IntStreakTarget", "StreakData",
    "MenuUIState", "HealthPresentationLabelCondition",
]

# Filtres de quete.
QUESTS = [
    "QuestFilterManager", "QuestFilterType", "ActiveQuestsFilter", "AllQuestsFilter",
    "CompletedQuestsFilter", "CurrentQuestsFilter",
]

# Filtres de secteur basees sur les labels (consommateurs de LabelFilter).
SECTOR_FILTERS = [
    "DirectionalSectorPriorityFilterType", "DirectionalSectorPriorityFilterTable",
    "SectorFilterAndAbilitiesOr",
]

# Collections (PresentationLabelCache, SimPresentationLabelType).
COLLECTIONS = [
    "RGame.Collections/Uncapped/PresentationLabelCache.cs",
    "RGame.Collections/Uncapped/SimPresentationLabelType.cs",
]

FILES = list(CONTRACT)
for name in CONDITIONS + REQUIREMENTS + LABELS + QUESTS + SECTOR_FILTERS:
    FILES.append("RGame/Uncapped/%s.cs" % name)
FILES += COLLECTIONS

RX_TYPE = re.compile(
    r"^(?:public|internal|private|protected)?\s*"
    r"(?:static\s+|sealed\s+|abstract\s+|partial\s+|readonly\s+|ref\s+)*"
    r"(class|struct|interface|enum)\s+([A-Za-z0-9_`]+)", re.M)

rows = []
for rel in FILES:
    path = os.path.join(DIFF, rel)
    if not os.path.exists(path):
        print("MISSING", rel)
        continue
    text = open(path, encoding="utf-8-sig", errors="replace").read()
    for tm in RX_TYPE.finditer(text):
        if tm.group(2).startswith("<"):
            continue
        rows.append((tm.group(2), tm.group(1), rel))

seen = set()
uniq = []
for row in rows:
    key = (row[0], row[2])
    if key in seen:
        continue
    seen.add(key)
    uniq.append(row)
uniq.sort(key=lambda r: (r[0], r[2]))

with open(os.path.join(HERE, "_cond_types.txt"), "w",
          encoding="utf-8", newline="\n") as fh:
    for name, kind, rel in uniq:
        fh.write("%s\t%s\t%s\n" % (name, kind, rel))

print(len(uniq), "types ->", os.path.join(HERE, "_cond_types.txt"))
