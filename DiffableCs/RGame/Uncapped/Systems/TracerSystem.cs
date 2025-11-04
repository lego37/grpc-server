namespace Uncapped.Systems;

public class TracerSystem : ILateUpdateGameSystem, IGameplaySystem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<TracerState> <>9__25_0; //Field offset: 0x8
		public static Func<DeferredHitEffect> <>9__25_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal TracerState <.ctor>b__25_0() { }

		internal DeferredHitEffect <.ctor>b__25_1() { }

	}

	private class DeferredHitEffect
	{
		public float TimeLeft; //Field offset: 0x10
		public VisualEffect Effect; //Field offset: 0x18
		public Vector3 HitPoint; //Field offset: 0x20
		public Vector3 Direction; //Field offset: 0x2C
		public Nullable<Int32> Material; //Field offset: 0x38
		public Nullable<Single> TargetRadius; //Field offset: 0x40

		public DeferredHitEffect() { }

	}

	private struct TracerAimResult
	{
		public Vector3 AimDirection; //Field offset: 0x0
		public float Lifetime; //Field offset: 0xC
		public Vector3 Endpoint; //Field offset: 0x10
		public Unit AimTarget; //Field offset: 0x20
		public Vector3 HitNormal; //Field offset: 0x28
		public bool TargetHit; //Field offset: 0x34
		public bool TerrainHit; //Field offset: 0x35

	}

	private struct TracerHit
	{
		public Nullable<Vector3> HitPoint; //Field offset: 0x0
		public Vector3 Normal; //Field offset: 0x10
		public float Distance; //Field offset: 0x1C
		public bool TargetHit; //Field offset: 0x20
		public bool TerrainHit; //Field offset: 0x21

	}

	private class TracerState
	{
		public float TimeBeforeNextShot; //Field offset: 0x10
		public int ShotsLeft; //Field offset: 0x14
		public bool HasLandedShot; //Field offset: 0x18
		public Nullable<UInt32> TargetEntity; //Field offset: 0x1C
		public Nullable<Vector3> LastShotAtPosition; //Field offset: 0x24
		public TracerEvent TracerEvent; //Field offset: 0x38

		public TracerState() { }

	}

	private const int MaxExpectedActiveTracers = 2048; //Field offset: 0x0
	private const int MaxExpectedGunsPerUnit = 12; //Field offset: 0x0
	private static int DirectionID; //Field offset: 0x0
	private static int PositionID; //Field offset: 0x4
	private static int VelocityID; //Field offset: 0x8
	private static int LifetimeID; //Field offset: 0xC
	private static int UnitLayer; //Field offset: 0x10
	private static int TerrainLayer; //Field offset: 0x14
	private static int UnitLayerMask; //Field offset: 0x18
	private static int TerrainLayerMask; //Field offset: 0x1C
	private IPresentationTime _presentationTime; //Field offset: 0x10
	private Simulation _simulation; //Field offset: 0x18
	private UnitManager _unitManager; //Field offset: 0x20
	private SignalRouter _signalRouter; //Field offset: 0x28
	private ObjectPool<TracerState> _statesPool; //Field offset: 0x30
	private ObjectPool<DeferredHitEffect> _deferredHitsPool; //Field offset: 0x38
	private List<TracerEvent> _tracerEvents; //Field offset: 0x40
	private List<TracerState> _states; //Field offset: 0x48
	private List<DeferredHitEffect> _deferredHits; //Field offset: 0x50
	private ComponentBuffer<Int32> _hardpointIndex; //Field offset: 0x58
	private List<Int32> _indexCache; //Field offset: 0x60
	private FixedCapacityArray<UInt32> _hardpointIndiciesToRemove; //Field offset: 0x68

	private static TracerSystem() { }

	public TracerSystem(IGameDependenciesProvider dependencies) { }

	private Vector3 AimDirection(Vector3 from, Vector3 to, Vector2 accuracy, Vector3 defaultDirection) { }

	private Vector3 GetAimDirection(TracerState state, Unit targetUnit, Vector2 accuracy, Transform originTransform) { }

	private float GetCorrectedTimeToTarget(Vector3 targetPosition, Vector3 targetVelocity, float projectileSpeed, Vector3 shotOrigin) { }

	private Unit GetTargetUnit(TracerState state) { }

	public override void LateUpdate() { }

	private void OnTracerEvent(TracerEvent tracerEvent) { }

	private void PlayHit(VisualEffect effect, Vector3 position, Vector3 direction, Nullable<Int32> material, Nullable<Single> targetRadius) { }

	private TracerAimResult ProcessAimedTracer(TracerState state, Unit targetUnit, Transform originTransform, Vector2 accuracy) { }

	private void ProcessImpact(TracerData tracerData, TracerEvent tracerEvent, TracerAimResult aimResult, Unit targetUnit, Transform originTransform) { }

	private bool ProcessState(TracerState state) { }

	private TracerHit ProcessTracerHit(Unit targetUnit, Vector3 position, Vector3 direction, float maxDistance, bool mustHit) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private void UpdateHardpointAndPopulateIndexCache(TracerEvent tracerEvent, int volleyCount, Nullable<Vector3> targetPosition) { }

	private void UpkeepIndexBuffer() { }

}

