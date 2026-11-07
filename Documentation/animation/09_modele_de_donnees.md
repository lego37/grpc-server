# 09 — Modèle de données

**Rôle** : décrire les configs d'événement, les clips et les sélections.

---

## 1. `AnimationEventConfig`

`LoopEventData<AnimationEventConfig>` (pipeline d'événements).

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `+0x18` | `Clip` | `ClipSelection` | sélection de clips |
| `+0x20` | `SimSyncMode` | `AnimationSimSyncMode` | synchronisation sim |
| `+0x28` | `_timelineCallBackList` | `List<CallbackEventLabel>` | callbacks de timeline |
| `+0x30` | `Properties` | `IAnimationProperty[]` | propriétés dynamiques |
| `+0x38` | `StaticProperties` | `IEventProperty[]` | propriétés statiques |

Méthodes : `Play`, `Trigger`, `CreateEventHandle`, `GetReferenceClip`,
`GetStaticProperty<T>`, `HasProperty`, `get_IsValid`,
`get_AnimationTimelineCallBacks`.

## 2. Clips

### `IClipConfig` (interface)

`int Layer`, `AvatarMask Mask`, `bool RandomOffset`, `ITransition Transition`.

### `BaseClipConfig` (`ScriptableObject`)

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `Mask` | `AvatarMask` |
| `+0x18` | `Layer` | int |
| `+0x1C` | `RandomOffset` | bool |

`Transition` (abstrait).

### Implémentations

| Type | Transition | Extra |
|---|---|---|
| `ClipConfig` | `ClipTransition` (`+0x20`) | — |
| `ClipConfigRandom` | hérite `ClipConfig` | `Weight` (`+0x28`) |
| `MixerClipConfig` | `LinearMixerTransition` (`+0x20`) | — |
| `MixerClip2DConfig` | `MixerTransition2D` (`+0x20`) | — |

## 3. `ClipSelection`

| Type | Champs | Sens |
|---|---|---|
| `ClipSelection` (abstraite) | `ClipConfigs`, `HasRandom` | base |
| `ClipSelectionSingle` | `Clip` (`+0x10`) | un clip |
| `ClipSelectionRandom` | `DefaultRandomStyle` (`+0x10`), `EverChanging` (`+0x14`), `DontRepeatLastNClips` (`+0x18`), `Clips` (`+0x20`) | pondéré |
| `ClipSelectionSingleMixer` | `Clip` (`IMixerConfig`, `+0x10`) | mixeur |

## 4. Propriétés

| Interface | Méthode |
|---|---|
| `IAnimationProperty` | `Apply(IEventOwner data, AnimationEventRunTime state)` |
| `IEventProperty` (pipeline) | — (statique) |

`AnimationMaskFadeProperties` : `FadeOutTime` (`+0x10`), `FadeInTime` (`+0x14`).

`CullAnimationProperties` : `CullModeStart` (`+0x10`), `CullModeEnd` (`+0x14`)
(`AnimatorCullingMode`).

## 5. Timeline

| Type | Champs |
|---|---|
| `AnimationTimeLine` | `Marker` (`TimeMarker[]`, `+0x10`), `TriggerEvent` (`IUnitEventData`, `+0x18`) |
| `EventClipIndex` (struct) | `Event` (`+0x0`), `Clip` (`+0x4`) |
| `TimeMarker` | (type d'événement temporel) |

## 6. Trigger d'événements

| Type | Champs |
|---|---|
| `AnimationTriggerEventConfig` | `AnimationReference` (`+0x18`), `RepresentivieOnly` (`+0x20`), `TimeLineEvents` (`AnimationTimeLine[]`, `+0x28`) |
| `AnimationSyncTriggerEventConfig` | `AnimationReference` (`+0x18`), `TargetToSync` (`+0x20`), `AnimationSource` (`+0x28`), `AnimationBytes` (`TextAsset`, `+0x30`) |
| `TriggerEventProperty` (struct) | `EventData` (`IntKey<EventRequirementDataElement>`, `+0x0`) |
| `TriggerEventPropertyAdditionalEvents` | `EventData` (`IntKey<EventRequirementDataElement>[]`, `+0x20`), `LocalEventData` (`IEvent`, `+0x28`) |

## 7. Paramètres d'animator

| Type | Champs |
|---|---|
| `AnimatorParameter` | `_animatorParameter` (`string`, `+0x18`) |
| `AnimatorParameterTable` | catalogue (`IntegerTable`) |

## 8. Réimplémentation (extrait)

```csharp
[Serializable]
public class AnimationEventConfig : LoopEventData<AnimationEventConfig>
{
    public ClipSelection Clip;                 // +0x18
    public AnimationSimSyncMode SimSyncMode;   // +0x20
    public IAnimationProperty[] Properties;    // +0x30
    public IEventProperty[] StaticProperties;  // +0x38
}
```

## 9. Voir aussi

- [`10_animancer_et_bridge.md`](10_animancer_et_bridge.md)
- [`11_evenements_et_timeline.md`](11_evenements_et_timeline.md)
- [`services/01_configs_et_evenements.md`](services/01_configs_et_evenements.md)