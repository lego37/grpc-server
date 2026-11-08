# services/03 — Exigences d'événement (25)

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 25.

---

## Conteneurs et résolution

| Type | Base | Champs (offset) | Méthode clé |
|---|---|---|---|
| `EventRequirementConditional` | `IEventRequirement, IEvaluateContext, IEvaluateContextConditional` | `EventRequirementFromTable`@`0x10`, `CustomRequirement`@`0x18`, `LogicOperator`@`0x20` | `ResolveEventRequirement` `0x183BDA680` |
| `EventRequirementElement` | `IntegerElement<…, EventRequirementTable>, IEventRequirementMonitor` | `Name`@`0x18`, `Requirement`@`0x20`, `Conditions`@`0x28` | `MeetRequirement` `0x183E1CFB0` |
| `EventRequirementTable` | `IntTable<…>` | — | `HasCustomKey` |
| `EventRequirementDataElement` | `IntegerElement<…, EventRequirementDataTable>` | `Name`@`0x18`, `EventConfig`@`0x20` | — |
| `EventRequirementDataTable` | `IntTable<…>` | — | — |
| `RequirementList` | `IEventRequirement, IEvaluateContext` | `Requirements`@`0x10` (`EventRequirementConditional[]`) | `Evaluate` |
| `AlertEventRequirementElement` | `IntegerElement<…, AlertEventRequirementTable>` | `EventName`@`0x18` | `GetName` |
| `AlertEventRequirementTable` | `IntTable<…>` | — | — |

## Contextes

| Type | Champ (`+0x10`) | Création |
|---|---|---|
| `RequirementContextData` | `EventRequirement` (`IEventRequirementMonitor`) | `Create(IEventRequirementMonitor)` |
| `MonitorRequirementContextData` | `EventRequirement` (`IEventRequirementMonitor`) | `Create(IEventRequirementMonitor)` |

## Exigences concrètes

| Exigence | Champs (offset) | Interfaces |
|---|---|---|
| `FromToStateRequirement` | `From`@`0x10`, `To`@`0x14` | `IEventRequirement, IStateRequirement` |
| `ToStateRequirement` | `State`@`0x10` | `IEventRequirement, IStateRequirement` |
| `StateLabelRequirement` | `Prereq`@`0x10`, `PresentationLabelFilter`@`0x18` | `IEventRequirement, IStateRequirement, ILabelRequirement` |
| `LabelFilterPrereq` | `LabelFilter`@`0x10`, `PresentationLabelFilter`@`0x18` | `IEventRequirement, ILabelRequirement` |
| `HitEventRequirement` | `AttackRequirement`@`0x10` | `IEventRequirement` |
| `InteractionEventRequirement` | `Interaction`@`0x10` | `IEventRequirement` |
| `ArmyColorChangedRequirement` | — | `IEventRequirement` |
| `AssetCreationRequirement` | — | `IEventRequirement` |
| `BoomStreakStateRequirement` | `Prereq`@`0x10`, `TargetUnitType`@`0x18`, `BoomStreakTargets`@`0x20` | `IEventRequirement, IUnitStreakRequirement, IStateRequirement, ILabelRequirement` |

## Prérequis et données

| Type | Champs (offset) | Rôle |
|---|---|---|
| `Prerequisite` | `_requiredFilter`@`0x10`, `_techBuilding`@`0x18`, `_techTier`@`0x1C` | prérequis (proto) |
| `EntityStatePrereq` | `AnyState`@`0x10`, `From`@`0x14`, `State`@`0x18`, `LabelFilter`@`0x20` | prérequis d'état |
| `TechRequirement` | `Building`@`0x0`, `Tier`@`0x4`, `AbilityGroup`@`0x8`, `AbilityButton`@`0x10` | prérequis tech |
| `TooltipRequirement` | `_techText`@`0x20`, `_hotkeyText`@`0x28`, `_techImage`@`0x30`, `_requirementsContent`@`0x38` | UI de prérequis |
| `EventTriggerLabelSetIDContextData` | `CurrentLabelOverride`@`0x10` | override de label |
| `EventTriggerRequirementCache` | listes par catégorie (voir [`12`](../12_exigences_evenement.md) §7) | index d'événements |

---

## Comportement prouvé

- `EventRequirementElement.MeetRequirement` (`0x183E1CFB0`) = `Requirement`
  (IEvaluateContext) **ET** `EvaluateRequirement(Conditions)` (`0x183BD1650`).
- `EventRequirementElement.IsRepresentativeRequirement` (`0x183E1D030`)
  inspecte `LabelFilterPrereq` et les `IntKey<PresentationLabel>`.
- `EventRequirementConditional.ResolveEventRequirement` (`0x183BDA680`) :
  `-1` → `CustomRequirement`, sinon table.
- `FromToStateRequirement.Evaluate` (`0x183BD9BA0`) compare
  `PrevState`/`State` ; `ToStateRequirement.Evaluate` (`0x183BE4A60`) compare
  `State` ; `StateLabelRequirement.Evaluate` (`0x183BE3F20`) vérifie le
  prérequis puis les labels.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_cond_api.txt` |
| `MeetRequirement` | prouvé | `0x183E1CFB0` |
| `ResolveEventRequirement` | prouvé | `0x183BDA680` |
| exigences d'état | prouvé | `0x183BD9BA0` / `0x183BE4A60` / `0x183BE3F20` |

**État** : complet.

---

## Voir aussi

- [`../12_exigences_evenement.md`](../12_exigences_evenement.md)
