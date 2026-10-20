namespace Uncapped.Systems;

public class KillStreakSystem : IGameplaySystem
{
	private const float GlobalCooldown = 5; //Field offset: 0x0
	private Dictionary<UInt32, Dictionary`2<UInt32, StreakData>> _killStreakRuntimeData; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"attackerArmyId", "attackerUnitType", "attackerEntityId"}])]
	private ComponentBuffer<ValueTuple`3<UInt32, UInt32, UInt32>> _lethalHits; //Field offset: 0x18
	private SparseSet _targetUnitTypes; //Field offset: 0x20

	public KillStreakSystem(IGameDependenciesProvider deps) { }

	public StreakData GetKillStreakData(uint attackerArmyId, uint attackerUnitType) { }

	public void ProcessUnitData(uint unitType, Unit unit) { }

	private void Register(RegisterKillStreakSignal registration) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private void UnitManager_UnitsDying(object sender, UnitEventArgs args) { }

}

