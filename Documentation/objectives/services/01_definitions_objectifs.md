# services/01 — Définitions d'objectifs et de mission

**Namespace** : `Uncapped.ObjectiveFramework`. **État** : **complet**.

| Type | Champs (offset) | Rôle |
|---|---|---|
| `ObjectiveDefinition` | `Title`@0x18, `Description`@0x20, `Dependency`@0x28, `SkipIfObjectiveComplete`@0x30, `CleanUpTaskHistory_OnEnter`@0x38, `ShouldShowPointer`@0x39, `MetaDataArray`@0x40, `Conditions`@0x48 | étape d'objectif (136 assets) |
| `MissionDefinition` | `GameMode`@0x18, `GameScene`@0x20, `MissionMusic`@0x28, `TaskCompleteSFX`@0x30, `TaskPendingColor`@0x38, `TaskCompleteColor`@0x3C | mission (1 asset) |
| `DynamicObjectiveDefinition` | `Cadence`@0x18, `TriggerConditions`@0x20, `Objectives`@0x28 | objectifs conditionnels |
| `DynamicTutorialTipDefinition` | `TriggerConditions`@0x18, `Objectives`@0x20 | tip dynamique (26) |
| `DynamicTutorialTipGroupDefinition` | `TriggerConditions`@0x18, `TutorialTips`@0x20, `CompletionCondition`@0x28 | groupe de tips (16) |
| `MenuObjectiveStepDefinition` | `Highlighter`@0x18, `Text`@0x20 | étape de tutoriel menu (22) |
| `OpponentObjectiveDefinition` | `UnitType`@0x0, `UnitCount`@0x8, `SpawnLocation`@0x50, `UnitsToProduce`@0x58, `ShouldUnitsAttackLocation`@0x60, `AttackLocation`@0x68 | objectif adverse (1) |
| `TargetPopupUIDefinition` | — | définition de popup |

---

## Comportement

- `ObjectiveDefinition.Dependency` impose un **prérequis** ; si non satisfait,
  le statut est `DependencyFailed` (1).
- `SkipIfObjectiveComplete` : si l'objectif référencé est déjà terminé, l'étape
  est sautée (`ObjectiveStatus.CanSkip` ou skip direct).
- `MetaDataArray` : `IObjectiveMeta[]` appliqués à l'entrée (UIElementFlag, ...).
- `Conditions` : `Condition[]` évaluées par `ObjectiveOwner.CheckConditions`.
- `MenuObjectiveStepDefinition.Highlighter` est un `ShowUIObject` (asset) :
  l'unité `Highlight*` l'instancie.

## Réimplémentation

```csharp
[CreateAssetMenu(menuName = "ObjectiveFramework/Objective")]
public class ObjectiveDefinition : ScriptableObject
{
    public LocalizedString Title;                 // +0x18
    public LocalizedString Description;           // +0x20
    public ObjectiveDefinition Dependency;        // +0x28
    public ObjectiveDefinition SkipIfObjectiveComplete; // +0x30
    public bool CleanUpTaskHistory_OnEnter;       // +0x38
    public bool ShouldShowPointer;                // +0x39
    public IObjectiveMeta[] MetaDataArray;        // +0x40
    public Condition[] Conditions;                // +0x48
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_objectives_api.txt`, `DiffableCs` |
| 136 assets | prouvé | `_objectives_assets.py` (fileID + GUID) |
| `Dependency`→`DependencyFailed` | prouvé | `ObjectiveStatus` + `CheckConditions` (`0x183D7B8B0`) |

**État** : complet.

---

## Voir aussi

- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md)
- [`../10_assets_et_graphes.md`](../10_assets_et_graphes.md)