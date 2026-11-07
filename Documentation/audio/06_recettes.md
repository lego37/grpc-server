# 06 — Recettes reproductibles

**Rôle** : commandes et procédures exactes. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier les types

```powershell
python -u _audio_types.py                    # 79 types
python -u _audio_extract.py > _audio_api.txt
python -u _audio_table.py                    # -> _audio_table.md
```

Conversion UTF-8 des preuves (console PowerShell = UTF-16) :

```powershell
python -u _audio_u8.py
```

---

## 2. Prouver la chaîne de lecture

```powershell
python -u il2cpp_disasm.py 0x183B3A090 0x183BAB180 > _dis_audio_core.txt
```

Attendu :

- `PlayAudio` appelle `CanPlaySoundEvent` (`0x183B38A20`) puis
  `TryGetPlaybackContext` (`0x183B3A7C0`) ;
- `AudioEventConfig.Play` résout `IAudioManager`, applique les `IAudioProperty`
  et compare `TransitionEndTime` à `dspTime` (log « There is a gap between audio »).

---

## 3. Prouver le dispatch des conteneurs

```powershell
python -u il2cpp_disasm.py 0x183B29A20 0x183B29C10 0x183B29D00 `
    0x183B2D080 0x183B2DCE0 0x183B2EEF0 0x183B2FA20 0x183B30530 `
    0x183B31F00 0x183B32500 > _dis_audio_states.txt
```

Attendu : `NullContainer played!`, `non loop container created a loop context`,
les appels `RandomUtil.Range` / `GetNextSoundClip` / `GetAvailableAudioSource` /
`FadeIn` / `ScheduleEndTime`.

---

## 4. Prouver le pool et la sélection

```powershell
python -u il2cpp_disasm.py 0x183CBD0C0 0x183BCEB0 0x183B9F5D0 `
    0x183B9DB30 0x183B9E050 0x183B392C0 > _dis_audio_play.txt
```

Attendu : `ResetState` + `RandomCollection.GetNextItem(RandomStyle)`,
`UnsafeGenericPool<ActiveAudioSource>`, `FadeIn`, `ScheduleEndTime`,
`AudioSourceManager.InternalUpdate` + `AudioManager.InternalUpdate` + message
« AUDIO CRASHED ».

---

## 5. Reproduire une lecture directe

```csharp
// 1. enregistrer le conteneur (une seule fois)
AudioContainerState state = audioManager.RegisterAudioContainer(container); // 0x183B37E10

// 2. owner
AudioOwner owner = audioManager.RegisterOwner(...);   // 0x183B36B90 / GetOwner 0x183B36DA0

// 3. jouer
PlaybackContextHandle h = audioManager.PlayAudio(
    owner, state,
    scheduledDspTime: 0,
    audioChannelType: AudioChannelType.UnitSFX,
    soundEventType:   SoundEventType.Attack,
    lostOwnerBehaviour: LostOwnerReleaseBehaviour.Fadeout);

// 4. arrêter / annuler
audioManager.CancelPlayback(h, stopNow: true);        // 0x183B32EE0
```

---

## 6. Reproduire une lecture par événement

```csharp
// config asset (AudioEventConfig)
AudioEventConfig config = eventConfigAsset.Config;

// déclenchement soumis aux requirements
config.Trigger(eventContext);            // 0x183BAB0D0 -> 0x183BB8410

// ou lecture immédiate
PlaybackContextHandle h = config.Play(eventContext);  // 0x183BAB180
```

`Play` applique `LostOwnerProperty` et les autres `IAudioProperty`, puis appelle
`IAudioManager.PlayAudio`.

---

## 7. Reproduire un mixeur

```csharp
var settings = new[] { new MixerSetting { MixerNameSetting = "MusicVol", Value = -6f } };
var evt = new QueuedMixerEvent(settings, audioMixer);   // +0x10 / +0x18
audioManager.PlayMixerEvent(evt);                        // 0x183B38E60
audioManager.ScheduleMixerEvent(evt, dspTime + 2.0);     // 0x183B38F50
```

`MixerContainerState.Play` (`0x183B2EEF0`) fait exactement cela depuis un
`MixerContainer` (`MixerSettings`, `MixerBehavior`, `MixerChangeTTL`).

---

## 8. Reproduire un announcer FTUE

```csharp
IntKey<AlertEventRequirementElement> key = ...;
AudioOwner owner = ...;
announcerManager.PlayFTUEAnnouncerAudio(key, owner);     // 0x183B28B70
```

`GetFTUEVOBasedOnEventIntKey` (`0x183B28CD0`) résout l'`AudioContainer` dans
`FTUEAnnouncer.FTUEEventToAnnouncerVoiceOver`.

---

## 9. Reproduire une musique

```csharp
musicManager.StartInGamePlaylist();      // 0x183CBA070
musicManager.LoadPlaylist(2);            // 0x183CBB4A0 (repli 0 si hors bornes)
musicManager.FadeCurrentPlaylist(true);  // 0x183CBB2B0 -> AudioOwner.Release 0x183CB48E0
```

---

## 10. Vérifications

```powershell
python -u _audit_roadmap_types.py --types-file _audio_types.txt   # 79, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py                                        # odd_fences 0
```

---

## 11. Voir aussi

- [`04_points_entree_et_extensions.md`](04_points_entree_et_extensions.md)
- [`08_verifications.md`](08_verifications.md)
- [`../vfx/13_recettes.md`](../vfx/13_recettes.md)