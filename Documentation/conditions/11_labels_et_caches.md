# 11 — Labels, filtres et caches

**Rôle** : décrire le système de labels (`EntityLabel`, `PresentationLabel`) et
son évaluation.

---

## 1. Deux systèmes de labels

| Système | Type | Filtre | Table | Source |
|---|---|---|---|---|
| gameplay | `EntityLabel` | `LabelFilter` | `EntityLabelTable` | unités/entités |
| présentation | `PresentationLabel` | `PresentationLabelFilter` | `PresentationLabelTable` | États/sets |
| transformation | `TransformLabel` | — | `TransformLabelTable` | composants de transform |
| cosmétique | `CosmeticSlotLabel` | `CosmeticSlotLabelFilter` | `CosmeticSlotLabelTable` | cosmétiques |
| événement | `EventCollectionLabel` | `EventCollectionLabelFilter` | `EventCollectionLabelTable` | collections d'événements |
| menu | `MenuUIStateLabel` | — | `MenuUIStateTable` | état d'UI |

Tous sont des `IntegerElement<T, TTable>` (`IntTable<>`), indexés par
`IntKey<T>`.

---

## 2. `EntityLabel`

| Offset | Champ | Type |
|---:|---|---|
| `0x18` | `_name` | string |
| `0x20` | `ShowDmgMods` | bool |
| `0x28` | `_modifierDisplay` | `IDamageModifierDisplay` |

`GetName()`, `TryGetModifierDisplay(out IDamageModifierDisplay)`.

## 3. `PresentationLabel`

`_name`@`0x18` ; `GetName()`.

## 4. Filtres génériques

```csharp
public class GenericLabelFilter<TElement> : IGenericLabelFilter
{
    public IntKey<TElement>[] RequiredLabels;      // sérialisé
    public IntKey<TElement>[] ExcludedLabels;      // sérialisé
    private IReadOnlySparseSet _requiredLabelSet;
    private IReadOnlySparseSet _excludedLabelSet;

    public IReadOnlySparseSet RequiredLabelSet => _requiredLabelSet;
    public IReadOnlySparseSet ExcludedLabelSet => _excludedLabelSet;
    public bool HasNoLabels { get; }

    public bool Passes(IntKey<TElement> singleLabel);
    public bool PassesFilter(IntKey<TElement>[] labels);
    public bool PassesFilter(IReadOnlySparseSet setContent);   // IGenericLabelFilter
    public void FromProto(LabelFilter labelFilter);
    public LabelFilter ToProto();
}
```

Le corps est **générique** (non indexé) ; le comportement est prouvé par les
sites d'appel (`CheckCurrentSimFrameLabelRequirement`). Sémantique :

```text
passes(set) =
    (RequiredLabels vide  OU  tous présents dans set)
    ET
    (ExcludedLabels vide  OU  aucun présent dans set)
```

`LabelFilter` = `GenericLabelFilter<EntityLabel>` ;
`PresentationLabelFilter` = `GenericLabelFilter<PresentationLabel>` ;
`UnitTypeLabelFilter` = `GenericLabelFilter<UnitType>` ;
`CosmeticSlotLabelFilter`, `EventCollectionLabelFilter` idem.

## 5. Le pipeline d'évaluation des labels

```text
SelfLabelCondition.Evaluate    0x183BC6E10
TargetLabelCondition.Evaluate  0x183BC6C50
LabelFilterPrereq.Evaluate     0x183BDB120
StateLabelRequirement.Evaluate 0x183BE3F20
    -> CheckCurrentSimFrameLabelRequirement   0x183BD0D30
         -> PassesSimFrameLabels              0x183BD12B0
```

`CheckCurrentSimFrameLabelRequirement(Simulation, PresentationComponentBuffers,
uint entityId, LabelFilter, PresentationLabelFilter)` lit :

- `IReadOnlySparseDataSet_Common<CachedLabelSet<UnitLabelType>>` (labels unité) ;
- `IReadOnlyComponentBuffer<CachedLabelSet<PresentationLabelType>>` (labels
  présentation).

`PassesSimFrameLabels(UnitLabelCache, PresentationLabelCache, ...)` effectue le
test combiné (`EventCheckUtil`, `0x183BD12B0`).

## 6. `PresentationLabelCache`

| Offset | Champ | Rôle |
|---:|---|---|
| `0x10` | `_lastSyncedSetCount` | suivi |
| `0x18` | `_simToPresSetMap` | map set sim → set présentation |
| `0x20` | `_workingLabelSet` | set de travail |
| `0x28` | `_simPresentationLabelsCache` | `LabelSetCache<SimPresentationLabelType>` |
| `0x30` | `_presentationLabelsCache` | `LabelSetCache<PresentationLabelType>` |
| `0x38` | `_algebraComparer` | comparateur d'algèbre |
| `0x40` | `_setAlgebra` | liste d'opérations |

Méthodes : `SyncSimFedLabels` (`0x18377FCD0`), `MapToPresentation`
(`0x1837800D0`), `AddToSet` (`0x183780090` / `0x183780160`), `GetLabels`
(`0x18377FF60`), `SetContains` (`0x18377FFB0` / `0x183780010`), `Clear`
(`0x18377FEB0`), `get_EmptySet` (`0x18377F700`).

`s.SyncSimFedLabels()` synchronise les sets **simulation → présentation** ;
ensuite `GetLabels(setID)` renvoie l'ensemble des labels présentation.

## 7. `SimPresentationLabelType` et `CachedLabelSet<T>`

- `SimPresentationLabelType` (struct) : `const uint Value = 3` (source =
  simulation).
- `CachedLabelSet<T>` (généré) : identifiant de **set** de labels ; `LabelToAdd`
  / `SetAddedTo` / `ResultingSet` (struct de résultats).
- `LabelSetCache<T>` (généré) : cache de sets par type.

## 8. Streaks

| Type | Champs | Rôle |
|---|---|---|
| `IStreakTarget` | (extends `IComparison<int>`) | cible de comparaison |
| `IntStreakTarget` | `Target`@`0x0`, `EqualityOperator`@`0x4`, `LogicOperator`@`0x8` | compare un entier |
| `StreakData` | `_streak`@`0x10`, `_lastTrigger`@`0x14`, `_coolDownTime`@`0x18` | compteur de série |
| `BoomStreakStateRequirement` | `Prereq`@`0x10`, `TargetUnitType`@`0x18`, `BoomStreakTargets`@`0x20` | exigence de série |

`StreakData.DoStreak(float cooldown)` incrémente la série avec un
refroidissement ; `StreakCount` la lit.

## 9. `CallbackEventLabel` et contexte

`CallbackEventLabel` (struct) : `EventName`, `Timing`, `PresentationLabel`,
`ArgumentRef`, `SerializedData`, `EventIndex`.

`EventTriggerLabelSetIDContextData` : `CurrentLabelOverride`@`0x10`
(`CachedLabel<PresentationLabelType>`).

## 9bis. `HealthPresentationLabelCondition`

`HealthPresentationLabelCondition` (struct) :

| Offset | Champ | Type |
|---:|---|---|
| `0x0` | `Range` | `ComparisonNodeFloat[]` |
| `0x8` | `PresentationLabel` | `IntKey<PresentationLabel>[]` |

Associe une **plage** de valeurs (santé) à des labels de présentation : c'est
la donnée qui pilote l'affichage conditionnel de label selon un état de vie
(barre d'intelligence, tooltips). Structure pure, sans méthode.

## 9ter. Filtres de secteur basés sur les labels

Trois types `Uncapped` consomment les labels pour prioriser les secteurs
directionnels :

| Type | Champs (offset) |
|---|---|
| `DirectionalSectorPriorityFilterType` | `Name`@`0x18`, `Label`@`0x20` (`LabelFilter`), `Presentation`@`0x28` (`PresentationLabelFilter`) |
| `DirectionalSectorPriorityFilterTable` | (`IntTable`) |
| `SectorFilterAndAbilitiesOr` | `SectorFilterType`@`0x10`, `AbilityOrList`@`0x18`, `_situationHashCache`@`0x20` |

```text
SectorFilterAndAbilitiesOr (IDirectionalSectorRequirement)
  -> DirectionalSectorPriorityFilterType (LabelFilter + PresentationLabelFilter)
  -> GetSituationHashForEntityInstance  0x183E01E90
  -> get_PossibleSituationHashs         0x183E02160
```

`DirectionalSectorPriorityFilterType.GetName()` (`0x18070F380`).

---

## 10. Réimplémentation

```csharp
public class GenericLabelFilter<TElement> : IGenericLabelFilter
{
    public IntKey<TElement>[] RequiredLabels;
    public IntKey<TElement>[] ExcludedLabels;

    public bool HasNoLabels =>
        (RequiredLabels == null || RequiredLabels.Length == 0) &&
        (ExcludedLabels == null || ExcludedLabels.Length == 0);

    public bool PassesFilter(IReadOnlySparseSet setContent)
    {
        if (RequiredLabels != null)
            foreach (var l in RequiredLabels)
                if (!setContent.Contains(l)) return false;
        if (ExcludedLabels != null)
            foreach (var l in ExcludedLabels)
                if (setContent.Contains(l)) return false;
        return true;
    }
}
```

## 11. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| deux systèmes de labels | prouvé | `EntityLabel` / `PresentationLabel` |
| `GenericLabelFilter<T>` (requis/exclus) | prouvé | `_cond_api` |
| pipeline label | prouvé | `0x183BD0D30` → `0x183BD12B0` |
| `SyncSimFedLabels` | prouvé | `0x18377FCD0` |
| `SimPresentationLabelType.Value = 3` | prouvé | `_cond_api` |
| `StreakData.DoStreak` | prouvé | `_cond_api` |

**État** : complet.

---

## 12. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`12_exigences_evenement.md`](12_exigences_evenement.md)
- [`services/04_labels_et_caches.md`](services/04_labels_et_caches.md)
