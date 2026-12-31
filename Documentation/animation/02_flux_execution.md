# 02 — Flux d'exécution

**Rôle** : chaîne complète **événement → Animancer → marqueurs → sync**.

---

## 1. Vue d'ensemble

```text
[EventConfigAsset (VFX)]  contient un AnimationEventConfig
  AnimationEventConfig.Trigger(EventContext)          0x183BA20A0
      -> TriggerUpdatableAndMonitorRequirement(event, context)   0x183BB8410
  AnimationEventConfig.Play(EventContext)             0x183BA2110
      pour chaque IEventOwnerAnimationComponent de l'owner :
          CommonAnimationComponent.Play(req, config, ctx)   0x183B9C0F0
              -> new AnimationEventSingleRunTime           0x183BA56E0
              |  new AnimationEventRandomRunTime           0x183BA2960
              -> AnimationEventRunTime.Play(req)           0x183BA3B30
                   -> PlayInternal(clip, ...)              0x183BA48B0
                        AnimancerState Play(ITransition)   0x180700C80
                        set_NormalizedTime                 0x18070D750
                        CopyFrom(AnimancerEvent.Sequence)  0x1806FDE30
                        AnimationEventLabelDelegate -> AnimancerTimelineEventTrigger
              -> si SimSyncMode != None :
                   AnimationEventPostUpdater.Init(...)     0x183BA9E40
                   AnimationSyncPostUpdater.Init(...)      0x183BA6280
      -> AnimationEventPostUpdater.Update (IUpdatable)     0x183BAA220
             NormalizedTimeD -> AnimationTimeLine[] -> TimeMarker -> sous-événements
```

## 2. `AnimationEventConfig`

| Méthode | VA |
|---|---|
| `Trigger(EventContext)` | `0x183BA20A0` |
| `Play(EventContext)` | `0x183BA2110` |
| `CreateEventHandle(EventContext)` | `0x183BA22C0` |
| `GetReferenceClip()` | `0x183BA2380` |
| `get_IsValid` | `0x183BA1E50` |
| `get_AnimationTimelineCallBacks` | `0x183BA16E0` |

- `Trigger` **ne joue pas** : il soumet l'animation au pipeline d'événements
  (`TriggerUpdatableAndMonitorRequirement`) pour que les *requirements*
  (conditions) soient monitorés.
- `Play` itère les `IEventOwnerAnimationComponent` et leur délègue la lecture.
- `CreateEventHandle` alloue un `AnimationEventHandle` **poolé**
  (`UnsafeGenericPool<AnimationEventHandle>`).

## 3. `CommonAnimationComponent.Play` — `0x183B9C0F0`

```text
if (config.Clip is ClipSelectionRandom)      -> new AnimationEventRandomRunTime(...)
else                                          -> new AnimationEventSingleRunTime(...)
runTime.Play(requirement)
switch (config.SimSyncMode):
    SetupTime  -> verifier progression de setup   (sinon log "Could not find expected sim setup time!")
    Activation -> verifier progression d'activation(sinon log "Could not find expected activation progress!")
    TechTimer  -> verifier progression de tech     (sinon log "Could not find expected tech progress!")
    default    -> log "No logic specified for sync mechanism: {0}"
```

Preuves : `0x183B9C0F0` (TypeInfo `AnimationEventSingleRunTime` `0x186B02A40`,
`AnimationEventRandomRunTime` `0x186B02A50`, `AnimationSimSyncMode`
`0x186B02A48`, chaînes d'erreur `0x186B02970/0x186B02998/0x186B029A0/0x186B02990`).

## 4. `AnimationEventRunTime.Play` / `PlayInternal`

- `Play(req)` (`0x183BA3B30`) : prépare l'état, `AnimancerPlayable.get_Playable`,
  `set_Weight`, met à jour la `MaskFadeState`.
- `PlayInternal(clip, existingState, animancer, animComp, continuation)`
  (`0x183BA48B0`) : joue le clip **via Animancer** :
  `AnimancerState Play(ITransition)` (`0x180700C80`),
  `AnimancerState Play(AnimancerState, float, FadeMode)` (`0x180700900`),
  `set_NormalizedTime` (`0x18070D750`),
  `CopyFrom(AnimancerEvent.Sequence)` (`0x1806FDE30`),
  branche un `AnimationEventLabelDelegate` (`0x1822F6900`) sur
  `AnimancerTimelineEventTrigger`.

## 5. Marqueurs de timeline

- `AnimationTimeLine` : `TimeMarker[] Marker` (`+0x10`), `IUnitEventData TriggerEvent` (`+0x18`).
- `AnimationEventPostUpdater` : pour chaque timeline, surveille
  `AnimancerState.NormalizedTimeD` et déclenche l'événement quand un marqueur
  est franchi (index `_nextEventIndex`, `_nextRevolution`).
- `EventClipIndex` (`Event`/`Clip`) identifie un clip d'événement.

## 6. Synchronisation sim

| Mode | Source | Cible |
|---|---|---|
| `SetupTime` | progression de setup | lecture du clip |
| `Activation` | progression d'activation | lecture du clip |
| `TechTimer` | progression de tech | lecture du clip |

`AnimationSyncPostUpdater` pousse `NormalizedTimeD` vers
`IAnimationSyncControl.OnAnimationSyncUpdate(float)` ; utilisé par
`VFXAnimationClipBinder` (VFX piloté par l'animation) et
`AnimationSyncTriggerEventHandle`.

## 7. Audio playable (Timeline)

`AudioContainerPlayableAsset` (un `PlayableAsset`) crée un
`AudioContainerPlayable` (`PlayableBehaviour`) : `OnBehaviourPlay` joue le
`AudioContainer`, `OnBehaviourPause`/`OnGraphStop` le coupent. Utilisé dans les
`TimelineAsset` (cutscenes, intros).

## 8. One-off

`OneOffAnimation` : joue **un seul** `AnimationClip` hors Animancer, via un
`PlayableGraph` + `AnimationClipPlayable`. `Play()` (`0x183B1C450`) →
`Play(AnimationClip)` (`0x183B1C460`).

---

## 9. Voir aussi

- [`10_animancer_et_bridge.md`](10_animancer_et_bridge.md)
- [`11_evenements_et_timeline.md`](11_evenements_et_timeline.md)
- [`12_composants_et_audio.md`](12_composants_et_audio.md)