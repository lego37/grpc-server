# fonctions/05 — Événement audio

**Rôle** : prouver le déclenchement d'un événement audio et sa lecture.
**État** : **complet**.

---

## 1. `AudioEventConfig.Trigger(EventContext)` — `0x183BAB0D0`

```text
TypeInfo:IGameDependenciesProvider (0x186AFFC58) résolu
jmp 0x183BB8410   ; TriggerUpdatableAndMonitorRequirement(this, context)
```

`Trigger` **ne joue pas** : il soumet l'événement aux requirements.

## 2. `AudioEventConfig.Play(EventContext)` — `0x183BAB180`

```text
IAudioManager (0x186AED5B0), IAudioProperty (0x186B0C118),
IEventOwner (0x186AEE180), LostOwnerProperty (0x186B0C150)
foreach IAudioProperty : Apply(owner)                // 0x186B0C118
owner = eventContext.EventOwner                       // 0x183BD1880
gap test : owner.TransitionEndTime(...) (0x183CB38C0) vs dspTime (0x185015950)
    sinon LogWarning("There is a gap between audio " + name +
                     ", contact programmer to debug")  // 0x186B0C138 / 0x186B0C170
IAudioManager.PlayAudio(...)
AudioOwner.TrackSeamlessTransition(handle, hash)       // 0x183CB4640
```

## 3. `AudioEventConfig.CreateEventHandle(EventContext)` — `0x183BAB690`

```text
handle = UnsafeGenericPool<AudioLoopHandle>.Get()     // 0x186B0C2C0
handle.Config = this
return handle
```

## 4. `AudioLoopHandle.Dispose()` — `0x183BABB40`

Libère le playback (arrêt) et rend le handle au pool.

## 5. Réimplémentation

```csharp
public PlaybackContextHandle Play(EventContext ctx)
{
    foreach (var prop in Properties)
        prop?.Apply(ctx.EventOwner);                          // 0x186B0C118

    var am = ctx.Dependencies.Resolve<IAudioManager>();        // 0x186AED5B0
    var owner = am.GetOwner(ctx.EventOwner.Id);               // 0x183B36DA0
    double dsp = AudioSettings.dspTime;                        // 0x185015950
    if (owner != null && owner.TransitionEndTime(0) + 0.001 < dsp)
        Debug.LogWarning($"There is a gap between audio {name}, contact programmer to debug");

    var state = am.RegisterAudioContainer(AudioContainer);     // 0x183B37E10
    var handle = am.PlayAudio(owner, state, dsp, AudioChannelType,
                              SoundEventType, GetLostOwnerBehaviour(), null, AttachTo);
    owner?.TrackSeamlessTransition(handle, GetHashCode());     // 0x183CB4640
    return handle;
}

public override IEventHandle CreateEventHandle(EventContext ctx)
{
    var h = UnsafeGenericPool<AudioLoopHandle>.Get();          // 0x183BAB690
    h.Config = this;
    return h;
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Trigger` → pipeline (pas de jeu) | prouvé | `0x183BAB0D0` (`jmp 0x183BB8410`) |
| `Play` applique les propriétés + `PlayAudio` | prouvé | `0x183BAB180` |
| gap warning exact | prouvé | `0x186B0C138` / `0x186B0C170` |
| handle poolé | prouvé | `0x183BAB690` |

**État** : complet.

---

## 7. Voir aussi

- [`../services/09_configuration_et_composants.md`](../services/09_configuration_et_composants.md)
- [`../13_composants_et_evenements.md`](../13_composants_et_evenements.md)