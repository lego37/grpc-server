# 07 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges de comportement

| Piège | Réalité prouvée | Parade |
|---|---|---|
| `AnimationEventConfig.Trigger` joue le clip | il soumet l'animation aux requirements (`TriggerUpdatableAndMonitorRequirement` `0x183BB8410`) | utiliser `Play` |
| `Play` joue sur un seul composant | il itère **tous** les `IEventOwnerAnimationComponent` de l'owner | filtrer si besoin |
| un sous-événement se déclenche tout seul | c'est `AnimationEventPostUpdater.Update` qui surveille `NormalizedTimeD` | vérifier la timeline |
| `SimSyncMode` est cosmétique | il change la source de progression | tester le bon mode |
| un mode inconnu est ignoré | log `"No logic specified for sync mechanism: {0}"` | câbler le `switch` |
| le handle d'événement persiste | il est poolé (`UnsafeGenericPool<>`) | ne pas le garder après `Dispose` |

## 2. Pièges de clips

| Piège | Détail |
|---|---|
| `ClipSelectionRandom` sans poids | `ClipConfigRandom.Weight` |
| `DontRepeatLastNClips` | évite la répétition (0 = pas de contrainte) |
| `BaseClipConfig.Layer` | la couche Animancer n'est pas l'index de masque |
| `RandomOffset` | démarre le clip à un temps aléatoire |
| `AvatarMask` nul | le clip joue sur tout le rig |

## 3. Pièges de synchronisation

| Piège | Détail |
|---|---|
| `AnimationSyncPostUpdater` sans buffer | `_animationBuffer` (`NativeArray<float>`) obligatoire |
| progression sim absente | logs `"Could not find expected … !"` |
| `AnimationSyncTriggerEventConfig.AnimationBytes` | `TextAsset` de courbe (sinon pas de sync) |
| thread | ne pas écrire le `NativeArray` pendant la lecture |

## 4. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| bibliothèque Animancer | contrat seulement | [`annexes/animancer.md`](annexes/animancer.md) |
| pipeline d'événements | VFX | [`../vfx/03`](../vfx/03_evenements_et_eventowner.md) |
| audio containers | LOT-07 | — |
| `TimelineSystem` | LOT-01 | [`../systems/`](../systems/README.md) |
| UI animation | `ui_menus/` | [`../ui_menus/`](../ui_menus/README.md) |
| corps `RGame.dll` | stubs | désassembler `GameAssembly.dll` |

## 5. Fausses pistes

| Affirmation | Correction |
|---|---|
| « Animancer est du jeu » | c'est une bibliothèque Kybernetik |
| « `AnimationEventConfig` est autonome » | il est porté par un `EventConfigAsset` |
| « `AnimationSyncPostUpdater` remplace Animancer » | il lit `AnimancerState` |
| « `UnitAnimationComponent` = Animancer » | c'est un wrapper de `IEventOwnerAnimationComponent` |
| « `OneOffAnimation` utilise Animancer » | non : `Animator` + `PlayableGraph` |

## 6. Voir aussi

- [`05_contraintes.md`](05_contraintes.md)
- [`11_evenements_et_timeline.md`](11_evenements_et_timeline.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)