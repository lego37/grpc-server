# 03 — Dépendances

**Rôle** : qui dépend de quoi dans le domaine animation.

---

## 1. Sens des dépendances

```text
UnityEngine.Animations (Playables, Animator, AnimationClip)
Animancer (Kybernetik) : AnimancerComponent, AnimancerState, ITransition
      ▲
Uncapped (jeu) : configs, événements, timeline, sync, composants
      ▲
Pipeline d'événements (VFX) : EventConfigAsset -> AnimationEventConfig
      ▲
Simulation (buffers) : progression de setup/activation/tech
```

- Les types d'animation **dépendent d'Animancer** (`AnimancerComponent`,
  `AnimancerState`, `ITransition`, `AnimancerEvent.Sequence`).
- `CommonAnimationComponent` **dépend** de `IGameDependenciesProvider`,
  `IEventOwner`, `SignalRouter`, `ClientGlobalConfigDefinition`,
  `GameServerIntegration`.
- `AnimationSyncPostUpdater` **dépend** de `NativeArray<float>` (progression
  sim) et d'`IAnimationSyncControl`.

---

## 2. Dépendances par groupe

| Groupe | Dépend de | Utilisé par |
|---|---|---|
| `AnimationEventConfig` + `AnimationEventRunTime*` | Animancer, `EventContext`, `IEventRequirementMonitor` | pipeline d'événements |
| `ClipSelection*` / `BaseClipConfig` / `ClipConfig*` | Animancer (`ITransition`, `ClipTransition`, mixers) | `AnimationEventRunTime.PlayInternal` |
| `AnimationEventPostUpdater` | `AnimancerState`, `AnimationTimeLine`, `EventHandleManager` | événements de timeline |
| `AnimationSyncPostUpdater` | `AnimancerState`, `IAnimationSyncControl`, `NativeArray<float>` | VFX/sync |
| `CommonAnimationComponent` | Animancer, `IEventOwner`, services | unités/objets |
| `UnitAnimationComponent` | `Unit`, `CommonAnimationComponent` | unités |
| `AudioContainerPlayable*` | `IAudioManager`, `AudioOwner`, Playables | Timeline |
| `VFXAnimationClipBinder` | `VFXBinderBase`, `VisualEffect` | VFX |
| `AnimationTriggerEventConfig/Handle` | `EventConfigAsset`, Animancer | sous-événements |
| `AnimationSyncTriggerEventConfig/Handle` | `SyncAnimationClipSource`, `TextAsset` (bytes), Animancer | sync d'animation |

---

## 3. Points de couplage

| Couplage | Détail | Fiche |
|---|---|---|
| événement ↔ Animancer | `PlayInternal` joue via `ITransition` | [`10`](10_animancer_et_bridge.md) |
| animation ↔ simulation | `AnimationSimSyncMode` + progression | [`11`](11_evenements_et_timeline.md) |
| animation ↔ VFX | `VFXAnimationClipBinder` (`IAnimationSyncControl`) | [`12`](12_composants_et_audio.md) |
| animation ↔ audio | `AudioContainerPlayable` (Timeline) | [`12`](12_composants_et_audio.md) |
| animation ↔ événements | `EventConfigAsset` (VFX) | [`../vfx/03`](../vfx/03_evenements_et_eventowner.md) |
| unité ↔ animation | `UnitAnimationComponent._unit` | [`../HDRP/04`](../HDRP/04_unites_et_donnees.md) |

---

## 4. Ce que LOT-06 ne duplique pas

| Domaine | Où |
|---|---|
| Pipeline d'événements (EventOwner, requirements) | [`../vfx/03`](../vfx/03_evenements_et_eventowner.md) |
| `TimelineSystem` (système de jeu) | [`../systems/`](../systems/README.md) |
| Audio (containers) | LOT-07 |
| Unités (chargement) | [`../HDRP/04`](../HDRP/04_unites_et_donnees.md) |
| UI animation (Doozy) | [`../ui_menus/`](../ui_menus/README.md) |
| Bibliothèque Animancer | [`annexes/animancer.md`](annexes/animancer.md) (contrat) |

---

## 5. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`services/README.md`](services/README.md)