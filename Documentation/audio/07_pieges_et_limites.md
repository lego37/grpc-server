# 07 — Pièges et limites

**Rôle** : erreurs vérifiées et limites explicites.

---

## 1. Pièges de comportement

| Piège | Réalité prouvée | Parade |
|---|---|---|
| `AudioEventConfig.Trigger` joue le son | il passe par `TriggerUpdatableAndMonitorRequirement` (`0x183BB8410`) | utiliser `Play` (`0x183BAB180`) |
| tout `AudioContainer` joue | `NullContainerState` logge `"NullContainer played!"` (`0x183B2FA20`) | vérifier le type |
| un conteneur non-loop peut créer une boucle | `LoopContainerState.Play` logge `"non loop container created a loop context"` (`0x183B2DCE0`) | utiliser le bon conteneur |
| `AudioManager` continue après une exception | `LateUpdate` logge « AUDIO CRASHED » et fait `set_enabled(false)` (`0x183B392C0`) | corriger l'exception, redémarrer le client |
| un canal inconnu est ignoré | `GetAudioChannel`/`PlayAudio` lèvent `KeyNotFoundException` | câbler `IAudioConfigurationBase` |
| `PlaybackContext` est persistant | il vient de `UnsafeGenericPool<PlaybackContext>` (`0x183B3A7C0`) | garder le `PlaybackContextHandle` |
| `MixerBehavior` = priorité de mixage | c'est une **durée** (`TTLOnly`/`AddTTLToPlaybackLength`/`PlaybackLengthOnly`) | lire §5 de `11` |

---

## 2. Pièges de pool

| Piège | Détail |
|---|---|
| plafond invisible | `MaxAudioObjectCount = 512` |
| fuite de voix | `AudioOwner.Release`/`StopAll`/`CancelPlayback` non appelés |
| réutilisation | `ActiveAudioSource.Clean()` remet l'état à `Setup` |
| id recyclé | les `Id` viennent de `IdRegistry` ; un handle périmé est invalide |
| son « coupé » | limite de canal (`LimitMode`) ou `MaxSoundLimit` atteint |

---

## 3. Pièges de données

| Piège | Détail |
|---|---|
| `SoundCollection.ChanceToPlay` | probabilité (0–100) ; un clip peut ne jamais jouer |
| `SoundClip.PlaybackChance` | `string` (expression d'éditeur), pas un float |
| `RandomStyle` par défaut | `GetNextSoundClip(RandomStyle randomStyle = 5)` = `None` |
| `DontRepeatLastNClips` | `0` = pas de contrainte |
| `SoundCollection.LimitMode` | pas de valeur 2 (`StompOldest = 3`) |
| `AudioContainer.PlaybackOffset` | `Vector2` en millisecondes, relatif à `dspTime` |

---

## 4. Pièges de localisation

| Piège | Détail |
|---|---|
| table non résolue | `AudioLocTable.Unset` → nom `<unset>` |
| préfixe | `LSC_` / `Script_` (constantes de `AudioLocalizationHelpers`) |
| chargement asynchrone | `LocalizedSoundCollectionAccess.Preload` → callback ; pas de clip avant |
| storage | `LocalizedAudioStorage.TryGetAudioClipOrLoadSync` peut charger en synchrone |

---

## 5. Limites explicites

| Limite | Détail | Renvoi |
|---|---|---|
| `AudioContainerPlayable` (Timeline) | LOT-06 | [`../animation/12`](../animation/12_composants_et_audio.md) |
| audio UI (`UIAudioTemplate`, `UIAudioEventConfig`) | LOT-12 | — |
| `LargeGroupAudioSystem` | LOT-01 | [`../systems/`](../systems/README.md) |
| pipeline d'événements | VFX | [`../vfx/03`](../vfx/03_evenements_et_eventowner.md) |
| corps `RGame.dll` | stubs | désassembler `GameAssembly.dll` |
| `SoundClip` détaillé | LOT-06 | [`../animation/services/07`](../animation/services/07_audio_et_oneoff.md) |

---

## 6. Fausses pistes

| Affirmation | Correction |
|---|---|
| « `AudioManager` joue directement les clips » | il crée des `PlaybackContext` et délègue aux `AudioContainerState` |
| « `SoundCollection` est l'état runtime » | l'état est `SoundCollectionState` |
| « `AudioChannelState` décide du volume » | c'est la configuration (`IAudioConfigurationBase`) qui limite |
| « `MusicManager` joue un `AudioClip` » | il joue des `AudioContainer`/`LoopContainer` via un `AudioOwner` |
| « `ActiveAudioSource` est un `AudioSource` » | c'est un wrapper (`PoolObject<AudioSource>`) |
| « le mixeur est un canal » | c'est un conteneur (`MixerContainer`) + `QueuedMixerEvent` |

---

## 7. Voir aussi

- [`05_contraintes.md`](05_contraintes.md)
- [`11_mixage_et_canaux.md`](11_mixage_et_canaux.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)