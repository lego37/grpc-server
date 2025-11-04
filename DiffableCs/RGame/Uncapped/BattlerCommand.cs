namespace Uncapped;

public static class BattlerCommand
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public IGameInstance rgame; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal IEnumerable<UInt32> <StartAttacking>g__GetUnits|0(uint armyid) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public CommandArg arg; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal bool <ReadSpawnConfig>b__0(UnitType x) { }

	}


	public static void BattlerVsEnemyByRatio(CommandArg[] args) { }

	private static void CalculatGroupBuildDivisionAndRemainder(uint numberOfPlayerOnArmy, Int32[] armyPrimeResourcesCost, Int32[] armySecondaryResourcesCost, ref Int32[] division, ref Int32[] remainder) { }

	public static Vector3 GetArmySpawnPosition(uint numberOfPlayerOnArmy, uint curArmyId) { }

	public static Vector3 GetArmySpawnPositionByGap(int spawnDistanceGap) { }

	public static Vector3 GetArmySpawnPositionByGap(Vector3 pos, int spawnDistanceGap) { }

	private static void GetTotalCost(List<ValueTuple`2<UnitType, Int32>> spawnData, ref int armyPrimeResourcesCost, ref int armySecondaryResourcesCost) { }

	public static void KillAll() { }

	public static void KillUnits(IEnumerable<UInt32> units) { }

	public static void ReadSpawnConfig(CommandArg[] args, ref Dictionary<UInt32, List`1<ValueTuple`2<UnitType, Int32>>>& armySpawn, ref int spawnDistanceGap) { }

	public static void SmokeTestBattler(CommandArg[] args) { }

	public static void SmokeTestBattler(StaticGameData staticGameData, ServiceManager serverManager, int playerCount, int armySize, int spawnDistanceGap) { }

	public static void SpawnArmyByAbsoluteCount(StaticGameData staticGameData, uint armyId, Vector3 spawnPosition, ServiceManager serverManager, IEnumerable<ValueTuple`2<UnitType, Int32>> spawnData, Dictionary<UnitType, Int32> outSpawnCountPerArmy, ref int armyPrimeResourcesCost, ref int armySecondaryResourcesCost) { }

	private static void SpawnByMixedResource(uint armyId, Vector3 spawnPosition, List<ValueTuple`2<UnitType, Int32>> spawnData, ref int remainingMixedCost, Dictionary<UnitType, Int32> spawnCountPerArmy, ref int unusedMixedCost, Dictionary<UnitType, Int32> extraRemainderBuilt) { }

	public static void StartAttacking(ServiceManager serverManager, int numberofPlayer, Vector3 friendlyAttackPos, Vector3 enemyAttackPos) { }

}

