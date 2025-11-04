namespace Uncapped;

[Extension]
public static class EventUtilities
{
	[CompilerGenerated]
	private sealed class <>c__1
	{
		public static readonly <>c__1<TUnitEventData, TProperty> <>9; //Field offset: 0x0
		public static Predicate<TUnitEventData> <>9__1_0; //Field offset: 0x0

		private static <>c__1`2() { }

		public <>c__1`2() { }

		internal bool <HasEventDataAndProperty>b__1_0(TUnitEventData found) { }

	}


	public static void GatherEventOfType(UnitStateEvent[] events, List<TEvent> container) { }

	public static void GatherSpawnableChildPrefabs(UnitType unitType, List<PrewarmInfo<GameObject, GameObject, ManagedLifecyclePool`1<GameObject>>> childPrewarms, int countMultiplier) { }

	[Extension]
	public static bool HasEventDataAndProperty(IUnitEventData eventData) { }

}

