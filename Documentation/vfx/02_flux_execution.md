# 02 — Flux d'exécution

**Rôle** : documenter l'ordre réel d'initialisation et le cycle de vie d'un VFX,
du chargement de l'événement à l'instance rendue.

Preuves : `RGameSingleton..ctor` `0x183DEA900`,
`VisualEffectManager.Init` `0x183C0DCC0`,
`PlayGlobalVisualEffect` `0x183C0E4B0` / `PlayVisualEffectInstance` `0x183C0E800`,
`ReclaimVisualEffects` `0x183C0E090`, `InstancedVFXSystem..ctor` `0x183C28130`,
`LateUpdate` `0x183C2AA70`, `TracerSystem..ctor` `0x183C5E090`,
`LateUpdate` `0x183C62990`, `EventRunner`, `EventOwnerComponent`,
`RGameInstance.InitSystems` `0x183DE1510`.

---

## 1. Vue d'ensemble

```text
[A] Boot / dépendances
    RGameSingleton..ctor (0x183DEA900) crée :
      - PoolManager<VisualEffect, VisualEffectPool>  (IVisualEffectPool)
      - VisualEffectManager        (+0x188)
      - EventHandleManager         (+0x210)
    VisualEffectManager.Init(deps)
      - récupère pool / ClientGlobalConfig / GameServerIntegration
      - démarre la coroutine ProcessUpdate

[B] Création de partie
    RGameInstance.InitSystems(deps)
      - enregistre les IGameplaySystem, dont InstancedVFXSystem et TracerSystem
      - InstancedVFXSystem s'abonne aux signaux VFX
    EventOwnerComponent.Init / RegisterEvents
      - charge les EventCollection (Addressables -> EventConfigAsset)
      - EventRunner.RegisterRequirementEvents(...)

[C] Déclenchement (simulation -> présentation)
    état / hit / label / timeline
      -> EventRunner.TriggerStateEvents / TriggerHitEvents / ...
      -> EventData.Trigger(EventContext)
           ├─ VisualEffectEventConfig -> VisualEffectManager
           ├─ InstancedVFXEventConfig -> RootedVFXSignal -> InstancedVFXSystem
           ├─ TracerEffectEventConfig -> TracerEvent -> TracerSystem
           ├─ MaterialSwapEventConfig -> MaterialPropertyEffectComponent
           └─ MaterialPropertyEffectEventConfig -> MaterialPropertyEffectComponent

[D] Rendu
    VisualEffectManager.PlayGlobalVisualEffect
      -> VisualEffectPool.Take
      -> ActiveVisualEffect.Init
      -> PlayVisualEffectInstance -> vfx.Play()
      -> ProcessUpdate -> ReclaimVisualEffects (release)
```

---

## 2. `VisualEffectManager.Init` — `0x183C0DCC0`

```text
Init(IGameDependenciesProvider deps):
    _visualEffectPool            = deps[...]       // +0x10
    _clientGlobalConfigDefinition = deps[...]      // +0x18
    _gameServerIntegration        = deps[...]      // +0x20
    _pendingReclaimList.Clear()                    // +0x28
    _visualEffectHandle.Clear()                    // +0x30
    KillCoroutine(_processUpdateHandle)            // +0x40
    _processUpdateHandle = Timing.RunCoroutine(ProcessUpdate())
```

- le pool est `IVisualEffectPool` (implémenté par `VisualEffectPool`) ;
- `ProcessUpdate` tourne en coroutine et appelle `ReclaimVisualEffects` ;
- aucun VFX n'est créé à l'init : seuls les caches et la boucle.

---

## 3. `VisualEffectEventConfig` — `0x183BE5670`

```text
Trigger(EventContext ctx):
    if <looping>:
        EventHandleManager.TriggerUpdatableAndMonitorRequirement(this, ctx)
    else:
        Play(ctx, activeVfxList)
```

`Play` (`0x183BE5720`) :

```text
owner = ctx.EventOwner
armyColors = owner.ArmyColorsKey -> StaticTables.CosmeticArmyColors
foreach vfx in _visualEffects:
    properties = Properties.OfType<IVisualEffectEventProperty>()
    foreach p: p.PreSpawnApply(ctx)
    if _attachTo != null:
        VisualEffectManager.PlayLocalVisualEffect(vfx, armyColors)
    else:
        owner.OwnerPlayVFX(VisualEffectManager, vfx, position, rotation,
                           attachTo, armyColors, worldPositionStays)
    foreach p: p.PostSpawnApply(ctx, vfx)
activeVfx.Add(handle)
```

- `IVisualEffectEventProperty` : `PreSpawnApply` / `PostSpawnApply`
  (ex. `VisualEffectHitEventProperty` choisit le point d'impact) ;
- `LoopVFXHandle` gère les VFX **looping** (`Start`/`Update`/`EndAndRelease`).

---

## 4. `VisualEffectManager.PlayGlobalVisualEffect` — `0x183C0E4B0`

```text
PlayGlobalVisualEffect(vfx, position, rotation, armyColors, attachTo, worldPositionStays, onComplete):
    pooled = _visualEffectPool.Take(vfx)          // PoolObject<VisualEffect>
    active = UnsafeGenericPool<ActiveVisualEffect>.Get()
    handleId = _handleIdGenerator++
    active.Init(pooled, handleId, onComplete)
    PlayVisualEffectInstance(active, position, rotation, armyColors, attachTo, worldPositionStays)
    _visualEffectHandle[handleId] = active
    return handleId
```

`PlayVisualEffectInstance` (`0x183C0E800`) :

```text
AssignArmyColors(vfx, armyColors)
vfx.transform.SetParent(attachTo, worldPositionStays)
vfx.transform.SetPositionAndRotation(position, rotation)
vfx.Play()
```

`PlayLocalVisualEffect` (`0x183C0FBA0`) : `AssignArmyColors` + `vfx.Play()`,
sans pool ni handle (VFX déjà présent dans le prefab).

---

## 5. `ProcessUpdate` / `ReclaimVisualEffects`

`ProcessUpdate` (`0x183C0E1E0`) est une coroutine ; chaque tick appelle
`ReclaimVisualEffects(false)` (`0x183C0E090`) :

```text
pour i de _pendingReclaimList.Count-1 à 0:
    active = _pendingReclaimList[i]
    if active.IsFinished():
        _visualEffectHandle.Remove(active.HandleId)
        active.Release()
        _pendingReclaimList.RemoveAt(i)
```

`ActiveVisualEffect.IsFinished` (`0x183C0D740`) lit
`VisualEffect.aliveParticleCount` et `VisualEffect.time` ; `Release`
(`0x183C0DB50`) rend le `PoolObject` au pool et l'`ActiveVisualEffect` à
`UnsafeGenericPool`.

---

## 6. `InstancedVFXSystem`

### 6.1 Initialisation — `0x183C28130`

Le constructeur initialise les listes, la map `Dictionary<VisualEffect,
EffectInstance>`, puis s'abonne à :

```text
RootedVFXSignal        -> OnRootedVFXEvent
LooseVFXSignal         -> OnLooseVFXEvent
PrewarmVFXSignal       -> OnPrewarmVFXEvent
ClearRootedVFXSignal   -> OnClearVFXEvent
GameSpeedChangedSignal -> OnGameSpeedChanged
```

Il récupère `IPresentationTime`, `Simulation`, `IVisualEffectPool`,
`EventHandleManager` et `PresentationComponentBuffers`.

### 6.2 `LateUpdate` — `0x183C2AA70`

```text
UpdateVFXPlayRate()
pour chaque RootedVFXSignal en attente:
    ExecuteRootedVFXSignal(signal, delay)
pour chaque LooseVFXSignal:
    SetFloat/SetInt/Play(VFXEventAttribute)
mettre à jour les binders:
    VFXAttachBinder.SetPositionDirectionFade(...)
    VFXEndpointAttachBinder.SetEndpoint(...)
    SetInvalid(...) pour les slots libres
```

`ExecuteRootedVFXSignal` (`0x183C29BF0`) appelle `GetEffectInstance(vfx)` puis
configure `VFXEventAttribute` (`SetFloat`, `SetInt`, `Play`).

---

## 7. `TracerSystem`

```text
TracerEffectEventConfig.Trigger(ctx)
  -> TracerEvent (muzzle/tracer/impact, data, owner)
  -> TracerSystem.OnTracerEvent
       -> _tracerEvents.Add
LateUpdate
  -> pour chaque TracerState: ProcessState
       -> ProcessAimedTracer -> ProcessImpact -> PlayHit
```

`TracerSystem..ctor` (`0x183C5E090`) crée deux `ObjectPool` (`TracerState`,
`DeferredHitEffect`) et s'abonne à `Action<TracerEvent>`.

`TracerEffectEventConfig.CreateEventHandle` (`0x183E98A00`) lève
`NotImplementedException` : les tracers ne sont **pas** des événements looping.

---

## 8. Sprays / emotes

```text
SpraySystem.OnSpray(SpraySignal)
  -> GetSprayTemplate(player)          // prefab de spray
  -> _gameObjectPool.Take(template)
  -> SprayFadeController.ScheduleFadeAndRelease(poolObj, releaseAction)

EmoteSystem.TriggerEmote(EmoteSignal)
  -> ArmyEmoteState.TryGetEmote(index)
  -> CosmeticEmoteAssetReference.TryGetEmoteAssetReference(...)
  -> UIEmoteDisplay.Show(player, emote)
       -> EmoteDisplayVM.Show()
            -> UpdateVfx(VisualEffectAsset) -> _vfxPlayer.Play()
```

---

## 9. Ordre résumé

```text
[1] RGameSingleton : dépendances (pool, manager, event manager)
[2] VisualEffectManager.Init -> ProcessUpdate
[3] RGameInstance.InitSystems -> InstancedVFXSystem / TracerSystem
[4] GameCreated -> EventOwnerComponent.RegisterEvents (Addressables)
[5] Simulation -> EventRunner.Trigger...
[6] EventData.Trigger -> manager/système
[7] LateUpdate / coroutine -> rendu + reclaim
```

---

## 10. Pièges

| Piège | Réalité |
|---|---|
| `VisualEffectManager` crée les événements | il ne fait que pooler/jouer |
| `InstancedVFXSystem` est un MonoBehaviour | c'est un `IGameplaySystem` |
| un tracer est un événement looping | `CreateEventHandle` lève `NotImplementedException` |
| les VFX sont réseau | purement présentationnels |
| `VisualEffectPool` = `ObjectPool<T>` | c'est `Pool<VisualEffect>` (VFX Graph) |
| `EventCollection` = prefab | c'est une table → `EventConfigAsset` |

## 11. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183C0DCC0 0x183C0E4B0 0x183C0E800 0x183C0E090
python -u il2cpp_disasm.py 0x183C28130 0x183C2AA70 0x183C5E090 0x183C62990
```

Voir aussi : [03_evenements_et_eventowner.md](03_evenements_et_eventowner.md),
[04_visual_effect_manager_et_pool.md](04_visual_effect_manager_et_pool.md).