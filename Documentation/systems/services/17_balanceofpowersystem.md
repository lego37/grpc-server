# 17 — `BalanceOfPowerSystem`

**Identité** : `Uncapped.Systems.BalanceOfPowerSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/BalanceOfPowerSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul). `Reset` = **corps vide** partagé.

**Adresses** : constructeur `0x183C12B30`,
`Simulation_FrameUpdatedEvent` `0x183C12DA0`,
`Simulation_GameCreatedEvent` `0x183C12D90` (vide),
`ProcessBalanceOfPower` `0x183C13000`,
`TriggerBalanceOfPowerAlert` `0x183C130C0`,
`TriggerSuddenDeathAlert` `0x183C13430`,
`IsWinningInSuddenDeath` `0x183C137A0`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il surveille l'**équilibre des forces** (`BalanceOfPower`) et déclenche les
alertes d'annonceur « balance of power » et « mort subite » (sudden death).

Il **possède** : `_suddenDeathTriggered`, `_balanceOfPowerTriggered`, les deux
alertes.
Il **ne possède pas** : le calcul de l'équilibre (flatbuffer `BalanceOfPower`),
l'annonceur (`AnnouncerManager`).

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_suddenDeathTriggered` | `bool` |
| `+0x11` | `_balanceOfPowerTriggered` | `bool` |
| `+0x18` | `_announcerManager` | `AnnouncerManager` |
| `+0x20` | `_simulation` | `Simulation` |
| `+0x28` | `_unitManager` | `UnitManager` |

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C12B30`

```text
BalanceOfPowerSystem(deps):
    _announcerManager = deps.AnnouncerManager
    _simulation       = deps.Simulation
    _unitManager      = deps.UnitManager
    _simulation.FrameUpdatedEvent += Simulation_FrameUpdatedEvent
    _simulation.GameCreatedEvent  += Simulation_GameCreatedEvent   // vide
```

### 3.2 `Simulation_FrameUpdatedEvent` — `0x183C12DA0`

```text
FrameUpdatedEvent(sender, args):
    bop = args.Frame.BalanceOfPower          // flatbuffer
    if (bop == null) return
    ProcessBalanceOfPower(_simulation, bop)
```

### 3.3 `ProcessBalanceOfPower` — `0x183C13000`

```text
ProcessBalanceOfPower(sim, bop):
    if (!_balanceOfPowerTriggered && bop.IsAliased == false)  // get_IsAliased
    {
        isWinning = IsWinningInSuddenDeath(bop, localAllianceId)
        TriggerBalanceOfPowerAlert(isWinning)
        _balanceOfPowerTriggered = true
    }
    if (bop.SuddenDeathActive)                                // get_SuddenDeathActive
    {
        if (!_suddenDeathTriggered)
        {
            TriggerSuddenDeathAlert(IsWinningInSuddenDeath(bop, localAllianceId))
            _suddenDeathTriggered = true
        }
    }
```

**Preuves** : `get_IsAliased` (`0x1839FF1C0`), `get_SuddenDeathActive`
(`0x183A070F0`), `IsWinningInSuddenDeath` (`0x183C137A0`).

### 3.4 `TriggerBalanceOfPowerAlert(isWinning)` — `0x183C130C0`

```text
hqId = GetHeadQuartersId(frame, localAllianceId)   // 0x183C6F290
if (hqId == 0) {
    Debug.LogWarning($"Player{0} HQ not found by Unit Manager, not able to trigger {1} in balance of power");
    return
}
ctx = UnsafeGenericPool<EventContext>.Get()
ctx.EventOwnerId = hqId
_announcerManager.TriggerAnnouncerTimelineEvent(ctx, hqUnit, null, alertKey)
```

`alertKey` est un `IntKey<AlertEventRequirementElement>` choisi selon
`isWinning`.

`TriggerSuddenDeathAlert` (`0x183C13430`) est **identique** mais compile
uniquement si `ENABLE_SUDDEN_DEATH_ALERTS` est défini
(`[Conditional("ENABLE_SUDDEN_DEATH_ALERTS")]`).

### 3.5 `IsWinningInSuddenDeath` — `0x183C137A0`

Compare les valeurs `BalanceOfPower` (flatbuffer) de l'alliance locale et de
l'adversaire : lecture `GetUint`/`GetShort`, puis comparaison.

### 3.6 `Reset`

Corps **vide** (`0x186AF170`) : les flags `_suddenDeathTriggered` /
`_balanceOfPowerTriggered` **ne sont pas remis à zéro** par `ResetSystems`.

> C'est un **piège réel** : après un reset de partie dans le même processus, les
> alertes ne se redéclenchent pas. Contournement : réinstancier le système ou
> patcher `Reset`.

---

## 4. Dépendances

`Simulation` (`BalanceOfPower`), `UnitManager` (HQ), `AnnouncerManager`,
`EventContext` (pool), `AlertEventRequirementElement`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer le texte/annonce | `AlertEventRequirementElement` (table d'alertes) |
| changer la condition | `IsWinningInSuddenDeath` |
| réarmer les alertes | patch de `Reset` (sinon nouveau processus) |

---

## 6. Contraintes

- **Flags non réinitialisés** (voir §3.6).
- **HQ obligatoire** : sans `HeadQuarters` trouvé, l'alerte est un
  `LogWarning`, pas une exception.
- **Aliasing** : `bop.IsAliased` empêche de déclencher sur une valeur
  « partagée ».
- **Compilation conditionnelle** : l'alerte de mort subite peut être absente.

---

## 7. Exemples techniques

```csharp
// réarmer manuellement les alertes (contournement)
typeof(BalanceOfPowerSystem)
    .GetField("_balanceOfPowerTriggered", BindingFlags.NonPublic | BindingFlags.Instance)
    .SetValue(system, false);
```

---

## 8. Recettes

**Observer** : provoquer un déséquilibre → annonce « balance of power » ; activer
la mort subite → seconde annonce.

**Reproduire** : lire `BalanceOfPower` par frame, comparer les deux alliances,
déclencher une seule fois par état.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| deux flags one-shot | prouvé | champs + `ProcessBalanceOfPower` |
| `Reset` vide | prouvé | `0x186AF170` |
| annonce via `AnnouncerManager` | prouvé | `0x183B27DC0` |
| condition `IsAliased == false` | prouvé | getter `0x1839FF1C0` appelé puis branche dans `0x183C13000` |

**État** : complet.