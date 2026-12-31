# 03 — Dépendances

**Rôle** : qui dépend de quoi dans le domaine audio.

---

## 1. Sens des dépendances

```text
UnityEngine (AudioClip, AudioSource, AudioMixer, AudioMixerGroup,
             AudioListener, AudioRolloffMode, AudioSpeakerMode)
      ▲
Unity Addressables / Localization (AssetReference, LocalizedAsset,
             TableReference, LocalizedString)
      ▲
RGame.Collections (SparseSet, SparseDataSet, FixedCapacityArray,
             RandomCollection, RandomStyle, PriorityQueue, IdRegistry,
             UnsafeGenericPool, GenericPool)
      ▲
RGame (Uncapped.) — audio
      ▲
Services : IGameDependenciesProvider, Simulation, SignalRouter,
             GameServerIntegration, ClientGlobalConfigDefinition,
             Cosmetics, ServiceManager, IDeckSelector, StaticTables
      ▲
Pipeline d'événements (VFX) : AudioEventConfig.Trigger/Play
```

---

## 2. Dépendances par groupe

| Groupe | Dépend de | Utilisé par |
|---|---|---|
| `AudioManager` | `AudioSourceManager`, configuration de canal, `AudioMixer`, signaux, `Simulation`, `IGameDependenciesProvider` | tout le jeu (via `IAudioManager` et les événements) |
| `AudioSourceManager` | `AudioSourcePool`, `SparseDataSet<ActiveAudioSource>`, `IdRegistry` | `AudioManager`, `AudioContainerState` |
| `ActiveAudioSource` | `PoolObject<AudioSource>`, `AudioSourceState`, `IntKey<TransformLabel>` | `AudioSourceManager`, `AudioContainerState` |
| `AudioContainer` (+ sous-classes) | `ScriptableObject`, `LocalizedSoundCollectionAccess` | assets, `AudioEventConfig`, `MusicManager` |
| `AudioContainerState` (+ états) | `AudioManager`, `AudioSourceManager`, `SoundCollectionState`, `RandomCollection` | `AudioManager._audioContainerStates` |
| `SoundCollection` / `SoundCollectionState` | `SoundClip`, `SoundCollectionSettings`, `RandomCollection`, `ClientGlobalConfigDefinition` | conteneurs, announcer |
| `AudioChannelState` | `IAudioConfigurationBase`, `AudioManager` | `AudioManager._audioChannels` |
| configurations de canal | `AudioManager`, `AudioSourceManager`, `ClientGlobalConfigDefinition` | `AudioManager.Init` |
| `AnnouncerManager` | `IAudioManager`, `Simulation`, `SignalRouter`, `Cosmetics`, `ServiceManager`, `AlertManager`, `MenuUIAudioManager` | alertes, FTUE, menus |
| `MusicManager` | `BaseListener`, `AudioManager`, `AudioSourceManager`, `Simulation`, `IDeckSelector`, `IngameMusicTrackTable` | musique de jeu |
| `MenuUIAudioManager` | `BaseListener`, `AnnouncerManager`, `MenuUIState` | sons de menu |
| `AudioEventConfig` | `LoopEventData<AudioEventConfig>`, `IAudioProperty`, `IEventOwner`, `IGameDependenciesProvider` | pipeline d'événements |
| `LocalizedSoundCollection*` | `LocalizedAsset<SoundCollection>`, `AudioLocTable`, Addressables | conteneurs localisés |
| `AudioListenerController` | `AudioListenerControllable`, `AudioListenerControlContext` | caméra/listener |

---

## 3. Points de couplage

| Couplage | Détail | Fiche |
|---|---|---|
| audio ↔ événements | `AudioEventConfig` (`LoopEventData`) | [`13`](13_composants_et_evenements.md), [`../vfx/03`](../vfx/03_evenements_et_eventowner.md) |
| audio ↔ simulation | `SoundEventType`, `AnnouncerManager` (frame), `MusicManager.Simulation_FrameUpdated` | [`12`](12_announcer_et_musique.md) |
| audio ↔ unités | `AudioOwner` (`ITransformProvider`), `AudioCollision`, `AudioOnSpawn` | [`13`](13_composants_et_evenements.md) |
| audio ↔ animation/Timeline | `AudioContainerPlayable` (LOT-06) | [`../animation/12`](../animation/12_composants_et_audio.md) |
| audio ↔ UI | `MenuUIAudioManager`, `UIAudioTemplate` (LOT-12) | [`10`](10_chargement_et_assets.md) |
| audio ↔ localisation | `LocalizedSoundCollection`, `AudioLocTable` | [`10`](10_chargement_et_assets.md) |
| audio ↔ collections | `SparseDataSet`, `RandomCollection`, `PriorityQueue` | [`../collections/`](../collections/README.md) |
| audio ↔ signaux | `SignalRouter`, `SignalStream` | [`../signals/`](../signals/README.md) |

---

## 4. Couplage mixage

`MixerContainerState.Play` (`0x183B2EEF0`) crée un `QueuedMixerEvent`
(`MixerSetting[]` + `AudioMixer`) et appelle `AudioManager.PlayMixerEvent`
(`0x183B38E60`), qui pousse sur `_mixerEventQueue` puis programme dans
`_futureMixerEventList` (`SortedList<Double, List<QueuedMixerEvent>>`).
Voir [`11_mixage_et_canaux.md`](11_mixage_et_canaux.md).

---

## 5. Ce que LOT-07 ne duplique pas

| Domaine | Où |
|---|---|
| `AudioContainerPlayable` (Timeline) | [`../animation/12`](../animation/12_composants_et_audio.md) |
| `SoundClip` (`Audition`, `PreloadClip`) | [`../animation/services/07`](../animation/services/07_audio_et_oneoff.md) (repris ici pour le modèle) |
| audio UI (`UIAudioTemplate`, `UIAudioEventConfig`) | LOT-12 |
| `LargeGroupAudioSystem` (système) | [`../systems/`](../systems/README.md) |
| pipeline d'événements | [`../vfx/03`](../vfx/03_evenements_et_eventowner.md) |
| `RandomCollection` (sélection pondérée) | [`../collections/`](../collections/README.md) |

---

## 6. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`services/README.md`](services/README.md)
