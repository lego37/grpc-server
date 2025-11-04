namespace Uncapped;

[RequireComponent(typeof(ConfirmationWidgetPool))]
public class UnitSelector : MonoBehaviour, IAbilityInputHandler, IPlayerInputSubscriber
{
	[CompilerGenerated]
	private struct <>c__DisplayClass130_0
	{
		public UnitSelector <>4__this; //Field offset: 0x0
		public Unit currentFrameDoubleClickReferenceUnit; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class <FocusControlGroupRepeat>d__119 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UnitSelector <>4__this; //Field offset: 0x18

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
		public <FocusControlGroupRepeat>d__119(int <>1__state) { }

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
	private sealed class <HideSelectionBoxVisual>d__122 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UnitSelector <>4__this; //Field offset: 0x18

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
		public <HideSelectionBoxVisual>d__122(int <>1__state) { }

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
	private sealed class <UpdateProcess>d__93 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UnitSelector <>4__this; //Field offset: 0x18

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
		public <UpdateProcess>d__93(int <>1__state) { }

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

	[Flags]
	internal enum AbilityButtonActivationStatus
	{
		NotActive = 0,
		Pending = 1,
		Activated = 2,
	}

	private enum DeferredClickMode
	{
		None = 0,
		SingleClickOnMouseUp = 1,
		DoubleClickOnMouseUp = 2,
	}

	private class SelectionChangeHelper : SuspendedEventHelper
	{
		private class PlainSelectionSet : HashSet<UInt32>, IReadOnlySet<UInt32>, IReadOnlyCollection<UInt32>, IEnumerable<UInt32>, IEnumerable
		{

			public PlainSelectionSet(int capacity) { }

			public bool SetEquals(UnitSelectionSet unitSet) { }

			public void UnionWith(UnitSelectionSet unitSet) { }

		}

		private Unit _confirmerOverride; //Field offset: 0x18
		private UnitSelector _unitSelector; //Field offset: 0x20
		private UnitManager _unitManager; //Field offset: 0x28
		private PlainSelectionSet _oldSelectionSet; //Field offset: 0x30
		private UnitSelectionSet _newlySelectedUnits; //Field offset: 0x38

		public SelectionChangeHelper(UnitSelector unitSelector) { }

		private Unit DetermineConfirmer() { }

		public void ForceConfirmer(Unit unit) { }

		protected virtual void OnBeginSuspension() { }

		protected virtual void OnEndSuspension() { }

		protected virtual void OnRaiseEvent() { }

	}

	public const int MaxSelectedUnits = 800; //Field offset: 0x0
	public static ISet<Unit> EmptySelectionSet; //Field offset: 0x0
	[FormerlySerializedAs("cameraController")]
	[SerializeField]
	private CameraController _cameraController; //Field offset: 0x20
	[FormerlySerializedAs("doubleClickTime")]
	[Range(0, 1)]
	[SerializeField]
	private float _doubleClickTime; //Field offset: 0x28
	[SerializeField]
	private float _doubleClickDeltaThreshold; //Field offset: 0x2C
	[SerializeField]
	private float _dragSelectDeltaThreshold; //Field offset: 0x30
	private ControlGroupPanel _controlGroupPanel; //Field offset: 0x38
	private UnitManager _unitManager; //Field offset: 0x40
	private UIUnitSelectionBox _unitSelectionBox; //Field offset: 0x48
	private MapManager _mapManager; //Field offset: 0x50
	private ServiceManager _serverManager; //Field offset: 0x58
	private IUIPointerChecker _pointerChecker; //Field offset: 0x60
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x68
	private PlayerInputHandler _playerInputHandler; //Field offset: 0x70
	[CompilerGenerated]
	private EventHandler<SelectionChangedArgs> SelectionChanged; //Field offset: 0x78
	private SelectionChangeHelper _selectionChangeHelper; //Field offset: 0x80
	private UnitSelectionSet _previewSelectionSet; //Field offset: 0x88
	private UnitSelectionSet _selectionSet; //Field offset: 0x90
	private UnitSelectionSet _castingSet; //Field offset: 0x98
	private int _focusChaseControlGroup; //Field offset: 0xA0
	private Unit _repeatFocusUnit; //Field offset: 0xA8
	private CoroutineHandle _repeatControlGroupFocusHandle; //Field offset: 0xB0
	private Vector2 _startingPosition; //Field offset: 0xB4
	private Camera _camera; //Field offset: 0xC0
	private CommandPanel _commandPanel; //Field offset: 0xC8
	private ConfirmationWidgetPool _confirmationWidgetPool; //Field offset: 0xD0
	private WaypointManager _waypointManager; //Field offset: 0xD8
	private bool _hasCastOnce; //Field offset: 0xE0
	private bool _noDragUntilNextLeftClick; //Field offset: 0xE1
	private AbilityButtonActivationStatus[] _abilityButtonActivationStatuses; //Field offset: 0xE8
	private IAbilityCaster _hqAbilityCaster; //Field offset: 0xF0
	private IAbilityCaster _sprayCaster; //Field offset: 0xF8
	private IAbilityCaster _activeAbilityCaster; //Field offset: 0x100
	private ContextualAbilityCaster _contextualAbilityCaster; //Field offset: 0x108
	private AbilityCasterFactory _abilityCasterFactory; //Field offset: 0x110
	private bool _appendCommands; //Field offset: 0x118
	private bool _isDragging; //Field offset: 0x119
	private CoroutineHandle _pendingHideDragBox; //Field offset: 0x11C
	private Plane[] _frustumPlanes; //Field offset: 0x120
	private uint _doubleClickFirstClickReferenceUnitEntityId; //Field offset: 0x128
	private Vector2 _doubleClickFirstClickReferencePosition; //Field offset: 0x12C
	private Simulation _simulation; //Field offset: 0x138
	private CursorManager _cursorProvider; //Field offset: 0x140
	private bool _mouseOverFriendly; //Field offset: 0x148
	private bool _mouseOverEnemy; //Field offset: 0x149
	private Vector2 _currentPointerPosition; //Field offset: 0x14C
	private float _lastPointerUpTime; //Field offset: 0x154
	private Vector3 _currentPointerWorldPosition; //Field offset: 0x158
	private Vector2 _pointerDownPosition; //Field offset: 0x164
	private bool _isPointerDown; //Field offset: 0x16C
	private bool _isContextPointerDown; //Field offset: 0x16D
	private DeferredClickMode _deferredClickMode; //Field offset: 0x170
	private CoroutineHandle _update; //Field offset: 0x174
	private AudioManager _audioManager; //Field offset: 0x178
	private SignalRouter _signalRouter; //Field offset: 0x180
	private HitTestData _dragBoxData; //Field offset: 0x188
	[CompilerGenerated]
	private bool <ForceSelectAllUnitsOfSameType>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private Action<IUnitPlacementAbility> <PlacingPreviewChanged>k__BackingField; //Field offset: 0x198
	private IUnitPlacementAbility _currentPlacingPreview; //Field offset: 0x1A0

	public event EventHandler<SelectionChangedArgs> SelectionChanged
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public IAbilityCaster ActiveAbilityCaster
	{
		 get { } //Length: 8
	}

	private bool AllowInputHandling
	{
		private get { } //Length: 103
	}

	public bool AppendCommands
	{
		 get { } //Length: 8
		 set { } //Length: 137
	}

	public IUnitPlacementAbility CurrentPlacingPreview
	{
		 get { } //Length: 8
	}

	public bool ForceSelectAllUnitsOfSameType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsDragSelecting
	{
		 get { } //Length: 8
	}

	public bool MouseOverEnemy
	{
		 get { } //Length: 8
	}

	public bool MouseOverFriendly
	{
		 get { } //Length: 8
	}

	public Action<IUnitPlacementAbility> PlacingPreviewChanged
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public UnitSelectionSet PreviewSelection
	{
		 get { } //Length: 8
	}

	public UnitSelectionSet SelectedUnits
	{
		 get { } //Length: 8
	}

	private static UnitSelector() { }

	public UnitSelector() { }

	[CompilerGenerated]
	private void <ProcessClickSelect>g__HandleAsDoubleClick|130_1(ref <>c__DisplayClass130_0 unnamed_param_0) { }

	[CompilerGenerated]
	private void <ProcessClickSelect>g__HandleAsSingleClick|130_0(ref <>c__DisplayClass130_0 unnamed_param_0) { }

	private bool AbilityInProgress(IntKey<UnitType> unitType, SimCommand cmd, AbilityGroup abilityGroup) { }

	public void ActivateAbility(AbilityButton abilityButton, ButtonActivationInfo buttonActivationInfo) { }

	public bool ActuateControlGroup(int controlGroupId) { }

	[CompilerGenerated]
	public void add_SelectionChanged(EventHandler<SelectionChangedArgs> value) { }

	private void AddToPreviewSelection(uint entityId) { }

	private void AddToSelection(uint entityId) { }

	public void AssignSelectionToControlGroup(int controlGroupId, bool replaceExistingContents) { }

	private IDisposable BeginSelectionChange(bool playerInitiated) { }

	private void ClearAllSelection() { }

	private void ClearDrag() { }

	private void ClearPreviewSelection() { }

	private void ClearSelection() { }

	private void ClearSelectionStates() { }

	private void ConfirmSelection() { }

	private void CreateMinimapNotification(IAbilityCaster caster, Vector3 mapPosition) { }

	public bool DebugAllowSelectAll() { }

	private bool DebugAllowSelectionInReplay() { }

	private AbilityButtonActivationStatus DetermineButtonActivationStatus(AbilityCastType abilityButtonCastType, int buttonIndex) { }

	private bool EnqueueCasterCommand(CasterInputResult result) { }

	public void FocusControlGroup(int controlGroupId, bool repeatUntilCancel) { }

	public void FocusControlGroupCancel(int controlGroupId) { }

	private void FocusControlGroupCancel0(CallbackContext context) { }

	private void FocusControlGroupCancel1(CallbackContext context) { }

	private void FocusControlGroupCancel2(CallbackContext context) { }

	private void FocusControlGroupCancel3(CallbackContext context) { }

	private void FocusControlGroupCancel4(CallbackContext context) { }

	[IteratorStateMachine(typeof(<FocusControlGroupRepeat>d__119))]
	private IEnumerator<Single> FocusControlGroupRepeat() { }

	public IAbilityCaster get_ActiveAbilityCaster() { }

	private bool get_AllowInputHandling() { }

	public bool get_AppendCommands() { }

	public IUnitPlacementAbility get_CurrentPlacingPreview() { }

	[CompilerGenerated]
	public bool get_ForceSelectAllUnitsOfSameType() { }

	public bool get_IsDragSelecting() { }

	public bool get_MouseOverEnemy() { }

	public bool get_MouseOverFriendly() { }

	[CompilerGenerated]
	public Action<IUnitPlacementAbility> get_PlacingPreviewChanged() { }

	public UnitSelectionSet get_PreviewSelection() { }

	public UnitSelectionSet get_SelectedUnits() { }

	private UnitSelectionSet GetCasterSet(Vector3 worldPoint, UnitSelectionSet selectionSet, bool queuingCommand) { }

	private IAbilityCaster GetContextualCasterAndActivate() { }

	private bool HasMouseMovedOnlySlightly(Vector2 position1, Vector3 position2, float deltaThreshold) { }

	[IteratorStateMachine(typeof(<HideSelectionBoxVisual>d__122))]
	private IEnumerator<Single> HideSelectionBoxVisual() { }

	private bool HitTestAllUnits(Vector2 mousePos, Simulation sim, out Unit unit, bool isTarget = false) { }

	private bool HitTestFriendlyUnits(Vector2 mousePos, out Unit unit) { }

	public void Init(IGameDependenciesProvider deps, ServiceManager serverManager, CursorManager cursorProvider, UIUnitSelectionBox unitSelectionBox) { }

	public bool IsCurrentCursorOverTargetUI(GameObject target) { }

	public bool IsCurrentCursorOverUI() { }

	public bool IsTargeted(uint entityId) { }

	private bool IsUnitSelectionRelatedAbility(IAbilityCaster caster) { }

	public bool MouseOverAllUnit(Simulation sim, out Unit unit, bool isTarget = false) { }

	public void OnActuateControlGroup(int groupId) { }

	private void OnActuateControlGroup0(CallbackContext context) { }

	private void OnActuateControlGroup1(CallbackContext context) { }

	private void OnActuateControlGroup2(CallbackContext context) { }

	private void OnActuateControlGroup3(CallbackContext context) { }

	private void OnActuateControlGroup4(CallbackContext context) { }

	private void OnAppendSelectionToControlGroup1(CallbackContext context) { }

	private void OnAppendSelectionToControlGroup2(CallbackContext context) { }

	private void OnAppendSelectionToControlGroup3(CallbackContext context) { }

	private void OnAppendSelectionToControlGroup4(CallbackContext context) { }

	private void OnAssignSelectionToControlGroup1(CallbackContext context) { }

	private void OnAssignSelectionToControlGroup2(CallbackContext context) { }

	private void OnAssignSelectionToControlGroup3(CallbackContext context) { }

	private void OnAssignSelectionToControlGroup4(CallbackContext context) { }

	private void OnBuildReleaseChanged(BuildRelease buildRelease) { }

	private void OnCancelActiveAbility(CallbackContext context) { }

	protected void OnDestroy() { }

	protected void OnDisable() { }

	private void OnDisplayDependenciesCreated(InGameUICreatedSignal signal) { }

	protected void OnEnable() { }

	private void OnFocusControlGroup(int controlGroupId, CallbackContext context) { }

	private void OnFocusControlGroup0(CallbackContext context) { }

	private void OnFocusControlGroup1(CallbackContext context) { }

	private void OnFocusControlGroup2(CallbackContext context) { }

	private void OnFocusControlGroup3(CallbackContext context) { }

	private void OnFocusControlGroup4(CallbackContext context) { }

	private void OnFocusOnHQ(CallbackContext context) { }

	public void OnFocusOnHQ() { }

	private void OnForceSelectAllUnitsOfSameType(CallbackContext context) { }

	private void OnLocalArmyChanged(LocalArmyChangedSignal signal) { }

	private void OnPing(PingStartInputSignal pingSignal) { }

	private void OnPlayerPointerContextDown(CallbackContext context) { }

	private void OnPlayerPointerContextUp(CallbackContext context) { }

	private void OnPlayerPointerDown(CallbackContext context) { }

	private void OnPlayerPointerPosition(CallbackContext context) { }

	private void OnPlayerPointerUp(CallbackContext context) { }

	private void OnQueueCommands(CallbackContext context) { }

	private void OnSelectHQ(CallbackContext context) { }

	public void OnSelectHQ() { }

	private void OnSpray(SprayStartInputSignal _) { }

	public Vector3 PointerWorldPosition() { }

	public void PopActiveAbility() { }

	private ICommand ProcessActiveAbilityCast_Pointer(Vector2 eventData) { }

	public bool ProcessActiveAbilityCaster_Minimap(Vector3 mapPosition) { }

	private void ProcessClickSelect() { }

	public void ProcessContextualHover_Pointer(Vector2 mousePos) { }

	public void ProcessContextualRightClick_Minimap(Vector3 mapPosition) { }

	public void ProcessContextualRightClick_Pointer(Vector2 position) { }

	public void ReleaseAllWaypoints() { }

	[CompilerGenerated]
	public void remove_SelectionChanged(EventHandler<SelectionChangedArgs> value) { }

	private void RemoveFromSelection(uint entityId) { }

	private void RemoveSelection(IReadOnlyUnitSet units) { }

	private void ResetAbilityButtonActivationStatuses() { }

	private void SelectAllOnScreenUnitsOfType(Unit referenceUnit) { }

	public void set_AppendCommands(bool value) { }

	[CompilerGenerated]
	public void set_ForceSelectAllUnitsOfSameType(bool value) { }

	[CompilerGenerated]
	public void set_PlacingPreviewChanged(Action<IUnitPlacementAbility> value) { }

	public void SetPlacingPreview(IUnitPlacementAbility placing) { }

	private void SimEvent_GameCompleted(object sender, GameCompletedEventArgs eventData) { }

	private void SimEvent_SimulationShutdown(object sender, SimulationShutdownEventArgs args) { }

	private void Simulation_FrameUpdated(object sender, FrameUpdatedEventArgs args) { }

	private void Simulation_GameCreated(object sender, GameCreatedEventArgs e) { }

	private void Simulation_GamePresentationStarted() { }

	private bool TryGetContextualCaster(out IAbilityCaster abilityCaster) { }

	private bool TryGetReferenceUnit(ISet<UInt32> entityIds, out Unit referenceUnit) { }

	private override void Uncapped.IAbilityInputHandler.OnAbilityRepeatCastChange(AbilityButton button, ButtonActivationInfo buttonActivationInfo) { }

	private override void Uncapped.IAbilityInputHandler.OnActivateAbilityInputAction(AbilityButton button, ButtonActivationInfo buttonActivationInfo) { }

	private override void Uncapped.IPlayerInputSubscriber.SubscribeInputActions(PlayerInputHandler playerInputHandler) { }

	private override void Uncapped.IPlayerInputSubscriber.UnsubscribeInputActions(PlayerInputHandler playerInputHandler) { }

	private void UnitManager_LocalPlayerHQBirthed(object sender, UnitEventArgs args) { }

	private void UnitManager_UnitsDying(object sender, UnitEventArgs e) { }

	private AbilityButtonActivationStatus UpdateAbilityButtonActivationStatus(AbilityButton abilityButton) { }

	private void UpdateDragBoxSelection() { }

	private Unit UpdatePreviewSelection(Vector2 mousePosition) { }

	[IteratorStateMachine(typeof(<UpdateProcess>d__93))]
	private IEnumerator<Single> UpdateProcess() { }

	private void UpdateSelectionBoxExtents() { }

}

