# 04 — `FundSystem`

**Identité** : `Uncapped.Systems.FundSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/FundSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C252C0`, `Reset` `0x183C25570`,
`OnLocalArmyChanged` `0x183C25610`, `UnitManager_UnitsReleased` `0x183C25660`,
`Sim_FrameUpdatedEvent` `0x183C25750`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il met à jour le **visuel des gisements** (`Ore`) : pour chaque bâtiment de
ressources, il retrouve la base (`MapSystem.TryGetMapBaseFund`), calcule la
fraction de ressources restantes et l'applique à chaque `Ore` via
`Ore.SetRemainingResources(float)`.

Il **possède** : `_oreBuffer` (`ComponentArrayBuffer<Ore>`), le calcul de la
fraction.
Il **ne possède pas** : les fonds de base (`MapSystem`), la consommation réelle
(simulation), le HUD (`UIPlayerFunds`).

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_oreBuffer` | `ComponentArrayBuffer<Ore>` |
| `+0x18` | `_mapSystem` | `MapSystem` |
| `+0x20` | `_staticGameData` | `StaticGameData` |

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C252C0`

```text
FundSystem(deps):
    _oreBuffer      = new ComponentArrayBuffer<Ore>()
    _mapSystem      = deps.MapSystem
    _staticGameData = deps.GlobalConfig / StaticGameData
    _unitManager.UnitsReleased        += UnitManager_UnitsReleased
    _simulation.FrameUpdatedEvent     += Sim_FrameUpdatedEvent
    _signalRouter.Subscribe<LocalArmyChangedSignal>(OnLocalArmyChanged)
```

### 3.2 Par frame — `0x183C25750`

```text
Sim_FrameUpdatedEvent(sender, args):
    armyId = _simulation.LocalPlayerArmyId
    pour chaque bâtiment de ressources (IReadOnlyComponentBuffer<ResourceBuildingData>):
        entityId       = unit.EntityId
        expansionOrder = building.ExpansionOrder          // GetUint
        si _mapSystem.TryGetMapBaseFund(args, entityId, expansionOrder, out var baseFund):
            total  = building.MaxWorkersTotalMiningTime    // GetFloat, __offset(0xA)
            left   = building.MaxWorkersTotalMiningTimeLeft // GetFloat, __offset(0xC)
            fraction = left / total                        // divss xmm6,xmm0
            pour chaque ore de baseFund.Ore:               // IReadOnlyCollection<Ore>
                ore.SetRemainingResources(fraction)        // 0x183BE69F0
```

**Preuves** : `TryGetMapBaseFund` `0x183C36E20`, `GetUint`/`GetFloat`
(FlatBuffers `Table`), `SetRemainingResources` `0x183BE69F0`,
`IReadOnlyUnitSet`, `ComponentArrayBuffer<Ore>`, `MapBaseFund.Ore`.

> **Preuve du sens** : le code lit `__offset(0xA)` (champ 3 =
> `max_workers_total_mining_time`) puis `__offset(0xC)` (champ 4 =
> `max_workers_total_mining_time_left`), et fait `divss xmm6, xmm0` avec
> `xmm6` = valeur du champ 4 : c'est donc **`left / total`**, la fraction
> **restante**. `Ore.SetRemainingResources` la compare à 0 (`comiss`/`seta`) :
> `> 0` active `_remainingResourcesContent`, `<= 0` active
> `_emptyResourcesContent`. Les deux sens concordent.

### 3.3 Signaux et reset

| Déclencheur | Handler | Effet |
|---|---|---|
| `LocalArmyChangedSignal` | `OnLocalArmyChanged` (`0x183C25610`) | recalcul au changement d'armée locale |
| `UnitManager.UnitsReleased` | `UnitManager_UnitsReleased` | retire les unités mortes du cache |
| `Reset(ResetMode)` | — | vide `_oreBuffer` et les caches |

---

## 4. Dépendances

`MapSystem` (fonds), `Simulation` (armée locale + frames), `UnitManager`
(unités), `SignalRouter`, `StaticGameData` (types de bâtiments).

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer la source de revenu | `Sim_FrameUpdatedEvent` (ajouter un buffer) |
| changer l'affichage | `SetRemainingResources` (côté unité/HUD) |
| recalculer à la demande | publier `LocalArmyChangedSignal` |

---

## 6. Contraintes

- **Dépend de la carte** : sans `MapSystem.TryGetMapBaseFund`, aucune ressource
  n'est présentée (`LogError`).
- **Une seule armée** : le calcul utilise `LocalPlayerArmyId` ; le multi-armée
  (spectateur) n'est pas couvert ici.
- **Valeurs flatbuffer** : le montant est un `GetFloat` ; une erreur de schéma
  donne 0 silencieusement.

---

## 7. Exemples techniques

```csharp
foreach (var building in frame.ResourceBuildings)
{
    if (!building.IsBuilt) continue;

    if (!mapSystem.TryGetMapBaseFund(args, building.EntityId,
                                     building.ExpansionOrder, out var baseFund))
        continue;

    float total = building.MaxWorkersTotalMiningTime;
    float left  = building.MaxWorkersTotalMiningTimeLeft;
    float fraction = total > 0f ? left / total : 0f;

    foreach (var ore in baseFund.Ore)          // IReadOnlyCollection<Ore>
        ore.SetRemainingResources(fraction);   // 0x183BE69F0
}
```

---

## 8. Recettes

**Observer** : miner un gisement → son visuel s'épuise
(`Ore.SetRemainingResources`) ; couper la simulation fige le visuel.

**Reproduire** : voir §7 ; l'ordre des bâtiments est indifférent, chaque `Ore`
n'appartient qu'à une base.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| lecture des fonds de base | prouvé | `0x183C25750` → `0x183C36E20` |
| `Ore.SetRemainingResources(float)` | prouvé | `0x183BE69F0` |
| abonnements | prouvé | constructeur `0x183C252C0` |
| champs lus (`IsBuilt`, `ExpansionOrder`, `MaxWorkersTotalMiningTime*`) | prouvé | accès flatbuffer `GetUint`/`GetFloat` |
| ratio `left / total` | prouvé | `divss` après `__offset(0xC)`/`__offset(0xA)` (`0x183C25BD0`→`0x183C25C1D`) |

**État** : complet.