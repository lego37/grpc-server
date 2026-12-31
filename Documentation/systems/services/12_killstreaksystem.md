# 12 — `KillStreakSystem`

**Identité** : `Uncapped.Systems.KillStreakSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/KillStreakSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C2DB70`, `Register` `0x183C2DFD0`,
`UnitManager_UnitsDying` `0x183C2E060`, `ProcessUnitData` `0x183C2E750`,
`GetKillStreakData` `0x183C2E910`, `Reset` `0x183C2EAD0`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il comptabilise les **séries d'éliminations** par couple
`(armyId, unitType)` et déclenche les événements de série sur l'unité tueuse.

Il **possède** : `_killStreakRuntimeData`
(`Dictionary<uint, Dictionary<uint, StreakData>>`), `_lethalHits`
(coups létaux de la frame), `_targetUnitTypes` (types suivis).
Il **ne possède pas** : la mort (natif), les récompenses/annonces
(`EventRunner`, announcer).

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_killStreakRuntimeData` | `Dictionary<uint, Dictionary<uint, StreakData>>` |
| `+0x18` | `_lethalHits` | `ComponentBuffer<(uint attackerArmyId, uint attackerUnitType, uint attackerEntityId)>` |
| `+0x20` | `_targetUnitTypes` | `SparseSet` |

Constante : `GlobalCooldown = 5f` (secondes).

`StreakData` : compteur de série, dernier temps, cible.

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C2DB70`

```text
KillStreakSystem(deps):
    _killStreakRuntimeData = new Dictionary<uint, Dictionary<uint, StreakData>>()
    _lethalHits            = new ComponentBuffer<(uint, uint, uint)>(new EntityIdSet(...))
    _targetUnitTypes       = new SparseSet(...)
    _unitManager.UnitsDying += UnitManager_UnitsDying
    _signalRouter.Subscribe<RegisterKillStreakSignal>(Register)
```

### 3.2 `Register` — `0x183C2DFD0`

```text
Register(RegisterKillStreakSignal s):
    _targetUnitTypes.Add(s.UnitType);       // IntKey<UnitType>
```

Seuls les types enregistrés produisent des séries.

### 3.3 `UnitManager_UnitsDying` — `0x183C2E060`

```text
UnitManager_UnitsDying(sender, args):
    pour chaque unité mourante:
        (army, type, entity) = _lethalHits[entityId]     // coup létal
        if (!_targetUnitTypes.Contains(type)) continue
        ProcessUnitData(type, unit)                       // 0x183C2E750
        unit.EventOwner.TriggerKillStreakEvents();        // 0x183C02150
```

**Preuves** : `IReadOnlyNativeSparseDataSet<uint>`, `UnitManager` (TypeInfo),
`TriggerKillStreakEvents` (`0x183C02150`).

### 3.4 `ProcessUnitData` / `GetKillStreakData`

```text
ProcessUnitData(unitType, unit):
    data = GetKillStreakData(unit.ArmyId, unitType)       // crée l'entrée si absente
    si (now - data.LastTime) > GlobalCooldown:
        data.Count = 1
    sinon:
        data.Count++
    data.LastTime = now
```

`GetKillStreakData(armyId, unitType)` (`0x183C2E910`) crée les deux niveaux de
dictionnaire à la demande.

### 3.5 `Reset` — `0x183C2EAD0`

Vide `_killStreakRuntimeData`, `_lethalHits` et `_targetUnitTypes` (les types
doivent être ré-enregistrés par `RegisterKillStreakSignal`).

---

## 4. Dépendances

`UnitManager.UnitsDying`, `EventOwner.TriggerKillStreakEvents`,
`SignalRouter`, `ComponentBuffer` (coups létaux), `SparseSet`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| suivre un nouveau type | publier `RegisterKillStreakSignal` |
| changer le cooldown | constante `GlobalCooldown = 5f` |
| lire une série | `GetKillStreakData(armyId, unitType)` |
| réinitialiser | `Reset` (perd les types enregistrés) |

---

## 6. Contraintes

- **Cooldown global** : 5 s entre deux incréments pour un même couple.
- **Enregistrement obligatoire** : un type non enregistré ne compte pas.
- **Coup létal** : dépend de `_lethalHits` rempli par la simulation ; une mort
  sans coup létal (script, environnement) n'incrémente pas.
- **Reset** : vide aussi les types ; un reset sans ré-enregistrement désactive le
  système.

---

## 7. Exemples techniques

```csharp
signalRouter.PostSignal(new RegisterKillStreakSignal(new IntKey<UnitType>(42)));
StreakData d = killStreak.GetKillStreakData(armyId, unitType);
```

---

## 8. Recettes

**Observer** : tuer 5 unités du même type en moins de 5 s → série ; au-delà, la
série repart à 1.

**Reproduire** : voir §3.3/§3.4.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| cooldown 5 s | prouvé | constante `GlobalCooldown` |
| déclenchement sur `UnitsDying` | prouvé | constructeur + handler |
| `TriggerKillStreakEvents` | prouvé | `0x183C02150` |
| sémantique de `StreakData` | prouvé | `DoStreak` (`0x183BE41C0`) : `_streak++` si `_lastTrigger+cooldown > now`, sinon `_streak=1` ; `_lastTrigger=Time.time` |

**État** : complet.