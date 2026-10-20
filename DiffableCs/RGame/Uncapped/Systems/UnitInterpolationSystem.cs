namespace Uncapped.Systems;

public class UnitInterpolationSystem : IDisposable, IGameplaySystem, IJobUpdate
{
	[BurstCompile]
	private struct ComputeVisualTurretIdleRotationsJob : IJobFor
	{
		[ReadOnly]
		public NativeArray<UInt32> Entities; //Field offset: 0x0
		[ReadOnly]
		public NativeSlice<VisualTurretData> Data; //Field offset: 0x10
		[ReadOnly]
		public NativeSparseSetJobData<Quaternion> SimRotations; //Field offset: 0x20
		[WriteOnly]
		public NativeArray<Quaternion> TurretIdleRotation; //Field offset: 0x58

		public override void Execute(int inputIndex) { }

	}

	[BurstCompile]
	private struct ComputeVisualTurretTargetAnglesJob : IJobFor
	{
		[ReadOnly]
		public NativeSlice<VisualTurretData> Data; //Field offset: 0x0
		[ReadOnly]
		public NativeSlice<Vector3> AimFromPositions; //Field offset: 0x10
		[ReadOnly]
		public NativeSlice<TargetData> AimTargets; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<Quaternion> TurretIdleRotation; //Field offset: 0x30
		[WriteOnly]
		public NativeArray<Single> TargetHorizontalAngles; //Field offset: 0x40
		[WriteOnly]
		public NativeArray<Single> TargetVerticalAngles; //Field offset: 0x50

		public override void Execute(int inputIndex) { }

	}

	[BurstCompile]
	private struct ConstructTurretLocalRotationJob : IJobFor
	{
		[ReadOnly]
		public NativeArray<StandardTurretData> Data; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Single> CurrentHorizontalAngle; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Single> CurrentVerticalAngle; //Field offset: 0x20
		[WriteOnly]
		public NativeArray<Quaternion> ResultingLocalRotation; //Field offset: 0x30

		public override void Execute(int inputIndex) { }

	}

	[BurstCompile]
	private struct CopyArrayJob : IJob
	{
		[ReadOnly]
		public NativeSlice<T> Source; //Field offset: 0x0
		[WriteOnly]
		public NativeSlice<T> Target; //Field offset: 0x0

		public override void Execute() { }

	}

	[BurstCompile]
	private struct ExtractRotationAngleJob : IJobFor
	{
		[ReadOnly]
		public NativeSparseSetJobData<Quaternion> TurretRotations; //Field offset: 0x0
		[ReadOnly]
		public NativeSparseSetJobData<Quaternion> UnitRotations; //Field offset: 0x38
		[ReadOnly]
		public NativeSlice<UInt32> PresentationIds; //Field offset: 0x70
		[WriteOnly]
		public NativeSlice<Single> Destination; //Field offset: 0x80

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct ExtractRotationAngleWithFallbackJob : IJobFor
	{
		[ReadOnly]
		public NativeSparseSetJobData<Quaternion> TurretRotations; //Field offset: 0x0
		[ReadOnly]
		public NativeSparseSetJobData<Quaternion> TurretRotationsFallback; //Field offset: 0x38
		[ReadOnly]
		public NativeSparseSetJobData<Quaternion> UnitRotations; //Field offset: 0x70
		[ReadOnly]
		public NativeSparseSetJobData<Quaternion> UnitRotationsFallback; //Field offset: 0xA8
		[ReadOnly]
		public NativeSlice<UInt32> PresentationIds; //Field offset: 0xE0
		[WriteOnly]
		public NativeSlice<Single> Destination; //Field offset: 0xF0

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct InterpolateAngleJob : IJobFor
	{
		[ReadOnly]
		public NativeSlice<Single> From; //Field offset: 0x0
		[ReadOnly]
		public NativeSlice<Single> To; //Field offset: 0x10
		[WriteOnly]
		public NativeSlice<Single> Interpolated; //Field offset: 0x20
		[ReadOnly]
		public float PercentageOfTimeBetweenFrames; //Field offset: 0x30

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct InterpolatePositionJob : IJobFor
	{
		[ReadOnly]
		public NativeSlice<Vector3> From; //Field offset: 0x0
		[ReadOnly]
		public NativeSlice<Vector3> To; //Field offset: 0x10
		[WriteOnly]
		public NativeSlice<Vector3> Interpolated; //Field offset: 0x20
		[ReadOnly]
		public float PercentageOfTimeBetweenFrames; //Field offset: 0x30

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct InterpolateRotationJob : IJobFor
	{
		[ReadOnly]
		public NativeSlice<Quaternion> From; //Field offset: 0x0
		[ReadOnly]
		public NativeSlice<Quaternion> To; //Field offset: 0x10
		[WriteOnly]
		public NativeSlice<Quaternion> Interpolated; //Field offset: 0x20
		[ReadOnly]
		public float PercentageOfTimeBetweenFrames; //Field offset: 0x30

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct InterpolateVerticalAngleAndRotation : IJobFor
	{
		[ReadOnly]
		public NativeArray<Vector3> AimFromPositions; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TargetData> AimTargetPositions; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<StandardTurretData> Data; //Field offset: 0x20
		[ReadOnly]
		public float DeltaTime; //Field offset: 0x30
		public NativeArray<Single> CurrentVerticalAngle; //Field offset: 0x38

		public override void Execute(int inputIndex) { }

	}

	[BurstCompile]
	private struct InterpolateVisualTurretAnglesJob : IJobFor
	{
		[ReadOnly]
		public NativeSlice<VisualTurretData> Data; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Single> TargetHorizontalAngles; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Single> TargetVerticalAngles; //Field offset: 0x20
		public NativeArray<Single> CurrentHorizontalAngle; //Field offset: 0x30
		public NativeArray<Single> CurrentVerticalAngle; //Field offset: 0x40
		[ReadOnly]
		public float DeltaTime; //Field offset: 0x50
		[WriteOnly]
		public NativeArray<Quaternion> ResultingRotation; //Field offset: 0x58

		public override void Execute(int inputIndex) { }

	}

	[BurstCompile]
	private struct PopulateAimFromPositionsJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<UInt32> InputEntities; //Field offset: 0x0
		[ReadOnly]
		public NativeSparseSetJobData<Vector3> SimPositions; //Field offset: 0x10
		[ReadOnly]
		public NativeSparseSetJobData<Vector3> PreviousSimPositions; //Field offset: 0x48
		[WriteOnly]
		public NativeArray<Vector3> AimFromPositions; //Field offset: 0x80

		public override void Execute(int inputIndex, TransformAccess inputTransform) { }

	}

	[BurstCompile]
	private struct PopulateTargetAimPositionsJob : IJobFor
	{
		[ReadOnly]
		public NativeArray<UInt32> InputEntities; //Field offset: 0x0
		[ReadOnly]
		public NativeSparseSetJobData<UInt32> SimTargets; //Field offset: 0x10
		[ReadOnly]
		public NativeSparseSetJobData<Vector3> SimPositions; //Field offset: 0x48
		[ReadOnly]
		public NativeSparseSetJobData<UInt32> SimEntityTypes; //Field offset: 0x80
		[ReadOnly]
		public NativeHashMap<UInt32, Single> TypeToUnitRadiusMap; //Field offset: 0xB8
		[WriteOnly]
		public NativeArray<TargetData> AimTargetPositions; //Field offset: 0xC0

		public override void Execute(int inputIndex) { }

	}

	[BurstCompile]
	private struct SortBufferJob : IJobFor
	{
		[ReadOnly]
		public NativeSparseSetJobData<T> SparseData; //Field offset: 0x0
		[ReadOnly]
		public NativeSlice<UInt32> PresentationIds; //Field offset: 0x0
		[WriteOnly]
		public NativeSlice<T> Destination; //Field offset: 0x0

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct SortBufferWithFallbackValuesJob : IJobFor
	{
		[ReadOnly]
		public NativeSparseSetJobData<T> SparseData; //Field offset: 0x0
		[ReadOnly]
		public NativeSparseSetJobData<T> FallbackValues; //Field offset: 0x0
		[ReadOnly]
		public NativeSlice<UInt32> PresentationIds; //Field offset: 0x0
		[WriteOnly]
		public NativeSlice<T> Destination; //Field offset: 0x0

		public override void Execute(int index) { }

	}

	private struct StandardTurretData
	{
		public bool UsesHorizontalAim; //Field offset: 0x0
		public bool UsesVerticalAim; //Field offset: 0x1
		public float VerticalRotationSpeed; //Field offset: 0x4
		public Quaternion InitialLocalRotation; //Field offset: 0x8

	}

	private class StandardTurretsBuffer
	{
		public NativeArray<Single> FromAimingBuffer; //Field offset: 0x10
		public NativeArray<Single> ToAimingBuffer; //Field offset: 0x20
		public NativeArray<Single> InterpolatedAimingBuffer; //Field offset: 0x30
		public NativeArray<Quaternion> TurretLocalRotations; //Field offset: 0x40
		public NativeEntityIdSet AimingEntityLookup; //Field offset: 0x50
		public NativeList<UInt32> TrackedAimingEntities; //Field offset: 0x58
		public TransformAccessArray AimingTransforms; //Field offset: 0x60
		public NativeList<Single> CurrentAimingVerticalAngle; //Field offset: 0x68
		public NativeList<StandardTurretData> AimData; //Field offset: 0x70
		public NativeArray<TargetData> AimTargetPositions; //Field offset: 0x78
		public NativeArray<Vector3> AimFromPositions; //Field offset: 0x88

		public StandardTurretsBuffer() { }

		public void Clear() { }

		public void DisposeBuffers() { }

		public void InitBuffers() { }

		public JobHandle StartInterpolatedFrameJobs(float deltaTime, float simFrameTimePercentage, JobHandle mainDependency) { }

		public JobHandle StartSimFrameJobs(IReadOnlySimFrameCollection simFrames, float deltaTime, NativeHashMap<UInt32, Single> typeToUnitRadiusMap, JobHandle mainDependency) { }

		public void TryRegisterTurret(Unit unit, AimingRotationComponent aimingRotationComponent) { }

		public void TryUnregisterTurret(NativeEntityIdSet removeSet) { }

	}

	private struct TargetData
	{
		public bool ValidTarget; //Field offset: 0x0
		public Vector3 TargetPosition; //Field offset: 0x4

	}

	private class VisualTurretBuffers
	{
		public NativeEntityIdSet EntityLookup; //Field offset: 0x10
		public NativeList<UInt32> TrackedEntities; //Field offset: 0x18
		public TransformAccessArray Transforms; //Field offset: 0x20
		public NativeList<Single> CurrentHorizontalAngles; //Field offset: 0x28
		public NativeList<Single> CurrentVerticalAngles; //Field offset: 0x30
		public NativeList<VisualTurretData> VisualTurretData; //Field offset: 0x38
		public NativeList<Quaternion> WorldIdleRotations; //Field offset: 0x40
		public NativeArray<Single> TargetHorizontalAngles; //Field offset: 0x48
		public NativeArray<Single> TargetVerticalAngles; //Field offset: 0x58
		public NativeArray<Quaternion> CurrentRotations; //Field offset: 0x68
		public NativeArray<TargetData> AimTargets; //Field offset: 0x78
		public NativeArray<Vector3> AimFromPositions; //Field offset: 0x88

		public VisualTurretBuffers() { }

		public void Clear() { }

		public void DisposeBuffers() { }

		public void InitBuffers() { }

		public JobHandle StartInterpolatedFrameJobs(float deltaTime, JobHandle mainDependency) { }

		public JobHandle StartSimFrameJobs(IReadOnlySimFrameCollection simFrames, float deltaTime, NativeHashMap<UInt32, Single> typeToUnitRadiusMap, JobHandle mainDependency) { }

		public void TryRegisterVisualTurret(Unit unit, AimingRotationComponent aimingRotationComponent) { }

		public void TryUnregisterVisualTurrets(NativeEntityIdSet removeSet) { }

	}

	private struct VisualTurretData
	{
		public bool UsesVerticalAim; //Field offset: 0x0
		public float HalfAngle; //Field offset: 0x4
		public float HalfCos; //Field offset: 0x8
		public float RotationSpeed; //Field offset: 0xC
		public Quaternion InitialWorldRotation; //Field offset: 0x10
		public Quaternion InitialLocalRotation; //Field offset: 0x20

	}

	[BurstCompile]
	private struct WriteToTransformsJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeSlice<Vector3> Positions; //Field offset: 0x0
		[ReadOnly]
		public NativeSlice<Quaternion> Rotations; //Field offset: 0x10

		public override void Execute(int index, TransformAccess transform) { }

	}

	[BurstCompile]
	private struct WriteTransformsLocalRotationJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeSlice<Quaternion> Rotations; //Field offset: 0x0

		public override void Execute(int index, TransformAccess transform) { }

	}

	public const int ParallelForLoad = 256; //Field offset: 0x0
	public const int TargetTransformJobs = 4; //Field offset: 0x0
	private NativeSparseDataSet<Vector3> _interpolatedPositions; //Field offset: 0x10
	private PresentationComponentBuffers _presentationComponentBuffers; //Field offset: 0x18
	private NativeEntityIdSet _trackedUnitTransformEntities; //Field offset: 0x20
	private TransformAccessArray _unitTransformAccessArray; //Field offset: 0x28
	private NativeArray<Vector3> _fromPositionsBuffer; //Field offset: 0x30
	private NativeArray<Quaternion> _fromRotationsBuffer; //Field offset: 0x40
	private NativeArray<Vector3> _toPositionsBuffer; //Field offset: 0x50
	private NativeArray<Quaternion> _toRotationsBuffer; //Field offset: 0x60
	private NativeArray<Vector3> _interpolatedPositionsBuffer; //Field offset: 0x70
	private NativeArray<Quaternion> _interpolatedRotationsBuffer; //Field offset: 0x80
	private NativeEntityIdSet _turretEntityRemoveLookup; //Field offset: 0x90
	private JobHandle _simUnitJobs; //Field offset: 0x98
	private JobHandle _simAimingJobs; //Field offset: 0xA8
	private JobHandle _simVisualTurretJobs; //Field offset: 0xB8
	private NativeHashMap<UInt32, Single> _typeToUnitRadiusMap; //Field offset: 0xC8
	private StandardTurretsBuffer _standardTurretsBuffer; //Field offset: 0xD0
	private VisualTurretBuffers _visualTurretBuffers; //Field offset: 0xD8
	private Simulation _simulation; //Field offset: 0xE0
	private UnitManager _unitManager; //Field offset: 0xE8
	private IPresentationTime _presentationTime; //Field offset: 0xF0
	private ServiceManager _serverManager; //Field offset: 0xF8
	private float _interpolationStartTime; //Field offset: 0x100
	private bool _memoryIsInitialized; //Field offset: 0x104

	private override int Uncapped.Systems.IJobUpdate.MaxSteps
	{
		private get { } //Length: 6
	}

	public UnitInterpolationSystem(IGameDependenciesProvider deps) { }

	[CompilerGenerated]
	private void <.ctor>b__30_0(object _, FrameUpdatedEventArgs _) { }

	private static void ClearTransformAccessArray(TransformAccessArray accessArray) { }

	private static float ComputeHorizontalAngle(Quaternion rotation) { }

	private static float ComputeHorizontalAngle(Vector3 forward) { }

	private static Quaternion ComputeHorizontalRotation(float horizontalAngle) { }

	private static float ComputeVerticalAngle(Vector3 forward) { }

	private static float ComputeVerticalAngle(Quaternion rotation) { }

	private static Quaternion ComputeVerticalRotation(float verticalAngle) { }

	public override void Dispose() { }

	private void EnsureJobsComplete() { }

	private void InitNativeMemory() { }

	public void ProcessSimulationUpdate() { }

	private void StartSimFrameUnitJobs() { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private override int Uncapped.Systems.IJobUpdate.get_MaxSteps() { }

	private override void Uncapped.Systems.IJobUpdate.UpdateSteps(int step, int lastStep) { }

	private void UnitManager_UnitsInitialized(object sender, UnitEventArgs args) { }

	private void UnitManager_UnitsReleased(object sender, UnitEventArgs args) { }

	private static float WrapedAngleDelta(float from, float to) { }

}

