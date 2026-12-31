# 05 — Contraintes

**Rôle** : ce que la pile des conditions impose.

---

## 1. Contraintes Unity

| Contrainte | Détail |
|---|---|
| `ScriptableObject` | `EntityLabel`, `PresentationLabel`, `TransformLabel`, `CosmeticSlotLabel`, `EventCollectionLabel`, `MenuUIStateLabel`, `EventRequirementElement`, `EventRequirementDataElement`, `AlertEventRequirementElement` |
| `[Serializable]` | `Condition` et ses 55 sous-classes, `IEventRequirement` impls, `IntStreakTarget`, `TechRequirement`, `CallbackEventLabel` |
| `[SerializeField]` | `Prerequisite._requiredFilter`, `EntityStatePrereq.LabelFilter`, ... |
| `IntegerElement`/`IntTable` | labels et exigences indexés par `IntKey<T>` |
| `MonoBehaviour` | `TransformLabelComponent`, `TooltipRequirement`, `FilteredInputActionListener` |
| `LocalizedString` | `CastAbilityNearLatestUnitCondition.TextOnLocation`, `SetRallyPointCondition.AlternativeOnlocationText` |

Une condition sérialisée dans un asset `EventRequirementElement` doit garder un
**nom de type stable** : renommer une condition casse les assets.

## 2. Contraintes de contrat

| Contrainte | Détail |
|---|---|
| `Evaluate(EventContext)` | méthode unique de `IEvaluateContext` ; doit être déterministe dans une frame |
| `FetchContextValue(IContextValue, EventContext)` | séparé de l'évaluation ; alimente les valeurs de contexte (UI/tooltip) |
| `LogicOperator` | `Default=0`, `AND=1`, `OR=2` ; `Default` combiné comme `AND` |
| `IEvaluateContextConditional` | un `IEvaluateContext` + un `LogicOperator` |
| `IEventRequirement.Name` | utilisé pour le debug (`LabelFilterPrereq` compose son nom) |
| `IEventRequirementMonitor` | `Requirement`, `IsRepresentativeRequirement`, `MeetRequirement` |

## 3. Contraintes de labels

| Contrainte | Détail |
|---|---|
| `LabelFilter` = `GenericLabelFilter<EntityLabel>` | `RequiredLabels` **et** `ExcludedLabels` |
| `PresentationLabelFilter` = `GenericLabelFilter<PresentationLabel>` | idem, pour les labels de présentation |
| `IGenericLabelFilter.PassesFilter(IReadOnlySparseSet)` | test sur un set de labels |
| `HasNoLabels` | vrai si aucun requis et aucun exclu (filtre neutre) |
| `SimPresentationLabelType` | `const uint Value = 3` : marqueur de source |
| caches | `LabelSetCache<T>` (généré) + `PresentationLabelCache` |

Un label `IntKey<T>` **doit** exister dans sa table (`EntityLabelTable`,
`PresentationLabelTable`, `TransformLabelTable`, `CosmeticSlotLabelTable`,
`EventCollectionLabelTable`, `MenuUIStateTable`).

## 4. Contraintes d'événement

| Contrainte | Détail |
|---|---|
| `EventContext` | porte `EventOwner` (`IEventOwner`) ; requis par toutes les conditions d'événement |
| `EventOwner.get_State()` / `get_PrevState()` | lus par `ToStateRequirement`/`FromToStateRequirement` |
| `EventRequirementConditional` | `-1` (`IntKey` vide) → `CustomRequirement` ; sinon résolution par `StaticTables` |
| `EventTriggerRequirementCache` | limites `MaxEntityStateEvents = 32`, `MaxEntityStateTransitionEvents = 4` |
| `RegisterRequirementEvents` | classe les événements par catégorie ; `MarkAsImmutable` après |
| `EventRequirementDataElement.IEventConfig` | référence l'événement déclencheur |

## 5. Contraintes économiques

| Contrainte | Détail |
|---|---|
| `RangeCheckInt` / `RangeCheckFloat` | plages `[min,max]` ; `FundCondition`, `GameTimeCondition`, `SupplyCondition`, `ResourceBuildingOwned` |
| source de données | `IGameDependenciesProvider` → `Simulation` → buffers de frame |
| `FundCondition` | `PrimeFund` (`+0x18`) + `SecondaryFund` (`+0x20`) |
| `SupplyCondition` | `SupplyPercent` (`+0x18`, `RangeCheckFloat`) |
| `GameTimeCondition` | `TimeRange` (`+0x18`) ; lu via `get_ElapsedUnscaledSimTimeSeconds` (`0x183E65040`) |

## 6. Limites connues

- Le **déclenchement effectif** (exécution de l'événement) est hors périmètre :
  voir [`../vfx/03`](../vfx/03_evenements_et_eventowner.md).
- Les corps `GenericLabelFilter<T>` / `CachedLabelSet<T>` sont génériques et non
  indexés : comportement prouvé par les sites d'appel non génériques.
- Le moteur flou natif est hors périmètre : voir
  [`../IA_Navigation_Collisions/`](../IA_Navigation_Collisions/README.md).
- Les conditions `UI` (highlight, caméra, command panel) dépendent de LOT-12
  (UI) ; le comportement prouvé est celui du binaire retail.
- Les corps de `RGame.dll` exportés sont vides : comportement prouvé par
  désassemblage.

## 7. Voir aussi

- [`07_pieges_et_limites.md`](07_pieges_et_limites.md)
- [`11_labels_et_caches.md`](11_labels_et_caches.md)
