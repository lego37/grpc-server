# fonctions/01 — `PlayAudio` et le contexte de lecture

**Rôle** : prouver le point unique de lecture et la création du contexte.
**État** : **complet**.

---

## 1. `AudioManager.PlayAudio(...)` — `0x183B3A090`

```text
PlaybackContextHandle PlayAudio(AudioOwner audioOwner,
    AudioContainerState soundState, double scheduledDspTime = 0,
    AudioChannelType channel = 0, SoundEventType evt = 0,
    LostOwnerReleaseBehaviour lost = Fadeout, Vector3? pos = null,
    IntKey<TransformLabel> attachTo = null)
```

Séquence prouvée :

```asm
call 0x183B38A20   ; CanPlaySoundEvent(ownerId, state, channel, evt)
call 0x183B3A7C0   ; TryGetPlaybackContext(evt, out context)
lea  rcx,[0x186AED330]  ; TypeInfo:IAudioConfigurationBase
```

## 2. `CanPlaySoundEvent(...)` — `0x183B38A20`

```text
ownerId -> AudioChannelType canal -> IAudioConfigurationBase.CanPlaySound(...)
```

Preuve : `TypeInfo:IAudioConfigurationBase` (`0x186AED330`) résolu dans le corps.

## 3. `TryGetPlaybackContext(evt, out context)` — `0x183B3A7C0`

```text
context = UnsafeGenericPool<PlaybackContext>.Get()   // 0x186AECBB0
context.Init(IdRegistry.CreateId())                  // 0x183781690
```

Preuve : `TypeInfo:UnsafeGenericPool<PlaybackContext>` (`0x186AECBB0`),
`IdRegistry.CreateId()` (`0x183781690`).

## 4. `Resolve(handle)` — `0x183B32E70` et `CancelPlayback(handle, stopNow)` — `0x183B32EE0`

`Resolve` renvoie le `PlaybackContext` associé au handle depuis
`_activePlayback`. `CancelPlayback` l'arrête (immédiatement si `stopNow`) et le
retire.

## 5. Réimplémentation

```csharp
public PlaybackContextHandle PlayAudio(
    AudioOwner owner, AudioContainerState state, double scheduledDspTime = 0,
    AudioChannelType channel = 0, SoundEventType evt = 0,
    LostOwnerReleaseBehaviour lost = LostOwnerReleaseBehaviour.Fadeout,
    Vector3? pos = null, IntKey<TransformLabel> attachTo = null)
{
    if (!CanPlaySoundEvent(owner?.ID, state, channel, evt))    // 0x183B38A20
        return default;

    var ctx = UnsafeGenericPool<PlaybackContext>.Get();         // 0x186AECBB0
    ctx.Init(IdRegistry.CreateId());                            // 0x183781690
    ctx.AudioOwner = owner?.ID;
    ctx.SoundState = state;
    ctx.AudioChannelType = channel;
    ctx.SoundEventType = evt;
    ctx.LostOwnerBehaviour = lost;
    ctx.PlayPosition = pos;
    ctx.AttachTo = attachTo;
    ctx.StartTime = scheduledDspTime > 0 ? scheduledDspTime : AudioSettings.dspTime;
    _activePlayback[ctx.Id] = ctx;
    RegisterUpdate(ctx.Id);                                     // 0x183B3A5D0
    return ctx.Id;
}

public PlaybackContext Resolve(PlaybackContextHandle h) => _activePlayback[h];
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `PlayAudio` vérifie puis crée un contexte | prouvé | `0x183B3A090` |
| `CanPlaySoundEvent` passe par la config | prouvé | `0x183B38A20` |
| contexte poolé + id | prouvé | `0x183B3A7C0` |
| `Resolve` / `CancelPlayback` | prouvé | `0x183B32E70` / `0x183B32EE0` |

**État** : complet.

---

## 7. Voir aussi

- [`../services/03_playback.md`](../services/03_playback.md)
- [`../02_flux_execution.md`](../02_flux_execution.md)