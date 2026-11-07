# Audio (`Uncapped` audio)

**But** : documenter **toute la pile audio** du client retail `37822` : les
**79 types** `Uncapped` (containers, collections, playback, canaux, mixage,
announcer, musique, localisation) et le flux de lecture — de façon à **écrire du
code** qui joue un son, gère un canal, limite les voix ou synchronise une
musique.

**Périmètre** :

- `DiffableCs/RGame/Uncapped/` : `Audio*.cs`, `Sound*.cs`, `Announcer*.cs`,
  `Mixer*.cs`, `MusicManager.cs`, `Localized*`, `Loop/Parallel/Random/Sequence
  Container*`, `PlaybackContext*`, `AudioSource*`, `AudioListener*` ;
- hors périmètre : les **UI audio** (`UIAudio*`, `UIButtonAudio*`, ...) → LOT-12 ;
  les **AudioContainerPlayable** Timeline → LOT-06 ; `LargeGroupAudioSystem`
  (système) → LOT-01.

**Ce que cette documentation n'est pas** :

- ce n'est pas une fiche animation : les `AudioContainerPlayable` de Timeline
  sont dans [`../animation/12_composants_et_audio.md`](../animation/12_composants_et_audio.md) ;
- ce n'est pas une fiche UI : les composants audio UI sont dans
  [`../ui_menus/`](../ui_menus/README.md) ;
- ce n'est pas une fiche systèmes : `LargeGroupAudioSystem` est dans
  [`../systems/`](../systems/README.md).

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json` ou des dumps managés. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. `AudioContainer` (asset abstrait) définit **toutes** les règles communes
   (chance, pitch, volume, fade, délai, cooldown, offset) ; ses sous-classes
   `LoopContainer`, `ParallelContainer`, `RandomContainer`, `SequenceContainer`,
   `MixerContainer` produisent chacune un `AudioContainerState`.
2. `SoundCollection` est la **banque de clips** (`SoundClip[]`) avec ses
   réglages 3D (mixer group, volume, pitch, spatial blend, reverb, spread,
   rolloff) ; `SoundCollectionState` en est l'état runtime.
3. `AudioManager.PlayAudio(...)` (`0x183B3A090`) est le **point unique** de
   lecture : vérifie `CanPlaySoundEvent`, crée un `PlaybackContext`, réserve un
   `AudioSource` et renvoie un `PlaybackContextHandle`.
4. `AudioManager.LateUpdate` (`0x183B392C0`) met à jour le pool et les canaux ;
   en cas d'exception, il logge
   `"********AUDIO CRASHED! AUDIO WILL NOT WORK UNTIL GAME CLIENT RESTART *************"`
   et **désactive** le composant.
5. `AudioSourceManager` plafonne à **512** `AudioSource` et les gère dans un
   `SparseDataSet<ActiveAudioSource>`.

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_cartographie_stack.md](01_cartographie_stack.md) | 79 types, enums | **complet** |
| [02_flux_execution.md](02_flux_execution.md) | init → PlayAudio → pool → canaux | **complet** |
| [03_dependances.md](03_dependances.md) | qui dépend de quoi | **complet** |
| [04_points_entree_et_extensions.md](04_points_entree_et_extensions.md) | où intervenir | **complet** |
| [05_contraintes.md](05_contraintes.md) | Unity Audio, mixer, thread | **complet** |
| [06_recettes.md](06_recettes.md) | recettes reproductibles | **complet** |
| [07_pieges_et_limites.md](07_pieges_et_limites.md) | pièges vérifiés, limites | **complet** |
| [08_verifications.md](08_verifications.md) | commandes et résultats | **complet** |
| [09_modele_de_donnees.md](09_modele_de_donnees.md) | containers, collections, playback | **complet** |
| [10_chargement_et_assets.md](10_chargement_et_assets.md) | Addressables, localisation audio | **complet** |
| [11_mixage_et_canaux.md](11_mixage_et_canaux.md) | mixer, canaux, limites | **complet** |
| [12_announcer_et_musique.md](12_announcer_et_musique.md) | announcer, playlists musique | **complet** |
| [13_composants_et_evenements.md](13_composants_et_evenements.md) | AudioEventConfig, spawn, listener | **complet** |
| [services/README.md](services/README.md) | index des 10 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 6 fiches de fonctions | **complet** |

---

## 2. Résumé en une page

```text
Assets (ScriptableObject)
  AudioContainer (abstrait)
    ├─ SoundCollection        SoundClip[] + réglages 3D
    ├─ LoopContainer          boucle (LoopCount/LoopDelay)
    ├─ ParallelContainer      plusieurs collections/children en parallèle
    ├─ RandomContainer        RandomClip[] pondérés
    ├─ SequenceContainer      SequenceClip[] séquentiels
    └─ MixerContainer         AudioMixer + MixerSetting[]
  LocalizedSoundCollectionAccess  résout un SoundCollection localisé
  IngameMusicTrackTable / LargeGroupAudioTable / SoundEventLimiterTable

Runtime
  AudioManager (MonoBehaviour, IAudioManager)
    _audioContainerStates, _soundState, _activePlayback,
    _futureSoundEventList (PriorityQueue<PlaybackContextHandle,double>)
    PlayAudio(owner, state, dsp, channel, event, lost, pos, attachTo)
      -> CanPlaySoundEvent (canal)
      -> TryGetPlaybackContext
      -> PlaybackContext (id, owner, state, channel, event, position, parent, childs)
      -> AudioSourceManager.GetAvailableAudioSource
           -> AudioSourcePool (Pool<AudioSource>), max 512
           -> ActiveAudioSource (fade in/out, scheduled end)
    LateUpdate -> InternalUpdate (sources + canaux + mixers)
  AudioChannelState (par AudioChannelType) : CanPlaySound, LimitModeHandling
  AnnouncerManager : FTUE / InGame / Menu announcers
  MusicManager : playlists (lobby, in-game, FTUE, edit deck, sudden death)
```

**Chaîne `PlayAudio`** : `AudioEventConfig.Play` → `IAudioManager.PlayAudio`
→ `PlaybackContext` → `AudioSourceManager.GetAvailableAudioSource` →
`ActiveAudioSource.FadeIn`/`ScheduleEndTime`.

---

## 3. Ordre de lecture conseillé

| Objectif | Chemin |
|---|---|
| Comprendre les données | `09_modele_de_donnees.md` |
| Comprendre la lecture | `02_flux_execution.md` → `services/03_playback.md` |
| Comprendre le mixage | `11_mixage_et_canaux.md` |
| Comprendre l'announcer/musique | `12_announcer_et_musique.md` |
| Ajouter un son | `06_recettes.md` → `04_points_entree_et_extensions.md` |
| Diagnostiquer un son absent | `07_pieges_et_limites.md` |

---

## 4. Avancement

| Livrable | État |
|---|---|
| Index + 14 fiches transverses | **complet** |
| 10 fiches de service (79 types) | **complet** |
| 6 fiches de fonctions | **complet** |
| Audit de couverture (79 types, 0 absent) | **complet** |

Toute fiche dont l'état n'est pas « complet » est un **bug de documentation** :
voir [`../LEDGER/09_roadmap_documentation.md`](../LEDGER/09_roadmap_documentation.md)
(lot LOT-07).

---

## 5. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé** : lu dans un désassemblage, `il2cpp.json` ou un dump managé.
- **observé** : constaté au runtime.
- **inféré** : déduit sans observation ; à ce jour **aucune affirmation de ce
  dossier n'est « inférée »**.
- **reconstruction** : proposition, pas le retail.
- Les offsets (`+0x10`) sont ceux du dump managé (`Field offset`).