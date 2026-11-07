# 04 — Points d'entrée et extensions

**Rôle** : où intervenir pour modifier ou étendre l'audio.

---

## 1. Jouer un son (code)

```csharp
// via un événement (pipeline VFX)
AudioEventConfig config = ...;          // asset
config.Play(eventContext);              // 0x183BAB180

// directement via le manager
AudioContainer container = ...;
AudioContainerState state = audioManager.RegisterAudioContainer(container); // 0x183B37E10
AudioOwner owner = audioManager.GetOwner(ownerId);                        // 0x183B36DA0
PlaybackContextHandle handle = audioManager.PlayAudio(
    owner, state, 0, AudioChannelType.UnitSFX, SoundEventType.Attack);
```

Points :

| Point | Type | Méthode |
|---|---|---|
| événement | `AudioEventConfig.Play` | `0x183BAB180` |
| soumission différée | `AudioEventConfig.Trigger` | `0x183BAB0D0` |
| lecture directe | `IAudioManager.PlayAudio` | `0x183B3A090` |
| enregistrement conteneur | `AudioManager.RegisterAudioContainer` | `0x183B37E10` |
| enregistrement collection | `AudioManager.RegisterSoundCollectionState` | `0x183B37B70` |
| enregistrement owner | `AudioManager.RegisterOwner` / `DeRegisterOwner` | `0x183B36B90` / `0x183B36D40` |

---

## 2. Ajouter un conteneur

1. dériver `AudioContainer` et implémenter
   `CreateAudioState(AudioManager, AudioSourceManager)` et `PlayLengthUI()` ;
2. dériver `AudioContainerState` et implémenter
   `double Play(PlaybackContext, bool isScheduledLoop)` (+ surcharges utiles :
   `ShouldPlay`, `HasLoop`, `ResetAudio`, `PlaybackContextRelease`) ;
3. `AudioManager.RegisterAudioContainer` met en cache
   `_audioContainerStates[definition]`.

Modèle minimal :

```csharp
public sealed class MyContainer : AudioContainer
{
    public SoundCollection Collection;
    public override AudioContainerState CreateAudioState(
        AudioManager am, AudioSourceManager asm)
        => new MyContainerState(am, asm, this);
    public override float PlayLengthUI() => 0f;
}

public sealed class MyContainerState : AudioContainerState
{
    public MyContainerState(AudioManager am, AudioSourceManager asm, AudioContainer def)
        : base(am, asm, def) { }

    public override double Play(PlaybackContext ctx, bool isScheduledLoop)
    {
        var sc = ((MyContainer)Definition).Collection;
        var state = _audioManager.RegisterSoundCollectionState(sc);
        var clip = state.GetNextSoundClip();          // 0x183CBD0C0
        var src  = _audioSourceManager.GetAvailableAudioSource(ctx.AttachTo, false);
        SetupAudioSource(src, clip, clip.GetAudioClip(), state, ctx); // 0x183B2BA50
        src.FadeIn(ctx.StartTime);                     // 0x183B9DB30
        return 0d;
    }
}
```

---

## 3. Ajouter un mode de limite

`SoundCollection.LimitMode` (`LimitMode`) est appliqué par
`SoundCollectionState.ShouldPlay` (`0x183CBCEB0`) et
`IAudioConfigurationBase.LimitModeHandling` (`0x183B29D00` →
`AudioChannelState.LimitModeHandling` `0x183B29D00`).

Pour un nouveau mode :
1. étendre `LimitMode` ;
2. traiter la valeur dans `ShouldPlay`/`LimitModeHandling` (sinon comportement
   par défaut = `Prevent`).

---

## 4. Ajouter une propriété audio

Implémenter `IAudioProperty.Apply(IEventOwner)` puis l'ajouter à
`AudioEventConfig.Properties` :

```csharp
public sealed class PitchBoostProperty : IAudioProperty
{
    public float Semitones;
    public void Apply(IEventOwner owner) { /* ajuste le pitch */ }
}
```

Exemples existants : `LostOwnerProperty` (`Behaviour`), `StopAllAudioProperty`.

---

## 5. Ajouter un canal

1. ajouter une valeur à `AudioChannelType` ;
2. créer une `IAudioConfigurationBase` (modèle :
   `DialogAudioConfiguration`, `UnitSFXConfiguration`) ;
3. l'instancier dans `AudioManager.Init` (`0x183B343B0`) — la configuration est
   associée à un `AudioChannelState` via `AudioChannelState(config, am)`
   (`0x183B29750`) ;
4. si le canal n'est pas câblé, `AudioManager.GetAudioChannel`
   (`0x183B35640`) / `PlayAudio` lève `KeyNotFoundException`.

---

## 6. Ajouter une musique

1. créer un `LoopContainer` (ou un `AudioContainer`) pour la playlist ;
2. l'ajouter à `MusicManager._playlists` et l'exposer via le champ dédié
   (`_inGamePlaylist`, `_lobbyPlaylist`, `_suddenDeathPlaylist`, `_ftuePlaylist`,
   `_editDeckPlaylist`) ;
3. `MusicManager.StartInGamePlaylist` (`0x183CBA070`) /
   `StartLobbylist` (`0x183CBA0C0`) / `StartFTUEPlaylist` (`0x183CBA040`) ;
4. ou `MusicManager.LoadPlaylist(index)` (`0x183CBB4A0`) (index hors bornes →
   repli sur 0 + warning).

---

## 7. Ajouter un announcer

1. créer un `InGameAnnouncer` (`AlertEventToAnnouncerAudios`) et/ou un
   `FTUEAnnouncer` (`FTUEEventToAnnouncerVoiceOver`) ;
2. le référencer via `AnnouncerManager.SelectedGameAnnouncer` /
   `SelectedMenuUIAnnouncer` (`AnnouncerManager.Initialize` `0x183B269B0`) ;
3. `AnnouncerManager.PlayFTUEAnnouncerAudio(event, owner)` (`0x183B28B70`) ou
   `TriggerAlertEvent(ctx, alert)` (`0x183B28040`).

---

## 8. Ne pas faire

- appeler `AudioManager.PlayAudio` avec un `AudioChannelType` non câblé
  (`KeyNotFoundException`) ;
- garder un `PlaybackContext` au lieu du `PlaybackContextHandle` (le contexte est
  poolé et réutilisé) ;
- modifier `SoundClip`/`SoundCollection` pendant la lecture sans passer par les
  setters prévus ;
- oublier `AudioOwner.Release`/`StopAll` (les sources restent occupées dans le
  pool, plafond 512) ;
- supposer que `NullContainerState` joue : il logge
  `"NullContainer played!"`.

---

## 9. Voir aussi

- [`06_recettes.md`](06_recettes.md)
- [`13_composants_et_evenements.md`](13_composants_et_evenements.md)
- [`services/README.md`](services/README.md)