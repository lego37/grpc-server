namespace Uncapped;

public class ControlGroup
{
	private class ControlGroupChangeHelper : SuspendedEventHelper
	{
		private ControlGroup _controlGroup; //Field offset: 0x18

		public ControlGroupChangeHelper(ControlGroup controlGroup) { }

		protected virtual void OnRaiseEvent() { }

	}

	private EntityIdSet _trackedReleasedUnits; //Field offset: 0x10
	private List<UInt32> _trackedUnitEvictCache; //Field offset: 0x18
	private UnitSelectionSet _unitIDs; //Field offset: 0x20
	private ControlGroup[] _allControlGroups; //Field offset: 0x28
	private HashSet<IntKey`1<UnitType>> _autoAssignments; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <ID>k__BackingField; //Field offset: 0x38
	private ControlGroupChangeHelper _controlGroupChangeHelper; //Field offset: 0x40
	private Simulation _simulation; //Field offset: 0x48
	private StaticGameData _staticGameData; //Field offset: 0x50
	private UnitLabelCache _unitLabelCache; //Field offset: 0x58
	private UnitManager _unitManager; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68

	public int ID
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IReadOnlyUnitSelectionSet UnitIDs
	{
		 get { } //Length: 5
	}

	public ControlGroup(int controlGroupId) { }

	public void AutoAssignUnitType(IntKey<UnitType> unitType) { }

	public IDisposable BeginControlGroupChange(bool playerInitiated) { }

	public void Clear() { }

	public void Create(ControlGroup[] allControlGroups) { }

	public void EndControlGroupChange() { }

	[CompilerGenerated]
	public int get_ID() { }

	public IReadOnlyUnitSelectionSet get_UnitIDs() { }

	public static bool HasAssignableUnit(IEnumerable<UInt32> units, UnitManager unitManager, uint localPlayerArmyId) { }

	public void Inject(IGameDependenciesProvider gameDeps) { }

	private static bool IsAssignable(Unit unit, uint localPlayerArmyId) { }

	private bool IsIncludedInSelectAllArmy(uint entityId) { }

	public void ProcessLocalPlayerArmyChange(IEnumerable<Unit> playersUnits) { }

	internal static void Reassign(uint entity, ControlGroup oldGroup, ControlGroup newGroup, uint localPlayerArmyId, UnitManager unitManager) { }

	private void UnitManager_UnitsInitialized(object sender, UnitEventArgs e) { }

	private void UnitManager_UnitsReleased(object sender, UnitEventArgs e) { }

}

