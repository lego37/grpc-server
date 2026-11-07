# 05 — Contraintes

**Rôle** : ce que la pile audio impose (moteur, pool, canaux, localisation).

---

## 1. Contraintes Unity

| Contrainte | Détail |
|---|---|
| `AudioSource` | poolé ; `AudioSourcePool : Pool<AudioSource>` crée/détruit les objets |
| `AudioMixer` | `AudioManager.MasterMixer` (`+0x88`), paramètres exposés |
| `AudioMixerGroup` | `SoundCollection.AudioMixerGroup` (`+0x48`) + `AudioMixerGroupSync` |
| `AudioListener` | `AudioListenerController` prend le contrôle via `AudioListenerControllable` |
| `AudioSpeakerMode` | lu au démarrage (`InitializeAudioConfiguration` `0x183B367A0`) |
| `AudioRolloffMode` | `SoundCollection.VolumeRolloffMode` (`+0xC4`) |
| `dspTime` | base de tous les timings (`AudioSource.get_dspTime` `0x185015950`) |
| `AudioClip.length` / `GetPitch` | `0x185015F50` / `0x185017490` |

---

## 2. Contraintes de pool

| Contrainte | Détail |
|---|---|
| plafond | `AudioSourceManager.MaxAudioObjectCount = 512` (`const int`) |
| réservation | `GetAvailableAudioSource(attachTo, canUseReserve)` (`0x183B9F5D0`) |
| réserve | `canUseReserve` autorise le dépassement de la réserve |
| recyclage | `AudioSourcePool.OnTakeFromPool` / `OnReleasedToPool` / `OnDestroyPoolObject` |
| ids | `IdRegistry` pour `ActiveAudioSource` et `PlaybackContext` |
| fin de vie | `ActiveAudioSource.IsFinished()` + `_tempFinishedAudio` (`SparseSet`) |

Si le pool est saturé, `GetAvailableAudioSource` renvoie `null`/réutilise une
source ; les voix non prioritaires sont coupées par les canaux
(`LimitMode`).

---

## 3. Contraintes de canal

| Contrainte | Détail |
|---|---|
| câblage | chaque `AudioChannelType` doit avoir une `IAudioConfigurationBase` dans `AudioManager._audioChannels` |
| inconnu | `KeyNotFoundException` |
| limite | `SoundCollection.LimitMode` + `LimitThreshold` + `MaxSoundLimit` |
| priorité | `SoundCollection.Priority` (`+0x78`) + `PrioritySync` |
| boucle | `IAudioConfigurationBase.LimitLoop()` |
| update | `AudioChannelState.ProcessUpdate` (`0x183B29A20`) parcourt `ActivePlayback` |

`LimitMode` : `Prevent=0`, `StompFurthest=1`, `StompOldest=3` (pas de valeur 2).

---

## 4. Contraintes de localisation

| Contrainte | Détail |
|---|---|
| table | `AudioLocTable` (`Unset`, `BotVO`, `FTUEVO`, `AdminVO`) |
| préfixe | `AudioLocalizationHelpers.SoundCollectionTablePrefix = "LSC_"` |
| préfixe script | `ScriptTextTablePrefix = "Script_"` |
| défaut | `UnsetTableName = "<unset>"` |
| chargement | `LocalizedSoundCollectionAccess.Preload` (Addressables) → `SoundCollection` |
| storage | `LocalizedAudioStorage` (`LocalizedAudioClip` + `AudioClip` interne) |

`AudioLocalizationHelpers.GenerateLocTableName(table)` produit le nom de table à
partir de l'énumération ; voir [`10_chargement_et_assets.md`](10_chargement_et_assets.md).

---

## 5. Contraintes de mixage

| Contrainte | Détail |
|---|---|
| événement différé | `QueuedMixerEvent` poussé dans `_mixerEventQueue` |
| planification | `_futureMixerEventList` (`SortedList<Double, List<QueuedMixerEvent>>`) |
| durée | `MixerBehavior` : `TTLOnly`, `AddTTLToPlaybackLength`, `PlaybackLengthOnly` |
| re-planification | `AudioManager.RescheduleMixerEvent` (`0x183B390C0`) |
| application | `AudioManager.PlayMixerEvent` (`0x183B38E60`) écrit `MixerSetting.Value` |

---

## 6. Contraintes de thread et de cycle de vie

- `AudioManager.LateUpdate` (`0x183B392C0`) tourne sur le **thread principal** ;
  toute exception désactive définitivement l'audio (`set_enabled(false)`).
- Les `AudioContainerState` sont **mis en cache** par `AudioManager` : ne pas
  recréer un état par lecture.
- Les `PlaybackContext` et `ActiveAudioSource` viennent de **pools** : ne pas les
  conserver après la fin de lecture.
- `AudioEventConfig` est un `LoopEventData` : il peut **boucler** ; ne pas
  supposer une lecture unique.

---

## 7. Limites connues

- Les **corps** de `RGame.dll` exportés sont vides : le comportement vient du
  désassemblage de `GameAssembly.dll`.
- `AudioContainerPlayable` (Timeline) appartient à LOT-06.
- Les types **UI audio** (`UIAudioTemplate`, `UIAudioEventConfig`, tables
  `UI*Audio*`) appartiennent à LOT-12.
- `LargeGroupAudioSystem` (système) appartient à LOT-01.

---

## 8. Voir aussi

- [`07_pieges_et_limites.md`](07_pieges_et_limites.md)
- [`11_mixage_et_canaux.md`](11_mixage_et_canaux.md)
- [`10_chargement_et_assets.md`](10_chargement_et_assets.md)