namespace Uncapped;

public class UnitManager
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_0
	{
		public IntKey<UnitType> workerTypeKey; //Field offset: 0x10
		public UnitManager <>4__this; //Field offset: 0x18

		public <>c__DisplayClass35_0() { }

		internal void <PrewarmUnitPool>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass35_1
	{
		public IntKey<UnitType> unitTypeKey; //Field offset: 0x10
		public int numberToInstantiate; //Field offset: 0x14
		public EntityConfig config; //Field offset: 0x18
		public int numberOfProjectilePerUnit; //Field offset: 0x20
		public <>c__DisplayClass35_0 CS$<>8__locals1; //Field offset: 0x28

		public <>c__DisplayClass35_1() { }

		internal void <PrewarmUnitPool>b__1() { }

	}

	private UnitSet _units; //Field offset: 0x10
	private EntityIdSet _entitiesPendingCreation; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"unit", "priorState", "newState"}])]
	private List<ValueTuple`3<Unit, EntityState, EntityState>> _unitStateCache; //Field offset: 0x20
	private EntityIdSet _resourceThresholdWarnings; //Field offset: 0x28
	private EntityIdSet _unitsOutOfResources; //Field offset: 0x30
	private float _alertResourceThreshold; //Field offset: 0x38
	[CompilerGenerated]
	private float <DeathRagdollPercentage>k__BackingField; //Field offset: 0x3C
	private Simulation _simulation; //Field offset: 0x40
	private StaticGameData _staticGameData; //Field offset: 0x48
	private UnitPresentationFactory _unitFactory; //Field offset: 0x50
	private SignalRouter _signalRouter; //Field offset: 0x58
	private ArmyColorsManager _armyColorManager; //Field offset: 0x60
	private IGameDependenciesProvider _dependencies; //Field offset: 0x68
	private Dictionary<UInt32, UnitLoadedResultCache> _unitLoadResultCache; //Field offset: 0x70
	[CompilerGenerated]
	private EventHandler<UnitEventArgs> UnitsInitialized; //Field offset: 0x78
	[CompilerGenerated]
	private EventHandler<UnitEventArgs> UnitsDying; //Field offset: 0x80
	[CompilerGenerated]
	private EventHandler<UnitEventArgs> UnitsReleased; //Field offset: 0x88
	[CompilerGenerated]
	private EventHandler<UnitResourceEventArgs> UnitResourceThreshold; //Field offset: 0x90
	[CompilerGenerated]
	private EventHandler<UnitResourceEventArgs> UnitResourceDepleted; //Field offset: 0x98
	private UnitSet _presentationOnlyUnits; //Field offset: 0xA0

	public event EventHandler<UnitResourceEventArgs> UnitResourceDepleted
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public event EventHandler<UnitResourceEventArgs> UnitResourceThreshold
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public event EventHandler<UnitEventArgs> UnitsDying
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public event EventHandler<UnitEventArgs> UnitsInitialized
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public event EventHandler<UnitEventArgs> UnitsReleased
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public private float DeathRagdollPercentage
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public IReadOnlyUnitSet Units
	{
		 get { } //Length: 5
	}

	public UnitManager() { }

	[CompilerGenerated]
	public void add_UnitResourceDepleted(EventHandler<UnitResourceEventArgs> value) { }

	[CompilerGenerated]
	public void add_UnitResourceThreshold(EventHandler<UnitResourceEventArgs> value) { }

	[CompilerGenerated]
	public void add_UnitsDying(EventHandler<UnitEventArgs> value) { }

	[CompilerGenerated]
	public void add_UnitsInitialized(EventHandler<UnitEventArgs> value) { }

	[CompilerGenerated]
	public void add_UnitsReleased(EventHandler<UnitEventArgs> value) { }

	[CompilerGenerated]
	public float get_DeathRagdollPercentage() { }

	public IReadOnlyUnitSet get_Units() { }

	private bool HasStreakRequirement(UnitStateEvent unitStateEvent) { }

	public void Init(UnitPresentationFactory unitFactory, Simulation simulation, StaticGameData staticGameData, IGameDependenciesProvider deps) { }

	public void LoadUnit(IntKey<UnitType> unitTypeKey, SimDeck deck, uint armyId) { }

	private void OnCosmeticArmyColorsLoaded(CosmeticArmyColorsLoadedSignal signal) { }

	private void OnPerspectiveArmyColorsChanged(PerspectiveArmyColorsChangedSignal signal) { }

	private void OnUnitFinishLoading(IntKey<UnitType> unitType) { }

	public void PrewarmUnitPool(SimPlayer player) { }

	public void ProcessHits(ReadOnlySpan<HitByEventData> hitByData) { }

	internal void ProcessSimulationUpdate(IReadOnlySimFrameCollection frames) { }

	private void ReleaseFromSim(UnitSet unitsToBeReleased) { }

	[CompilerGenerated]
	public void remove_UnitResourceDepleted(EventHandler<UnitResourceEventArgs> value) { }

	[CompilerGenerated]
	public void remove_UnitResourceThreshold(EventHandler<UnitResourceEventArgs> value) { }

	[CompilerGenerated]
	public void remove_UnitsDying(EventHandler<UnitEventArgs> value) { }

	[CompilerGenerated]
	public void remove_UnitsInitialized(EventHandler<UnitEventArgs> value) { }

	[CompilerGenerated]
	public void remove_UnitsReleased(EventHandler<UnitEventArgs> value) { }

	internal void Reset() { }

	[CompilerGenerated]
	private void set_DeathRagdollPercentage(float value) { }

	private void TriggerOnResourcesDepleted(uint entityId, ResourceBuildingData resourceData) { }

	private void TriggerOnResourceThreshold(uint entityId, ResourceBuildingData resourceData) { }

	public bool TryGetArmyHeadQuarters(uint armyId, out Unit headQuarters) { }

}

