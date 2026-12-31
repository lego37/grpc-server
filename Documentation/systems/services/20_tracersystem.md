# 20 — `TracerSystem`

**Identité** : `Uncapped.Systems.TracerSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/TracerSystem.cs`.
**Niveau** : **prouvé** (contrat) + renvoi.

**Interfaces** : `IGameplaySystem`, `ILateUpdateGameSystem`.

**Adresses** : constructeur `0x183C5E090`, `LateUpdate` `0x183C62990`,
`Reset` `0x183C5EC70`, `OnTracerEvent` `0x183C635B0`,
`ProcessState` `0x183C61C90`, `ProcessImpact` `0x183C60660`,
`PlayHit` `0x183C604E0`, `ProcessTracerHit` `0x183C5FA20`.

**État** : **complet** — le détail fonctionnel (muzzle/tracer/impact, `TracerData`)
est dans [`../../vfx/06_tracers_projectiles_et_impacts.md`](../../vfx/06_tracers_projectiles_et_impacts.md)
et [`../../vfx/fonctions/04_tracer_system.md`](../../vfx/fonctions/04_tracer_system.md).

---

## 1. Rôle et frontière

Il joue les **tracers** (muzzle → point d'impact) et les effets d'impact, en
présentation pure. Il ne décide pas des tirs (simulation).

Il **possède** : `_tracerEvents`, `_states`, `_deferredHits`, les pools
(`ObjectPool<TracerState>`, `ObjectPool<DeferredHitEffect>`).
Il **ne possède pas** : la décision de tir, les dégâts.

---

## 2. Cartographie (contrat système)

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_presentationTime` | `IPresentationTime` |
| `+0x18` | `_simulation` | `Simulation` |
| `+0x20` | `_unitManager` | `UnitManager` |
| `+0x28` | `_signalRouter` | `SignalRouter` |
| `+0x30` | `_statesPool` | `ObjectPool<TracerState>` |
| `+0x38` | `_deferredHitsPool` | `ObjectPool<DeferredHitEffect>` |
| `+0x40` | `_tracerEvents` | `List<TracerEvent>` |
| `+0x48` | `_states` | `List<TracerState>` |
| `+0x50` | `_deferredHits` | `List<DeferredHitEffect>` |
| `+0x58` | `_hardpointIndex` | `ComponentBuffer<int>` |
| `+0x60` | `_indexCache` | `List<int>` |
| `+0x68` | `_hardpointIndiciesToRemove` | `FixedCapacityArray<uint>` |

Constantes : `MaxExpectedActiveTracers = 2048`, `MaxExpectedGunsPerUnit = 12`.

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C5E090`

```text
TracerSystem(deps):
    _presentationTime = deps.PresentationTime
    _simulation       = deps.Simulation
    _unitManager      = deps.UnitManager
    _signalRouter     = deps.SignalRouter
    _statesPool        = new ObjectPool<TracerState>(...)
    _deferredHitsPool  = new ObjectPool<DeferredHitEffect>(...)
    _hardpointIndex    = new ComponentBuffer<int>(...)
    _hardpointIndiciesToRemove = new FixedCapacityArray<uint>(...)
    // abonnement Action<TracerEvent> (preuve : TypeInfo dans le ctor)
```

### 3.2 Par frame

```text
LateUpdate():                       // 0x183C62990
    UpkeepIndexBuffer()
    pour chaque TracerEvent: créer/remplir TracerState
    pour chaque TracerState:
        if (!ProcessState(state)) libérer
    pour chaque DeferredHitEffect: si TimeLeft écoulé -> PlayHit
```

`PlayHit` (`0x183C604E0`) passe par `VisualEffectManager.PlayGlobalVisualEffect`.

### 3.3 `Reset` — `0x183C5EC70`

Vide `_tracerEvents`, `_states`, `_deferredHits` et rend les objets aux pools.

---

## 4. Dépendances

`Simulation`, `UnitManager`, `SignalRouter`, `VisualEffectManager`
(impacts), `IVisualEffectPool`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| changer le rendu d'un tracer | `TracerEffectEventConfig` (asset) |
| changer la cadence | `TracerData.Delay` / `Speed` |
| ajouter un impact | `PlayHit` / `ProcessImpact` |

---

## 6. Contraintes

- **Non looping** : `TracerEffectEventConfig.CreateEventHandle` lève
  `NotImplementedException` (preuve `0x183E98A00`).
- **Pool** : `TracerState` et `DeferredHitEffect` doivent être rendus.
- **Capacité** : 2048 tracers actifs attendus.

---

## 7. Exemples techniques

Voir [`../../vfx/06`](../../vfx/06_tracers_projectiles_et_impacts.md) §7.

---

## 8. Recettes

Voir [`../../vfx/13_recettes.md`](../../vfx/13_recettes.md) §4.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `LateUpdate` actif | prouvé | `0x183C62990` |
| pools d'état | prouvé | champs + ctor |
| `Reset` vide les listes | prouvé | `0x183C5EC70` |

**État** : complet (contrat) ; détail dans `vfx/06`.