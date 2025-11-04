namespace Uncapped.Systems;

[BurstCompile]
public class ConditionStatsTrackingSystem : IGameplaySystem
{
	private Dictionary<UInt32, Dictionary`2<IntKey`1<UnitType>, Int32>> _unitProducedCount; //Field offset: 0x10
	private Dictionary<UInt32, Dictionary`2<IntKey`1<UnitType>, Int32>> _unitKillCount; //Field offset: 0x18
	private Dictionary<UInt32, Dictionary`2<IntKey`1<UnitType>, Int32>> _unitLostCount; //Field offset: 0x20
	private Dictionary<UInt32, Dictionary`2<IntKey`1<UnitType>, UInt32>> _unitLastProducedEntityId; //Field offset: 0x28
	private Dictionary<UInt32, Dictionary`2<IntKey`1<Ability>, Int32>> _abilityUseCount; //Field offset: 0x30
	private Dictionary<Int32, Int32> _contextKillCounts; //Field offset: 0x38
	private Dictionary<Int32, Int32> _contextLostCounts; //Field offset: 0x40
	private Dictionary<Int32, Dictionary`2<IntKey`1<UnitType>, Int32>> _contextProducedCounts; //Field offset: 0x48
	private bool _trackUnitsProduced; //Field offset: 0x50
	private Dictionary<UInt32, EntityIdSet> _unitsProducedEntityId; //Field offset: 0x58
	private StaticGameData _staticGameData; //Field offset: 0x60
	private bool _softResetting; //Field offset: 0x68

	public bool TrackEntityIdOfUnitsProduced
	{
		 get { } //Length: 5
	}

	public ConditionStatsTrackingSystem(IGameDependenciesProvider deps) { }

	public void CleanUpHistory(ConditionStatsContextType contextType) { }

	public void CleanUpHistory() { }

	public bool get_TrackEntityIdOfUnitsProduced() { }

	public EntityIdSet GetTrackedProducedUnits(uint armyId) { }

	private int LookUpCommon(Dictionary<UInt32, Dictionary`2<IntKey`1<UnitType>, Int32>> dict, uint armyId, IntKey<UnitType> unitType, LabelFilter filter) { }

	public void SetTrackProducedEntityIds(bool val) { }

	private void Simulation_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs e) { }

	private void Simulation_SimulationShutdownEvent(object sender, SimulationShutdownEventArgs e) { }

	[BurstCompile]
	public int TotalAbilityUsageCount(uint armyId, IntKey<Ability> ability) { }

	[BurstCompile]
	public int TotalUnitsKilled(uint armyId, LabelFilter filter) { }

	[BurstCompile]
	public int TotalUnitsLost(uint armyId, LabelFilter filter) { }

	[BurstCompile]
	public int TotalUnitsProduced(uint armyId, LabelFilter filter) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	[BurstCompile]
	public int UnitKilled(uint armyId, IntKey<UnitType> unitType, LabelFilter filter, object contextObject = null) { }

	[BurstCompile]
	public int UnitLost(uint armyId, IntKey<UnitType> unitType, LabelFilter filter, object contextObject = null) { }

	[BurstCompile]
	private void UnitManager_UnitsInitialized(object sender, UnitEventArgs e) { }

	[BurstCompile]
	public int UnitProduced(uint armyId, IntKey<UnitType> unitType, LabelFilter filter, object contextObject = null) { }

	[BurstCompile]
	public uint UnitProducedLastEntity(uint armyId, IntKey<UnitType> unitType, LabelFilter filter) { }

}

