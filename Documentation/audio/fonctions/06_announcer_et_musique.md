# fonctions/06 — Announcer et musique

**Rôle** : prouver la lecture des announcers et la gestion des playlists.
**État** : **complet**.

---

## 1. `AnnouncerManager.PlayFTUEAnnouncerAudio(key, owner)` — `0x183B28B70`

```text
TypeInfo:IAudioManager (0x186AED5B0)
container = GetFTUEVOBasedOnEventIntKey(key)      // 0x183B28CD0
IAudioManager.PlayAudio(owner, state, ...)
```

## 2. `AnnouncerManager.TriggerAlertEvent(ctx, alert)` — `0x183B28040`

```text
container = AlertEventAnnouncerAudioPair -> AudioContainer
    sinon LogWarning("Announcer audio container not properly set up for " + ...) // 0x186AED590
GenericPool<AlertContext>.Get()                   // 0x186AED6D0
AlertContext.AddUnitAlert(...)                    // 0x183B248B0
    sinon LogWarning("Fail to create alert context, check alert event set up")  // 0x186AED580
Camera.main.IsViewableFrom(camera)                // 0x183BFD960
IAudioManager.PlayAudio(...)
```

`TriggerAnnouncerTimelineEvent` (`0x183B27DC0`) évalue d'abord
`EvaluateRequirement` (`0x183BD1650`) puis appelle `TriggerAlertEvent`.

## 3. `MusicManager.Init(am, asm, sim, deckSelector)` — `0x183CB9A00`

```text
new AudioOwner(...)                               // 0x186AED6A0
add_FrameUpdatedEvent(Simulation_FrameUpdated)    // 0x183E5F7B0
SignalsService.GetStream(...)                     // 0x1808FC310
VariableRegister.get_Instance()                   // 0x183B0A670
```

## 4. `MusicManager.StartInGamePlaylist()` — `0x183CBA070`

```text
CleanUp()                                         // 0x183CB9FB0
jmp StartPlaylist(_inGamePlaylist, bool)          // 0x183CBB330
```

`StartLobbylist` (`0x183CBA0C0`) et `StartFTUEPlaylist` (`0x183CBA040`) suivent
le même schéma.

## 5. `MusicManager.LoadPlaylist(index)` — `0x183CBB4A0`

```text
si index hors bornes :
    LogWarning("Index " + index + " is outside of range for playlist count = "
               + count + ". Defaulting to 0.")     // 0x186B42E88/0x186B42EA0/0x186B42E98
    index = 0
jmp StartPlaylist(...)                             // 0x183CBB330
```

## 6. `MusicManager.FadeCurrentPlaylist(stopAbruptly, fadeOut)` — `0x183CBB2B0`

```text
jmp AudioOwner.Release(stopAbruptly, fadeOut)      // 0x183CB48E0
```

## 7. Réimplémentation

```csharp
public void PlayFTUEAnnouncerAudio(
    IntKey<AlertEventRequirementElement> key, AudioOwner owner)
{
    var container = GetFTUEVOBasedOnEventIntKey(key);      // 0x183B28CD0
    if (container == null) return;
    var state = _audioManager.RegisterAudioContainer(container);
    _audioManager.PlayAudio(owner, state, 0,
        AudioChannelType.FTUE, SoundEventType.None);
}

public void TriggerAlertEvent(EventContext ctx, AlertEvent alert)
{
    var container = ResolveAlertContainer(alert);
    if (container == null)
    {
        Debug.LogWarning("Announcer audio container not properly set up for " + alert);
        return;
    }
    var alertCtx = GenericPool<AlertContext>.Get();        // 0x186AED6D0
    if (!alertCtx.AddUnitAlert(alert)) return;             // 0x183B248B0
    if (!Camera.main.IsViewableFrom(alertCtx.Camera)) return; // 0x183BFD960
    var state = _audioManager.RegisterAudioContainer(container);
    _audioManager.PlayAudio(GetOwner(alertCtx.OwnerId), state, 0,
        AudioChannelType.AlertDialog, SoundEventType.Alert);
}
```

## 8. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `PlayFTUEAnnouncerAudio` → résolution + `PlayAudio` | prouvé | `0x183B28B70` |
| `TriggerAlertEvent` : pool + `AddUnitAlert` + `Camera.main` | prouvé | `0x183B28040` |
| `TriggerAnnouncerTimelineEvent` → `TriggerAlertEvent` | prouvé | `0x183B27DC0` |
| `MusicManager.Init` abonne `FrameUpdatedEvent` | prouvé | `0x183CB9A00` |
| `Start*` = `CleanUp` + `StartPlaylist` | prouvé | `0x183CBA070`/`0x183CBA0C0`/`0x183CBA040` |
| `FadeCurrentPlaylist` → `AudioOwner.Release` | prouvé | `0x183CBB2B0` (`0x183CB48E0`) |

**État** : complet.

---

## 9. Voir aussi

- [`../services/06_announcer.md`](../services/06_announcer.md)
- [`../services/07_musique.md`](../services/07_musique.md)
- [`../12_announcer_et_musique.md`](../12_announcer_et_musique.md)