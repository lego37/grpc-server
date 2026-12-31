# 01 — Cartographie de la stack

**Rôle** : inventaire des **79 types** audio et de leurs dépendances Unity/jeu.

---

## 1. Enums

### 1.1 `AudioChannelType` (`AudioChannelType.cs`)

| Valeur | Nom | Canal |
|---:|---|---|
| 0 | `None` | pas de canal |
| 1 | `Audition` | écoute dans l'éditeur |
| 2 | `UnitDialog` | voix d'unité |
| 3 | `DEPRECATED_BIRTH` | obsolète |
| 4 | `AlertDialog` | alertes vocales |
| 5 | `AlertSFX` | effets d'alerte |
| 6 | `UnitSFX` | effets d'unité |
| 7 | `HQ` | quartier général / interface |
| 8 | `Ambient` | ambiance |
| 9 | `Music` | musique |
| 10 | `FTUE` | tutoriel |
| 11 | `UI` | interface |

### 1.2 `SoundEventType` (`SoundEventType.cs`)

| Valeur | Nom | Valeur | Nom |
|---:|---|---:|---|
| 0 | `None` | 11 | `OnDeath` |
| 1 | `Audition` | 12 | `SelectSoundFX` |
| 2 | `SelectDialog` | 13 | `Activate` |
| 3 | `MoveDialog` | 14 | `Deactivate` |
| 4 | `AttackDialog` | 15 | `Ambient` |
| 5 | `PatrolDialog` | 16 | `Music` |
| 6 | `BirthDialog` | 17 | `Mixer` |
| 7 | `UnderAttackPing` | 18 | `Alert` |
| 8 | `AllyPing` | 19 | `MenuTransition` |
| 9 | `Attack` | 20 | `FootStep` |
| 10 | `OnBirth` | 21 | `MAX` |

### 1.3 `AudioSourceState` (`AudioSourceState.cs`)

`Setup=0`, `Scheduled=1`, `FadeIn=2`, `Playing=3`, `FadeOut=4`, `Stopped=5`.

### 1.4 `AudioLocTable` (`AudioLocTable.cs`)

`Unset=0`, `BotVO=1`, `FTUEVO=2`, `AdminVO=3`.

### 1.5 `MixerBehavior` (`MixerBehavior.cs`)

| Valeur | Nom | Sens |
|---:|---|---|
| 0 | `TTLOnly` | le mixer ne dure que `MixerChangeTTL` |
| 1 | `AddTTLToPlaybackLength` | durée = lecture + TTL |
| 2 | `PlaybackLengthOnly` | durée = lecture seule |

### 1.6 `LostOwnerReleaseBehaviour` (`LostOwnerReleaseBehaviour.cs`)

`DoNothing=0`, `Fadeout=1`, `Stop=2`.

### 1.7 `LimitMode` (`LimitMode.cs`)

`Prevent=0`, `StompFurthest=1`, `StompOldest=3`.

> `RandomStyle` (`RGame.Collections`) : `RandomWeighted=0`, `RandomWeightedNoRepeat=1`,
> `RandomNoRepeat=2`, `Shuffle=3`, `Sequential=4`, `None=5` (défaut `= 5` dans
> `GetNextSoundClip`).

---

## 2. Pile technique

```text
UnityEngine (AudioClip, AudioSource, AudioMixer, AudioMixerGroup,
             AudioListener, AudioRolloffMode, AudioSpeakerMode, Sound)
   ▲
Addressables / Localization (AssetReference, LocalizedAsset, LocalizedString,
             TableReference, TableEntryReference)
   ▲
RGame.Collections (SparseSet, SparseDataSet, FixedCapacityArray, RandomCollection,
             RandomStyle, PriorityQueue, IdRegistry, UnsafeGenericPool, GenericPool)
   ▲
RGame (Uncapped.) — données : AudioContainer, SoundCollection, PlaybackContext, états
   ▲
Services de jeu : IGameDependenciesProvider, Simulation, SignalRouter,
             GameServerIntegration, ClientGlobalConfigDefinition, CosmeticSlot
```

Preuves : `AudioManager.Init` (`0x183B343B0`) résout `SparseDataSet<uint>`,
`SparseSet`, `AlertAudioConfiguration`, `DialogAudioConfiguration`,
`EnvironmentSFXAudioConfiguration`, `UnitSFXConfiguration`, `AudioChannelState` ;
`MusicManager.Init` (`0x183CB9A00`) résout `AudioOwner`, `SignalsService`,
`StaticTables`.

---

## 3. Les 79 types

| Type | Genre | Famille | Champs (offset) |
|---|---|---|---|
| `ActiveAudioSource` | class | Playback / sources | AudioSource:PoolObject<AudioSource>@0x10 ; FadeGoalVolume:float@0x20 ; FadeFromVolume:float@0x24 ; FadeOutVolume:float@0x28 ; State:AudioSourceState@0x2C ; FadeInTime:double@0x30 ; FadeInStartTime:double@0x38 ; FadeOutTime:double@0x40 ; FadeOutStartTime:double@0x48 ; SoundEventType:SoundEventType@0x50 ; LostOwnerBehaviour:LostOwnerReleaseBehaviour@0x54 ; TriggerName:string@0x58 ; Pitch:float@0x60 ; AttachTo:IntKey<TransformLabel>@0x64 ; PlaybackOffset:float@0x68 ; _id:Id@0x6C |
| `ActiveSoundEventSorter` | class | Playback / sources | — |
| `AlertAudioConfiguration` | class | Config / integration | _soundEventLimit:int@0x10 ; _channelType:AudioChannelType@0x14 ; _audioManager:AudioManager@0x18 ; _audioChannelState:AudioChannelState@0x20 ; _priorityACS:AudioChannelState@0x28 ; _audioSourceManager:AudioSourceManager@0x30 |
| `AlertEventAnnouncerAudioPair` | struct | Announcer | AlertEvent:IntKey<AlertEvent>@0x0 ; AnnouncerAlertAudioContainer:AudioContainer@0x8 |
| `Announcer` | class | Announcer | — |
| `AnnouncerManager` | class | Announcer | onComplete:Action<Announcer>@0x10 ; ftueEvent:IntKey<AlertEventRequirementElement>@0x10 ; _audioManager:IAudioManager@0x20 ; _simulation:Simulation@0x28 ; _dependencies:IGameDependenciesProvider@0x30 ; _signalRouter:SignalRouter@0x38 ; _cosmetics:Cosmetics@0x40 ; _serviceManager:ServiceManager@0x48 ; <AlertManager>k__BackingField:AlertManager@0x50 ; <MenuUIAudioManager>k__BackingField:MenuUIAudioManager@0x58 ; <SelectedGameAnnouncer>k__BackingField:InGameAnnouncer@0x60 ; <SelectedMenuUIAnnouncer>k__BackingField:MenuUIAnnouncer@0x68 ; <AnnouncerUIStreamIdNames>k__BackingField:IEnumerable<UI>@0x70 ; InGameAnnouncerCosmeticSlot:IntKey<CosmeticSlot>@0x78 ; MenuAnnouncerCosmeticSlot:IntKey<CosmeticSlot>@0x7C ; _registeredAlertEvent:Dictionary<IntKey`1<AlertEventRequirementElement>, List`1<AlertEvent>>@0x80 ; _previousScreenSignalStream:SignalStream@0x88 |
| `AudioChannelHelpers` | class | Divers | — |
| `AudioChannelState` | class | Divers | ActivePlayback:List<PlaybackContextHandle>@0x10 ; _audioConfiguration:IAudioConfigurationBase@0x18 ; _audioManager:AudioManager@0x20 |
| `AudioChannelType` | enum | Enum | — |
| `AudioCollision` | class | Composant / asset | _collisionSound:AudioContainer@0x20 ; _impact:float@0x28 ; _impactThreshold:float@0x2C ; _audioManager:IAudioManager@0x30 |
| `AudioContainer` | class | Conteneur / collection | ChanceToPlay:float@0x18 ; Pitch:Vector2@0x1C ; Volume:Vector2@0x24 ; OverrideFadeIn:bool@0x2C ; FadeInTimeMilliseconds:float@0x30 ; InitialPlayDelay:Vector2@0x34 ; PlayCooldown:Vector2@0x3C ; PlaybackOffset:Vector2@0x44 ; ResumeFromPreviousPlay:bool@0x4C ; EnableLoopPlaybackOffset:bool@0x4D ; IsDirty:bool@0x4E |
| `AudioContainerSourceComponent` | class | Conteneur / collection | AudioContainer:AudioContainer@0x20 |
| `AudioContainerState` | class | Conteneur / collection | _audioManager:AudioManager@0x10 ; _audioSourceManager:AudioSourceManager@0x18 ; _definition:AudioContainer@0x20 ; _playCooldown:double@0x28 ; _lastPlayedPlaybackOffset:float@0x30 ; _preloadsRemaining:int@0x34 |
| `AudioContainerTrack` | class | Conteneur / collection | — |
| `AudioEventConfig` | class | Config / integration | <>9:<>c__12<T>@0x0 ; <>9__12_0:Func<IAudioProperty, Boolean>@0x0 ; AttachTo:IntKey<TransformLabel>@0x18 ; AudioContainer:AudioContainer@0x20 ; AudioChannelType:AudioChannelType@0x28 ; SoundEventType:SoundEventType@0x2C ; Properties:IAudioProperty[]@0x30 |
| `AudioListenerControlContext` | class | Listener | Parent:Transform@0x10 ; LocalPosition:Vector3@0x18 ; LocalRotation:Quaternion@0x24 |
| `AudioListenerControllable` | class | Listener | — |
| `AudioListenerController` | class | Listener | ListenerControlPrioirty:int@0x20 ; _listener:AudioListenerControllable@0x28 ; _listenerContext:AudioListenerControlContext@0x30 |
| `AudioLocTable` | enum | Enum | — |
| `AudioLocalizationHelpers` | class | Localisation | — |
| `AudioLoopHandle` | class | Playback / sources | Config:AudioEventConfig@0x10 ; _playback:PlaybackContextHandle@0x18 |
| `AudioManager` | class | Manager | audioMixer:AudioMixer@0x0 ; HasDefaultValue:bool@0x0 ; <DefaultMasterVolume>k__BackingField:float@0x4 ; <DefaultMusicVolume>k__BackingField:float@0x8 ; <DefaultSFXVolume>k__BackingField:float@0xC ; <DefaultEnvironmentVolume>k__BackingField:float@0x10 ; <DefaultDialogVolume>k__BackingField:float@0x14 ; <DefaultAnnouncerVolume>k__BackingField:float@0x18 ; <DefaultUnitVolume>k__BackingField:float@0x1C ; <DefaultUnitMovementVolume>k__BackingField:float@0x20 ; _uiAudioTemplate:UIAudioTemplate@0x20 ; _clientGlobalConfig:ClientGlobalConfigDefinition@0x28 ; _audioContainerStates:Dictionary<AudioContainer, AudioContainerState>@0x30 ; _soundState:Dictionary<SoundCollection, SoundCollectionState>@0x38 ; _playerbackContextRegistry:IdRegistry@0x40 ; _registeredAudioOwner:Dictionary<Int32, AudioOwner>@0x48 ; _activePlayback:Dictionary<PlaybackContextHandle, PlaybackContext>@0x50 ; _updatingContext:List<LoopUpdateContext>@0x58 ; _futureSoundEventList:PriorityQueue<PlaybackContextHandle, Double>@0x60 ; _mixerEventQueue:Queue<QueuedMixerEvent>@0x68 ; _futureMixerEventList:SortedList<Double, List`1<QueuedMixerEvent>>@0x70 ; _soundTypeEventCount:SparseDataSet<UInt32>@0x78 ; _soundTypeCountSum:Dictionary<UInt32, UInt32>@0x80 ; MasterMixer:AudioMixer@0x88 ; _audioChannels:Dictionary<AudioChannelType, AudioChannelState>@0x90 ; _unitSelector:UnitSelector@0x98 ; _unitManager:UnitManager@0xA0 ; _signalRouter:SignalRouter@0xA8 ; _simulation:Simulation@0xB0 ; _gameServerIntegration:GameServerIntegration@0xB8 ; _audioSourceManager:AudioSourceManager@0xC0 ; _processUpdateHandle:CoroutineHandle@0xC8 ; _mainListener:AudioListenerControllable@0xD0 ; _cyclicDetectionVisitedNodes:List<AudioContainer>@0xD8 |
| `AudioMenuOptions` | class | Config / integration | _masterVolumeDecibelMinValue:float@0x18 ; _masterVolumeDecibelMaxValue:float@0x1C ; _dialogueVolumeDecibelMinValue:float@0x20 ; _dialogueVolumeDecibelMaxValue:float@0x24 ; _sfxVolumeDecibelMinValue:float@0x28 ; _sfxVolumeDecibelMaxValue:float@0x2C ; _musicVolumeDecibelMinValue:float@0x30 ; _musicVolumeDecibelMaxValue:float@0x34 ; _transferFunctionCurvature:float@0x38 |
| `AudioOnSpawn` | class | Composant / asset | Audio:AudioContainer@0x20 ; _audioManager:IAudioManager@0x28 |
| `AudioOwner` | class | Playback / sources | _id:int@0x10 ; _transformProvider:ITransformProvider@0x18 ; _audioManager:AudioManager@0x20 ; _audioSourceManager:AudioSourceManager@0x28 ; _activePlayback:List<PlaybackContextHandle>@0x30 ; _seamlessTransitionPlayback:List<ValueTuple`2<Int32, PlaybackContextHandle>>@0x38 |
| `AudioSourceManager` | class | Manager | AudioFinished:Action<IReadOnlySparseSet>@0x10 ; _audioSourcePool:AudioSourcePool@0x18 ; _inUseAudioSources:SparseDataSet<ActiveAudioSource>@0x20 ; _tempFinishedAudio:SparseSet@0x28 ; _activeAudioSourceIdRegistry:IdRegistry@0x30 ; _musicPitch:float@0x38 ; _sfxPitch:float@0x3C ; _clientGlobalConfig:ClientGlobalConfigDefinition@0x40 ; _gameServerIntegration:GameServerIntegration@0x48 |
| `AudioSourcePool` | class | Playback / sources | — |
| `AudioSourceState` | enum | Enum | — |
| `CosmeticAnnouncerAssetReference` | class | Announcer | AnnouncerReference:AssetReference@0x10 ; AnnouncerDemoAudioReference:AssetReference@0x18 |
| `DialogAudioConfiguration` | class | Config / integration | _soundEventLimit:int@0x10 ; _audioChannelState:AudioChannelState@0x18 ; _audioManager:AudioManager@0x20 |
| `EnvironmentSFXAudioConfiguration` | class | Config / integration | _audioChannelState:AudioChannelState@0x10 ; _audioManager:AudioManager@0x18 ; _audioSourceManager:AudioSourceManager@0x20 |
| `FTUEAnnouncer` | class | Announcer | FTUEEventToAnnouncerVoiceOver:FTUEAnnouncerAudioPair[]@0x18 |
| `FTUEAnnouncerAudioPair` | struct | Announcer | FTUEAnnoucerEvent:IntKey<AlertEventRequirementElement>@0x0 ; AnnouncerVoiceOver:AudioContainer@0x8 |
| `IAudioConfigurationBase` | interface | Interface | — |
| `IAudioManager` | interface | Interface | — |
| `IAudioProperty` | interface | Interface | — |
| `IAudioSourcePool` | interface | Interface | — |
| `IAudioStateCondition` | interface | Interface | — |
| `IAudioStateManager` | interface | Interface | — |
| `InGameAnnouncer` | class | Announcer | FTUEAnnouncer:AssetReference@0x18 ; AlertEventToAnnouncerAudios:AlertEventAnnouncerAudioPair[]@0x20 |
| `IngameMusicTrackElement` | class | Composant / asset | Name:string@0x18 ; MusicTrack:AudioContainer@0x20 ; PreviewMusicTrack:AudioContainer@0x28 ; MusicFaction:IntKey<FactionType>@0x30 ; MusicName:LocalizedString@0x38 ; IsMusicDefaultSelected:bool@0x40 |
| `IngameMusicTrackTable` | class | Composant / asset | — |
| `LargeGroupAudioElement` | class | Composant / asset | Requirement:IDirectionalSectorRequirement@0x18 ; AudioEvent:IUnitLoopingEventData@0x20 ; AudioMergeRadius:float@0x28 ; VolumnScaleByCount:AnimationCurve@0x30 |
| `LargeGroupAudioTable` | class | Composant / asset | Comment:string@0x28 |
| `LimitMode` | enum | Enum | — |
| `LocalizedAudioStorage` | class | Localisation | _audioClip:LocalizedAudioClip@0x10 ; _internalAudioClip:AudioClip@0x18 |
| `LocalizedSoundCollection` | class | Localisation | — |
| `LocalizedSoundCollectionAccess` | class | Localisation | <>4__this:LocalizedSoundCollectionAccess@0x10 ; onPreloadComplete:LoadCompleteHandler@0x18 ; _soundCollectionCache:SoundCollection@0x10 ; _localizedSoundCollection:LocalizedSoundCollection@0x18 ; _tableOptions:List<ValueDropdownItem>@0x20 ; _tableEntryOptions:List<ValueDropdownItem>@0x28 ; Table:AudioLocTable@0x30 ; RowKey:string@0x38 |
| `LoopContainer` | class | Conteneur / collection | <>9:<>c@0x0 ; <>9__11_0:Func<SoundClip, Single>@0x8 ; LoopIndefinitely:bool@0x50 ; LoopCount:int@0x54 ; EnableLoopOverride:bool@0x58 ; LoopOverrideRange:Vector2@0x5C ; LoopDelay:Vector2@0x64 ; SoundCollection:SoundCollection@0x70 ; LocalizedSoundCollection:LocalizedSoundCollectionAccess@0x78 ; _soundCollectionsHashe:int@0x80 ; _localizedSoundCollectionsHashe:int@0x84 |
| `LoopContainerState` | class | Conteneur / collection | <>4__this:LoopContainerState@0x10 ; access:LocalizedSoundCollectionAccess@0x18 ; _soundState:SoundCollectionState@0x38 |
| `LostOwnerProperty` | class | Divers | Behaviour:LostOwnerReleaseBehaviour@0x10 |
| `LostOwnerReleaseBehaviour` | enum | Enum | — |
| `MenuUIAnnouncer` | class | Announcer | <>9:<>c@0x0 ; <>9__1_0:Func<MenuUIStateAudioPair, UI>@0x8 ; MenuStateAudioPairs:MenuUIStateAudioPair[]@0x18 |
| `MenuUIAudioManager` | class | Manager | <>9:<>c@0x0 ; <>9__13_1:Func<UI, IEnumerable`1<MenuUIState>>@0x8 ; screen:UI@0x10 ; _announcerManager:AnnouncerManager@0x38 ; _uiScreenSignalStream:List<SignalStream>@0x40 ; <MenuUIStates>k__BackingField:MenuUIState[]@0x48 |
| `MenuUIStateAudioPair` | struct | Announcer | MenuUIStreamName:UI@0x0 ; MenuStateLabelIntKey:IntKey<MenuUIStateLabel>@0x4 ; NextStateCondition:IMenuUIStateCondition@0x8 ; MenuStateAudio:AudioContainer@0x10 |
| `MixerBehavior` | enum | Enum | — |
| `MixerContainer` | class | Mixage | AudioMixer:AudioMixer@0x50 ; MixerSettings:MixerSetting[]@0x58 ; MixerBehavior:MixerBehavior@0x60 ; MixerChangeTTL:float@0x64 ; IsTTLReschedulable:bool@0x68 |
| `MixerContainerState` | class | Mixage | _timeForReset:double@0x38 |
| `MixerManager` | class | Mixage | — |
| `MixerSetting` | class | Mixage | MixerNameSetting:string@0x10 ; Value:float@0x18 |
| `MusicManager` | class | Manager | <>9:<>c@0x0 ; <>9__50_1:Func<IngameMusicTrackElement, Int32>@0x8 ; element:IngameMusicTrackElement@0x10 ; _loadoutScreenSignal:StreamId@0x38 ; _mainScreenSignal:StreamId@0x40 ; _playlists:List<AudioContainer>@0x48 ; _inGamePlaylist:AudioContainer@0x50 ; _lobbyPlaylist:AudioContainer@0x58 ; _playerSelectedInGamePlaylist:LoopContainer@0x60 ; _suddenDeathPlaylist:AudioContainer@0x68 ; _ftuePlaylist:AudioContainer@0x70 ; _editDeckPlaylist:AudioContainer@0x78 ; _balanceOfPowerFadeOut:float@0x80 ; _suddenDeathTriggered:bool@0x84 ; _balanceOfPowerTriggered:bool@0x85 ; _musicTrackTable:IngameMusicTrackTable@0x88 ; _audioManager:AudioManager@0x90 ; _audioSourceManager:AudioSourceManager@0x98 ; _simulation:Simulation@0xA0 ; _deckSelector:IDeckSelector@0xA8 ; _audioOwner:AudioOwner@0xB0 ; _currentPlaylist:AudioContainer@0xB8 ; _uiScreenSignalStream:List<SignalStream>@0xC0 ; _loadoutScreenSignalStream:SignalStream@0xC8 ; _mainScreenSignalStream:SignalStream@0xD0 |
| `NullContainerState` | class | Conteneur / collection | — |
| `ParallelContainer` | class | Conteneur / collection | <>9:<>c@0x0 ; <>9__8_0:Func<SoundCollection, IEnumerable`1<SoundClip>>@0x8 ; <>9__8_1:Func<SoundClip, Single>@0x10 ; SoundCollections:SoundCollection[]@0x50 ; LocalizedSoundCollections:LocalizedSoundCollectionAccess[]@0x58 ; Children:AudioContainer[]@0x60 ; _childrenHashes:Int32[]@0x68 ; _soundCollectionsHashes:Int32[]@0x70 ; _localizedSoundCollectionsHashes:Int32[]@0x78 |
| `ParallelContainerState` | class | Conteneur / collection | access:LocalizedSoundCollectionAccess@0x10 ; <>4__this:ParallelContainerState@0x18 ; _soundStates:List<SoundCollectionState>@0x38 ; _childStates:List<AudioContainerState>@0x40 |
| `PlaybackContext` | class | Playback / sources | Id:PlaybackContextHandle@0x10 ; AudioOwner:Nullable<Int32>@0x14 ; SoundState:AudioContainerState@0x20 ; SoundEventType:SoundEventType@0x28 ; AudioChannelType:AudioChannelType@0x2C ; LostOwnerBehaviour:LostOwnerReleaseBehaviour@0x30 ; PlayPosition:Nullable<Vector3>@0x34 ; StartTime:double@0x48 ; EndTime:double@0x50 ; AttachTo:IntKey<TransformLabel>@0x58 ; Parent:Nullable<PlaybackContextHandle>@0x5C ; Childs:List<PlaybackContextHandle>@0x68 ; LongestPlayTime:double@0x70 ; PlaybackDelay:double@0x78 ; PlaybackOffset:float@0x80 ; ActiveAudioSources:FixedCapacityArray<UInt32>@0x88 ; _currentLoopCount:int@0x90 |
| `PlaybackContextHandle` | struct | Playback / sources | ID:Id@0x0 |
| `QueuedMixerEvent` | class | Mixage | MixerSettings:MixerSetting[]@0x10 ; AudioMixer:AudioMixer@0x18 |
| `RandomContainer` | class | Conteneur / collection | <>9:<>c@0x0 ; <>9__4_0:Func<RandomClip, Single>@0x8 ; RandomClips:RandomClip[]@0x50 ; DefaultRandomStyle:RandomStyle@0x58 ; DontRepeatLastNClips:int@0x5C |
| `RandomContainerState` | class | Conteneur / collection | _randomCollection:RandomCollection@0x38 |
| `SequenceContainer` | class | Conteneur / collection | <>9:<>c@0x0 ; <>9__4_0:Func<SequenceClip, Single>@0x8 ; _sequenceClips:SequenceClip[]@0x50 |
| `SequenceContainerState` | class | Conteneur / collection | _sequenceClips:List<SequenceClip>@0x38 ; _activePlaybackHandle:PlaybackContextHandle@0x40 |
| `SoundCollection` | class | Conteneur / collection | SoundClips:SoundClip[]@0x18 ; ChanceToPlay:float@0x20 ; DefaultRandomStyle:RandomStyle@0x24 ; DontRepeatLastNClips:int@0x28 ; LimitMode:LimitMode@0x2C ; LimitThreshold:int@0x30 ; MaxSoundLimit:int@0x34 ; SoundCollectionSettings:SoundCollectionSettings@0x38 ; AudioMixerGroupSync:bool@0x40 ; AudioMixerGroup:AudioMixerGroup@0x48 ; VolumeSync:bool@0x50 ; Volume:Vector2@0x54 ; PitchSync:bool@0x5C ; Pitch:Vector2@0x60 ; DelaySync:bool@0x68 ; InitialDelay:Vector2@0x6C ; PrioritySync:bool@0x74 ; Priority:int@0x78 ; StereoPanSync:bool@0x7C ; StereoPan:float@0x80 ; DopplerSync:bool@0x84 ; DopplerLevel:float@0x88 ; SpatialBlendSync:bool@0x8C ; SpatialBlend:float@0x90 ; SpatialBlendCurve:AnimationCurve@0x98 ; ReverbZoneSync:bool@0xA0 ; ReverbZoneMix:float@0xA4 ; ReverbZoneCurve:AnimationCurve@0xA8 ; SpreadSync:bool@0xB0 ; Spread:int@0xB4 ; SpreadCurve:AnimationCurve@0xB8 ; VolumeRolloffSync:bool@0xC0 ; VolumeRolloffMode:AudioRolloffMode@0xC4 ; VolumeDistance:Vector2@0xC8 ; VolumeRolloffCurve:AnimationCurve@0xD0 |
| `SoundCollectionSettings` | class | Conteneur / collection | AudioMixerGroup:AudioMixerGroup@0x18 ; Volume:Vector2@0x20 ; Pitch:Vector2@0x28 ; InitialDelay:Vector2@0x30 ; Priority:int@0x38 ; StereoPan:float@0x3C ; DopplerLevel:float@0x40 ; SpatialBlend:float@0x44 ; SpatialBlendCurve:AnimationCurve@0x48 ; ReverbZoneMix:float@0x50 ; ReverbZoneCurve:AnimationCurve@0x58 ; Spread:int@0x60 ; SpreadCurve:AnimationCurve@0x68 ; VolumeRolloffMode:AudioRolloffMode@0x70 ; VolumeDistance:Vector2@0x74 ; VolumeRolloffCurve:AnimationCurve@0x80 |
| `SoundCollectionState` | class | Conteneur / collection | _audioManager:AudioManager@0x10 ; _audioSourceManager:AudioSourceManager@0x18 ; _definition:SoundCollection@0x20 ; _randomCollection:RandomCollection@0x28 ; _mainListener:Transform@0x30 ; _clientGlobalConfig:ClientGlobalConfigDefinition@0x38 ; _globalPlaybackContexts:SparseDataSet<PlaybackContextHandle>@0x40 ; _tempFinishedPlaybackContext:SparseSet@0x48 |
| `SoundEventLimiterElement` | class | Divers | Name:string@0x18 ; LimiterSoundEventType:SoundEventType[]@0x20 ; _limiterSoundEventTypeHash:uint@0x28 ; PercentActiveSoundEventType:float@0x2C ; NumberActiveSoundEventType:int@0x30 |
| `SoundEventLimiterTable` | class | Divers | Comment:string@0x28 |
| `SoundEventType` | enum | Enum | — |
| `StopAllAudioProperty` | class | Divers | — |
| `UnitSFXConfiguration` | class | Config / integration | _clientGlobalConfig:ClientGlobalConfigDefinition@0x10 ; _audioChannelState:AudioChannelState@0x18 ; _audioManager:AudioManager@0x20 ; _audioSourceManager:AudioSourceManager@0x28 |

---

## 4. Familles et responsabilités

| Famille | Types | Responsabilité |
|---|---|---|
| Conteneur / collection | 14 | définitions (`AudioContainer*`, `Loop/Parallel/Random/SequenceContainer`), banques de clips (`SoundCollection*`), états runtime |
| Announcer | 9 | `AnnouncerManager`, announcers FTUE/menu/in-game, paires d'événements |
| Config / integration | 8 | `AudioEventConfig`, configurations de canal, `AudioMenuOptions`, `AudioContainerSourceComponent`/`Track` |
| Playback / sources | 7 | `PlaybackContext*`, `ActiveAudioSource`, `AudioSource*`, `AudioOwner` |
| Enum | 7 | canaux, événements, états, localisation, mixage |
| Composant / asset | 6 | `AudioCollision`, `AudioOnSpawn`, `LargeGroupAudio*`, `IngameMusicTrack*` |
| Interface | 6 | `IAudioManager`, `IAudioProperty`, `IAudioSourcePool`, `IAudioConfigurationBase`, `IAudioStateCondition`, `IAudioStateManager` |
| Divers | 6 | `AudioChannelHelpers`, `AudioChannelState`, `SoundEventLimiter*`, `LostOwnerProperty`, `StopAllAudioProperty` |
| Mixage | 5 | `MixerContainer*`, `MixerManager`, `MixerSetting`, `QueuedMixerEvent` |
| Manager | 4 | `AudioManager`, `AudioSourceManager`, `MusicManager`, `MenuUIAudioManager` |
| Localisation | 4 | `AudioLocalizationHelpers`, `LocalizedAudioStorage`, `LocalizedSoundCollection*` |
| Listener | 3 | `AudioListenerControl*` |

---

## 5. Points de repère (champs)

| Type | Champs clés | Offsets |
|---|---|---|
| `AudioManager` | `_audioContainerStates` / `_soundState` / `_activePlayback` / `_futureSoundEventList` / `MasterMixer` / `_audioChannels` / `_audioSourceManager` | `0x30` / `0x38` / `0x50` / `0x60` / `0x88` / `0x90` / `0xC0` |
| `PlaybackContext` | `Id` / `AudioOwner` / `SoundState` / `StartTime` / `EndTime` / `ActiveAudioSources` | `0x10` / `0x14` / `0x20` / `0x48` / `0x50` / `0x88` |
| `AudioContainerState` | `_definition` / `_playCooldown` / `_preloadsRemaining` | `0x20` / `0x28` / `0x34` |
| `AudioSourceManager` | `_audioSourcePool` / `_inUseAudioSources` | `0x18` / `0x20` |
| `ActiveAudioSource` | `AudioSource` / `State` / `SoundEventType` / `_id` | `0x10` / `0x2C` / `0x50` / `0x6C` |
| `SoundCollection` | `SoundClips` / `LimitMode` / `MaxSoundLimit` / `SoundCollectionSettings` | `0x18` / `0x2C` / `0x34` / `0x38` |
| `AudioChannelState` | `ActivePlayback` / `_audioConfiguration` | `0x10` / `0x18` |

---

## 6. Voir aussi

- [`09_modele_de_donnees.md`](09_modele_de_donnees.md)
- [`11_mixage_et_canaux.md`](11_mixage_et_canaux.md)
- [`services/README.md`](services/README.md)
