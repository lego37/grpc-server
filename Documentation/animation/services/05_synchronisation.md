# services/05 — Synchronisation

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `AnimationSimSyncMode` | enum | — | `None=0`, `SetupTime=1`, `Activation=2`, `TechTimer=3` |
| `AnimationSyncPostUpdater` | `IUpdatable` | `_eventOwnerId`@0x18, `_animancerState`@0x20, `_animationBuffer`@0x28, `_syncTarget`@0x38, `_eventHandleManager`@0x40 | pousse la progression |
| `AnimationSyncTriggerEventConfig` | `UnitEventData` | `AnimationReference`@0x18, `TargetToSync`@0x20, `AnimationSource`@0x28, `AnimationBytes`@0x30 | config de sync |
| `AnimationSyncTriggerEventHandle` | `IEventHandle, IDisposable` | `Config`@0x10, `_animationSyncUpdater`@0x18, `_syncTarget`@0x20, `_animancerComponent`@0x28, `_animationBuffer`@0x30, `_refClipTransition`@0x40, `_isRunning`@0x48 | handle |
| `SyncAnimationClipSource` | class | `Clip`@0x10, `PropertyPath`@0x18, `PropertyName`@0x20 | courbe source |
| `IAnimationSyncControl` | interface | — | `OnAnimationSyncStart/Update/End` |

---

## Comportement

- `AnimationSyncPostUpdater.Init(state, owner, syncTarget, buffer, deps)`
  (`0x183BA6280`) : mémorise l'état, la cible et le `NativeArray<float>`.
- `Update` (`0x183BA6420`, `IUpdatable`) : lit `NormalizedTimeD` (`0x18070D7A0`),
  écrit le buffer et appelle `IAnimationSyncControl.OnAnimationSyncUpdate(value)`.
- `AnimationSyncTriggerEventHandle` : instancie l'updater à partir de la config
  (`AnimationSource`/`AnimationBytes`), suit `_isRunning`.
- `AnimationSyncTriggerEventConfig.AnimationBytes` (`TextAsset`) : courbe
  pré-cuite utilisée quand la cible n'est pas l'AnimancerState.

## Réimplémentation

```csharp
public void Update()
{
    float value = (float)_animancerState.NormalizedTimeD;
    if (_animationBuffer.IsCreated && _animationBuffer.Length > 0)
        _animationBuffer[0] = value;
    _syncTarget?.OnAnimationSyncUpdate(value);
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| modes de sync | prouvé | `AnimationSimSyncMode.cs` |
| `Init`/`Update` | prouvé | `0x183BA6280` / `0x183BA6420` |
| appel `OnAnimationSyncUpdate` | prouvé | `0x183BA6420` (TypeInfo `IAnimationSyncControl`) |
| log mode inconnu | prouvé | `0x186B02990` |

**État** : complet.

---

## Voir aussi

- [`../11_evenements_et_timeline.md`](../11_evenements_et_timeline.md)
- [`../12_composants_et_audio.md`](../12_composants_et_audio.md) §4