# 03 — `MapSystem`

**Identité** : `Uncapped.Systems.MapSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/MapSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C36540`, `Reset` `0x183C36A30`,
`Sim_FrameUpdatedEvent` `0x183C36DE0`, `TryGetMapBaseFund` `0x183C36E20`,
`InitializeBaseFundBuffers` `0x183C38310`, `InitializeTechBuildingBuffer`
`0x183C376D0`, `InitializeArmyColors` `0x183C37270`,
`InitializeExpansionActivationBuffer` `0x183C38D60`,
`GetMapPerspective` `0x183C398E0`,
`GetLocalAlliancePerspectiveArmyId` `0x183C39950`,
`GetAllianceMapTechBuildings` `0x183C371F0`,
`OnExpansionBuilt` `0x183C373E0`, `OnGameSpeedChangedSignal` `0x183C39AD0`,
`ClearAllMapTechBuildingCachedInfo` `0x183C369C0`.

**État** : **complet**.

---

## 1. Rôle et frontière

`MapSystem` est le **cache de la carte statique et des ressources de base** :
fonds de HQ/expansions, bâtiments technologiques par alliance, activation des
expansions, perspective de carte (miroir X pour l'armée locale).

Il **possède** : `_hqFundBuffer`, `_expansionFundBuffer`,
`_techBuildingAllianceBuffer`, `_expansionActivationBuffer`, `MaxOreCount`,
`GetMapPerspective`, `TryGetMapBaseFund`.
Il **ne possède pas** : le chargement de la scène de map (`MapManager`), les
fonds dynamiques par unité (`FundSystem`), le rendu.

---

## 2. Cartographie

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `+0x10` | `_hqFundBuffer` | `SparseDataSet<MapBaseFund>` | fonds des HQ par entité |
| `+0x18` | `_expansionFundBuffer` | `ComponentArrayBuffer<MapBaseFund>` | fonds des expansions |
| `+0x20` | `_techBuildingAllianceBuffer` | `ComponentArrayBuffer<MapTechBuilding>` | bâtiments tech |
| `+0x28` | `_expansionActivationBuffer` | `ComponentArrayBuffer<MapExpansionActivation>` | activation |
| `+0x30` | `_simulation` | `Simulation` | frames |
| `+0x38` | `_mapManager` | `MapManager` | scène / données de map |
| `+0x40` | `_armyColorsManager` | `ArmyColorsManager` | couleurs de perspective |
| `+0x48` | `_clientGlobalConfig` | `ClientGlobalConfigDefinition` | tuning |
| `+0x50` | `_hasUpdated` | `bool` | init unique |
| `+0x54` | `MaxOreCount` | `int` (propriété) | nombre max de gisements |

### 2.1 Structures lues

| Type | Source | Champs utiles |
|---|---|---|
| `MapBaseFund` | **MonoBehaviour** (mapping armée/expansion) | `IsHQ`, `ExpansionOrder`, `ArmyPosition`, `Ore` (`IReadOnlyCollection<Ore>`), `SpawnWorkerProgressBars` |
| `MapTechBuilding` | flatbuffer | alliance, position, type |
| `MapExpansionActivation` | flatbuffer | expansion, état |
| `Ore` | `ComponentArrayBuffer<Ore>` | gisements |
| `ResourceBuildingData` | `IReadOnlyComponentBuffer<...>` | bâtiment de ressources |

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C36540`

```text
MapSystem(deps):
    _simulation      = deps.Simulation
    _mapManager      = deps.MapManager
    _armyColorsManager = deps.ArmyColorsManager
    _clientGlobalConfig = deps.ClientGlobalConfig

    _simulation.FrameUpdatedEvent          += Sim_FrameUpdatedEvent
    _signalRouter.Subscribe<LocalArmyChangedSignal>(OnLocalArmyChanged)
    _signalRouter.Subscribe<ExpansionBuiltSignal>(OnExpansionBuilt)
    _signalRouter.Subscribe<CosmeticArmyColorsLoadedSignal>(OnCosmeticArmyColorsLoaded)
    _signalRouter.Subscribe<GameSpeedChangedSignal>(OnGameSpeedChangedSignal)
```

### 3.2 Première frame — `0x183C36DE0`

```text
Sim_FrameUpdatedEvent(sender, args):
    if (_hasUpdated) return;              // init unique (prouvé par le saut)
    _hasUpdated = true;
    InitializeBaseFundBuffers();
    InitializeTechBuildingBuffer();
    InitializeArmyColors();
    InitializeExpansionActivationBuffer();
```

Les quatre `Initialize*` :

| Méthode | Ce qu'elle construit | Types |
|---|---|---|
| `InitializeBaseFundBuffers` | `_hqFundBuffer` + `_expansionFundBuffer`, triés (`Comparison<MapBaseFund>`) | `Ore`, `MapBaseFund` |
| `InitializeTechBuildingBuffer` | `_techBuildingAllianceBuffer` + dictionnaire alliance → liste | `MapTechBuilding` |
| `InitializeArmyColors` | applique `CosmeticArmyColors` de la perspective locale | `CosmeticItem` |
| `InitializeExpansionActivationBuffer` | `_expansionActivationBuffer` | `MapExpansionActivation` |

### 3.3 `TryGetMapBaseFund` — `0x183C36E20`

```csharp
public bool TryGetMapBaseFund(FrameUpdatedEventArgs args, uint entityId,
                              uint expansionOrder, out MapBaseFund baseFund)
{
    if (expansionOrder == 0)  // HQ
    {
        if (!TryGetHqFund(entityId, out baseFund)) {
            Debug.LogError($"Missing HQ BaseFund in Map for armyId:{armyId}");
            return false;
        }
    }
    else
    {
        if (!TryGetExpansionFund(entityId, expansionOrder, out baseFund)) {
            Debug.LogError($"Missing Expansion BaseFund in Map for armyId:{armyId}, expansionOrder:{expansionOrder}");
            return false;
        }
    }
    return true;
}
```

**Preuve** : les deux chaînes exactes `"Missing HQ BaseFund in Map for
armyId:{0}"` et `"Missing Expansion BaseFund in Map for armyId:{0},
expansionOrder:{1}"`, plus `IReadOnlySparseDataSet_Common<uint>` et les
accesseurs flatbuffer `__offset`/`GetUint`.

C'est **le** point d'entrée utilisé par `FundSystem` et `SpawnWorkerSystem`.

### 3.4 `GetMapPerspective` — `0x183C398E0`

Renvoie `Map.Perspective` (enum) : indique si la carte est vue depuis
l'alliance locale ou retournée (miroir X). Utilisé par tout ce qui convertit
des coordonnées flatbuffer ↔ Unity (`Map+Perspective`).

### 3.5 Signaux

| Signal | Handler | Effet |
|---|---|---|
| `LocalArmyChangedSignal` | `OnLocalArmyChanged` (`0x183C369B0`) | saute directement à `Reset` (preuve : `jmp 0x183C36A30`) |
| `ExpansionBuiltSignal` | `OnExpansionBuilt` | lit `ResourceBuildingData`, appelle `TriggerEvent(IUnitEventData)` |
| `CosmeticArmyColorsLoadedSignal` | `OnCosmeticArmyColorsLoaded` | `GetLocalAlliancePerspectiveArmyId` → `UpdateArmyColors` |
| `GameSpeedChangedSignal` | `OnGameSpeedChangedSignal` | `GetScaledValue(float)` (`0x183DE1290`) sur les caches |

### 3.6 `Reset` — `0x183C36A30`

Vide les quatre buffers (`Clear(Array, int, int)`), remet `_hasUpdated = false`
et appelle `ClearAllMapTechBuildingCachedInfo()`. Au prochain
`FrameUpdatedEvent`, tout est réinitialisé.

---

## 4. Dépendances

| Dépendance | Usage |
|---|---|
| `Simulation.FrameUpdatedEvent` | déclenche l'init |
| `MapManager` | données de map (scène, `SimMap`) |
| `ArmyColorsManager` | couleurs de perspective |
| `ClientGlobalConfig` | `MaxOreCount`, seuils |
| `SignalRouter` | 4 signaux |
| `FundSystem`, `SpawnWorkerSystem`, `TechSystem` | consommateurs de `TryGetMapBaseFund` |

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| ajouter une donnée de carte | étendre `MapFrame` (flatbuffer) + un buffer ici |
| changer la perspective | `GetMapPerspective`, `GetLocalAlliancePerspectiveArmyId` |
| réinitialiser les caches | `Reset` (appelé aussi par `LocalArmyChangedSignal`) |
| exposer un bâtiment tech | `GetAllianceMapTechBuildings(allianceId)` |

---

## 6. Contraintes

- **Init unique** : si `Sim_FrameUpdatedEvent` n'est jamais appelé (partie sans
  map), tous les buffers restent vides et `TryGetMapBaseFund` loggue une erreur.
- **Flatbuffers** : les données de `MapFrame` sont lues par `__offset`/`GetUint`/`GetFloat` ;
  un décalage de schéma casse silencieusement les valeurs.
- **Perspective** : toute conversion de coordonnée doit passer par
  `GetMapPerspective` ; sinon les expansions sont en miroir.
- **Reset** : `Reset` est appelé par le reset global **et** par un changement
  d'armée locale ; il ne doit pas libérer la mémoire native (elle est réutilisée).

---

## 7. Exemples techniques

```csharp
// base d'une entité (HQ : expansionOrder = 0)
if (mapSystem.TryGetMapBaseFund(args, entityId, 0, out MapBaseFund hq))
{
    Debug.Log($"HQ={hq.IsHQ} order={hq.ExpansionOrder}");
    foreach (var ore in hq.Ore) ore.SetRemainingResources(1f);
}

// bâtiments tech d'une alliance
ReadOnlySpan<MapTechBuilding> techs = mapSystem.GetAllianceMapTechBuildings(allianceId);
```

---

## 8. Recettes

**Observer** : provoquer un `Debug.LogError` en demandant un `entityId` inconnu ;
le message exact identifie le cas (HQ vs expansion).

**Reproduire** :

1. charger le `MapFrame` de la simulation ;
2. construire les buffers triés par `armyId` puis `expansionOrder` ;
3. exposer `TryGetMapBaseFund` et `GetAllianceMapTechBuildings` ;
4. sur `LocalArmyChanged`, vider et réinitialiser.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| init unique sur la première frame | prouvé | `0x183C36DE0` |
| `TryGetMapBaseFund` + messages d'erreur | prouvé | `0x183C36E20` |
| `LocalArmyChanged` → `Reset` | prouvé | `jmp 0x183C36A30` |
| quatre buffers | prouvé | champs + `Initialize*` |
| `MapBaseFund` = MonoBehaviour portant `Ore` et `SpawnWorkerProgressBars` | prouvé | `MapBaseFund.cs` (`IsHQ`, `ExpansionOrder`, `Ore`, `SpawnWorkerProgressBars`) |

**État** : complet.