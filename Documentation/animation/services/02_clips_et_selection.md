# services/02 — Clips et sélection

**Namespace** : `Uncapped`. **État** : **complet**.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `IClipConfig` | interface | `Layer`, `Mask`, `RandomOffset`, `Transition` | contrat |
| `BaseClipConfig` | `ScriptableObject` | `Mask`@0x10, `Layer`@0x18, `RandomOffset`@0x1C | base |
| `ClipConfig` | `BaseClipConfig` | `Clip`@0x20 (`ClipTransition`) | clip unique |
| `ClipConfigRandom` | `ClipConfig` | `Weight`@0x28 | pondéré |
| `MixerClipConfig` | `BaseClipConfig` | `MixerClip`@0x20 (`LinearMixerTransition`) | mixeur linéaire |
| `MixerClip2DConfig` | `BaseClipConfig` | `Mixer2D`@0x20 (`MixerTransition2D`) | mixeur 2D |
| `ClipSelection` | `ScriptableObject` | `ClipConfigs`, `HasRandom` | base |
| `ClipSelectionSingle` | `ClipSelection` | `Clip`@0x10 | un clip |
| `ClipSelectionRandom` | `ClipSelection` | `DefaultRandomStyle`@0x10, `EverChanging`@0x14, `DontRepeatLastNClips`@0x18, `Clips`@0x20 | pondéré |
| `ClipSelectionSingleMixer` | `ClipSelection` | `Clip`@0x10 (`IMixerConfig`) | mixeur |
| `OneOffAnimation` | `MonoBehaviour` | `_animator`@0x20, `_speed`@0x28, `_clip`@0x30, `_graph`@0x38, `_playable`@0x48 | clip hors Animancer |

---

## Comportement

- `BaseClipConfig.Transition` est abstrait ; les sous-classes renvoient leur
  `ITransition`.
- `RandomOffset` : démarre le clip à un temps aléatoire (boucle).
- `ClipSelectionRandom.DefaultRandomStyle` : `RandomStyle` (voir
  [`../01_cartographie_stack.md`](../01_cartographie_stack.md) §1.2).
- `DontRepeatLastNClips` : évite les N derniers clips.
- `OneOffAnimation.Play()` (`0x183B1C450`) → `Play(AnimationClip)`
  (`0x183B1C460`) : `PlayableGraph` + `AnimationClipPlayable`, `SetTimeScale`.

## Réimplémentation

```csharp
public abstract class BaseClipConfig : ScriptableObject, IClipConfig
{
    public AvatarMask Mask;     // +0x10
    public int Layer;           // +0x18
    public bool RandomOffset;   // +0x1C
    public abstract ITransition Transition { get; }
}

public class ClipConfig : BaseClipConfig
{
    public ClipTransition Clip;                        // +0x20
    public override ITransition Transition => Clip;
}

[Serializable]
public class ClipSelectionRandom : ClipSelection
{
    public RandomStyle DefaultRandomStyle;  // +0x10
    public bool EverChanging;               // +0x14
    public int DontRepeatLastNClips;        // +0x18
    public ClipConfigRandom[] Clips;        // +0x20
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_anim_api.txt` |
| transitions | prouvé | `ClipTransition`, `LinearMixerTransition`, `MixerTransition2D` |
| `OneOffAnimation.Play` | prouvé | `0x183B1C450` |

**État** : complet.

---

## Voir aussi

- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md)
- [`../10_animancer_et_bridge.md`](../10_animancer_et_bridge.md)