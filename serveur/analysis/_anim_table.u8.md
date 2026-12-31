| Type | Genre | Famille | Champs (offset) |
|---|---|---|---|
| `AnimAttackEvent` | class | Composant / runtime | _eventData:IUnitEventData@0x20 ; _unit:Unit@0x28 ; _eventOwner:IEventOwner@0x30 ; _gameDeps:IGameDependenciesProvider@0x38 |
| `AnimationEventConfig` | class | Evenement | Clip:ClipSelection@0x18 ; SimSyncMode:AnimationSimSyncMode@0x20 ; _timelineCallBackList:List<CallbackEventLabel>@0x28 ; Properties:IAnimationProperty[]@0x30 ; StaticProperties:IEventProperty[]@0x38 |
| `AnimationEventHandle` | class | Evenement | Config:AnimationEventConfig@0x10 |
| `AnimationEventLabelDelegate` | class | Evenement | Data:AnimationMaskFadeProperties@0x18 ; Dependencies:IGameDependenciesProvider@0x20 ; OwningRuntime:AnimationEventRunTime@0x28 ; AnimancerState:AnimancerState@0x30 ; TriggeredBy:IEventRequirementMonitor@0x38 ; TransitionState:float@0x40 ; <TriggeredBy>k__BackingField:IEventRequirementMonitor@0x18 ; _configRef:AnimationEventConfig@0x20 ; _eventOwner:IEventOwner@0x28 ; _animancerComponent:AnimancerComponent@0x30 ; _maskFadeState:MaskFadeState@0x38 ; _mixerTween:IUpdatable@0x40 ; _activeCullMode:CullAnimationProperties@0x48 ; _hasInterrupteePendingRetrigger:bool@0x50 |
| `AnimationEventPostUpdater` | class | Evenement | _deps:IGameDependenciesProvider@0x18 ; _eventOwnerId:Id@0x20 ; _timelines:AnimationTimeLine[]@0x28 ; _animancerState:AnimancerState@0x30 ; _nextEventIndex:Int32[]@0x38 ; _nextRevolution:Single[]@0x40 |
| `AnimationEventRandomRunTime` | class | Evenement | <>9:<>c@0x0 ; <>9__7_0:Func<ClipConfigRandom, Int32>@0x8 ; _randomCollection:RandomCollection@0x58 ; _refClips:IClipConfig[]@0x60 ; _existingStates:ValueTuple<Boolean, AnimancerState>[]@0x68 ; _activeIndex:int@0x70 ; _animComp:IEventOwnerAnimationComponent@0x78 ; _config:ClipSelectionRandom@0x80 ; _cachedChangeAnimationCallback:Action@0x88 |
| `AnimationEventRunTime` | class | Evenement | Data:AnimationMaskFadeProperties@0x18 ; Dependencies:IGameDependenciesProvider@0x20 ; OwningRuntime:AnimationEventRunTime@0x28 ; AnimancerState:AnimancerState@0x30 ; TriggeredBy:IEventRequirementMonitor@0x38 ; TransitionState:float@0x40 ; <TriggeredBy>k__BackingField:IEventRequirementMonitor@0x18 ; _configRef:AnimationEventConfig@0x20 ; _eventOwner:IEventOwner@0x28 ; _animancerComponent:AnimancerComponent@0x30 ; _maskFadeState:MaskFadeState@0x38 ; _mixerTween:IUpdatable@0x40 ; _activeCullMode:CullAnimationProperties@0x48 ; _hasInterrupteePendingRetrigger:bool@0x50 |
| `AnimationEventSingleRunTime` | class | Evenement | _clipToPlay:IClipConfig@0x58 ; _existingState:AnimancerState@0x60 ; _animComp:IEventOwnerAnimationComponent@0x68 |
| `AnimationMaskFadeProperties` | class | Divers | FadeOutTime:float@0x10 ; FadeInTime:float@0x14 |
| `AnimationSimSyncMode` | enum | Enum | ÔÇö |
| `AnimationSyncPostUpdater` | class | Synchronisation | _eventOwnerId:Id@0x18 ; _animancerState:AnimancerState@0x20 ; _animationBuffer:NativeArray<Single>@0x28 ; _syncTarget:IAnimationSyncControl@0x38 ; _eventHandleManager:EventHandleManager@0x40 |
| `AnimationSyncTriggerEventConfig` | class | Synchronisation | AnimationReference:ParentEventReference@0x18 ; TargetToSync:MonoBehaviour@0x20 ; AnimationSource:SyncAnimationClipSource@0x28 ; AnimationBytes:TextAsset@0x30 |
| `AnimationSyncTriggerEventHandle` | class | Synchronisation | Config:AnimationSyncTriggerEventConfig@0x10 ; _animationSyncUpdater:AnimationSyncPostUpdater@0x18 ; _syncTarget:IAnimationSyncControl@0x20 ; _animancerComponent:AnimancerComponent@0x28 ; _animationBuffer:NativeArray<Single>@0x30 ; _refClipTransition:ClipTransition@0x40 ; _isRunning:bool@0x48 |
| `AnimationTimeLine` | class | Divers | <>9:<>c@0x0 ; <>9__2_0:Comparison<TimeMarker>@0x8 ; Marker:TimeMarker[]@0x10 ; TriggerEvent:IUnitEventData@0x18 |
| `AnimationTriggerEventConfig` | class | Trigger | <>9:<>c@0x0 ; <>9__8_0:Func<AnimationTimeLine, IUnitEventData>@0x8 ; <>9__8_1:Func<IUnitEventData, IEnumerable`1<IUnitEventData>>@0x10 ; AnimationReference:ParentEventReference@0x18 ; RepresentivieOnly:bool@0x20 ; TimeLineEvents:AnimationTimeLine[]@0x28 |
| `AnimationTriggerEventHandle` | class | Trigger | Config:AnimationTriggerEventConfig@0x10 ; _animationEventUpdater:AnimationEventPostUpdater@0x18 ; _animancerComponent:AnimancerComponent@0x20 ; _refClipTransition:ClipTransition@0x28 ; _isRunning:bool@0x30 |
| `AnimatorParameter` | class | Parametre | _animatorParameter:string@0x18 |
| `AnimatorParameterTable` | class | Table d'assets | ÔÇö |
| `AudioContainerPlayable` | class | Composant / runtime | AudioContainer:AudioContainer@0x10 ; AudioChannelType:AudioChannelType@0x18 ; SoundEventType:SoundEventType@0x1C ; AudioManager:IAudioManager@0x20 ; _audioOwner:AudioOwner@0x28 |
| `AudioContainerPlayableAsset` | class | Composant / runtime | <>1__state:int@0x10 ; <>2__current:PlayableBinding@0x18 ; <>l__initialThreadId:int@0x38 ; <>4__this:AudioContainerPlayableAsset@0x40 ; AudioContainer:AudioContainer@0x18 ; AudioChannelType:AudioChannelType@0x20 ; SoundEventType:SoundEventType@0x24 |
| `BaseClipConfig` | class | Clip | Mask:AvatarMask@0x10 ; Layer:int@0x18 ; RandomOffset:bool@0x1C |
| `ClipConfig` | class | Clip | Clip:ClipTransition@0x20 |
| `ClipConfigRandom` | class | Clip | Weight:int@0x28 |
| `ClipSelection` | class | Clip | ÔÇö |
| `ClipSelectionRandom` | class | Clip | DefaultRandomStyle:RandomStyle@0x10 ; EverChanging:bool@0x14 ; DontRepeatLastNClips:int@0x18 ; Clips:ClipConfigRandom[]@0x20 |
| `ClipSelectionSingle` | class | Clip | Clip:ClipConfig@0x10 |
| `ClipSelectionSingleMixer` | class | Clip | Clip:IMixerConfig@0x10 |
| `CommonAnimationComponent` | class | Composant / runtime | _animancer:AnimancerComponent@0x20 ; _eventOwner:IEventOwner@0x28 ; _signalRouter:SignalRouter@0x30 ; _clientGlobalConfig:ClientGlobalConfigDefinition@0x38 ; _gameServerIntegration:GameServerIntegration@0x40 ; _activeRunTime:AnimationEventRunTime@0x48 ; _runTimeCache:Dictionary<AnimationEventConfig, AnimationEventRunTime>@0x50 ; _hasPendingTransition:bool@0x58 |
| `CosmeticItemAssetReferenceAnimation` | class | Composant / runtime | AssetReferenceAnimation:AssetReferenceT<AnimationClip>@0x10 |
| `CullAnimationProperties` | class | Divers | CullModeStart:AnimatorCullingMode@0x10 ; CullModeEnd:AnimatorCullingMode@0x14 |
| `EventClipIndex` | struct | Evenement | Event:uint@0x0 ; Clip:uint@0x4 |
| `EventOwnerAnimationComponent` | class | Composant / runtime | ÔÇö |
| `HealthTimeline` | class | Composant / runtime | Timeline:HealthPresentationLabelCondition[]@0x20 ; ImmunityLabel:IntKey<PresentationLabel>@0x28 ; HitLabel:IntKey<PresentationLabel>@0x2C ; _owner:IEventOwner@0x30 ; _router:SignalRouter@0x38 |
| `IAnimationProperty` | interface | Interface | ÔÇö |
| `IAnimationSyncControl` | interface | Interface | ÔÇö |
| `IClipConfig` | interface | Interface | ÔÇö |
| `IEventOwnerAnimationComponent` | interface | Interface | ÔÇö |
| `ITimelineContextProvider` | interface | Interface | ÔÇö |
| `InGameTimelineController` | class | Composant / runtime | <>1__state:int@0x10 ; <>2__current:float@0x14 ; <>4__this:InGameTimelineController@0x18 ; _inGamePlayableDirector:PlayableDirector@0x20 ; _signalRouter:SignalRouter@0x28 ; _simulation:Simulation@0x30 ; _serviceManager:ServiceManager@0x38 ; _audioManager:IAudioManager@0x40 ; _gameTimelineUpdateHandle:CoroutineHandle@0x48 ; _presentationTime:IPresentationTime@0x50 ; _lastSimPresentedFrameTime:float@0x58 |
| `MixerClip2DConfig` | class | Clip | Mixer2D:MixerTransition2D@0x20 |
| `MixerClipConfig` | class | Clip | MixerClip:LinearMixerTransition@0x20 |
| `OneOffAnimation` | class | Composant / runtime | _animator:Animator@0x20 ; _speed:float@0x28 ; _clip:AnimationClip@0x30 ; _graph:PlayableGraph@0x38 ; _playable:AnimationClipPlayable@0x48 |
| `RandomClip` | class | Clip | Name:string@0x10 ; Container:AudioContainer@0x18 ; State:AudioContainerState@0x20 ; Weight:int@0x28 |
| `SequenceClip` | class | Clip | Name:string@0x10 ; Container:AudioContainer@0x18 ; State:AudioContainerState@0x20 ; InitialDelay:float@0x28 |
| `SoundClip` | class | Clip | Name:string@0x10 ; PlaybackChance:string@0x18 ; Weight:int@0x20 ; Pitch:Vector2@0x24 ; Volume:Vector2@0x2C ; AuditionCallback:EventHandler<OnAuditionArgs>@0x38 ; AudioClip:AudioClip@0x40 |
| `SyncAnimationClipSource` | class | Synchronisation | Clip:AnimationClip@0x10 ; PropertyPath:string@0x18 ; PropertyName:string@0x20 |
| `TimelineEventConfig` | class | Config | Timeline:TimelineAsset@0x18 |
| `TriggerEventProperty` | struct | Trigger | EventData:IntKey<EventRequirementDataElement>@0x0 |
| `TriggerEventPropertyAdditionalEvents` | class | Trigger | EventData:IntKey<EventRequirementDataElement>[]@0x20 ; LocalEventData:IEvent@0x28 |
| `UnitAnimationComponent` | class | Composant / runtime | _unit:Unit@0x60 ; _cachedPostTransitionCallback:Action@0x68 |
| `VFXAnimationClipBinder` | class | Clip | AnimatedVfxProperty:ExposedProperty@0x28 ; _currentAnimatedValue:float@0x30 ; _visualEffect:VisualEffect@0x38 |
