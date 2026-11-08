# services/04 — Labels, filtres et caches (26)

**Namespace** : `Uncapped` + `Uncapped.Collections`. **État** : **complet**.
**Types** : 26.

---

## Labels

| Type | Base | Champs (offset) |
|---|---|---|
| `EntityLabel` | `IntegerElement<EntityLabel, EntityLabelTable>` | `_name`@`0x18`, `ShowDmgMods`@`0x20`, `_modifierDisplay`@`0x28` |
| `EntityLabelTable` | `IntTable<…>` | — |
| `PresentationLabel` | `IntegerElement<PresentationLabel, PresentationLabelTable>` | `_name`@`0x18` |
| `PresentationLabelTable` | `IntTable<…>` | — |
| `TransformLabel` | `IntegerElement<TransformLabel, TransformLabelTable>` | `Name`@`0x18` |
| `TransformLabelTable` | `IntTable<…>` | — |
| `TransformLabelComponent` | `MonoBehaviour` | `Label`@`0x20` |
| `CosmeticSlotLabel` | `IntegerElement<CosmeticSlotLabel, CosmeticSlotLabelTable>` | `Name`@`0x18` |
| `CosmeticSlotLabelTable` | `IntTable<…>` | — |
| `EventCollectionLabel` | `IntegerElement<EventCollectionLabel, EventCollectionLabelTable>` | `Name`@`0x18` |
| `EventCollectionLabelTable` | `IntTable<…>` | — |
| `MenuUIStateLabel` | `IntegerElement<MenuUIStateLabel, MenuUIStateTable>` | `Name`@`0x18` |
| `MenuUIStateTable` | `IntTable<…>` | — |

## Filtres

| Type | Base | Membres |
|---|---|---|
| `GenericLabelFilter<TElement>` | `IGenericLabelFilter` | `RequiredLabels`, `ExcludedLabels`, `RequiredLabelSet`, `ExcludedLabelSet`, `HasNoLabels`, `Passes`, `PassesFilter`, `FromProto`, `ToProto` |
| `LabelFilter` | `GenericLabelFilter<EntityLabel>` | — |
| `PresentationLabelFilter` | `GenericLabelFilter<PresentationLabel>` | — |
| `UnitTypeLabelFilter` | `GenericLabelFilter<UnitType>` | — |
| `CosmeticSlotLabelFilter` | `GenericLabelFilter<CosmeticSlotLabel>` | — |
| `EventCollectionLabelFilter` | `GenericLabelFilter<EventCollectionLabel>` | — |

## Caches et structures

| Type | Base | Champs (offset) |
|---|---|---|
| `PresentationLabelCache` | `LabelSetCache`-based | `_lastSyncedSetCount`@`0x10`, `_simToPresSetMap`@`0x18`, `_workingLabelSet`@`0x20`, `_simPresentationLabelsCache`@`0x28`, `_presentationLabelsCache`@`0x30`, `_algebraComparer`@`0x38`, `_setAlgebra`@`0x40` |
| `SimPresentationLabelType` | struct | `const uint Value = 3` |
| `PresentationLabelCacheUpdateEventArgs` | struct | `Type`@`0x0`, `LabelBuffer`@`0x8` |
| `CallbackEventLabel` | struct | `EventName`@`0x0`, `Timing`@`0x8`, `PresentationLabel`@`0xC`, `ArgumentRef`@`0x10`, `SerializedData`@`0x18`, `EventIndex`@`0x20` |
| `IntStreakTarget` | struct (`IStreakTarget, IComparison<int>`) | `Target`@`0x0`, `EqualityOperator`@`0x4`, `LogicOperator`@`0x8` |
| `StreakData` | class | `_streak`@`0x10`, `_lastTrigger`@`0x14`, `_coolDownTime`@`0x18` |
| `MenuUIState` | class | `ScreenName`@`0x10`, `StateLabelIntKey`@`0x14`, `CanTrigger`@`0x18`, `LastTriggeredUTCTime`@`0x20`, `ScreenSignalStream`@`0x28` |

## Condition de label de santé

`HealthPresentationLabelCondition` (struct) :

| Offset | Champ | Type |
|---:|---|---|
| `0x0` | `Range` | `ComparisonNodeFloat[]` |
| `0x8` | `PresentationLabel` | `IntKey<PresentationLabel>[]` |

Relie une **plage** de valeurs (`ComparisonNodeFloat[]`) à des labels de
présentation : utilisée pour afficher un label selon le niveau de vie. Pas de
méthode (structure de données pure).

---

## Filtres de secteur basés sur les labels (3)

Ces types `Uncapped` consomment les contrats de label ; ils sont inclus dans
LOT-11 car ils n'ont pas d'autre foyer dans la documentation.

| Type | Base | Champs (offset) |
|---|---|---|
| `DirectionalSectorPriorityFilterType` | `IntegerElement<…, DirectionalSectorPriorityFilterTable>` | `Name`@`0x18`, `Label`@`0x20` (`LabelFilter`), `Presentation`@`0x28` (`PresentationLabelFilter`) |
| `DirectionalSectorPriorityFilterTable` | `IntTable<…>` | — |
| `SectorFilterAndAbilitiesOr` | `IDirectionalSectorRequirement` (`Uncapped.Systems`) | `SectorFilterType`@`0x10` (`IntKey<DirectionalSectorPriorityFilterType>`), `AbilityOrList`@`0x18` (`IntKey<Ability>[]`), `_situationHashCache`@`0x20` (`uint[]`) |

`DirectionalSectorPriorityFilterType.GetName()` (`0x18070F380`) renvoie `Name`.
`SectorFilterAndAbilitiesOr` calcule les hashs de situation directionnelle :
`get_PossibleSituationHashs` (`0x183E02160`) et
`GetSituationHashForEntityInstance(Simulation, PresentationComponentBuffers,
Unit, uint, out uint)` (`0x183E01E90`), qui teste les labels de l'entité contre
`DirectionalSectorPriorityFilterType`.

`IDirectionalSectorRequirement` (contrat) est documenté dans
[`../../systems/`](../../systems/README.md) (LOT-01) ; son implémentation
`SectorFilterAndAbilitiesOr` vit ici car elle consomme les labels.

## Comportement prouvé

- `PresentationLabelCache.SyncSimFedLabels` (`0x18377FCD0`) synchronise
  `LabelSetCache<SimPresentationLabelType>` → `LabelSetCache<PresentationLabelType>`.
- `MapToPresentation` (`0x1837800D0`), `AddToSet` (`0x183780090` /
  `0x183780160`), `GetLabels` (`0x18377FF60`), `SetContains`
  (`0x18377FFB0` / `0x183780010`), `Clear` (`0x18377FEB0`).
- `PassesSimFrameLabels` (`0x183BD12B0`) teste un `entityId` contre les labels
  unité + présentation.
- `StreakData.DoStreak(float cooldown)` incrémente la série.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_cond_api.txt` |
| `SyncSimFedLabels` | prouvé | `0x18377FCD0` |
| `PassesSimFrameLabels` | prouvé | `0x183BD12B0` |
| `SimPresentationLabelType.Value = 3` | prouvé | `_cond_api` |

**État** : complet.

---

## Voir aussi

- [`../11_labels_et_caches.md`](../11_labels_et_caches.md)
