# 08 — Vérifications

**Rôle** : commandes et résultats attendus. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Identité du build

```powershell
Get-FileHash 'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\GameAssembly.dll' -Algorithm SHA256
```

Hash dans [`../LEDGER/03_preuves_et_versions.md`](../LEDGER/03_preuves_et_versions.md).

---

## 2. Types et API

```powershell
python -u _audio_types.py     # 79 types
python -u _audio_extract.py > _audio_api.txt
```

Attendu : `79 types` ; API contenant `AudioManager`, `AudioContainer`,
`SoundCollection`, `PlaybackContext`, `AnnouncerManager`, `MusicManager`,
`MixerContainer*`, les états et les interfaces.

---

## 3. `PlayAudio` = point unique

```powershell
python -u il2cpp_disasm.py 0x183B3A090 > _dis_audio_playaudio.txt
```

Attendu : `CanPlaySoundEvent` (`0x183B38A20`) puis
`TryGetPlaybackContext` (`0x183B3A7C0`).

---

## 4. `TryGetPlaybackContext` est poolé

```powershell
python -u il2cpp_disasm.py 0x183B3A7C0 > _dis_audio_ctx.txt
```

Attendu : `TypeInfo:UnsafeGenericPool<PlaybackContext>` (`0x186AECBB0`) +
`IdRegistry.CreateId()` (`0x183781690`).

---

## 5. `LateUpdate` est défensif

```powershell
python -u il2cpp_disasm.py 0x183B392C0 > _dis_audio_lateupdate.txt
```

Attendu : `AudioSourceManager.InternalUpdate` (`0x183B9FD70`),
`AudioManager.InternalUpdate` (`0x183B39350`), chaîne
`"********AUDIO CRASHED! AUDIO WILL NOT WORK UNTIL GAME CLIENT RESTART ..."`,
`Debug.LogException`, `set_enabled(false)` (`0x1850846B0`).

---

## 6. Pool de sources

```powershell
python -u il2cpp_disasm.py 0x183B9F5D0 > _dis_audio_pool.txt
```

Attendu : `TypeInfo:UnsafeGenericPool<ActiveAudioSource>` (`0x186B028D0`) +
`TypeInfo:Id` (`0x186B35418`).

---

## 7. Dispatch des conteneurs

```powershell
python -u il2cpp_disasm.py 0x183B2DCE0 0x183B2EEF0 0x183B2FA20 0x183B30530 0x183B31F00 0x183B32500 > _dis_audio_dispatch.txt
```

Attendu : `"non loop container created a loop context"`,
`AudioManager.PlayMixerEvent` (`0x183B38E60`), `"NullContainer played!"`,
`SoundCollectionState.GetNextSoundClip` (`0x183CBD0C0`),
`ActiveAudioSource.FadeIn` (`0x183B9DB30`),
`ActiveAudioSource.ScheduleEndTime` (`0x183B9E050`).

---

## 8. Sélection de clip

```powershell
python -u il2cpp_disasm.py 0x183CBD0C0 > _dis_audio_next.txt
```

Attendu : `SoundCollectionState.ResetState()` (`0x183CBC710`) puis
`RandomCollection.GetNextItem(RandomStyle)` (`0x183780BF0`).

---

## 9. Announcer et musique

```powershell
python -u il2cpp_disasm.py 0x183B28040 0x183B28B70 0x183CB9A00 0x183CBB4A0 > _dis_audio_ann_music.txt
```

Attendu : `GenericPool<AlertContext>` + `AddUnitAlert` (`0x183B248B0`) +
`Camera.main.IsViewableFrom` (`0x183BFD960`) ;
`MusicManager` abonne `FrameUpdatedEvent` (`0x183E5F7B0`) ;
`LoadPlaylist` logge « Index ... is outside of range for playlist count = ... ».

---

## 10. Couverture du lot

```powershell
python -u _audit_roadmap_types.py --types-file _audio_types.txt
```

Attendu : `TOTAL 79 types, 0 absents de la documentation`.

---

## 11. Cohérence documentaire

```powershell
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'   # broken 0
python -u _check_fences.py                                                        # odd_fences 0
```

---

## 12. Tableau récapitulatif

| Vérification | Attendu |
|---|---|
| types du lot | 79, 0 absent |
| `PlayAudio` | `CanPlaySoundEvent` puis `TryGetPlaybackContext` |
| contexte | poolé (`UnsafeGenericPool<PlaybackContext>`) |
| `LateUpdate` | défensif (`set_enabled(false)`) |
| pool | `MaxAudioObjectCount = 512` |
| dispatch | 6 états de conteneur + `NullContainer` |
| sélection | `ResetState` + `GetNextItem(RandomStyle)` |

---

## 13. Voir aussi

- [`00_sources_et_preuves.md`](00_sources_et_preuves.md)
- [`06_recettes.md`](06_recettes.md)