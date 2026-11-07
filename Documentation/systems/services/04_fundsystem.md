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

Il présente les **ressources restantes** de l'armée locale : il lit les fonds de
base (`MapSystem.TryGetMapBaseFund`) et un buffer de gisements (`Ore`), puis
pousse le total sur l'unité/le HUD via `SetRemainingResources(float)`.

Il **possède** : `_oreBuffer`, le calcul du total.
Il **ne possède pas** : les fonds de base (`MapSystem`), l'affichage
(`UIPlayerFunds`), la consommation réelle (simulation).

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
    pour chaque unité de type "resource building" (IntKey<UnitType>):
        entityId      = unit.EntityId
        expansionOrder = lecture flatbuffer (GetUint)
        si _mapSystem.TryGetMapBaseFund(args, entityId, expansionOrder, out fund):
            total += fund.Amount            // GetFloat
    total += gisements (_oreBuffer)
    SetRemainingResources(total)
```

**Preuves** : `TryGetMapBaseFund` `0x183C36E20`, `GetUint`/`GetFloat`
(FlatBuffers `Table`), `SetRemainingResources` `0x183BE69F0`,
`IReadOnlyUnitSet`, `ComponentArrayBuffer<Ore>`.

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
// reproduire le total
float total = 0f;
foreach (var ore in oreBuffer) total += ore.Amount;
if (mapSystem.TryGetMapBaseFund(args, hqEntityId, 0, out var fund))
    total += fund.Amount;
unit.SetRemainingResources(total);
```

---

## 8. Recettes

**Observer** : mettre `MapSystem.TryGetMapBaseFund` en échec (entité inconnue)
→ `Debug.LogError("Missing HQ BaseFund...")`, le total reste à 0.

**Reproduire** : voir §3.2 ; l'ordre est indifférent (somme).

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| lecture des fonds de base | prouvé | `0x183C25750` → `0x183C36E20` |
| `SetRemainingResources(float)` | prouvé | `0x183BE69F0` |
| abonnements | prouvé | constructeur `0x183C252C0` |
| calcul exact du total (ordre, monnaie) | inféré | somme des `GetFloat` |

**État** : complet.