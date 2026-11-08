# Annexe A — Inventaire des types par lot

**Rôle** : donner la liste **exhaustive** des types que la feuille de route
[`../09_roadmap_documentation.md`](../09_roadmap_documentation.md) doit couvrir,
namespace par namespace, avec le fichier source.

**Génération** : [`serveur/analysis/_audit_roadmap_types.py`](../../../serveur/analysis/_audit_roadmap_types.py).
Les colonnes « absent » comptent les types dont le nom n'apparaît **nulle part**
dans `Documentation/` ; c'est un majorant de la couverture (un type cité dans un
tableau n'est pas documenté).

**Convention** : les chemins sont réduits au nom de fichier ; le dossier est
donné dans le titre de chaque section.

---

## A.1 Systèmes enregistrés par `RGameInstance.InitSystems`

Preuve : `RGameInstance.InitSystems` (`0x183DE1510`), désassemblage
[`serveur/analysis/_dis_vfx_systems.txt`](../../../serveur/analysis/_dis_vfx_systems.txt)
(ordre des `TypeInfo` dans le corps de la méthode).

| # | Système | Fichier |
|---:|---|---|
| 1 | `ActivationSystem` | `ActivationSystem.cs` |
| 2 | `BalanceOfPowerSystem` | `BalanceOfPowerSystem.cs` |
| 3 | `CapacitySystem` | `CapacitySystem.cs` |
| 4 | `ConditionStatsTrackingSystem` | `ConditionStatsTrackingSystem.cs` |
| 5 | `DeathSpawnPrefabSystem` | `DeathSpawnPrefabSystem.cs` |
| 6 | `DirectionalSectorSystem` | `DirectionalSectorSystem.cs` |
| 7 | `DynamicResolutionSystem` | `DynamicResolutionSystem.cs` |
| 8 | `EmoteSystem` | `EmoteSystem.cs` |
| 9 | `ExpansionCreatedSystem` | `ExpansionCreatedSystem.cs` |
| 10 | `FixedRotationSystem` | `FixedRotationSystem.cs` |
| 11 | `FrameRateLimiterSystem` | `FrameRateLimiterSystem.cs` |
| 12 | `FundSystem` | `FundSystem.cs` |
| 13 | `HealthSystem` | `HealthSystem.cs` |
| 14 | `InstancedVFXSystem` | `InstancedVFXSystem.cs` |
| 15 | `KillStreakSystem` | `KillStreakSystem.cs` |
| 16 | `LargeGroupAudioSystem` | `LargeGroupAudioSystem.cs` |
| 17 | `LightLimiterSystem` | `LightLimiterSystem.cs` |
| 18 | `LightSystem` | `LightSystem.cs` |
| 19 | `MapSystem` | `MapSystem.cs` |
| 20 | `PresentationLabelsSystem` | `PresentationLabelsSystem.cs` |
| 21 | `RangePreviewSystem` | `RangePreviewSystem.cs` |
| 22 | `RepresentativeSystem` | `RepresentativeSystem.cs` |
| 23 | `SelectionCircleSystem` | `SelectionCircleSystem.cs` |
| 24 | `SpawnWorkerSystem` | `SpawnWorkerSystem.cs` |
| 25 | `SpraySystem` | `SpraySystem.cs` |
| 26 | `TechSystem` | `TechSystem.cs` |
| 27 | `TimeSystem` | `TimeSystem.cs` |
| 28 | `TimelineSystem` | `TimelineSystem.cs` |
| 29 | `TracerSystem` | `TracerSystem.cs` |
| 30 | `UnitFadeSystem` | `UnitFadeSystem.cs` |
| 31 | `UnitInterpolationSystem` | `UnitInterpolationSystem.cs` |

**Non enregistrés dans `InitSystems`** (instanciés ailleurs ou désactivés en
retail) :

| Système | Fichier | Remarque |
|---|---|---|
| `DebugDrawSystem` | `DebugDrawSystem.cs` | aucun `TypeInfo` dans `InitSystems` |
| `ProfilingSystem` | `ProfilingSystem.cs` | aucun `TypeInfo` dans `InitSystems` |

**Interfaces du contrat** :

| Type | Membres |
|---|---|
| `IGameplaySystem` | `void Reset(ResetMode)` |
| `IUpdateGameSystem` | `void Update()` |
| `ILateUpdateGameSystem` | `void LateUpdate()` |
| `IJobUpdate` | `int MaxSteps { get; }`, `void UpdateSteps(int stepIndex, int lastStep)` |

`ResetMode` : `SoftReset = 0`, `HardReset = 1`.

---

### A.2 `Uncapped.Systems` (99 types)

**Namespace** : `Uncapped.Systems` — 50 fichiers, **99 types**, 46 absents de la documentation.

Dossier : `DiffableCs/RGame/Uncapped/Systems/`. Les 20 types `*Job`/`*Buffer` de `UnitInterpolationSystem` et les 4 de `DirectionalSectorSystem` sont les jobs Burst du rendu.

| Type | Genre | Fichier |
|---|---|---|
| `ActivationBarData` | struct | `ActivationSystem.cs` |
| `ActivationSystem` | classe | `ActivationSystem.cs` |
| `AddTimePresenterSignal` | struct | `AddTimePresenterSignal.cs` |
| `BalanceOfPowerSystem` | classe | `BalanceOfPowerSystem.cs` |
| `CapacitySystem` | classe | `CapacitySystem.cs` |
| `ConditionStatsContextType` | enum | `ConditionStatsContextType.cs` |
| `ConditionStatsTrackingSystem` | classe | `ConditionStatsTrackingSystem.cs` |
| `DeathSpawnPrefabSystem` | classe | `DeathSpawnPrefabSystem.cs` |
| `PendingReleaseData` | struct | `DeathSpawnPrefabSystem.cs` |
| `TurretMaps` | classe | `DeathSpawnPrefabSystem.cs` |
| `DebugDrawSystem` | classe | `DebugDrawSystem.cs` |
| `AssignSectorIDJob` | struct | `DirectionalSectorSystem.cs` |
| `CalculateSituationSumJob` | struct | `DirectionalSectorSystem.cs` |
| `DebugDrawingClusterMemberJob` | struct | `DirectionalSectorSystem.cs` |
| `DirectionalSectorSystem` | classe | `DirectionalSectorSystem.cs` |
| `SectorMember` | struct | `DirectionalSectorSystem.cs` |
| `DynamicResolutionSystem` | classe | `DynamicResolutionSystem.cs` |
| `ArmyEmoteState` | classe | `EmoteSystem.cs` |
| `EmoteSystem` | classe | `EmoteSystem.cs` |
| `ExpansionCreatedSystem` | classe | `ExpansionCreatedSystem.cs` |
| `FixedRotationSystem` | classe | `FixedRotationSystem.cs` |
| `FrameRateLimiterSystem` | classe | `FrameRateLimiterSystem.cs` |
| `FundSystem` | classe | `FundSystem.cs` |
| `HealthSystem` | classe | `HealthSystem.cs` |
| `HealthbarComponentData` | struct | `HealthSystem.cs` |
| `PresentedHealth` | struct | `HealthSystem.cs` |
| `IDirectionalSectorQuery` | interface | `IDirectionalSectorQuery.cs` |
| `IDirectionalSectorRequirement` | interface | `IDirectionalSectorRequirement.cs` |
| `IGameplaySystem` | interface | `IGameplaySystem.cs` |
| `IJobUpdate` | interface | `IJobUpdate.cs` |
| `ILateUpdateGameSystem` | interface | `ILateUpdateGameSystem.cs` |
| `ActiveBinding` | struct | `InstancedVFXSystem.cs` |
| `ActiveEndpointBinding` | struct | `InstancedVFXSystem.cs` |
| `DelayedVFXData` | struct | `InstancedVFXSystem.cs` |
| `EffectAttachBinding` | struct | `InstancedVFXSystem.cs` |
| `EffectEndpointAttachBinding` | struct | `InstancedVFXSystem.cs` |
| `EffectInstance` | struct | `InstancedVFXSystem.cs` |
| `InstancedVFXSystem` | classe | `InstancedVFXSystem.cs` |
| `IRepresentativeQuery` | interface | `IRepresentativeQuery.cs` |
| `IUpdateGameSystem` | interface | `IUpdateGameSystem.cs` |
| `KillStreakSystem` | classe | `KillStreakSystem.cs` |
| `DebugDrawingJob` | struct | `LargeGroupAudioSystem.cs` |
| `LargeGroupAudioSystem` | classe | `LargeGroupAudioSystem.cs` |
| `EntityLightActivation` | struct | `LightLimiterSystem.cs` |
| `LightLimiterSystem` | classe | `LightLimiterSystem.cs` |
| `ActiveLight` | struct | `LightSystem.cs` |
| `LightSystem` | classe | `LightSystem.cs` |
| `MapSystem` | classe | `MapSystem.cs` |
| `PopupTextData` | classe | `PopupTextData.cs` |
| `PresentationLabelsSystem` | classe | `PresentationLabelsSystem.cs` |
| `DataToCollect` | classe | `ProfilingSystem.cs` |
| `ProfilingSystem` | classe | `ProfilingSystem.cs` |
| `RangePreviewSystem` | classe | `RangePreviewSystem.cs` |
| `TrackedRangePreview` | struct | `RangePreviewSystem.cs` |
| `RemoveTimePresenterSignal` | struct | `RemoveTimePresenterSignal.cs` |
| `Rep` | struct | `Rep.cs` |
| `Representative` | classe | `Representative.cs` |
| `RepresentativeSystem` | classe | `RepresentativeSystem.cs` |
| `ResetMode` | enum | `ResetMode.cs` |
| `SectorAudioData` | classe | `SectorAudioData.cs` |
| `SectorAudioOwner` | classe | `SectorAudioOwner.cs` |
| `SelectionCircleSystem` | classe | `SelectionCircleSystem.cs` |
| `SpawnWorkerSystem` | classe | `SpawnWorkerSystem.cs` |
| `SpraySystem` | classe | `SpraySystem.cs` |
| `TechResearchEventArgs` | classe | `TechSystem.cs` |
| `TechSystem` | classe | `TechSystem.cs` |
| `ActiveTimeline` | struct | `TimelineSystem.cs` |
| `TimelineSystem` | classe | `TimelineSystem.cs` |
| `TimeSystem` | classe | `TimeSystem.cs` |
| `DeferredHitEffect` | classe | `TracerSystem.cs` |
| `TracerAimResult` | struct | `TracerSystem.cs` |
| `TracerHit` | struct | `TracerSystem.cs` |
| `TracerState` | classe | `TracerSystem.cs` |
| `TracerSystem` | classe | `TracerSystem.cs` |
| `UnitFadeRecord` | struct | `UnitFadeRecord.cs` |
| `UnitFadeSystem` | classe | `UnitFadeSystem.cs` |
| `ComputeVisualTurretIdleRotationsJob` | struct | `UnitInterpolationSystem.cs` |
| `ComputeVisualTurretTargetAnglesJob` | struct | `UnitInterpolationSystem.cs` |
| `ConstructTurretLocalRotationJob` | struct | `UnitInterpolationSystem.cs` |
| `CopyArrayJob` | struct | `UnitInterpolationSystem.cs` |
| `ExtractRotationAngleJob` | struct | `UnitInterpolationSystem.cs` |
| `ExtractRotationAngleWithFallbackJob` | struct | `UnitInterpolationSystem.cs` |
| `InterpolateAngleJob` | struct | `UnitInterpolationSystem.cs` |
| `InterpolatePositionJob` | struct | `UnitInterpolationSystem.cs` |
| `InterpolateRotationJob` | struct | `UnitInterpolationSystem.cs` |
| `InterpolateVerticalAngleAndRotation` | struct | `UnitInterpolationSystem.cs` |
| `InterpolateVisualTurretAnglesJob` | struct | `UnitInterpolationSystem.cs` |
| `PopulateAimFromPositionsJob` | struct | `UnitInterpolationSystem.cs` |
| `PopulateTargetAimPositionsJob` | struct | `UnitInterpolationSystem.cs` |
| `SortBufferJob` | struct | `UnitInterpolationSystem.cs` |
| `SortBufferWithFallbackValuesJob` | struct | `UnitInterpolationSystem.cs` |
| `StandardTurretData` | struct | `UnitInterpolationSystem.cs` |
| `StandardTurretsBuffer` | classe | `UnitInterpolationSystem.cs` |
| `TargetData` | struct | `UnitInterpolationSystem.cs` |
| `UnitInterpolationSystem` | classe | `UnitInterpolationSystem.cs` |
| `VisualTurretBuffers` | classe | `UnitInterpolationSystem.cs` |
| `VisualTurretData` | struct | `UnitInterpolationSystem.cs` |
| `WriteToTransformsJob` | struct | `UnitInterpolationSystem.cs` |
| `WriteTransformsLocalRotationJob` | struct | `UnitInterpolationSystem.cs` |

### A.3 `Uncapped.Systems.Settings` (6 types)

**Namespace** : `Uncapped.Systems.Settings` — 6 fichiers, **6 types**, 4 absents de la documentation.

Dossier : `DiffableCs/RGame/Uncapped/Systems/Settings/`.

| Type | Genre | Fichier |
|---|---|---|
| `DirectionalSectorSystemSettings` | classe | `DirectionalSectorSystemSettings.cs` |
| `DynamicResolutionSettings` | classe | `DynamicResolutionSettings.cs` |
| `GameSystemSettings` | classe | `GameSystemSettings.cs` |
| `RangePreviewSystemSettings` | classe | `RangePreviewSystemSettings.cs` |
| `SpraySystemSettings` | classe | `SpraySystemSettings.cs` |
| `UnitFadeSystemSettings` | classe | `UnitFadeSystemSettings.cs` |

### A.4 `Uncapped.Collections` (56 types)

**Namespace** : `Uncapped.Collections` — 34 fichiers, **56 types**, 40 absents de la documentation.

Dossiers : `DiffableCs/RGame/Uncapped/Collections/` et `DiffableCs/RGame.Collections/Uncapped/Collections/`.

| Type | Genre | Fichier |
|---|---|---|
| `AbstractSparseSet` | classe | `AbstractSparseSet.cs` |
| `BitHelper` | classe | `AbstractSparseSet.cs` |
| `Enumerator` | struct | `AbstractSparseSet.cs` |
| `LookupResult` | enum | `AbstractSparseSet.cs` |
| `EntityIdSet` | classe | `EntityIdSet.cs` |
| `EntityIdSetDebugView` | classe | `EntityIdSetDebugView.cs` |
| `FastParallelArrayEnumerator` | struct | `FastParallelArrayEnumerator`2.cs` |
| `FixedCapacityArray` | classe | `FixedCapacityArray`1.cs` |
| `FixedCapacityArrayView` | classe | `FixedCapacityArrayView`1.cs` |
| `ImmutableList` | classe | `ImmutableList`1.cs` |
| `IndexSetCollection` | classe | `IndexSetCollection.cs` |
| `IReadOnlyNativeSparseDataSet` | interface | `IReadOnlyNativeSparseDataSet`1.cs` |
| `IReadOnlySet` | interface | `IReadOnlySet`1.cs` |
| `IReadOnlySparseDataSet_Common` | interface | `IReadOnlySparseDataSet_Common`1.cs` |
| `IReadOnlySparseDataSet` | interface | `IReadOnlySparseDataSet`1.cs` |
| `IReadOnlySparseSet` | interface | `IReadOnlySparseSet.cs` |
| `IReadOnlyUnitSelectionSet` | interface | `IReadOnlyUnitSelectionSet.cs` |
| `IReadOnlyUnitSet` | interface | `IReadOnlyUnitSet.cs` |
| `ISparseDataSet_Common` | interface | `ISparseDataSet_Common`1.cs` |
| `NativeEntityIdSet` | classe | `NativeEntityIdSet.cs` |
| `NativeSliceExtensions` | classe | `NativeSliceExtensions.cs` |
| `NativeSparseDataSet` | classe | `NativeSparseDataSet`1.cs` |
| `SlowEnumerator` | struct | `NativeSparseDataSet`1.cs` |
| `NativeSparseSet` | classe | `NativeSparseSet.cs` |
| `NativeSparseSetJobData` | struct | `NativeSparseSetJobData`1.cs` |
| `Enumerator` | struct | `OrderedDictionary`2.cs` |
| `Enumerator` | struct | `OrderedDictionary`2.cs` |
| `KeysCollection` | classe | `OrderedDictionary`2.cs` |
| `OrderedDictionary` | classe | `OrderedDictionary`2.cs` |
| `ValuesCollection` | classe | `OrderedDictionary`2.cs` |
| `Pool` | classe | `Pool`1.cs` |
| `Enumerator` | struct | `PriorityQueue`2.cs` |
| `PriorityQueue` | classe | `PriorityQueue`2.cs` |
| `UnorderedItemsCollection` | classe | `PriorityQueue`2.cs` |
| `PriorityQueueDebugView` | classe | `PriorityQueueDebugView`2.cs` |
| `RingBuffer` | classe | `RingBuffer`1.cs` |
| `SlowEnumerator` | struct | `SparseDataSet`1.cs` |
| `SparseDataSet` | classe | `SparseDataSet`1.cs` |
| `SparseDataSetDebugView` | classe | `SparseDataSetDebugView`1.cs` |
| `SparseSet` | classe | `SparseSet.cs` |
| `SparseSetCollisionException` | classe | `SparseSetCollisionException.cs` |
| `SparseSetDebugView` | classe | `SparseSetDebugView`1.cs` |
| `Enumerator` | struct | `UnitSelectionSet.cs` |
| `LedUnitSet` | classe | `UnitSelectionSet.cs` |
| `SelectedEntitiesOfType` | struct | `UnitSelectionSet.cs` |
| `SelectedEntitiesOfTypeEnumerator` | struct | `UnitSelectionSet.cs` |
| `SelectedEntitiesWithAbility` | struct | `UnitSelectionSet.cs` |
| `SelectedEntitiesWithAbilityEnumerator` | struct | `UnitSelectionSet.cs` |
| `SelectedUnitTypeAndAbilities` | struct | `UnitSelectionSet.cs` |
| `SelectedUnitTypes` | struct | `UnitSelectionSet.cs` |
| `SelectedUnitTypesAndAbilitiesEnumerator` | struct | `UnitSelectionSet.cs` |
| `SelectedUnitTypesEnumerator` | struct | `UnitSelectionSet.cs` |
| `UnitSelectionSet` | classe | `UnitSelectionSet.cs` |
| `Enumerator` | struct | `UnitSet.cs` |
| `UnitSet` | classe | `UnitSet.cs` |
| `UnitSetDebugView` | classe | `UnitSetDebugView.cs` |

### A.5 `Uncapped.Collections.ComponentBuffers` (21 types)

**Namespace** : `Uncapped.Collections.ComponentBuffers` — 19 fichiers, **21 types**, 13 absents de la documentation.

Dossiers : `DiffableCs/RGame/Uncapped/Collections/ComponentBuffers/` et `DiffableCs/RGame.Collections/Uncapped/Collections/ComponentBuffers/`.

| Type | Genre | Fichier |
|---|---|---|
| `ComponentArrayBuffer` | classe | `ComponentArrayBuffer`1.cs` |
| `Enumerator` | struct | `ComponentArrayBuffer`1.cs` |
| `ComponentArrayBufferDebugView` | classe | `ComponentArrayBufferDebugView`1.cs` |
| `ComponentBuffer` | classe | `ComponentBuffer`1.cs` |
| `ComponentBufferDebugView` | classe | `ComponentBufferDebugView`1.cs` |
| `ComponentBufferExtensions` | classe | `ComponentBufferExtensions.cs` |
| `ComponentLookup` | classe | `ComponentLookup.cs` |
| `EntityComponentBuffers` | classe | `EntityComponentBuffers.cs` |
| `HitByEventData` | struct | `HitByEventData.cs` |
| `IReadOnlyComponentArrayBuffer` | interface | `IReadOnlyComponentArrayBuffer`1.cs` |
| `IReadOnlyComponentBuffer` | interface | `IReadOnlyComponentBuffer`1.cs` |
| `IReadOnlySimFrameCollection` | interface | `IReadOnlySimFrameCollection.cs` |
| `IReadOnlySimFrameComponentBuffers` | interface | `IReadOnlySimFrameComponentBuffers.cs` |
| `NativeComponentBuffer` | classe | `NativeComponentBuffer`1.cs` |
| `SelfDestructAuthorizationData` | struct | `SelfDestructAuthorizationData.cs` |
| `SimFrameCollection` | classe | `SimFrameCollection.cs` |
| `SimFrameComponentBuffers` | classe | `SimFrameComponentBuffers.cs` |
| `SimFrameComponentBuffersExtensions` | classe | `SimFrameComponentBuffersExtensions.cs` |
| `BufferMetrics` | classe | `SimFrameComponentBufferUsageMetrics.cs` |
| `SimFrameComponentBufferUsageMetrics` | classe | `SimFrameComponentBufferUsageMetrics.cs` |
| `StatusEffectData` | struct | `StatusEffectData.cs` |

### A.6 `Uncapped.Signals` (86 types)

**Namespace** : `Uncapped.Signals` — 84 fichiers, **86 types**, **0 absent** de
la documentation (LOT-03 : [`../../signals/`](../../signals/README.md)).

Dossier : `DiffableCs/RGame/Uncapped/Signals/`.

| Type | Genre | Fichier |
|---|---|---|
| `AddPresentationLabelSignal` | struct | `AddPresentationLabelSignal.cs` |
| `AnyRecommendedDeckSelectedSignal` | struct | `AnyRecommendedDeckSelectedSignal.cs` |
| `CapacityInitializedSignal` | struct | `CapacityInitializedSignal.cs` |
| `CapacityReleaseSignal` | struct | `CapacityReleaseSignal.cs` |
| `CinematicFinishedSignal` | classe | `CinematicFinishedSignal.cs` |
| `ClearRootedVFXSignal` | struct | `ClearRootedVFXSignal.cs` |
| `CosmeticArmyColorsLoadedSignal` | struct | `CosmeticArmyColorsLoadedSignal.cs` |
| `CountdownFinishedSignal` | struct | `CountdownFinishedSignal.cs` |
| `CycleLoadingScreenTipSignal` | struct | `CycleLoadingScreenTipSignal.cs` |
| `DebugDrawPopupTextSignal` | struct | `DebugDrawPopupTextSignal.cs` |
| `DragAndDropStartedSignal` | struct | `DragAndDropStartedSignal.cs` |
| `EmoteSignal` | struct | `EmoteSignal.cs` |
| `EnterCustomGameLobbySignal` | struct | `EnterCustomGameLobbySignal.cs` |
| `ExpansionBuiltSignal` | struct | `ExpansionBuiltSignal.cs` |
| `GameConnectionActionReceiveDelayed` | struct | `GameConnectionActionReceiveDelayed.cs` |
| `GameConnectionActionReceiveRestored` | struct | `GameConnectionActionReceiveRestored.cs` |
| `GameConnectionLost` | struct | `GameConnectionLost.cs` |
| `GameConnectionRestablished` | struct | `GameConnectionRestablished.cs` |
| `GameIntroCompletedSignal` | struct | `GameIntroCompletedSignal.cs` |
| `GameSpeedChangedSignal` | struct | `GameSpeedChangedSignal.cs` |
| `HealthComponentInitializedSignal` | struct | `HealthComponentInitializedSignal.cs` |
| `HealthPresenterInitializedSignal` | struct | `HealthPresenterInitializedSignal.cs` |
| `HideAbilityTooltipSignal` | struct | `HideAbilityTooltipSignal.cs` |
| `HideInGameUISignal` | struct | `HideInGameUISignal.cs` |
| `HideLoadingScreenSignal` | struct | `HideLoadingScreenSignal.cs` |
| `InGameUICreatedSignal` | struct | `InGameUICreatedSignal.cs` |
| `InsufficientResourcesSignal` | struct | `InsufficientResourcesSignal.cs` |
| `InvalidUnitPlacementSignal` | struct | `InvalidUnitPlacementSignal.cs` |
| `JoiningGameSignal` | struct | `JoiningGameSignal.cs` |
| `LightRequestSignal` | struct | `LightRequestSignal.cs` |
| `LoadedGameUISignal` | struct | `LoadedGameUISignal.cs` |
| `LocalArmyChangedSignal` | struct | `LocalArmyChangedSignal.cs` |
| `LooseAudioSignal` | struct | `LooseAudioSignal.cs` |
| `LooseVFXSignal` | struct | `LooseVFXSignal.cs` |
| `FlowState` | enum | `MainMenuEntryPopupFlowStateSignal.cs` |
| `MainMenuEntryPopupFlowStateSignal` | struct | `MainMenuEntryPopupFlowStateSignal.cs` |
| `MapLoadedSignal` | struct | `MapLoadedSignal.cs` |
| `PerspectiveArmyColorsChangedSignal` | struct | `PerspectiveArmyColorsChangedSignal.cs` |
| `PingStartInputSignal` | struct | `PingStartInputSignal.cs` |
| `PlayCinematicSignal` | struct | `PlayCinematicSignal.cs` |
| `PlayerCanIssueInputCommandsSignal` | struct | `PlayerCanIssueInputCommandsSignal.cs` |
| `PlayerMusicSelectionChangedSignal` | struct | `PlayerMusicSelectionChangedSignal.cs` |
| `PointerEndHoverPlayerDeckUnitSignal` | struct | `PointerEndHoverPlayerDeckUnitSignal.cs` |
| `PointerEndHoverUnitDeckSlotSignal` | struct | `PointerEndHoverUnitDeckSlotSignal.cs` |
| `PointerStartHoverPlayerDeckUnitSignal` | struct | `PointerStartHoverPlayerDeckUnitSignal.cs` |
| `PointerStartHoverUnitDeckSlotSignal` | struct | `PointerStartHoverUnitDeckSlotSignal.cs` |
| `PredictJoiningGameFailedSignal` | struct | `PredictJoiningGameFailedSignal.cs` |
| `PredictJoiningGameSignal` | struct | `PredictJoiningGameSignal.cs` |
| `PreviewMusicTrackChangedSignal` | struct | `PreviewMusicTrackChangedSignal.cs` |
| `PrewarmVFXSignal` | struct | `PrewarmVFXSignal.cs` |
| `QuitFTUESignal` | struct | `QuitFTUESignal.cs` |
| `ReadyToPlaySignal` | struct | `ReadyToPlaySignal.cs` |
| `RegisterEmoteSignal` | struct | `RegisterEmoteSignal.cs` |
| `RegisterKillStreakSignal` | struct | `RegisterKillStreakSignal.cs` |
| `RegisterTimelineSignal` | struct | `RegisterTimelineSignal.cs` |
| `ResetSystemsAndManagersSignal` | struct | `ResetSystemsAndManagersSignal.cs` |
| `RootedVFXSignal` | struct | `RootedVFXSignal.cs` |
| `SelectedArmyColorUnitSignal` | struct | `SelectedArmyColorUnitSignal.cs` |
| `SelectedBundleItemChangedSignal` | struct | `SelectedBundleItemChangedSignal.cs` |
| `SelectedProgressionRewardItemChangedSignal` | struct | `SelectedProgressionRewardItemChangedSignal.cs` |
| `ShowAbilityTooltipSignal` | struct | `ShowAbilityTooltipSignal.cs` |
| `ShowAbilityTooltipSignalSimple` | struct | `ShowAbilityTooltipSignalSimple.cs` |
| `ShowInGameUISignal` | struct | `ShowInGameUISignal.cs` |
| `ShowLoadingScreenSignal` | struct | `ShowLoadingScreenSignal.cs` |
| `SpawnPrefabSignal` | struct | `SpawnPrefabSignal.cs` |
| `SpraySignal` | struct | `SpraySignal.cs` |
| `SprayStartInputSignal` | struct | `SprayStartInputSignal.cs` |
| `StartFTUESignal` | struct | `StartFTUESignal.cs` |
| `ToggleDynamicResolutionTuningSignal` | struct | `ToggleDynamicResolutionTuningSignal.cs` |
| `UIBackSignal` | struct | `UIBackSignal.cs` |
| `UIHideInGameSelectorSignal` | struct | `UIHideInGameSelectorSignal.cs` |
| `UIIntelligenceBarVisibilitySignal` | struct | `UIIntelligenceBarVisibilitySignal.cs` |
| `UIModalPopupDisplay` | struct | `UIModalPopupDisplay.cs` |
| `UIObjectRequestSignal` | struct | `UIObjectRequestSignal`1.cs` |
| `UIPostGameFlowEndSignal` | struct | `UIPostGameFlowEndSignal.cs` |
| `PostGameScreens` | enum | `UIPostGameFlowSignal.cs` |
| `UIPostGameFlowSignal` | struct | `UIPostGameFlowSignal.cs` |
| `UIPostGamePGRewardDismissSignal` | struct | `UIPostGamePGRewardDismissSignal.cs` |
| `UIPostGamePGUnitChoicePopupSignal` | struct | `UIPostGamePGUnitChoicePopupSignal.cs` |
| `UIPostGamePGUnitChoiceSelectedSignal` | struct | `UIPostGamePGUnitChoiceSelectedSignal.cs` |
| `UIPostGamePopUpDismissSignal` | struct | `UIPostGamePopUpDismissSignal.cs` |
| `UIShopRewardUnlockContinueSignal` | struct | `UIShopRewardUnlockContinueSignal.cs` |
| `UIShopRewardUnlockEquipSignal` | struct | `UIShopRewardUnlockEquipSignal.cs` |
| `UITutorialBotMatchDialogDismissSignal` | struct | `UITutorialBotMatchDialogDismissSignal.cs` |
| `UnregisterEmoteSignal` | struct | `UnregisterEmoteSignal.cs` |
| `ValidatedLightSignal` | struct | `ValidatedLightSignal.cs` |

### A.7 `Uncapped.ObjectiveFramework` (119 types)

**Namespace** : `Uncapped.ObjectiveFramework` — 112 fichiers, **119 types**, **0 absent** de la documentation (LOT-05 : [`../../objectives/`](../../objectives/README.md)).

Dossiers : `DiffableCs/RGame/Uncapped/ObjectiveFramework/` (92 fichiers) et `DiffableCs/RGame.ObjectiveFramework/` (24 fichiers).

| Type | Genre | Fichier |
|---|---|---|
| `AbilityButtonMapping` | enum | `AbilityButtonMapping.cs` |
| `ArmyBuildExpansion` | classe | `ArmyBuildExpansion.cs` |
| `ArmyTechUp` | classe | `ArmyTechUp.cs` |
| `AttackMoveArmyToMarker` | classe | `AttackMoveArmyToMarker.cs` |
| `AttackMoveLastProducedUnitsToMarker` | classe | `AttackMoveLastProducedUnitsToMarker.cs` |
| `CameraToMapMarker` | classe | `CameraToMapMarker.cs` |
| `CleanUpHistory` | classe | `CleanUpHistory.cs` |
| `CleanUpStats` | classe | `CleanUpStats.cs` |
| `ConditionalExectuable` | classe | `ConditionalExectuable.cs` |
| `ConditionCheck` | classe | `ConditionCheck.cs` |
| `ConditionPrewarm` | classe | `ConditionPrewarm.cs` |
| `CounterUIController` | classe | `CounterUIController.cs` |
| `CurrentOutOfRequired` | classe | `CurrentOutOfRequired.cs` |
| `DeckRecommendationUIEnum` | enum | `DeckRecommendationUIEnum.cs` |
| `DestroyGameObject` | classe | `DestroyGameObject.cs` |
| `DynamicObjectiveDefinition` | classe | `DynamicObjectiveDefinition.cs` |
| `DynamicTutorialTipDefinition` | classe | `DynamicTutorialTipDefinition.cs` |
| `DynamicTutorialTipGroupDefinition` | classe | `DynamicTutorialTipGroupDefinition.cs` |
| `EndMainMenuTutorial` | classe | `EndMainMenuTutorial.cs` |
| `EnterObjective` | classe | `EnterObjective.cs` |
| `EnterOpponentObjective` | classe | `EnterOpponentObjective.cs` |
| `ExitObjective` | classe | `ExitObjective.cs` |
| `ExtractProductionUnit` | classe | `ExtractProductionUnit.cs` |
| `FindAbilityButton` | classe | `FindAbilityButton.cs` |
| `FindBuildUnitButton` | classe | `FindBuildUnitButton.cs` |
| `FloatingKeyboardKeyModel` | classe | `FloatingKeyboardKeyModel.cs` |
| `FloatingKeyboardKeyVM` | classe | `FloatingKeyboardKeyVM.cs` |
| `FocusFirePopupUI` | classe | `FocusFirePopupUI.cs` |
| `InvolvedUnitCache` | classe | `FocusFirePopupUI.cs` |
| `SimCommandCache` | struct | `FocusFirePopupUI.cs` |
| `FocusFirePopupUITrigger` | classe | `FocusFirePopupUITrigger.cs` |
| `FocusLastUnit` | classe | `FocusLastUnit.cs` |
| `FocusOnLocation` | classe | `FocusOnLocation.cs` |
| `GuardianShieldPopupUI` | classe | `GuardianShieldPopupUI.cs` |
| `GuardianShieldPopupUITrigger` | classe | `GuardianShieldPopupUITrigger.cs` |
| `HideCounterSquare` | classe | `HideCounterSquare.cs` |
| `HighlightAbilityFromUnitSelect` | classe | `HighlightAbilityFromUnitSelect.cs` |
| `HighlightCounterSquare` | classe | `HighlightCounterSquare.cs` |
| `HighlightDeckAbilitySlot` | classe | `HighlightDeckAbilitySlot.cs` |
| `HighlightDeckEdit` | classe | `HighlightDeckEdit.cs` |
| `HighlightTarget` | enum | `HighlightDeckEdit.cs` |
| `HighlightDeckRecommendationUIElement` | classe | `HighlightDeckRecommendationUIElement.cs` |
| `HighlightEquipFromUnitSelect` | classe | `HighlightEquipFromUnitSelect.cs` |
| `HighlightMainMenuButton` | classe | `HighlightMainMenuButton.cs` |
| `HighlightProvingGroundsReward` | classe | `HighlightProvingGroundsReward.cs` |
| `HighlightResourcesUI` | classe | `HighlightResourcesUI.cs` |
| `HighlightStyles` | classe | `HighlightStyles.cs` |
| `IContextValue` | interface | `IContextValue.cs` |
| `IExectuableMeta` | interface | `IExectuableMeta.cs` |
| `IObjectiveContextProvider` | interface | `IObjectiveContextProvider.cs` |
| `IObjectiveController` | interface | `IObjectiveController.cs` |
| `IObjectiveMeta` | interface | `IObjectiveMeta.cs` |
| `LocStringArgsContextValue` | classe | `LocStringArgsContextValue.cs` |
| `MainMenuButtonEnum` | enum | `MainMenuButtonEnum.cs` |
| `MarkFTUEFullyComplete` | classe | `MarkFTUEFullyComplete.cs` |
| `MarkMainMenuTutorialComplete` | classe | `MarkMainMenuTutorialComplete.cs` |
| `MenuObjectiveOwner` | classe | `MenuObjectiveOwner.cs` |
| `MenuObjectiveStepDefinition` | classe | `MenuObjectiveStepDefinition.cs` |
| `MissionDefinition` | classe | `MissionDefinition.cs` |
| `ObjectiveCanSkipEvent` | classe | `ObjectiveCanSkipEvent.cs` |
| `ObjectiveCompleteEvent` | classe | `ObjectiveCompleteEvent.cs` |
| `ObjectiveController` | classe | `ObjectiveController.cs` |
| `ObjectiveDefinition` | classe | `ObjectiveDefinition.cs` |
| `ObjectiveExtensions` | classe | `ObjectiveExtensions.cs` |
| `ObjectiveOnActivateEvent` | classe | `ObjectiveOnActivateEvent.cs` |
| `ObjectiveOnExitEvent` | classe | `ObjectiveOnExitEvent.cs` |
| `ObjectiveOwner` | classe | `ObjectiveOwner.cs` |
| `ObjectiveRuntimeData` | classe | `ObjectiveRuntimeData.cs` |
| `ObjectiveSkippedEvent` | classe | `ObjectiveSkippedEvent.cs` |
| `ObjectiveStartEvent` | classe | `ObjectiveStartEvent.cs` |
| `ObjectiveStatus` | enum | `ObjectiveStatus.cs` |
| `ObjectiveTaskExtension` | classe | `ObjectiveTaskExtension.cs` |
| `HighlightArrowDirection` | enum | `ObjectiveUIController.cs` |
| `ObjectiveUIController` | classe | `ObjectiveUIController.cs` |
| `ObjectiveUpdateNode` | classe | `ObjectiveUpdateNode.cs` |
| `OpponentObjectiveDefinition` | classe | `OpponentObjectiveDefinition.cs` |
| `UnitTypeProductionDef` | struct | `OpponentObjectiveDefinition.cs` |
| `PlayAudio` | classe | `PlayAudio.cs` |
| `PlayAudioContainer` | classe | `PlayAudioContainer.cs` |
| `ReleasePopup` | classe | `ReleasePopup.cs` |
| `RGameObjectiveUIController` | classe | `RGameObjectiveUIController.cs` |
| `SelectUnitFromUnitSelect` | classe | `SelectUnitFromUnitSelect.cs` |
| `SetAbilityButtonStateOverrides` | classe | `SetAbilityButtonStateOverrides.cs` |
| `SetAllowRangePreview` | classe | `SetAllowRangePreview.cs` |
| `SetArmyResources` | classe | `SetArmyResources.cs` |
| `SetRallyPoint` | classe | `SetRallyPoint.cs` |
| `SetTrackUnitsProduced` | classe | `SetTrackUnitsProduced.cs` |
| `SpawnUIGameObject` | classe | `SpawnUIGameObject.cs` |
| `SpawnUnitTypeOnMarker` | classe | `SpawnUnitTypeOnMarker.cs` |
| `TargetedPopupUIBase` | classe | `TargetedPopupUIBase.cs` |
| `TargetedPopupUIDependencies` | classe | `TargetedPopupUIDependencies.cs` |
| `TargetedPopupUIProperties` | struct | `TargetedPopupUIProperties.cs` |
| `TargetedPopupUITrigger` | classe | `TargetedPopupUITrigger.cs` |
| `TargetPopupUIDefinition` | classe | `TargetPopupUIDefinition.cs` |
| `TargetPopupUITypeEnum` | enum | `TargetPopupUITypeEnum.cs` |
| `TogglePlayerInputState` | classe | `TogglePlayerInputState.cs` |
| `TriggerAnnouncerEvent` | classe | `TriggerAnnouncerEvent.cs` |
| `TutorialTargetPopup` | classe | `TutorialTargetPopup.cs` |
| `TutorialTipHighlight` | classe | `TutorialTipHighlight.cs` |
| `TutorialTipHighlightElement` | enum | `TutorialTipHighlightElement.cs` |
| `TutorialTipPosition` | enum | `TutorialTipPosition.cs` |
| `UICounterSquareEnum` | enum | `UICounterSquareEnum.cs` |
| `UIElementFlag` | classe | `UIElementFlag.cs` |
| `UIFloatingKeyboardContextValue` | classe | `UIFloatingKeyboardContextValue.cs` |
| `ShowFloatingKeyboardState` | classe | `UIFloatingKeyboardDisplay.cs` |
| `UIFloatingKeyboardDisplay` | classe | `UIFloatingKeyboardDisplay.cs` |
| `WaitForInputState` | classe | `UIFloatingKeyboardDisplay.cs` |
| `UIFocusContextValue` | struct | `UIFocusContextValue.cs` |
| `UIFocusContextValues` | classe | `UIFocusContextValues.cs` |
| `UITutorialTipController` | classe | `UITutorialTipController.cs` |
| `UnloadUIObject` | classe | `UnloadUIObject.cs` |
| `UseHighlightArrowDirection` | classe | `UseHighlightArrowDirection.cs` |
| `WaitForAnyRecommendedDeckSelected` | classe | `WaitForAnyRecommendedDeckSelected.cs` |
| `WaitForAnyScreenTransition` | classe | `WaitForAnyScreenTransition.cs` |
| `WaitForArmyWin` | classe | `WaitForArmyWin.cs` |
| `WaitForScreenTransition` | classe | `WaitForScreenTransition.cs` |
| `WaitForUnitSpawn` | classe | `WaitForUnitSpawn.cs` |
| `WorldFocusContextValue` | classe | `WorldFocusContextValue.cs` |
| `ZipTie` | classe | `ZipTie.cs` |

### A.8 `Uncapped.AI` (22 types)

**Namespace** : `Uncapped.AI` — 22 fichiers, **22 types**, 2 absents de la documentation.

Dossier : `DiffableCs/RGame/Uncapped/AI/`. Déjà partiellement couvert par [`../../IA_Navigation_Collisions/03_profils_et_assets_ia.md`](../../IA_Navigation_Collisions/03_profils_et_assets_ia.md).

| Type | Genre | Fichier |
|---|---|---|
| `AIProfileObject` | classe | `AIProfileObject.cs` |
| `AIProfileOrganizer` | classe | `AIProfileOrganizer.cs` |
| `HQRule` | classe | `HQRule.cs` |
| `HQRuleEntries` | classe | `HQRuleEntries.cs` |
| `HQRuleGroup` | classe | `HQRuleGroup.cs` |
| `HQRuleInlineGroup` | classe | `HQRuleInlineGroup.cs` |
| `HQRules` | classe | `HQRules.cs` |
| `HQRuleSingle` | classe | `HQRuleSingle.cs` |
| `IRuleId` | interface | `IRuleId.cs` |
| `IRuleOrganizer` | interface | `IRuleOrganizer.cs` |
| `IRuleSet` | interface | `IRuleSet`2.cs` |
| `TacticalGroupRule` | classe | `TacticalGroupRule.cs` |
| `TacticalGroupRuleEntries` | classe | `TacticalGroupRuleEntries.cs` |
| `TacticalGroupRules` | classe | `TacticalGroupRules.cs` |
| `TacticalRuleGroup` | classe | `TacticalRuleGroup.cs` |
| `UnitAbilityRule` | classe | `UnitAbilityRule.cs` |
| `UnitAbilityRuleGroup` | classe | `UnitAbilityRuleGroup.cs` |
| `UnitAbilityRules` | classe | `UnitAbilityRules.cs` |
| `UnitRule` | classe | `UnitRule.cs` |
| `UnitRuleGroup` | classe | `UnitRuleGroup.cs` |
| `UnitRules` | classe | `UnitRules.cs` |
| `UnitRuleSingle` | classe | `UnitRuleSingle.cs` |

### A.9 `Uncapped.FogOfWar` (9 types)

**Namespace** : `Uncapped.FogOfWar` — 8 fichiers, **9 types** — **lot LOT-09** : 33 types (Fog of War + minimap + volumétrique) documentés dans [`../../fog_of_war/`](../../fog_of_war/README.md).

Dossier : `DiffableCs/RGame/Uncapped/FogOfWar/`.

| Type | Genre | Fichier |
|---|---|---|
| `Blur` | classe | `Blur.cs` |
| `BlurType` | enum | `BlurType.cs` |
| `FoWUnitData` | struct | `FogOfWarManager.cs` |
| `FogOfWarManager` | classe | `FogOfWarManager.cs` |
| `FogOfWarOverlayPass` | classe | `FogOfWarOverlayPass.cs` |
| `MapInfo` | struct | `MapInfo.cs` |
| `OverlayFogPreview` | classe | `OverlayFogPreview.cs` |
| `RefreshFogOfWarModeSignal` | struct | `RefreshFogOfWarModeSignal.cs` |
| `VisibilityRendererCompute` | classe | `VisibilityRendererCompute.cs` |

### A.10 `Uncapped.Extensions` (19 types)

**Namespace** : `Uncapped.Extensions` — 16 fichiers, **19 types**, 16 absents de la documentation.

Dossiers : `DiffableCs/RGame/Uncapped/Extensions/` et `DiffableCs/RGame.Util/Uncapped/Extensions/`.

| Type | Genre | Fichier |
|---|---|---|
| `ArrayExtensions` | classe | `ArrayExtensions.cs` |
| `BoundsExtensions` | classe | `BoundsExtensions.cs` |
| `CommonPbExtensions` | classe | `CommonPbExtensions.cs` |
| `CosmeticAssetExtensions` | classe | `CosmeticAssetExtensions.cs` |
| `DeepCloneHelper` | classe | `DeepCloneHelper.cs` |
| `EnumerableExtensions` | classe | `EnumerableExtensions.cs` |
| `GameObjectExtensions` | classe | `GameObjectExtensions.cs` |
| `GeometryUtilityExtensions` | classe | `GeometryUtilityExtensions.cs` |
| `SpherePlaneIntersection` | enum | `GeometryUtilityExtensions.cs` |
| `HitTestData` | classe | `HitTestData.cs` |
| `JobExtension` | classe | `JobExtension.cs` |
| `JsonArrayHelper` | classe | `JsonArrayHelper.cs` |
| `Wrapper` | classe | `JsonArrayHelper.cs` |
| `ListExtensions` | classe | `ListExtensions.cs` |
| `CRC32` | classe | `MathfExtensions.cs` |
| `MathfExtensions` | classe | `MathfExtensions.cs` |
| `RefLinqExtensions` | classe | `RefLinqExtensions.cs` |
| `RefLinqOfTypeParam` | struct | `RefLinqOfTypeParam`1.cs` |
| `TimelineExtensions` | classe | `TimelineExtensions.cs` |

### A.11 `Uncapped.Utils` (4 types)

**Namespace** : `Uncapped.Utils` — 4 fichiers, **4 types**, 2 absents de la documentation.

Dossier : `DiffableCs/RGame/Uncapped/Utils/`.

| Type | Genre | Fichier |
|---|---|---|
| `AbstractListenerStack` | classe | `AbstractListenerStack`1.cs` |
| `IListenerStack` | interface | `IListenerStack`1.cs` |
| `RGameListenerSet` | struct | `RGameListenerSet.cs` |
| `RGameMainListenerStack` | classe | `RGameMainListenerStack.cs` |

### A.12 `Uncapped.UI.Signals` (10 types)

**Namespace** : `Uncapped.UI.Signals` — 10 fichiers, **10 types**, 0 absents de la documentation.

Dossier : `DiffableCs/RGame/Uncapped/UI/Signals/`.

| Type | Genre | Fichier |
|---|---|---|
| `DisconnectQuitGameSignal` | struct | `DisconnectQuitGameSignal.cs` |
| `DismissAllUINotificationsSignal` | struct | `DismissAllUINotificationsSignal.cs` |
| `DismissUINotificationSignal` | struct | `DismissUINotificationSignal.cs` |
| `RestartFTUESignal` | struct | `RestartFTUESignal.cs` |
| `UIHideSpinnerDialogSignal` | struct | `UIHideSpinnerDialogSignal.cs` |
| `UINotificationDataSignal` | struct | `UINotificationDataSignal.cs` |
| `UIShowPurchaseErrorDialogSignal` | struct | `UIShowPurchaseErrorDialogSignal.cs` |
| `UIShowServerErrorDialogSignal` | struct | `UIShowServerErrorDialogSignal.cs` |
| `UIShowSimpleDialogSignal` | struct | `UIShowSimpleDialogSignal.cs` |
| `UIShowSpinnerDialogSignal` | struct | `UIShowSpinnerDialogSignal.cs` |

### A.13 `Uncapped.Lifecycle` (4 types)

**Namespace** : `Uncapped.Lifecycle` — 4 fichiers, **4 types**, 0 absents de la documentation.

Dossier : `DiffableCs/RGame.Interfaces/Uncapped/Lifecycle/` — contrat `ICreateHandler`/`IInitializeHandler`/`IReleaseHandler`/`IDestroyHandler`.

| Type | Genre | Fichier |
|---|---|---|
| `ICreateHandler` | interface | `ICreateHandler.cs` |
| `IDestroyHandler` | interface | `IDestroyHandler.cs` |
| `IInitializeHandler` | interface | `IInitializeHandler.cs` |
| `IReleaseHandler` | interface | `IReleaseHandler.cs` |

### A.14 `Uncapped.UI.DragAndDrop` (4 types)

**Namespace** : `Uncapped.UI.DragAndDrop` — 4 fichiers, **4 types**, 0 absents de la documentation.

Dossier : `DiffableCs/RGame/Uncapped/UI/DragAndDrop/`.

| Type | Genre | Fichier |
|---|---|---|
| `DragAndDropVM` | classe | `DragAndDropVM.cs` |
| `DraggableVM` | classe | `DraggableVM.cs` |
| `DragPreviewVM` | classe | `DragPreviewVM.cs` |
| `DropTargetVM` | classe | `DropTargetVM.cs` |

## A.15 Assets de l'ObjectiveFramework

Les `ScriptableObject` exportés partagent le GUID `dd44eea2348736c5433002f2f1066f5a`
(script factice) : on les identifie par le **`fileID` de `m_Script`**, qui est
propre à chaque `MonoScript` d'assembly.

Preuve : [`serveur/analysis/_audit_asset_signatures.py`](../../../serveur/analysis/_audit_asset_signatures.py)
(`--class <Nom>` liste les assets d'une classe).

| Classe | `fileID` de `m_Script` | Assets | Rôle |
|---|---|---:|---|
| `ObjectiveDefinition` | `868490889` | 136 | une étape d'objectif (titre, description, conditions, méta) |
| `DynamicTutorialTipDefinition` | `501694324` | 26 | tip déclenché par conditions, pointe vers un objectif |
| `MenuObjectiveStepDefinition` | `-444890791` | 22 | étape de tutoriel menu (highlighter + texte) |
| `DynamicTutorialTipGroupDefinition` | `579520227` | 16 | groupe de tips séquencés |
| `OpponentObjectiveDefinition` | `-1104367014` | 1 | objectif avec production d'unités adverses |
| **StateGraph** (Visual Scripting) | `-1457404357` (GUID `6eb707c…`, ≠ GUID du jeu) | 2 | `FTUEtutorial`, `MainMenuTutorial` |
| `ProvingGroundsDefinition` | `-569478085` | 2 | définition des Proving Grounds |
| `ObjectiveController` | `1646351328` | 1 | contrôleur de mission (`RGame/Content/FTUE/ObjectiveController.asset`) |
| `MissionDefinition` | `1070452320` | 1 | `DefaultFTUETutorialMission` |

**Total vérifié** : 136 + 26 + 22 + 16 + 1 + 2 + 2 + 1 + 1 = **207 assets**
structurants.

> **Correction LOT-05** : les 2 assets `fileID -1457404357` ne sont **pas** des
> `OpponentObjectiveDefinition` mais des `StateGraphAsset` Visual Scripting
> (GUID `6eb707c38b47581331543c5818683537`) : `FTUEtutorial` et
> `MainMenuTutorial`. Un comptage par fileID **seul** les confond ; utiliser le
> couple (fileID, GUID). Voir
> [`../../objectives/07_pieges_et_limites.md`](../../objectives/07_pieges_et_limites.md) §2.

Hors périmètre de ce total mais liés au même pipeline (déjà documentés dans
[`../../vfx/03_evenements_et_eventowner.md`](../../vfx/03_evenements_et_eventowner.md)) :

| Classe | `fileID` | Assets | Remarque |
|---|---|---:|---|
| `EventCollectionTable` | `848339417` | 1 | table des 34 `EventConfigAsset` |
| `EventConfigAsset` | `385062202` | 35 | 34 référencés par la table, 1 hors table |

**Preuve négative** : `MenuObjectiveStepDefinition` a **22** assets ; un
comptage par le champ `Highlighter:` en trouve 33 (faux positifs : une autre
classe utilise le même nom de champ). Utiliser le `fileID`, pas le nom de champ.

---

## A.16 `Uncapped` — 797 types non mentionnés, groupés par thème

`Uncapped` contient 1 607 types (dont `Uncapped.UI` séparé) ; **810** sont
mentionnés quelque part, **797** ne le sont pas. Le regroupement ci-dessous est
un **classement de travail** (heuristique sur le nom et le chemin), pas une
frontière de code.

| Thème | Types | Exemples |
|---|---:|---|
| Capacités et combat | 96 | `AbilityButtonActivationStatus`, `AbilityCostResult`, `AbilityDefinitionToProto`, `AbilityGroupType`, `AbilityGroupUIVisibilityState` — **lot LOT-04** : 118 types documentés dans [`../../abilities/`](../../abilities/README.md) |
| Config, définitions, prédicats | 81 | `ABTestingBotConfigDefinition`, `AIManagementConfigDefinition`, `AIPlayerNameManagementConfigDefinition`, `AIS_EnabledConfig`, `ActivateTransformLabelEventConfig` — **lot LOT-08** : 89 types documentés dans [`../../entity_config/`](../../entity_config/README.md) |
| Animation et playables | 36 | `AnimancerComponentClip`, `AnimancerPerfRig`, `AnimancerTestRig`, `AnimationEventHandle`, `AnimationEventLabelDelegate` — **lot LOT-06** : 51 types documentés dans [`../../animation/`](../../animation/README.md) |
| Unités et sélection | 43 | `AllUnitsIdleCondition`, `AllUnitsKilledCondition`, `BaseSelectionCircle`, `CollectionUnitItemModel`, `ControlGroupButtonAction` |
| Audio | 33 | `ActiveSoundEventSorter`, `AlertEventAnnouncerAudioPair`, `AudioChannelHelpers`, `AudioCollision`, `AudioContainerSourceComponent` — **lot LOT-07** : 79 types documentés dans [`../../audio/`](../../audio/README.md) |
| États, labels, présentation | 55 | `AIUpdateLabelDelegate`, `AutoPanState`, `BindingState`, `BoomStreakStateRequirement`, `CachedLabelSet` |
| Conditions et exigences | 59 | `ActiveQuestsFilter`, `AlertEventRequirementElement`, `AllQuestsFilter`, `AnyTechUpCondition`, `ArmyAllianceCondition` |
| Événements et contextes | 62 | `AlertContext`, `AlertEventCreator`, `AlertPingSignal`, `CadenceHandle`, `CameraShakeEventData` |
| Map, caméra, entrées | 19 | `AbstractBindButtonToInputAction`, `BindButtonToInputAction`, `BindToggleToInputAction`, `CameraFrustumRenderer`, `CameraOnLocation` |
| Réseau, joueurs, social | 12 | `AIRemoveAIArmyIdDelegate`, `AISmokeTestTwoVsTwoArmyToProto`, `ArmySizeBelowThreshold`, `ArmyToProto`, `FTUEArmyToProto` |
| Assets, pools, mémoire | 11 | `ConfirmationWidgetPool`, `EntityMemory`, `IPoolAllocator`, `IVariableLoader`, `ManagedLifecyclePoolAllocator` |
| Debug, profilage, tests | 20 | `ABTestingGroupDailyQuestGroup`, `ABTestingGroupDailyQuestIds`, `ABTestingGroupWeeklyQuestGroup`, `ABTestingGroupWeeklyQuestIds`, `ABTestingPGBotDifficultyAdjustmentsByGameMode` |
| Quêtes, progression | 2 | `QuestUtil`, `UIFTUERewardsScreen` |
| Utilitaires et maths | 26 | `AIUtility`, `ConfirmationColorHelper`, `DateTimeUtilities`, `EntitlementExtensions`, `EnumExtensions` |
| Hors thème (à reclasser lors du lot) | 242 | `AIDestroyDelegate`, `AIDestroyWorldDelegate`, `AIDifficultyCategory`, `AIFuzzyInfoBuffer`, `AIProvingGroundsProfile`, `AIS_JudgeLoginData`, `AISetLogCallBackDelegate`, `AISetLogFlagsDelegate` |

> Le total des lignes vaut 797 ; « hors thème » regroupe les types dont le nom ne porte pas de domaine évident (`HeadQuarters`, `BoolParam`, `MatchInformation`, `ExchangeRule`...).