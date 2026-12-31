# services/06 — Announcer

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 9.

| Type | Base | Champs (offset) | Rôle |
|---|---|---|---|
| `AnnouncerManager` | `MonoBehaviour`, `IInjectGameDependencies`, `ICreateHandler`, `IInitializeHandler`, `IReleaseHandler` | `onComplete`@0x10, `_audioManager`@0x20, `_simulation`@0x28, `_dependencies`@0x30, `_signalRouter`@0x38, `_cosmetics`@0x40, `_serviceManager`@0x48, `_registeredAlertEvent`@0x80, `_previousScreenSignalStream`@0x88 | orchestrateur |
| `Announcer` | class | — | marqueur |
| `InGameAnnouncer` | `ScriptableObject` | `FTUEAnnouncer`@0x18, `AlertEventToAnnouncerAudios`@0x20 | announcer en jeu |
| `FTUEAnnouncer` | `ScriptableObject` | `FTUEEventToAnnouncerVoiceOver`@0x18 | VO FTUE |
| `MenuUIAnnouncer` | `ScriptableObject` | `MenuStateAudioPairs`@0x18 | sons de menu |
| `AlertEventAnnouncerAudioPair` | struct | `AlertEvent`@0x0, `AnnouncerAlertAudioContainer`@0x8 | paire alerte |
| `FTUEAnnouncerAudioPair` | struct | `FTUEAnnoucerEvent`@0x0, `AnnouncerVoiceOver`@0x8 | paire FTUE |
| `MenuUIStateAudioPair` | struct | `MenuUIStreamName`@0x0, `MenuStateLabelIntKey`@0x4, `NextStateCondition`@0x8, `MenuStateAudio`@0x10 | paire de menu |
| `CosmeticAnnouncerAssetReference` | class | `AnnouncerReference`@0x10, `AnnouncerDemoAudioReference`@0x18 | cosmétique |

---

## `AnnouncerManager`

| Méthode | VA | Rôle |
|---|---|---|
| `Create()` | `0x183B26880` | création |
| `Inject(IGameDependenciesProvider)` | `0x183B265B0` | injection |
| `Initialize()` | `0x183B269B0` | abonnements signaux |
| `Release()` | `0x183B26C80` | libération |
| `LoadFTUEAnnoucer()` / `UnloadFTUEAnnouncer()` | `0x183B28AB0` / `0x183B28AF0` | VO FTUE (Addressables) |
| `GetFTUEVOBasedOnEventIntKey(key)` | `0x183B28CD0` | résout l'`AudioContainer` |
| `PlayFTUEAnnouncerAudio(key, owner)` | `0x183B28B70` | joue la VO |
| `TriggerAlertEvent(ctx, alert)` | `0x183B28040` | joue l'alerte |
| `TriggerAnnouncerTimelineEvent(ctx, unit, pos, req)` | `0x183B27DC0` | évalue puis déclenche |
| `PlayMenuAudioBasedOnSignal(signal)` | `0x183B28720` | sons de menu |
| `TriggerUISoundEvent(req, frame)` | `0x183B27930` | sons UI |

### `TriggerAnnouncerTimelineEvent` — `0x183B27DC0`

`EvaluateRequirement(IEvaluateContextConditional[], EventContext)` (interface
`0x183BD1650`) puis `TriggerAlertEvent(ctx, alert)` (`0x183B28040`).

### `TriggerAlertEvent` — `0x183B28040`

```text
1. résout AlertEventAnnouncerAudioPair -> AudioContainer
      sinon Debug.LogWarning("Announcer audio container not properly set up for " + ...)
2. GenericPool<AlertContext>.Get()               0x186AED6D0
3. AlertContext.AddUnitAlert(...)                0x183B248B0
      sinon Debug.LogWarning("Fail to create alert context, check alert event set up")
4. Camera.main.IsViewableFrom(camera)            0x183BFD960
5. IAudioManager.PlayAudio(...)
```

### `PlayFTUEAnnouncerAudio` — `0x183B28B70`

`GetFTUEVOBasedOnEventIntKey` (`0x183B28CD0`) puis `IAudioManager.PlayAudio`.
`GetFTUEVOBasedOnEventIntKey` cherche dans
`FTUEAnnouncer.FTUEEventToAnnouncerVoiceOver` (predicate
`<GetFTUEVOBasedOnEventIntKey>b__0`).

---

## Réimplémentation

```csharp
public void TriggerAlertEvent(EventContext ctx, AlertEvent alert)
{
    AudioContainer container = ResolveAlertContainer(alert);
    if (container == null)
    {
        Debug.LogWarning("Announcer audio container not properly set up for " + alert);
        return;
    }
    var alertCtx = GenericPool<AlertContext>.Get();          // 0x186AED6D0
    if (!alertCtx.AddUnitAlert(alert))                       // 0x183B248B0
    {
        Debug.LogWarning("Fail to create alert context, check alert event set up");
        return;
    }
    if (!Camera.main.IsViewableFrom(alertCtx.Camera))         // 0x183BFD960
        return;
    var state = _audioManager.RegisterAudioContainer(container);
    _audioManager.PlayAudio(GetOwner(alertCtx.OwnerId), state, 0,
        AudioChannelType.AlertDialog, SoundEventType.Alert);
}
```

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_audio_api.txt` |
| `TriggerAlertEvent` : pool + `AddUnitAlert` + `Camera.main` | prouvé | `0x183B28040` |
| messages d'erreur exacts | prouvé | `0x186AED590` / `0x186AED580` |
| `PlayFTUEAnnouncerAudio` → résolution + `PlayAudio` | prouvé | `0x183B28B70` |
| `MenuUIState` utilisé | prouvé | `MenuUIState.cs` |

**État** : complet.

---

## Voir aussi

- [`../12_announcer_et_musique.md`](../12_announcer_et_musique.md)
- [`../10_chargement_et_assets.md`](../10_chargement_et_assets.md)