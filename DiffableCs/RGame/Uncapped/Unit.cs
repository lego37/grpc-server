namespace Uncapped;

public class Unit : AbstractEventOwnerComponent, IEquatable<Unit>, IComparable<Unit>, IEventOwnerComponent, IInjectGameDependencies, IReleaseHandler, IEventOwner, IMultipleTransformsProvider, ITransformProvider
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MaterialPropertyEffectComponent, Boolean> <>9__94_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <AnyRenderMeshBoundingBoxesThat>b__94_0(MaterialPropertyEffectComponent r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass94_0
	{
		public Func<Bounds, Boolean> predicate; //Field offset: 0x10
		public Func<Renderer, Boolean> <>9__1; //Field offset: 0x18

		public <>c__DisplayClass94_0() { }

		internal bool <AnyRenderMeshBoundingBoxesThat>b__1(Renderer r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass97_0
	{
		public Func<BoundingSphere, Boolean> predicate; //Field offset: 0x10

		public <>c__DisplayClass97_0() { }

		internal bool <AnyRenderMeshBoundingSpheresThat>b__0(Renderer r) { }

	}

	[CompilerGenerated]
	private sealed class <GetConsolidatedEvents>d__121 : IEnumerable<UnitStateEvent>, IEnumerable, IEnumerator<UnitStateEvent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private UnitStateEvent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Unit <>4__this; //Field offset: 0x28
		private UnitStateEvent[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38
		private IntKey<EventCollection>[] <>7__wrap3; //Field offset: 0x40
		private int <>7__wrap4; //Field offset: 0x48

		private override UnitStateEvent System.Collections.Generic.IEnumerator<Uncapped.UnitStateEvent>.Current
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
		public <GetConsolidatedEvents>d__121(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<UnitStateEvent> System.Collections.Generic.IEnumerable<Uncapped.UnitStateEvent>.GetEnumerator() { }

		[DebuggerHidden]
		private override UnitStateEvent System.Collections.Generic.IEnumerator<Uncapped.UnitStateEvent>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal enum VFXColliderID
	{
		All = 0,
		Melee = 1,
		Ranged = 2,
	}

	private static readonly IReadOnlyList<EventOwnerComponent> EmptyEventOwnersList; //Field offset: 0x0
	public const uint InvalidEntityId = 4294967295; //Field offset: 0x0
	private UnitAnimationComponent[] _localAnimationComponents; //Field offset: 0x88
	[FormerlySerializedAs("teamId")]
	[FormerlySerializedAs("_initialTeamId")]
	[FormerlySerializedAs("_teamId")]
	[OnlyShowInSceneEdit]
	[SerializeField]
	private uint _initialArmyId; //Field offset: 0x90
	[OnlyShowInSceneEdit]
	public uint SpawnAs; //Field offset: 0x94
	[FormerlySerializedAs("rootMeshModel")]
	[FormerlySerializedAs("initialRootMeshModel")]
	[SerializeField]
	private GameObject _initialRootMeshModel; //Field offset: 0x98
	private List<PoolObject`1<GameObject>> _trackingSubmeshes; //Field offset: 0xA0
	[CompilerGenerated]
	private GameObject <CurrentRootMeshModel>k__BackingField; //Field offset: 0xA8
	private EventRunner[] _allEventRunner; //Field offset: 0xB0
	private int _eventRunnerCount; //Field offset: 0xB8
	private List<EventRunner> _pendingEventRunner; //Field offset: 0xC0
	private List<MaterialPropertyEffectComponent> _activeMaterialComponents; //Field offset: 0xC8
	public AssetReference FallbackSubmeshEvent; //Field offset: 0xD0
	public UnitStateEvent[] Events; //Field offset: 0xD8
	public IntKey<EventCollection>[] EventCollections; //Field offset: 0xE0
	public DragSelectionHitBoxType DragSelectionHitBox; //Field offset: 0xE8
	private HashSet<Collider> _activeClickColliders; //Field offset: 0xF0
	private List<Collider> _activeDragColliders; //Field offset: 0xF8
	private List<Collider> _activeMeleeHitVfxColliders; //Field offset: 0x100
	private List<Collider> _activeRangedHitVfxColliders; //Field offset: 0x108
	private List<Collider> _allHitVfxColliders; //Field offset: 0x110
	private MaterialPropertyEffectComponent _materialEffectComponent; //Field offset: 0x118
	private List<EventOwnerComponent> _subMeshEventOwners; //Field offset: 0x120
	private IInjectGameDependencies[] _injectDependenciesHandlers; //Field offset: 0x128
	private IInjectEventOwner[] _injectOwnerHandlers; //Field offset: 0x130
	private Dictionary<VisualEffect, PriorityQueue`2<Int32, Single>> _ownerActiveVisualEffect; //Field offset: 0x138
	private Vector3 _lastHitDirection; //Field offset: 0x140
	[CompilerGenerated]
	private uint <EntityId>k__BackingField; //Field offset: 0x14C
	private uint _fallbackArmyId; //Field offset: 0x150
	private EntityComponentBuffers _componentData; //Field offset: 0x158
	[CompilerGenerated]
	private bool <DeadToTheSim>k__BackingField; //Field offset: 0x160
	private EntityConfig _entityConfig; //Field offset: 0x168
	private Simulation _simulation; //Field offset: 0x170
	private ArmyColorsManager _armyColorsManager; //Field offset: 0x178
	private IGameDependenciesProvider _dependencies; //Field offset: 0x180
	private SelectionComponent _selectionComponent; //Field offset: 0x188

	public IReadOnlyList<Collider> ActiveDragboxColliders
	{
		 get { } //Length: 8
	}

	private RefLinqEnumerable<EventOwnerComponent, IReadOnlyListEnumerator`1<EventOwnerComponent>> AllChildEventOwners
	{
		private get { } //Length: 157
	}

	public virtual IEventOwnerAnimationComponent[] AnimationComponents
	{
		 get { } //Length: 8
	}

	public virtual uint ArmyId
	{
		 get { } //Length: 73
	}

	public virtual EntityComponentBuffers ComponentData
	{
		 get { } //Length: 8
	}

	public private GameObject CurrentRootMeshModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public internal bool DeadToTheSim
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public IGameDependenciesProvider Dependencies
	{
		 get { } //Length: 8
	}

	public override EntityConfig EntityConfig
	{
		 get { } //Length: 8
	}

	public private uint EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal EventTriggerRequirementCache EventTriggerRequirementCache
	{
		internal get { } //Length: 27
	}

	public bool HasSubmeshs
	{
		 get { } //Length: 73
	}

	public uint InitialArmyId
	{
		 get { } //Length: 7
	}

	public GameObject InitialRootMeshModel
	{
		 get { } //Length: 8
	}

	public virtual bool IsControlledBySim
	{
		 get { } //Length: 24
	}

	public bool IsHQ
	{
		 get { } //Length: 30
	}

	public virtual Vector3 LastHitDirection
	{
		 get { } //Length: 25
	}

	public virtual IReadOnlyList<MaterialPropertyEffectComponent> MaterialPropertyEffectComponent
	{
		 get { } //Length: 8
	}

	public virtual Vector3 MovementDirection
	{
		 get { } //Length: 305
	}

	public virtual uint SimEntityId
	{
		 get { } //Length: 23
	}

	public override IntKey<UnitType> UnitType
	{
		 get { } //Length: 109
	}

	private static Unit() { }

	public Unit() { }

	[CompilerGenerated]
	internal static InteractionType <HandleAbilityAckEvent>g__ToOrientation|112_0(AbilityGroupType abilityType) { }

	public void AddSubmesh(GameObject subMesh) { }

	public void AddSubmesh(PoolObject<GameObject> subMesh) { }

	public bool AnyRenderMeshBoundingBoxesThat(Func<Bounds, Boolean> predicate) { }

	public bool AnyRenderMeshBoundingSpheresThat(Func<BoundingSphere, Boolean> predicate) { }

	public virtual void BuildLocalDataCache() { }

	public override int CompareTo(Unit other) { }

	public void DisplayAsStickyTarget() { }

	public void DisplayAsTargeted(AbilityGroup abilityGroup) { }

	public void DisplayAsTargeted(ConfirmationColor confirmationColor) { }

	public static void Encapsulate(ref BoundingSphere toGrow, BoundingSphere toAbsorb) { }

	public void EnsureEventCacheIsSet() { }

	public override bool Equals(Unit other) { }

	public virtual bool Equals(object other) { }

	public IReadOnlyList<Collider> get_ActiveDragboxColliders() { }

	private RefLinqEnumerable<EventOwnerComponent, IReadOnlyListEnumerator`1<EventOwnerComponent>> get_AllChildEventOwners() { }

	public virtual IEventOwnerAnimationComponent[] get_AnimationComponents() { }

	public virtual uint get_ArmyId() { }

	public virtual EntityComponentBuffers get_ComponentData() { }

	[CompilerGenerated]
	public GameObject get_CurrentRootMeshModel() { }

	[CompilerGenerated]
	public bool get_DeadToTheSim() { }

	public IGameDependenciesProvider get_Dependencies() { }

	public override EntityConfig get_EntityConfig() { }

	[CompilerGenerated]
	public uint get_EntityId() { }

	internal EventTriggerRequirementCache get_EventTriggerRequirementCache() { }

	public bool get_HasSubmeshs() { }

	public uint get_InitialArmyId() { }

	public GameObject get_InitialRootMeshModel() { }

	public virtual bool get_IsControlledBySim() { }

	public bool get_IsHQ() { }

	public virtual Vector3 get_LastHitDirection() { }

	public virtual IReadOnlyList<MaterialPropertyEffectComponent> get_MaterialPropertyEffectComponent() { }

	public virtual Vector3 get_MovementDirection() { }

	public virtual uint get_SimEntityId() { }

	public override IntKey<UnitType> get_UnitType() { }

	public Bounds GetCompositeColliderBoundingBox() { }

	public BoundingSphere GetCompositeColliderBoundingSphere() { }

	public Bounds GetCompositeRenderMeshBoundingBox() { }

	public BoundingSphere GetCompositeRenderMeshBoundingSphere() { }

	[IteratorStateMachine(typeof(<GetConsolidatedEvents>d__121))]
	public IEnumerable<UnitStateEvent> GetConsolidatedEvents() { }

	public virtual int GetHashCode() { }

	public List<Collider> GetHitVFXColliders(VFXColliderID id) { }

	public virtual List<Transform> GetTransformsByLabel(IntKey<TransformLabel> transformLabel, bool required = true) { }

	public Bounds GetUnitRadiusBoundingBox() { }

	public BoundingSphere GetUnitRadiusBoundingSphere(bool centerAtFeet = false) { }

	private PriorityQueue<Int32, Single> GetVFXHandle(VisualEffect vfx) { }

	public void HandleAbilityAckEvent(AbilityGroupType abilityType, Vector3 targetLocation) { }

	public virtual void HandleLabelChange() { }

	public void HandleStateTransition(EntityState previousState, EntityState newState) { }

	public bool HasSubmesh(IEnumerable<UnitStateEvent> events) { }

	public bool HasSubmesh(IntKey<EventCollection>[] tableEntries) { }

	public void Initialize(EntityConfig entityConfig) { }

	public void InitializeForPreviewPresentation() { }

	public void InitializeForSim(StaticGameData staticGameData, uint entityId, IReadOnlySimFrameComponentBuffers currentFrameBuffers) { }

	public void InitializeForUIPresentation(EntityConfig entityConfig) { }

	public override void InjectDependencies(IGameDependenciesProvider deps) { }

	public override void InjectOwner() { }

	public bool IsViewableFrom(Camera camera) { }

	public void MarkEventRequireRefresh() { }

	protected void OnDestroy() { }

	public virtual int OwnerPlayVFX(VisualEffectManager visualEffectManager, VisualEffect vfx, Vector3 position, Quaternion rotation, Transform attachToParent, CosmeticArmyColors armyColors, bool worldPositionStays) { }

	public void PlayTargetConfirmationEffect(ConfirmationColor confirmationColor) { }

	public void PlayTargetConfirmationEffect(AbilityGroup abilityGroup) { }

	internal static void PopulateActiveDragboxColliders(ColliderFilter[] inputColliders, ref List<Collider>& dragboxColliders, ref HashSet<Collider>& activeClick, ref List<Collider>& allHitVfx, ref List<Collider>& activeMeleeHitVfx, ref List<Collider>& activeRangeHitVfx) { }

	public void RebuildEventComponents() { }

	internal void RegisterCachedEvents(EventTriggerRequirementCache eventCache) { }

	public void RegisterEvent(IntKey<EventCollection> eventKey) { }

	public void RegisterEvents(Unit templateUnit, IntKey<EventCollection>[] cosmeticEvents) { }

	public void ReleaseFromSim() { }

	[CompilerGenerated]
	private void set_CurrentRootMeshModel(GameObject value) { }

	[CompilerGenerated]
	internal void set_DeadToTheSim(bool value) { }

	[CompilerGenerated]
	private void set_EntityId(uint value) { }

	public virtual void SetCosmeticArmyColors(IntKey<CosmeticItem> armyColors) { }

	private void SetPerspectiveArmyColors(uint armyID) { }

	internal void SetRootModelMesh(GameObject newModel) { }

	public virtual string ToString() { }

	private void TrackVFXHandle(VisualEffect vfx, int handle) { }

	public void TriggerAnimationsForState(EntityState initialAnimationState) { }

	public void TriggerInteraction() { }

	public void TriggerKillStreakEvents() { }

	public void TriggerStateEvents(EntityState toState) { }

	public virtual void TriggerTimelineEvent(IntKey<PresentationLabel> presentationLabel) { }

	public void TriggerTimelineEventWithContextData(IntKey<PresentationLabel> presentationLabel, IContextData contextData) { }

	public static void TriggerUnitHitsAnother(Unit attacker, Unit victim, bool hitByProjectile, IReadOnlySimFrameComponentBuffers currentFrameBuffers) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	public void UpdateCosmeticArmyColors() { }

	public void UpdatePerspectiveColors() { }

}

