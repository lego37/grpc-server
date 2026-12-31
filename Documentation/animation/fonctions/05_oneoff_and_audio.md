# fonctions/05 — One-off et audio playable

**Rôle** : prouver les deux lectures hors Animancer : clip unique et son de
Timeline.

**État** : **complet**.

---

## 1. `OneOffAnimation`

| Méthode | VA |
|---|---|
| `Play()` | `0x183B1C450` |
| `Play(AnimationClip)` | `0x183B1C460` |
| `SetTimeScale(float)` | `0x183B1C710` |
| `Awake` | `0x183B1C780` |
| `OnEnable` / `OnDisable` / `OnDestroy` | `0x183B1C810` / `0x183B1C8D0` / `0x183B1CA70` |
| `get_IsInitialized` | `0x183B1C400` |

- `Play()` (`0x183B1C450`) **jmp** vers `Play(AnimationClip)` (`0x183B1C460`) ;
- `Play(clip)` construit un `PlayableGraph` (`_graph` `+0x38`) et un
  `AnimationClipPlayable` (`_playable` `+0x48`) sur l'`Animator` (`_animator`
  `+0x20`) ;
- `_speed` (`+0x28`) est appliqué via `SetTimeScale` ;
- `StopOnDisable` (`get_StopOnDisable` `0x183B1C400`/`set_StopOnDisable`)
  contrôle l'arrêt à la désactivation.

### Réimplémentation

```csharp
public void Play(AnimationClip clip)
{
    if (!_animator) _animator = GetComponent<Animator>();
    _graph = PlayableGraph.Create();
    _playable = AnimationClipPlayable.Create(_graph, clip);
    _playable.SetSpeed(_speed);
    var output = AnimationPlayableOutput.Create(_graph, "OneOff", _animator);
    output.SetSourcePlayable(_playable);
    _graph.Play();
}
```

## 2. `AudioContainerPlayable`

| Méthode | Rôle |
|---|---|
| `OnBehaviourPlay(playable, info)` | joue le container |
| `OnBehaviourPause(playable, info)` | coupe |
| `OnGraphStop(playable)` | coupe |

`AudioContainerPlayableAsset.CreatePlayable(graph, owner)` construit le
`PlayableBehaviour` et copie `AudioContainer`, `AudioChannelType`,
`SoundEventType`. `get_outputs()` renvoie un `PlayableBinding`.

### Réimplémentation

```csharp
public class AudioContainerPlayableAsset : PlayableAsset
{
    public AudioContainer AudioContainer;
    public AudioChannelType AudioChannelType;
    public SoundEventType SoundEventType;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        var p = ScriptPlayable<AudioContainerPlayable>.Create(graph);
        var b = p.GetBehaviour();
        b.AudioContainer = AudioContainer;
        b.AudioChannelType = AudioChannelType;
        b.SoundEventType = SoundEventType;
        return p;
    }
}
```

## 3. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Play()` → `Play(clip)` | prouvé | `0x183B1C450` (`jmp 0x183B1C460`) |
| `PlayableGraph`/`AnimationClipPlayable` | prouvé | champs `_graph`/`_playable` |
| audio playable | prouvé | `OnBehaviourPlay`/`CreatePlayable` |

**État** : complet.

---

## 4. Voir aussi

- [`../12_composants_et_audio.md`](../12_composants_et_audio.md)
- [`../services/07_audio_et_oneoff.md`](../services/07_audio_et_oneoff.md)