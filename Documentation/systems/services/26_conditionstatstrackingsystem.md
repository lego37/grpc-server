# 26 — `ConditionStatsTrackingSystem`

**Identité** : `Uncapped.Systems.ConditionStatsTrackingSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/ConditionStatsTrackingSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C140D0`, `Reset` `0x183C17310`,
`Simulation_FrameUpdatedEvent` `0x183C148B0`,
`Simulation_SimulationShutdownEvent` `0x183C147C0`,
`UnitManager_UnitsInitialized` (`[BurstCompile]`),
`TotalUnitsKilled`/`Lost`/`Produced`, `TotalAbilityUsageCount`,
`UnitKilled`/`UnitLost`/`UnitProduced`, `UnitProducedLastEntity`,
`CleanUpHistory`, `SetTrackProducedEntityIds`, `GetTrackedProducedUnits`.

**État** : **complet**.

---

## 1. Rôle et frontière

C'est le **compteur des conditions d'objectifs** : unités produites, tuées,
perdues, usages d'aptitude, avec un **contexte** optionnel (par objectif).

Il **possède** : les dictionnaires par `armyId`/`unitType`, les compteurs de
contexte, `_unitsProducedEntityId`.
Il **ne possède pas** : les conditions elles-mêmes (`ConditionCheck`), les
objectifs (`ObjectiveFramework`).

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_unitProducedCount` | `Dictionary<uint, Dictionary<IntKey<UnitType>, int>>` |
| `+0x18` | `_unitKillCount` | idem |
| `+0x20` | `_unitLostCount` | idem |
| `+0x28` | `_unitLastProducedEntityId` | `Dictionary<uint, Dictionary<IntKey<UnitType>, uint>>` |
| `+0x30` | `_abilityUseCount` | `Dictionary<uint, Dictionary<IntKey<Ability>, int>>` |
| `+0x38` | `_contextKillCounts` | `Dictionary<int, int>` |
| `+0x40` | `_contextLostCounts` | `Dictionary<int, int>` |
| `+0x48` | `_contextProducedCounts` | `Dictionary<int, Dictionary<IntKey<UnitType>, int>>` |
| `+0x50` | `_trackUnitsProduced` | `bool` |
| `+0x58` | `_unitsProducedEntityId` | `Dictionary<uint, EntityIdSet>` |
| `+0x60` | `_staticGameData` | `StaticGameData` |
| `+0x68` | `_softResetting` | `bool` |

`ConditionStatsContextType` : `Kill = 0`, `Lost = 1`, `Produced = 2`.

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C140D0`

```text
ConditionStatsTrackingSystem(deps):
    _staticGameData = deps.StaticGameData
    // 8 dictionnaires
    _unitManager.UnitsInitialized        += UnitManager_UnitsInitialized
    _simulation.FrameUpdatedEvent        += Simulation_FrameUpdatedEvent
    _simulation.SimulationShutdownEvent  += Simulation_SimulationShutdownEvent
```

### 3.2 `Simulation_FrameUpdatedEvent` — `0x183C148B0`

```text
FrameUpdatedEvent(sender, e):
    events = frame.Events                // IReadOnlyNativeSparseDataSet<uint>
    pour chaque événement:
        switch (type):
            Kill:     _unitKillCount[army][unitType]++
            Lost:     _unitLostCount[army][unitType]++
            Produced: _unitProducedCount[army][unitType]++
                      _unitLastProducedEntityId[army][unitType] = entityId
                      si _trackUnitsProduced: _unitsProducedEntityId[army].Add(entityId)
            Ability:  _abilityUseCount[army][ability]++
        si contexte: mettre à jour _contextKill/Lost/ProducedCounts
```

**Preuves** : `Dictionary<IntKey<UnitType>,int>`,
`Dictionary<IntKey<Ability>,int>`, `EntityIdSet`, `IntKey<UnitType>`,
`IntKey<Ability>`.

### 3.3 API publique

```csharp
int TotalUnitsKilled(uint armyId, LabelFilter filter);
int TotalUnitsLost(uint armyId, LabelFilter filter);
int TotalUnitsProduced(uint armyId, LabelFilter filter);
int UnitKilled(uint armyId, IntKey<UnitType> unitType, LabelFilter filter, object context = null);
int UnitLost(uint armyId, IntKey<UnitType> unitType, LabelFilter filter, object context = null);
int UnitProduced(uint armyId, IntKey<UnitType> unitType, LabelFilter filter, object context = null);
uint UnitProducedLastEntity(uint armyId, IntKey<UnitType> unitType, LabelFilter filter);
int TotalAbilityUsageCount(uint armyId, IntKey<Ability> ability);
EntityIdSet GetTrackedProducedUnits(uint armyId);
void SetTrackProducedEntityIds(bool);
void CleanUpHistory(ConditionStatsContextType);
void CleanUpHistory();
```

`LookUpCommon` factorise la lecture des dictionnaires.

### 3.4 `Reset` — `0x183C17310`

`SoftReset` : `_softResetting = true` puis vide les compteurs de **contexte**
uniquement ; `HardReset` : vide tout. (La distinction est visible dans le corps :
`_softResetting` est lu.)

---

## 4. Dépendances

`Simulation` (événements de frame), `UnitManager`, `StaticGameData`
(types d'unités), `LabelFilter`, `EntityIdSet`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| compter pour un objectif | passer un `contextObject` à `UnitKilled/Lost/Produced` |
| suivre les entités produites | `SetTrackProducedEntityIds(true)` |
| lire un compteur | `TotalUnits*`, `Unit*` |
| purger | `CleanUpHistory` |

---

## 6. Contraintes

- **Clé de contexte** : `Dictionary<int,int>` indexé par un identifiant
  d'objet ; un `contextObject` null n'incrémente pas les compteurs de contexte.
- **Soft reset** : ne vide que le contexte, pas les totaux.
- **Mémoire** : les dictionnaires grandissent avec le nombre d'armées/types.
- **`[BurstCompile]` sur des méthodes managées** : attribut décoratif ici
  (les dictionnaires ne sont pas Burst-compatibles) ; il n'implique pas de job.

---

## 7. Exemples techniques

```csharp
int kills = stats.TotalUnitsKilled(armyId, filter);
int killsCtx = stats.UnitKilled(armyId, unitType, filter, objective);
```

---

## 8. Recettes

**Observer** : tuer une unité → `TotalUnitsKilled` +1.

**Reproduire** : consommer les événements de frame, incrémenter par
(armée, type, contexte).

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| 8 dictionnaires | prouvé | champs + ctor |
| distinction soft/hard | prouvé | `_softResetting` |
| API publique | prouvé | signatures `DiffableCs` |

**État** : complet.