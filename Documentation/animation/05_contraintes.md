# 05 — Contraintes

**Rôle** : ce que la pile d'animation impose.

---

## 1. Contraintes Unity

| Contrainte | Détail |
|---|---|
| Animator | `OneOffAnimation` utilise `Animator` + `PlayableGraph` |
| AnimationClip | ressource chargée (Addressables pour `CosmeticItemAssetReferenceAnimation`) |
| AvatarMask | `BaseClipConfig.Mask` (masque de rig) |
| Playables | `AudioContainerPlayableAsset.CreatePlayable` (Timeline) |
| execution order | `AnimancerComponent` a `[DefaultExecutionOrder(-5000)]` |

## 2. Contraintes Animancer

| Contrainte | Détail |
|---|---|
| composant | `AnimancerComponent` requis sur l'objet (`CommonAnimationComponent._animancer`) |
| état | `AnimancerState` (normalized time, poids, événements) |
| transition | `ITransition` (`ClipTransition`, `MixerTransition2D`, `LinearMixerTransition`) |
| événements de clip | `AnimancerEvent.Sequence` (`CopyFrom`, `set_Events`) |
| mise à jour | `IUpdatable.Update()` appelé par Animancer |
| `Play` | `AnimancerState Play(ITransition)` / `Play(state, fade, FadeMode)` |

## 3. Contraintes d'événement

| Contrainte | Détail |
|---|---|
| déclenchement | `Trigger` passe par les *requirements* (`IEventRequirementMonitor`) |
| sous-événements | marqueurs `TimeMarker` d'un `AnimationTimeLine`, indexés par `EventClipIndex` |
| handle poolé | `AnimationEventHandle`/`AnimationTriggerEventHandle`/`AnimationSyncTriggerEventHandle` viennent d'un `UnsafeGenericPool<>` ; ne pas les garder après `Dispose` |
| release | `AnimationEventRunTime.Release` libère le cache de `CommonAnimationComponent` |

## 4. Contraintes de synchronisation

| Contrainte | Détail |
|---|---|
| modes | `None`, `SetupTime`, `Activation`, `TechTimer` |
| source sim | `IReadOnlySimFrameComponentBuffers`, `IReadOnlyNativeSparseDataSet<float>` |
| non géré | log `"No logic specified for sync mechanism: {0}"` |
| buffer | `AnimationSyncPostUpdater._animationBuffer` (`NativeArray<float>`) |

## 5. Contraintes de thread

- la lecture (Animancer, Playables) se fait sur le **thread principal** ;
- `NativeArray<float>` de sync est lu côté présentation ; ne pas modifier en
  cours de lecture.

## 6. Limites connues

- La bibliothèque Animancer n'est **pas** re-documentée : seul son **contrat**
  est décrit ([`annexes/animancer.md`](annexes/animancer.md)).
- `CullAnimationProperties` utilise `AnimatorCullingMode` (Unity).
- `HealthTimeline` et `InGameTimelineController` touchent aussi la présentation
  de santé et la timeline de partie ; ils sont inclus ici pour leurs champs
  d'animation.
- L'`AnimationEventConfig` est **sérialisé dans** un `EventConfigAsset`
  ([`../vfx/03`](../vfx/03_evenements_et_eventowner.md)).

## 7. Voir aussi

- [`07_pieges_et_limites.md`](07_pieges_et_limites.md)
- [`10_animancer_et_bridge.md`](10_animancer_et_bridge.md)