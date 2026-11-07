# services/06 — Composants d'animation

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `UnitAnimationComponent` | `CommonAnimationComponent` | `_unit`@0x60, `_cachedPostTransitionCallback`@0x68 | animation d'unité |
| `EventOwnerAnimationComponent` | `CommonAnimationComponent` | — | animation d'`IEventOwner` |
| `AnimAttackEvent` | `MonoBehaviour`, `IInjectGameDependencies`, `IInjectEventOwner` | `_eventData`@0x20, `_unit`@0x28, `_eventOwner`@0x30, `_gameDeps`@0x38 | événement d'attaque |
| `HealthTimeline` | `MonoBehaviour` | `Timeline`@0x20, `ImmunityLabel`@0x28, `HitLabel`@0x2C, `_owner`@0x30, `_router`@0x38 | timeline santé |
| `InGameTimelineController` | `MonoBehaviour` | `_inGamePlayableDirector`@0x20, `_signalRouter`@0x28, `_simulation`@0x30, `_serviceManager`@0x38, `_audioManager`@0x40, `_gameTimelineUpdateHandle`@0x48, `_presentationTime`@0x50, `_lastSimPresentedFrameTime`@0x58 | timeline in-game |
| `ITimelineContextProvider` | interface | `AudioManager` | contexte timeline |
| `TimelineEventConfig` | `UnitEventData` | `Timeline`@0x18 (`TimelineAsset`) | événement timeline |
| `VFXAnimationClipBinder` | `VFXBinderBase`, `IAnimationSyncControl` | `AnimatedVfxProperty`@0x28, `_currentAnimatedValue`@0x30, `_visualEffect`@0x38 | VFX piloté par l'animation |

---

## Comportement

- `UnitAnimationComponent` : `Awake`, `PerformLifetimeInitialization`
  (héritage + `_unit`), `QueueTransition`, `HasPendingTransition`.
- `EventOwnerAnimationComponent` : implémentation minimale (aucun champ propre).
- `AnimAttackEvent` : `PlayAttackEvent()` déclenche l'événement d'attaque via
  `_eventData` / `_eventOwner` (pipeline d'événements).
- `InGameTimelineController` : coroutine `GameTimelineUpdate` (`d__14`) ;
  synchronise un `PlayableDirector` sur la simulation (`_lastSimPresentedFrameTime`),
  l'audio et les signaux.
- `TimelineEventConfig.Trigger` → `ObjectiveOwner`/events ? Non : c'est un
  `UnitEventData` qui joue un `TimelineAsset` (voir le contexte timeline).
- `VFXAnimationClipBinder` : `OnAnimationSyncUpdate(value)` met à jour
  `AnimatedVfxProperty` sur le `VisualEffect` (`IsValid`, `UpdateBinding`).

## Réimplémentation (binder VFX)

```csharp
public class VFXAnimationClipBinder : VFXBinderBase, IAnimationSyncControl
{
    public ExposedProperty AnimatedVfxProperty;
    private VisualEffect _visualEffect;

    public void OnAnimationSyncUpdate(float value)
    {
        if (_visualEffect == null) return;
        if (AnimatedVfxProperty != null)
            _visualEffect.SetFloat(AnimatedVfxProperty, value);
    }
    public void OnAnimationSyncStart() { }
    public void OnAnimationSyncEnd() => _visualEffect?.SetFloat(AnimatedVfxProperty, 0f);
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_anim_api.txt` |
| héritage `UnitAnimationComponent : CommonAnimationComponent` | prouvé | `DiffableCs` |
| `VFXAnimationClipBinder : VFXBinderBase` | prouvé | `DiffableCs` |
| `InGameTimelineController` coroutine | prouvé | `d__14` |

**État** : complet.

---

## Voir aussi

- [`../12_composants_et_audio.md`](../12_composants_et_audio.md)
- [`../../vfx/03_evenements_et_eventowner.md`](../../vfx/03_evenements_et_eventowner.md)