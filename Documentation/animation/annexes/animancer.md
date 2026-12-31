# annexes/animancer — bibliothèque et rigs

**Rôle** : décrire le contrat de la bibliothèque Animancer utilisé par le jeu et
les types annexes liés à l'Animancer.

**État** : **complet**.

---

## 1. Bibliothèque Animancer

Dossier : `DiffableCs/Animancer/Animancer/` (assembly `Animancer`).

| Type | Rôle |
|---|---|
| `AnimancerComponent` | composant Unity (`[DefaultExecutionOrder(-5000)]`), `IAnimancerComponent` |
| `AnimancerPlayable` | `PlayableGraph` d'Animancer |
| `AnimancerLayer` | couche (masque/poids) |
| `AnimancerState` | état d'un clip (`NormalizedTime`, `NormalizedTimeD`, `Weight`, `Events`) |
| `AnimancerNode` | nœud de base |
| `ITransition` / `ClipTransition` | transition sérialisée |
| `MixerTransition2D` / `LinearMixerTransition` | mixeurs |
| `AnimancerEvent` / `AnimancerEvent.Sequence` | événements de clip |
| `IUpdatable` | mise à jour par Animancer |
| `AnimancerJob<T>` | job Burst |
| `HybridAnimancerComponent` | pont avec l'Animator natif |
| `NamedAnimancerComponent` | clips nommés |
| `AnimancerTransitionAsset` | asset de transition |

Sous-espaces : `Animancer.FSM` (machine à états), `Animancer.Examples`,
`Animancer.Editor`.

**Version** : non exposée dans le dump (les DLL exportées ne portent pas
d'attribut de version exploitable) ; le `HelpURL` pointe
`https://kybernetik.com.au/animancer/`.

---

## 2. Contrat utilisé par le jeu

| Le jeu utilise | Type Animancer |
|---|---|
| `CommonAnimationComponent._animancer` | `AnimancerComponent` |
| `AnimationEventRunTime._animancerComponent` | `AnimancerComponent` |
| `PlayInternal` | `AnimancerState`, `ITransition`, `AnimancerEvent.Sequence` |
| `BaseClipConfig.Transition` | `ITransition` |
| `ClipConfig.Clip` | `ClipTransition` |
| `MixerClipConfig.MixerClip` | `LinearMixerTransition` |
| `MixerClip2DConfig.Mixer2D` | `MixerTransition2D` |
| post-updaters | `AnimancerState.NormalizedTimeD` |
| `IUpdatable.Update` | appelé par `AnimancerPlayable` |

---

## 3. Types annexes du jeu

### `RGame.Util/Uncapped/`

| Type | Rôle |
|---|---|
| `PlayAnimancerOnEnable` | joue des clips à l'`OnEnable` |
| `PlayAnimancerClipsAutoHide` | joue des clips et masque (`AnimancerComponentClip` struct) |

`AnimancerComponentClip` (struct) : paire (composant, clip) jouée par le helper.

### `Assembly-CSharp/Uncapped/`

| Type | Rôle |
|---|---|
| `AnimancerPerfRig` | rig de test de performance Animancer |
| `AnimancerTestRig` | rig de test Animancer |

Ces types sont des **outils de développement/perf** (assembly `Assembly-CSharp`),
hors du périmètre des 51 types `RGame`.

---

## 4. Points d'attention

- Animancer gère son propre `PlayableGraph` ; ne pas créer un second graphe sur
  le même `Animator` sans mixer (`HybridAnimancerComponent`).
- `AnimancerState.Events` est une `Sequence` mutable : `CopyFrom` puis
  `set_Events` (voir `PlayInternal`).
- `IUpdatable.Update` est appelé après la mise à jour d'Animancer : c'est le
  bon endroit pour lire `NormalizedTimeD` (post-updaters).
- `OneOffAnimation` n'utilise **pas** Animancer (graphe dédié).

---

## 5. Voir aussi

- [`../10_animancer_et_bridge.md`](../10_animancer_et_bridge.md)
- [`../fonctions/02_play_internal.md`](../fonctions/02_play_internal.md)
- [`../00_sources_et_preuves.md`](../00_sources_et_preuves.md)