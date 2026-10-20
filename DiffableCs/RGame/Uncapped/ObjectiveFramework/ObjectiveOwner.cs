namespace Uncapped.ObjectiveFramework;

[Inspectable]
public class ObjectiveOwner : IEventOwner, IMultipleTransformsProvider, ITransformProvider, IObjectiveContextProvider
{
	[CompilerGenerated]
	private sealed class <CleanUpTaskHistory>d__46 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectiveOwner <>4__this; //Field offset: 0x20
		public bool instant; //Field offset: 0x28
		private Enumerator<ObjectiveDefinition, AsyncOperationHandle<GameObject>> <>7__wrap1; //Field offset: 0x30
		private KeyValuePair<ObjectiveDefinition, AsyncOperationHandle`1<GameObject>> <objective>5__3; //Field offset: 0x70
		private UIContainer <animation>5__4; //Field offset: 0x98

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <CleanUpTaskHistory>d__46(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <EnterObjective>d__47 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectiveOwner <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <EnterObjective>d__47(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <ExitObjective>d__49 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectiveOwner <>4__this; //Field offset: 0x20
		public ObjectiveStatus exitingStatus; //Field offset: 0x28
		public bool skip; //Field offset: 0x2C

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <ExitObjective>d__49(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <LoadAsset>d__44 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectiveOwner <>4__this; //Field offset: 0x20
		private AsyncOperationHandle<GameObject> <taskhandle>5__2; //Field offset: 0x28
		private AsyncOperationHandle<String> <titleLocHandle>5__3; //Field offset: 0x48

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <LoadAsset>d__44(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <PreEnterCleanUp>d__45 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectiveOwner <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <PreEnterCleanUp>d__45(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <ProcessReady>d__39 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public ObjectiveOwner <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <ProcessReady>d__39(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <UpdateActiveTask>d__53 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectiveOwner <>4__this; //Field offset: 0x20
		private AsyncOperationHandle<String> <descLocHandle>5__2; //Field offset: 0x28
		private UIContainer <uicontainer>5__3; //Field offset: 0x48
		private TMP_Text <tmpText>5__4; //Field offset: 0x50
		private AsyncOperationHandle<String> <altDescLocHandle>5__5; //Field offset: 0x58

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <UpdateActiveTask>d__53(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private IGameDependenciesProvider _deps; //Field offset: 0x10
	private IObjectiveController _objectiveController; //Field offset: 0x18
	private ObjectiveUIController _objectiveUIController; //Field offset: 0x20
	private Dictionary<ObjectiveDefinition, ObjectiveRuntimeData> _objectiveRuntimeData; //Field offset: 0x28
	private Dictionary<ObjectiveDefinition, AsyncOperationHandle`1<GameObject>> _objectiveHistory; //Field offset: 0x30
	private ObjectiveDefinition _activeObjective; //Field offset: 0x38
	private AudioOwner _audioOwner; //Field offset: 0x40
	private AsyncOperationHandle<GameObject> _rangePreview; //Field offset: 0x48
	private AsyncOperationHandle<GameObject> _hoverObject; //Field offset: 0x68
	private AsyncOperationHandle<GameObject> _uiOnLocation; //Field offset: 0x88
	private string _titleHandle; //Field offset: 0xA8
	private string _descHandle; //Field offset: 0xB0
	private int _onEnterSimFrame; //Field offset: 0xB8
	private bool _showRangePreview; //Field offset: 0xBC
	private IAbilityCaster _activeAbilityCaster; //Field offset: 0xC0
	private Camera _uiCamera; //Field offset: 0xC8
	private SignalRouter _signalRouter; //Field offset: 0xD0
	private GameMode _gameMode; //Field offset: 0xD8
	private EventHandleManager _eventHandleManager; //Field offset: 0xE0
	private HashSet<GameObject> _dynamicGameObject; //Field offset: 0xE8
	private HashSet<ObjectiveMetaID> _completedObjectiveMeta; //Field offset: 0xF0
	private CoroutineHandle _readyToStartHandle; //Field offset: 0xF8
	[CompilerGenerated]
	private Id <EventOwnerId>k__BackingField; //Field offset: 0xFC
	private EventContext _eventContext; //Field offset: 0x100
	private UIFocusContextValues _focusInfo; //Field offset: 0x108
	private WorldFocusContextValue _worldFocusInfo; //Field offset: 0x110
	private UIFloatingKeyboardContextValue _floatingKeyboardInfo; //Field offset: 0x118
	private LocStringArgsContextValue _locStringArgsInfo; //Field offset: 0x120

	public AudioOwner AudioOwner
	{
		 get { } //Length: 5
	}

	public IGameDependenciesProvider Dependencies
	{
		 get { } //Length: 5
	}

	public override Id EventOwnerId
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public ObjectiveUIController ObjectiveUIController
	{
		 get { } //Length: 5
	}

	private override AimingRotationComponent Uncapped.IEventOwner.AimingRotationComponent
	{
		private get { } //Length: 62
	}

	private override IEventOwnerAnimationComponent[] Uncapped.IEventOwner.AnimationComponents
	{
		private get { } //Length: 62
	}

	private override IntKey<CosmeticItem> Uncapped.IEventOwner.ArmyColorsKey
	{
		private get { } //Length: 62
	}

	private override uint Uncapped.IEventOwner.ArmyId
	{
		private get { } //Length: 110
	}

	private override AudioOwner Uncapped.IEventOwner.AudioOwner
	{
		private get { } //Length: 5
	}

	private override EntityComponentBuffers Uncapped.IEventOwner.ComponentData
	{
		private get { } //Length: 62
	}

	private override Color Uncapped.IEventOwner.HealthbarArmyColor
	{
		private get { } //Length: 62
	}

	private override bool Uncapped.IEventOwner.IsControlledBySim
	{
		private get { } //Length: 3
	}

	private override Vector3 Uncapped.IEventOwner.LastHitDirection
	{
		private get { } //Length: 62
	}

	private override IReadOnlyList<MaterialPropertyEffectComponent> Uncapped.IEventOwner.MaterialPropertyEffectComponent
	{
		private get { } //Length: 62
	}

	private override Vector3 Uncapped.IEventOwner.MovementDirection
	{
		private get { } //Length: 62
	}

	private override PlayableDirector Uncapped.IEventOwner.PlayableDirector
	{
		private get { } //Length: 3
	}

	private override PresentationEventReceiver Uncapped.IEventOwner.PresentationEventReceiver
	{
		private get { } //Length: 62
	}

	private override uint Uncapped.IEventOwner.SimEntityId
	{
		private get { } //Length: 6
	}

	private override Transform Uncapped.IEventOwner.Transform
	{
		private get { } //Length: 3
	}

	private override LocStringArgsContextValue Uncapped.ObjectiveFramework.IObjectiveContextProvider.LocStringArgsContext
	{
		private get { } //Length: 8
	}

	private override UIFloatingKeyboardContextValue Uncapped.ObjectiveFramework.IObjectiveContextProvider.UIFloatingKeyboardContext
	{
		private get { } //Length: 8
	}

	private override UIFocusContextValues Uncapped.ObjectiveFramework.IObjectiveContextProvider.UIFocusContext
	{
		private get { } //Length: 8
	}

	private override WorldFocusContextValue Uncapped.ObjectiveFramework.IObjectiveContextProvider.WorldFocusContext
	{
		private get { } //Length: 8
	}

	public ObjectiveOwner() { }

	public void ActivateObjective(ObjectiveDefinition objective) { }

	public void ArmyTechUp(uint armyId, AbilityGroup abilityGroup) { }

	public void AttackMove(MapMarkerDef mapMarkerDef, uint armyId, uint perspectiveArmyId) { }

	public void AttackMoveUnitsToTarget(MapMarkerDef targetMapMarker, uint perspectiveArmyId, Dictionary<IntKey`1<UnitType>, List`1<UInt32>> unitList) { }

	public void BuildExpansion(uint asArmId) { }

	public bool CameraAtTarget(MapMarkerDef cameraTarget) { }

	public bool CheckConditions(Condition[] conditions) { }

	public void CheckObjectiveProgressConditionMet() { }

	public void CleanUp() { }

	public void CleanUpStats() { }

	[IteratorStateMachine(typeof(<CleanUpTaskHistory>d__46))]
	public IEnumerator CleanUpTaskHistory(bool instant) { }

	public void DespawnAllObject() { }

	public void DespawnObject(GameObject objToDestroy) { }

	public void EnableReadyButton() { }

	private void EndGameCleanUp() { }

	[IteratorStateMachine(typeof(<EnterObjective>d__47))]
	public IEnumerator EnterObjective() { }

	private void ExecuteObjectiveEventMeta() { }

	[IteratorStateMachine(typeof(<ExitObjective>d__49))]
	public IEnumerator ExitObjective(ObjectiveStatus exitingStatus, bool skip) { }

	public AudioOwner get_AudioOwner() { }

	public IGameDependenciesProvider get_Dependencies() { }

	[CompilerGenerated]
	public override Id get_EventOwnerId() { }

	public ObjectiveUIController get_ObjectiveUIController() { }

	public ObjectiveStatus GetObjectiveStatus() { }

	private void HandleModalPopupDisplay(UIModalPopupDisplay data) { }

	public void HideCounterUIHighlight() { }

	public void HighlightCounter(UICounterSquareEnum side) { }

	public void Init(Camera uiCamera, IMenuDependenciesProvider menuDeps, IGameDependenciesProvider gameDeps, IObjectiveController objectiveController) { }

	[IteratorStateMachine(typeof(<LoadAsset>d__44))]
	public IEnumerator LoadAsset() { }

	private void ObjectiveCleanUp(ObjectiveStatus exitingStatus) { }

	private void OnReady() { }

	public void PanCamera(MapMarkerDef cameraTarget) { }

	public void PlayObjectiveAudio(AudioContainer ao) { }

	[IteratorStateMachine(typeof(<PreEnterCleanUp>d__45))]
	public IEnumerator PreEnterCleanUp() { }

	public void PrewarmConditions(Condition[] conditions) { }

	public void ProcessLateUpdate() { }

	[IteratorStateMachine(typeof(<ProcessReady>d__39))]
	protected IEnumerator<Single> ProcessReady() { }

	[CompilerGenerated]
	public override void set_EventOwnerId(Id value) { }

	public void SetConditionalTrackProducedUnits(bool val) { }

	public void SetPlayerInputEnabled(bool enable) { }

	public void SetRallyPoint(uint asArmId, MapMarkerDef mapMarkerDef) { }

	public void SetResources(uint armyId, int primary, int secondary) { }

	public void SetShowRangePreview(bool val) { }

	private void Simulation_GameCompletedEvent(object sender, GameCompletedEventArgs e) { }

	private void Simulation_ShutDownEvent(object sender, SimulationShutdownEventArgs e) { }

	public GameObject SpawnObject(GameObject obj, Transform parent) { }

	public void SpawnUnit(IntKey<UnitType> unitType, MapMarkerDef mapMarkerDef, uint armyId, int count) { }

	private override AimingRotationComponent Uncapped.IEventOwner.get_AimingRotationComponent() { }

	private override IEventOwnerAnimationComponent[] Uncapped.IEventOwner.get_AnimationComponents() { }

	private override IntKey<CosmeticItem> Uncapped.IEventOwner.get_ArmyColorsKey() { }

	private override uint Uncapped.IEventOwner.get_ArmyId() { }

	private override AudioOwner Uncapped.IEventOwner.get_AudioOwner() { }

	private override EntityComponentBuffers Uncapped.IEventOwner.get_ComponentData() { }

	private override Color Uncapped.IEventOwner.get_HealthbarArmyColor() { }

	private override bool Uncapped.IEventOwner.get_IsControlledBySim() { }

	private override Vector3 Uncapped.IEventOwner.get_LastHitDirection() { }

	private override IReadOnlyList<MaterialPropertyEffectComponent> Uncapped.IEventOwner.get_MaterialPropertyEffectComponent() { }

	private override Vector3 Uncapped.IEventOwner.get_MovementDirection() { }

	private override PlayableDirector Uncapped.IEventOwner.get_PlayableDirector() { }

	private override PresentationEventReceiver Uncapped.IEventOwner.get_PresentationEventReceiver() { }

	private override uint Uncapped.IEventOwner.get_SimEntityId() { }

	private override Transform Uncapped.IEventOwner.get_Transform() { }

	private override void Uncapped.IEventOwner.HandleLabelChange() { }

	private override int Uncapped.IEventOwner.OwnerPlayVFX(VisualEffectManager visualEffectManager, VisualEffect vfx, Vector3 position, Quaternion rotation, Transform attachToParent, CosmeticArmyColors armyColors, bool worldPositionStays) { }

	private override void Uncapped.IEventOwner.TriggerTimelineEvent(IntKey<PresentationLabel> presentationLabel) { }

	private override List<Transform> Uncapped.IMultipleTransformsProvider.GetTransformsByLabel(IntKey<TransformLabel> transformLabel, bool required) { }

	private override Transform Uncapped.ITransformProvider.GetTransformByLabel(IntKey<TransformLabel> transformLabel, bool required) { }

	private override LocStringArgsContextValue Uncapped.ObjectiveFramework.IObjectiveContextProvider.get_LocStringArgsContext() { }

	private override UIFloatingKeyboardContextValue Uncapped.ObjectiveFramework.IObjectiveContextProvider.get_UIFloatingKeyboardContext() { }

	private override UIFocusContextValues Uncapped.ObjectiveFramework.IObjectiveContextProvider.get_UIFocusContext() { }

	private override WorldFocusContextValue Uncapped.ObjectiveFramework.IObjectiveContextProvider.get_WorldFocusContext() { }

	[IteratorStateMachine(typeof(<UpdateActiveTask>d__53))]
	public IEnumerator UpdateActiveTask() { }

}

