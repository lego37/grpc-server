# 01 — Pipeline d'événements

**Rôle** : comportement de `EventRunner`, `EventHandleManager` et
`VisualEffectEventConfig` — le maillon entre la simulation et le rendu.

| Méthode | VA |
|---|---|
| `EventHandleManager.Init` | `0x183BB6940` |
| `EventHandleManager.TriggerUpdatableAndMonitorRequirement` | `0x183BB8410` |
| `VisualEffectEventConfig.Trigger` | `0x183BE5670` |
| `VisualEffectEventConfig.Play` | `0x183BE5720` |
| `VisualEffectEventConfig.CreateEventHandle` | `0x183BE55B0` |
| `VisualEffectEventConfig.GetAttachToTransform` | `0x183BE54E0` |

---

## 1. `EventHandleManager.Init` — `0x183BB6940`

```text
Init(deps):
    _eventOwnerIdRegistry = new IdRegistry()
    _eventHandleIdRegistry = new IdRegistry()
    _eventHandleUpdating = new EntityIdSet(...)
    _eventOwners = new SparseDataSet<IEventOwner>()
    _presentationEventMonitorMap = new SparseDataSet<Dictionary<IEvent, ActiveEventMonitor>>()
    _eventHandles = new SparseDataSet<(Id, IEventHandle)>()
    _gameDeps = deps
    subscribe Simulation.FrameUpdatedEvent -> Simulation_FrameUpdatedEvent
    _updateHandle = Timing.RunCoroutine(ProcessUpdate())
    _lateUpdateHandle = Timing.RunCoroutine(ProcessLateUpdate())
```

`RGameSingleton` expose `EventHandleManager` (`+0x210`).

## 2. `TriggerUpdatableAndMonitorRequirement` — `0x183BB8410`

```text
TriggerUpdatableAndMonitorRequirement(persistentEvent, ctx):
    owner = ctx.EventOwner
    handle = persistentEvent.CreateEventHandle(ctx)
    handle.Start(ctx)
    (ownerId, handle) enregistré dans _eventHandles
    monitor créé dans _presentationEventMonitorMap[ownerId][persistentEvent]
```

Utilisé pour les `LoopEventData` (VFX looping, audio looping, tweens).

## 3. `VisualEffectEventConfig.Trigger` — `0x183BE5670`

```text
Trigger(ctx):
    if IsLooping:
        EventHandleManager.TriggerUpdatableAndMonitorRequirement(this, ctx)
    else:
        Play(ctx, activeVfx)
```

`CreateEventHandle` (`0x183BE55B0`) retourne un `LoopVFXHandle`
(`UnsafeGenericPool<LoopVFXHandle>`).

## 4. `VisualEffectEventConfig.Play` — `0x183BE5720`

```text
Play(ctx, activeVfx):
    owner = ctx.EventOwner
    colors = owner.ArmyColorsKey -> CosmeticArmyColors
    foreach vfx in _visualEffects:
        foreach p in Properties.OfType<IVisualEffectEventProperty>():
            p.PreSpawnApply(ctx)
        if _attachTo != null:
            VisualEffectManager.PlayLocalVisualEffect(vfx, colors)
        else:
            owner.OwnerPlayVFX(VisualEffectManager, vfx,
                               ctx.PositionOverride ?? owner.Transform.position,
                               ctx.RotationOverride ?? owner.Transform.rotation,
                               attachTo, colors, true)
        if handleId >= 0:
            activeVfx.Add(handleId)
        foreach p in Properties.OfType<IVisualEffectEventProperty>():
            p.PostSpawnApply(ctx, vfx)
```

Points prouvés : appels `get_EventOwner`, `get_ArmyColors`,
`PlayLocalVisualEffect`, `ResolveReference`, `get_VisualEffect`.

## 5. `LoopVFXHandle`

```text
Start(ctx):               joue les VFX, mémorise les handles
IsDone(ctx):              faux tant qu'un VFX est actif
EndAndRelease(ctx):       StopAndClearActiveVisualEffects()
UpdateInterrupted(ctx):   arrêt propre
```

## 6. Pièges

| Piège | Réalité |
|---|---|
| `Trigger` = `Play` toujours | selon `IsLooping` |
| `CreateEventHandle` pour un tracer | lève `NotImplementedException` |
| `activeVfx` vide | handle invalide |
| `ctx.EventOwner` null | NRE |

## 7. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183BB6940 0x183BB8410 0x183BE5670 0x183BE5720
```

Voir aussi : [../03_evenements_et_eventowner.md](../03_evenements_et_eventowner.md).