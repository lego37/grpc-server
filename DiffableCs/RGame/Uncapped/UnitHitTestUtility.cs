namespace Uncapped;

public static class UnitHitTestUtility
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public HitTestData dragBoxData; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		internal bool <PerformDragBoxHitTest>b__0(BoundingSphere sphere) { }

		internal bool <PerformDragBoxHitTest>b__1(Bounds aabb) { }

	}

	private static RaycastHit[] WorkingRaycastHits; //Field offset: 0x0
	private const int ExpectedMaxRaycastHits = 16; //Field offset: 0x0

	private static UnitHitTestUtility() { }

	public static bool IsValidArmyTarget(uint targetArmyId, uint targetAllianceId, uint casterArmyId, uint casterAllianceId, ArmyFilterType filterType) { }

	public static bool PassesHitTestFilter(Unit hitUnit, uint targetAllianceId, uint casterArmyId, uint casterAllianceId, IEnumerable<ArmyFilterType> validTargets, bool isTarget) { }

	public static bool PerformDragBoxHitTest(Unit unit, HitTestData dragBoxData) { }

	public static bool PerformRayHitTest(Ray ray, IEnumerable<ArmyFilterType> validTargets, bool isTarget, Simulation simulation, out Unit unit) { }

	public static bool PerformRayHitTestAgainstGround(Ray ray, out Vector3 hitPosition) { }

}

