# 12 — Announcer et musique

**Rôle** : décrire les voix (announcer) et la musique de jeu.

---

## 1. `AnnouncerManager`

`MonoBehaviour`, `IInjectGameDependencies`, `ICreateHandler`, `IInitializeHandler`,
`IReleaseHandler`.

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `onComplete` | `Action<Announcer>` |
| `0x20` | `_audioManager` | `IAudioManager` |
| `0x28` | `_simulation` | `Simulation` |
| `0x30` | `_dependencies` | `IGameDependenciesProvider` |
| `0x38` | `_signalRouter` | `SignalRouter` |
| `0x40` | `_cosmetics` | `Cosmetics` |
| `0x48` | `_serviceManager` | `ServiceManager` |
| `0x50` | `<AlertManager>` | `AlertManager` |
| `0x58` | `<MenuUIAudioManager>` | `MenuUIAudioManager` |
| `0x60` | `<SelectedGameAnnouncer>` | `InGameAnnouncer` |
| `0x68` | `<SelectedMenuUIAnnouncer>` | `MenuUIAnnouncer` |
| `0x70` | `<AnnouncerUIStreamIdNames>` | `IEnumerable<UI>` |
| `0x78` | `InGameAnnouncerCosmeticSlot` | `IntKey<CosmeticSlot>` |
| `0x7C` | `MenuAnnouncerCosmeticSlot` | `IntKey<CosmeticSlot>` |
| `0x80` | `_registeredAlertEvent` | `Dictionary<IntKey<AlertEventRequirementElement>, List<AlertEvent>>` |
| `0x88` | `_previousScreenSignalStream` | `SignalStream` |

| Méthode | VA | Rôle |
|---|---|---|
| `Inject(IGameDependenciesProvider)` | `0x183B265B0` | injection |
| `Initialize()` / `Create()` / `Release()` | `0x183B269B0` / `0x183B26880` / `0x183B26C80` | cycle de vie |
| `LoadFTUEAnnoucer()` / `UnloadFTUEAnnouncer()` | `0x183B28AB0` / `0x183B28AF0` | charge la VO FTUE (Addressables) |
| `GetFTUEVOBasedOnEventIntKey(key)` | `0x183B28CD0` | résout l'`AudioContainer` |
| `PlayFTUEAnnouncerAudio(key, owner)` | `0x183B28B70` | joue la VO |
| `TriggerAlertEvent(ctx, alert)` | `0x183B28040` | joue l'announcer d'alerte |
| `TriggerAnnouncerTimelineEvent(ctx, unit, pos, req)` | `0x183B27DC0` | évalue puis `TriggerAlertEvent` |
| `PlayMenuAudioBasedOnSignal(signal)` | `0x183B28720` | sons de menu |
| `TriggerUISoundEvent(req, frame)` | `0x183B27930` | sons UI |

### `TriggerAlertEvent` — `0x183B28040`

```text
1. résout le AudioContainer (AlertEventAnnouncerAudioPair)
      sinon Debug.LogWarning("Announcer audio container not properly set up for " + ...)
2. GenericPool<AlertContext>.Get()                    0x186AED6D0
3. AlertContext.AddUnitAlert(...)                     0x183B248B0
      sinon Debug.LogWarning("Fail to create alert context, check alert event set up")
4. Camera.main.IsViewableFrom(camera)                 0x183BFD960  (filtre visibilité)
5. IAudioManager.PlayAudio(...)
```

### `PlayFTUEAnnouncerAudio` — `0x183B28B70`

`GetFTUEVOBasedOnEventIntKey` (`0x183B28CD0`) puis `IAudioManager.PlayAudio`.

---

## 2. Données announcer

| Type | Champs | Rôle |
|---|---|---|
| `Announcer` | — | marqueur de chargement |
| `InGameAnnouncer` | `FTUEAnnouncer`@`0x18` (`AssetReference`), `AlertEventToAnnouncerAudios`@`0x20` (`AlertEventAnnouncerAudioPair[]`) | announcer en jeu |
| `FTUEAnnouncer` | `FTUEEventToAnnouncerVoiceOver`@`0x18` (`FTUEAnnouncerAudioPair[]`) | VO FTUE |
| `MenuUIAnnouncer` | `MenuStateAudioPairs`@`0x18` (`MenuUIStateAudioPair[]`) | sons de menu |
| `AlertEventAnnouncerAudioPair` | `AlertEvent`@`0x0`, `AnnouncerAlertAudioContainer`@`0x8` | paire alerte → audio |
| `FTUEAnnouncerAudioPair` | `FTUEAnnoucerEvent`@`0x0`, `AnnouncerVoiceOver`@`0x8` | paire FTUE → VO |
| `MenuUIStateAudioPair` | `MenuUIStreamName`@`0x0` (`UI`), `MenuStateLabelIntKey`@`0x4`, `NextStateCondition`@`0x8`, `MenuStateAudio`@`0x10` | paire état de menu → audio |
| `CosmeticAnnouncerAssetReference` | `AnnouncerReference`@`0x10`, `AnnouncerDemoAudioReference`@`0x18` | cosmétique |

`MenuUIState` (utilisé) : `ScreenName`@`0x10`, `StateLabelIntKey`@`0x14`,
`CanTrigger`@`0x18`, `LastTriggeredUTCTime`@`0x20`, `ScreenSignalStream`@`0x28`.
`MenuUIStateLabel : IntegerElement<MenuUIStateLabel, MenuUIStateTable>`
(`Name`@`0x18`).

---

## 3. `MusicManager`

`BaseListener`.

| Offset | Champ | Type |
|---:|---|---|
| `0x48` | `_playlists` | `List<AudioContainer>` |
| `0x50` | `_inGamePlaylist` | `AudioContainer` |
| `0x58` | `_lobbyPlaylist` | `AudioContainer` |
| `0x60` | `_playerSelectedInGamePlaylist` | `LoopContainer` |
| `0x68` | `_suddenDeathPlaylist` | `AudioContainer` |
| `0x70` | `_ftuePlaylist` | `AudioContainer` |
| `0x78` | `_editDeckPlaylist` | `AudioContainer` |
| `0x80` | `_balanceOfPowerFadeOut` | float |
| `0x84`/`0x85` | `_suddenDeathTriggered` / `_balanceOfPowerTriggered` | bool |
| `0x88` | `_musicTrackTable` | `IngameMusicTrackTable` |
| `0x90`–`0xB0` | managers + `AudioOwner` | — |
| `0xB8` | `_currentPlaylist` | `AudioContainer` |
| `0xC0`–`0xD0` | streams de signaux | — |

| Méthode | VA | Rôle |
|---|---|---|
| `Init(audioManager, audioSourceManager, simulation, deckSelector)` | `0x183CB9A00` | `AudioOwner` + `FrameUpdatedEvent` + `SignalsService` |
| `StartInGamePlaylist()` | `0x183CBA070` | `CleanUp()` puis `StartPlaylist` |
| `StartLobbylist()` | `0x183CBA0C0` | idem, playlist lobby |
| `StartFTUEPlaylist()` | `0x183CBA040` | idem, playlist FTUE |
| `LoadPlaylist(int)` | `0x183CBB4A0` | index → `StartPlaylist` (hors bornes : repli 0) |
| `UpdateMusicPlaylist()` | `0x183CBB080` | change de playlist selon la simulation |
| `PauseCurrentPlaylist()` | `0x183CBAF30` | pause |
| `FadeCurrentPlaylist(bool, float)` | `0x183CBB2B0` | `AudioOwner.Release` |
| `CleanUp()` | `0x183CB9FB0` | arrête la playlist courante |
| `Simulation_FrameUpdated(sender, args)` | `0x183CBB7B0` | réagit aux frames |
| `HandleApplicationQuit()` | `0x183CBAA70` | sauvegarde / arrêt |

`LoadPlaylist` journalise
`"Index " + index + " is outside of range for playlist count = " + count +
". Defaulting to 0."` puis replie sur 0.

Musiques spéciales :

| Champ | Déclencheur |
|---|---|
| `_suddenDeathPlaylist` | `_suddenDeathTriggered` (simulation) |
| `_inGamePlaylist` | `StartInGamePlaylist` |
| `_lobbyPlaylist` | `StartLobbylist` |
| `_ftuePlaylist` | `StartFTUEPlaylist` |
| `_editDeckPlaylist` | écran d'édition de deck |
| `_playerSelectedInGamePlaylist` | choix du joueur (`AddToPlayerSelectedInGamePlaylist`) |

---

## 4. `MenuUIAudioManager`

`BaseListener`, `IReleaseHandler`, `IInjectGameDependencies`.

| Offset | Champ |
|---:|---|
| `0x38` | `_announcerManager` (`AnnouncerManager`) |
| `0x40` | `_uiScreenSignalStream` (`List<SignalStream>`) |
| `0x48` | `<MenuUIStates>` (`MenuUIState[]`) |

Méthodes : `Init()`, `Inject(deps)`, `ResetUIState()`, `ProcessSignal`,
`ConnectReceiver`/`DisconnectReceiver`, `MenuUISavedStates`.

---

## 5. Réimplémentation (announcer FTUE)

```csharp
public void PlayFTUEAnnouncerAudio(
    IntKey<AlertEventRequirementElement> ftueVOEvent, AudioOwner audioOwner)
{
    AudioContainer container = GetFTUEVOBasedOnEventIntKey(ftueVOEvent); // 0x183B28CD0
    if (container == null) return;
    AudioContainerState state = _audioManager.RegisterAudioContainer(container);
    _audioManager.PlayAudio(audioOwner, state, 0,
        AudioChannelType.FTUE, SoundEventType.None);
}
```

---

## 6. Réimplémentation (musique)

```csharp
public void StartInGamePlaylist()
{
    CleanUp();                                    // 0x183CB9FB0
    StartPlaylist(_inGamePlaylist, true);         // 0x183CBB330
}
```

`StartPlaylist` joue la playlist via `_audioOwner` (un `AudioOwner` dédié),
ce qui permet `FadeCurrentPlaylist` → `AudioOwner.Release`.

---

## 7. Voir aussi

- [`10_chargement_et_assets.md`](10_chargement_et_assets.md)
- [`services/06_announcer.md`](services/06_announcer.md)
- [`services/07_musique.md`](services/07_musique.md)