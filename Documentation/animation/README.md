# Animation, Animancer et événements (`Uncapped` animation)

**But** : documenter **toute la pile** d'animation du client retail `37822` :
les **51 types** `Uncapped` (configs, clips, événements, timeline, synchro,
triggers, composants) et le **pont vers Animancer** (playables, états, poids),
de façon à **écrire du code** qui joue un clip, déclenche un événement au bon
instant et synchronise une animation sur la simulation.

**Périmètre** :

- `DiffableCs/RGame/Uncapped/Animation*.cs`, `.../Anim*.cs`, `.../Clip*.cs`,
  `.../MixerClip*.cs`, `.../SoundClip.cs`, `.../OneOffAnimation.cs`,
  `.../SyncAnimation*.cs`, `.../*AnimationComponent.cs`,
  `.../AudioContainerPlayable*.cs`, `.../VFXAnimationClipBinder.cs`,
  `.../AnimatorParameter*.cs`, `.../TriggerEventProperty*.cs` ;
- le pont avec la bibliothèque **Animancer** (`DiffableCs/Animancer/`) ;
- les helpers `/Animancer` du jeu (`RGame.Util`, `Assembly-CSharp`
  `AnimancerPerfRig`/`AnimancerTestRig`) — en annexe.

**Ce que cette documentation n'est pas** :

- ce n'est pas une fiche VFX : le pipeline `EventConfigAsset`/`EventCollection`
  est dans [`../vfx/03_evenements_et_eventowner.md`](../vfx/03_evenements_et_eventowner.md) ;
  ici on documente l'**animation** qui s'y branche ;
- ce n'est pas une fiche audio : les `AudioContainer` sont couverts par LOT-07 ;
  ici on documente l'**audio playable** (Timeline) ;
- ce n'est pas une fiche unités : `UnitAnimationComponent` est le composant
  d'animation d'une unité, mais le chargement des unités est dans
  [`../HDRP/04_unites_et_donnees.md`](../HDRP/04_unites_et_donnees.md) ;
- ce n'est pas une fiche systèmes : `TimelineSystem` est documenté par LOT-01.

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json` ou des dumps managés. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Fait structurant** : `AnimationEventConfig.Play(EventContext)` itère les
`IEventOwnerAnimationComponent` de l'event owner et crée un
`AnimationEventRunTime` (single ou random) qui joue le clip **via Animancer**
(`AnimancerState Play(...)`, `set_NormalizedTime`, `CopyFrom(AnimancerEvent.Sequence)`) ;
les marqueurs de timeline (`AnimationTimeLine`/`TimeMarker`) déclenchent les
sous-événements au fil de la lecture (`AnimationEventPostUpdater`).

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_cartographie_stack.md](01_cartographie_stack.md) | 51 types, enums, pont Animancer | **complet** |
| [02_flux_execution.md](02_flux_execution.md) | événement → Animancer → marqueurs → sync | **complet** |
| [03_dependances.md](03_dependances.md) | qui dépend de quoi | **complet** |
| [04_points_entree_et_extensions.md](04_points_entree_et_extensions.md) | où intervenir | **complet** |
| [05_contraintes.md](05_contraintes.md) | Unity, Animancer, playables, thread | **complet** |
| [06_recettes.md](06_recettes.md) | recettes reproductibles | **complet** |
| [07_pieges_et_limites.md](07_pieges_et_limites.md) | pièges vérifiés, limites | **complet** |
| [08_verifications.md](08_verifications.md) | commandes et résultats | **complet** |
| [09_modele_de_donnees.md](09_modele_de_donnees.md) | configs, clips, sélection | **complet** |
| [10_animancer_et_bridge.md](10_animancer_et_bridge.md) | contrat Animancer, pont | **complet** |
| [11_evenements_et_timeline.md](11_evenements_et_timeline.md) | événements, timeline, sync | **complet** |
| [12_composants_et_audio.md](12_composants_et_audio.md) | composants, audio playable, VFX binder | **complet** |
| [services/README.md](services/README.md) | index des 8 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 5 fiches de fonctions | **complet** |
| [annexes/animancer.md](annexes/animancer.md) | bibliothèque Animancer + rigs | **complet** |

---

## 2. Résumé en une page

```text
Animancer (Kybernetik)              playables, états, poids, événements de clip
   ▲
Uncapped (jeu)
   AnimationEventConfig       Clip (ClipSelection), SimSyncMode, Properties, StaticProperties
   AnimationEventRunTime      exécution d'un événement (single | random)
     AnimationEventSingleRunTime / AnimationEventRandomRunTime
     AnimationEventHandle     handle poole
   AnimationTimeLine/TimeMarker  marqueurs temporels -> sous-événements
   AnimationEventPostUpdater  surveille NormalizedTime, déclenche aux marqueurs
   AnimationSyncPostUpdater   pousse NormalizedTime vers IAnimationSyncControl
   AnimationTriggerEventConfig/Handle   déclenche des événements d'animation
   AnimationSyncTriggerEventConfig/Handle   synchronise sur une animation bytes
   Clips                     BaseClipConfig, ClipConfig, ClipConfigRandom,
                             MixerClipConfig, MixerClip2DConfig,
                             ClipSelection{Single,Random,SingleMixer}
   Composants                CommonAnimationComponent, UnitAnimationComponent,
                             EventOwnerAnimationComponent, AnimAttackEvent
   Audio/Timeline            AudioContainerPlayable(Asset), SoundClip, RandomClip, SequenceClip
   One-off                   OneOffAnimation (Animator + PlayableGraph)
   VFX                       VFXAnimationClipBinder (: VFXBinderBase, IAnimationSyncControl)
   Paramètres                AnimatorParameter(Table)
```

**Chaîne d'un événement d'animation** :

```text
EventConfigAsset (VFX) -> AnimationEventConfig.Trigger(eventContext)
   -> TriggerUpdatableAndMonitorRequirement (0x183BB8410)
   -> AnimationEventConfig.Play(eventContext)
        pour chaque IEventOwnerAnimationComponent de l'owner :
          CommonAnimationComponent.Play(requirement, config, context)
            -> new AnimationEventSingleRunTime | AnimationEventRandomRunTime
            -> AnimationEventRunTime.Play -> PlayInternal (Animancer)
                 AnimancerState Play(ITransition) ; set_NormalizedTime ; Events
            -> if SimSyncMode != None : AnimationEventPostUpdater / AnimationSyncPostUpdater
   -> AnimationEventPostUpdater.Update : NormalizedTimeD -> TimeMarker -> sous-événements
```

**Faits structurants** :

1. Le choix single/random se fait dans `CommonAnimationComponent.Play`
   (`0x183B9C0F0`) : il instancie `AnimationEventSingleRunTime` ou
   `AnimationEventRandomRunTime` selon `config.Clip`.
2. `AnimationEventConfig.Trigger` **ne joue pas** le clip : il passe par
   `TriggerUpdatableAndMonitorRequirement` (`0x183BB8410`) qui soumet
   l'animation au pipeline d'événements (requirements).
3. `AnimationSimSyncMode` : `None=0`, `SetupTime=1`, `Activation=2`,
   `TechTimer=3` ; un mode non géré lève un log
   `"No logic specified for sync mechanism: {0}"`.
4. `AnimationEventHandle`/`AnimationTriggerEventHandle`/
   `AnimationSyncTriggerEventHandle` sont **poolés** (`UnsafeGenericPool<>`).

---

## 3. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Comprendre les données | `09_modele_de_donnees.md` |
| Comprendre la lecture | `02_flux_execution.md` → `10_animancer_et_bridge.md` |
| Comprendre les événements | `11_evenements_et_timeline.md` |
| Comprendre les composants | `12_composants_et_audio.md` |
| Ajouter un événement | `06_recettes.md` → `04_points_entree_et_extensions.md` |
| Diagnostiquer une animation | `07_pieges_et_limites.md` |

---

## 4. Avancement

| Livrable | État |
|---|---|
| Index + 13 fiches transverses | **complet** |
| 8 fiches de service (51 types) | **complet** |
| 5 fiches de fonctions | **complet** |
| Annexe Animancer | **complet** |
| Audit de couverture (51 types, 0 absent) | **complet** |

Toute fiche dont l'état n'est pas « complet » est un **bug de documentation** :
voir [`../LEDGER/09_roadmap_documentation.md`](../LEDGER/09_roadmap_documentation.md)
(lot LOT-06).

---

## 5. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé** : lu dans un désassemblage, `il2cpp.json` ou un dump managé.
- **observé** : constaté au runtime.
- **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce
  dossier n'est « inférée »**.
- **reconstruction** : proposition, pas le retail.
- Les offsets (`+0x10`) sont ceux du dump managé (`Field offset`).