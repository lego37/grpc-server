# 27 — `LightLimiterSystem`

**Identité** : `Uncapped.Systems.LightLimiterSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/LightLimiterSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem` (seul).

**Adresses** : constructeur `0x183C32DE0`, `Reset` `0x183C354F0`,
`OnLightEvent` (`LightRequestSignal`),
`LimitEntityLightsBasedOnPriority`,
`BeginContextRendering(ScriptableRenderContext, List<Camera>)`,
`ReportEnvironmentLightsFrustumBudget(ScriptableRenderContext)`,
`TrackEntityLight`, `Simulation_GameCreatedEvent`,
`Simulation_GamePresentationStartedEvent`, `Simulation_SimulationShutdownEvent`,
`UnitManager_UnitsInitialized/Released`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il **budgète les lumières** : par entité, à l'écran, et pour l'environnement ;
il valide (`ValidatedLightSignal`) ou rejette les `LightRequestSignal`.

Il **possède** : `_entityLights`, `_lightLimitingPriorityQueue`,
`_environmentLightsForBudgetReporting`.
Il **ne possède pas** : le rendu des lumières (`LightSystem`), les composants
(`LightLimitingComponent`).

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_prevEnvironmentLightsSeen` | `int` |
| `+0x14` | `_maxEnvironmentLightsSeen` | `int` |
| `+0x18` | `_environmentLightsForBudgetReporting` | `HashSet<Light>` |
| `+0x20` | `_signalRouter` | `SignalRouter` |
| `+0x28` | `_entityLights` | `ComponentArrayBuffer<Light>` |
| `+0x30` | `_simulation` | `Simulation` |
| `+0x38` | `_lightLimitingPriorityQueue` | `PriorityQueue<EntityLightActivation,int>` |
| `+0x40` | `_lightScratchPad` | `List<Light>` |

Constantes :

| Constante | Valeur | Sens |
|---|---:|---|
| `EnvironmentLightCountInFrustumBudget` | 24 | budget lumières d'environnement |
| `MaxOnScreenLightCount` | 64 | max à l'écran |
| `MaxLightsPerEntity` | 8 | max par entité |

`EntityLightActivation` : `{ uint EntityId; Light Light; ValidatedLightSignal? LightSignal; }`.

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C32DE0`

```text
LightLimiterSystem(deps):
    _signalRouter = deps.SignalRouter
    _simulation   = deps.Simulation
    _entityLights = new ComponentArrayBuffer<Light>(...)
    _lightLimitingPriorityQueue = new PriorityQueue<...>()
    _lightScratchPad = new List<Light>()
    _router.Subscribe<LightRequestSignal>(OnLightEvent)
    _simulation.GamePresentationStartedEvent += Simulation_GamePresentationStartedEvent
    _unitManager.UnitsInitialized            += UnitManager_UnitsInitialized
    _unitManager.UnitsReleased               += UnitManager_UnitsReleased
    _simulation.GameCreatedEvent             += Simulation_GameCreatedEvent
    _simulation.SimulationShutdownEvent      += Simulation_SimulationShutdownEvent
```

### 3.2 `Simulation_GameCreatedEvent` — `0x183C334D0`

```text
GameCreatedEvent(...):
    RenderPipelineManager.beginContextRendering += BeginContextRendering
```

`beginContextRendering` est le **hook de rendu** (HDRP/SRP) : le budget est
recalculé à chaque début de contexte, avec la liste des caméras.

### 3.3 `BeginContextRendering`

```text
BeginContextRendering(context, cameras):
    LimitEntityLightsBasedOnPriority()
    ReportEnvironmentLightsFrustumBudget(context)
```

### 3.4 `LimitEntityLightsBasedOnPriority`

```text
pour chaque entité:
    trier ses lumières par priorité (PriorityQueue<EntityLightActivation,int>)
    garder au plus MaxLightsPerEntity (8)
    si le total à l'écran dépasse MaxOnScreenLightCount (64):
        désactiver les moins prioritaires
```

`PriorityQueue<,>` est la file 4-aire de `Uncapped.Collections` (`Arity = 4`,
`Log2Arity = 2`) : elle ne stocke **aucun numéro d'insertion** (champs
`_nodes`, `_comparer`, `_size`, `_version`). **À priorité égale, l'ordre n'est
donc pas garanti** (ce n'est pas FIFO) ; c'est un comportement prouvé par la
structure de la classe.

### 3.5 `OnLightEvent` (`LightRequestSignal`)

Ajoute la demande à la file ; la validation effective a lieu au prochain
`BeginContextRendering`, qui émet `ValidatedLightSignal` vers `LightSystem`.

### 3.6 `Simulation_SimulationShutdownEvent`

Désabonne `beginContextRendering` et vide les structures.

### 3.7 `Reset`

Vide `_entityLights`, la file de priorité et le scratchpad.

---

## 4. Dépendances

`SignalRouter`, `Simulation`, `RenderPipelineManager`
(`beginContextRendering`), `PriorityQueue`, `LightLimitingComponent`,
`ValidatedLightSignal`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer les budgets | constantes `MaxOnScreenLightCount`, `MaxLightsPerEntity`, `EnvironmentLightCountInFrustumBudget` |
| changer la priorité | `LightLimitingComponent` (priorité par entité) |
| émettre une lumière | `LightRequestSignal` |
| instrumenter | `ValidateLightLimiter` (editor) |

---

## 6. Contraintes

- **Hook de rendu** : sans `GameCreated`, `beginContextRendering` n'est pas
  abonné et aucune lumière n'est validée.
- **Budget global** : 64 lumières à l'écran, 8 par entité, 24 d'environnement.
- **Tri** : `PriorityQueue` par priorité ; à priorité égale, ordre indéfini.
- **Désabonnement** : obligatoire au shutdown (sinon callback sur objet mort).

---

## 7. Exemples techniques

```csharp
signalRouter.PostSignal(new LightRequestSignal {
    // entité, prefab, priorité, durée
});
```

---

## 8. Recettes

**Observer** : sélectionner 10 unités avec lumière → seules les 8 plus
prioritaires s'allument.

**Reproduire** : budget par entité + budget global, appliqué au début de chaque
contexte de rendu.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| hook `beginContextRendering` | prouvé | `0x1850C7EA0` |
| trois budgets | prouvé | constantes |
| `PriorityQueue` | prouvé | champ + ctor |
| désactivation | prouvé | `SetEnabled(Component, bool)` (`0x183B03750`) selon priorité et budgets |

**État** : complet.