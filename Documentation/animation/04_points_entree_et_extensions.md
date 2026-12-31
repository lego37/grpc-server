# 04 — Points d'entrée et extensions

**Rôle** : où intervenir pour modifier ou étendre l'animation.

---

## 1. Ajouter un événement d'animation

1. Créer/éditer un `EventConfigAsset` (pipeline VFX) et lui donner un
   `AnimationEventConfig` ;
2. renseigner `Clip` (`ClipSelectionSingle`/`Random`/`SingleMixer`),
   `SimSyncMode` (`None`/`SetupTime`/`Activation`/`TechTimer`),
   `Properties` (`IAnimationProperty[]`), `StaticProperties`
   (`IEventProperty[]`) ;
3. si l'événement doit déclencher des sous-événements au fil du clip, ajouter
   des `AnimationTimeLine` avec leurs `TimeMarker[]` ;
4. brancher sur un `CommonAnimationComponent` de l'owner.

## 2. Ajouter une propriété d'animation

Implémenter `IAnimationProperty` :

```csharp
public interface IAnimationProperty
{
    void Apply(IEventOwner data, AnimationEventRunTime state);
}
```

Puis l'ajouter à `AnimationEventConfig.Properties`. Pour une propriété
statique, implémenter `IEventProperty` et l'ajouter à `StaticProperties`.

## 3. Ajouter un mode de synchronisation

Étendre `AnimationSimSyncMode` **et** le `switch` dans
`CommonAnimationComponent.Play` (`0x183B9C0F0`) ; sinon le binaire journalise
`"No logic specified for sync mechanism: {0}"`.

## 4. Ajouter une sélection de clips

| Objectif | Point |
|---|---|
| clip unique | `ClipSelectionSingle` (`Clip`) |
| pondéré/random | `ClipSelectionRandom` (`Clips`, `DefaultRandomStyle`, `DontRepeatLastNClips`) |
| mixeur linéaire | `ClipSelectionSingleMixer` (`IMixerConfig`) |
| clip + poids | `ClipConfigRandom` (`Weight`) |
| mixeur 2D | `MixerClip2DConfig` (`Mixer2D`) |

## 5. Ajouter une synchronisation

- implémenter `IAnimationSyncControl` (`OnAnimationSyncStart/Update/End`) sur
  la cible (ex. `VFXAnimationClipBinder`), puis créer un
  `AnimationSyncTriggerEventConfig` (`AnimationReference`, `AnimationSource`,
  `AnimationBytes`, `TargetToSync`) ;
- ou utiliser `AnimationSyncPostUpdater` directement (mode sim).

## 6. Points d'entrée par composant

| Composant | Point |
|---|---|
| unité | `UnitAnimationComponent` (`_unit`, `QueueTransition`) |
| objet/owner | `EventOwnerAnimationComponent` |
| générique | `CommonAnimationComponent.Play` (`0x183B9C0F0`) |
| attaque | `AnimAttackEvent.PlayAttackEvent` |
| one-off | `OneOffAnimation.Play(clip)` |
| VFX piloté | `VFXAnimationClipBinder.UpdateBinding` |

## 7. Ne pas faire

- postuler que `Trigger` joue le clip : il passe par le pipeline d'événements ;
- ignorer `SimSyncMode` (l'animation ne sera pas alignée sur la sim) ;
- oublier `Release()` d'un `AnimationEventRunTime` (fuite de cache) ;
- rejouer `AnimationEventHandle` après `Dispose()` (il est poolé) ;
- supposer le clip joué une fois : `LoopEventData` peut boucler.

---

## 8. Voir aussi

- [`06_recettes.md`](06_recettes.md)
- [`09_modele_de_donnees.md`](09_modele_de_donnees.md)
- [`11_evenements_et_timeline.md`](11_evenements_et_timeline.md)