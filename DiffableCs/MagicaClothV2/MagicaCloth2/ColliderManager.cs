namespace MagicaCloth2;

public class ColliderManager : IManager, IDisposable, IValid
{
	internal enum ColliderType
	{
		None = 0,
		Sphere = 1,
		CapsuleX_Center = 2,
		CapsuleY_Center = 3,
		CapsuleZ_Center = 4,
		CapsuleX_Start = 5,
		CapsuleY_Start = 6,
		CapsuleZ_Start = 7,
		Plane = 8,
		Box = 9,
	}

	[BurstCompile]
	private struct CreateUpdatecolliderListJob : IJobParallelFor
	{
		public int updateIndex; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x8
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> jobColliderCounter; //Field offset: 0x18
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Int32> jobColliderIndexList; //Field offset: 0x28

		public override void Execute(int teamId) { }

	}

	[BurstCompile]
	private struct EndSimulationStepJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> jobColliderIndexList; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> nowPositions; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<quaternion> nowRotations; //Field offset: 0x20
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> oldPositions; //Field offset: 0x30
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<quaternion> oldRotations; //Field offset: 0x40

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct PostSimulationUpdateJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<float3> framePositions; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<quaternion> frameRotations; //Field offset: 0x30
		[WriteOnly]
		public NativeArray<float3> oldFramePositions; //Field offset: 0x40
		[WriteOnly]
		public NativeArray<quaternion> oldFrameRotations; //Field offset: 0x50

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct PreSimulationUpdateJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<CenterData> centerDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0x20
		public NativeArray<ExBitFlag8> flagArray; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<float3> centerArray; //Field offset: 0x40
		[WriteOnly]
		public NativeArray<float3> framePositions; //Field offset: 0x50
		[WriteOnly]
		public NativeArray<quaternion> frameRotations; //Field offset: 0x60
		[WriteOnly]
		public NativeArray<float3> frameScales; //Field offset: 0x70
		public NativeArray<float3> oldFramePositions; //Field offset: 0x80
		public NativeArray<quaternion> oldFrameRotations; //Field offset: 0x90
		public NativeArray<float3> nowPositions; //Field offset: 0xA0
		public NativeArray<quaternion> nowRotations; //Field offset: 0xB0
		public NativeArray<float3> oldPositions; //Field offset: 0xC0
		public NativeArray<quaternion> oldRotations; //Field offset: 0xD0
		[ReadOnly]
		public NativeArray<float3> transformPositionArray; //Field offset: 0xE0
		[ReadOnly]
		public NativeArray<quaternion> transformRotationArray; //Field offset: 0xF0
		[ReadOnly]
		public NativeArray<float3> transformScaleArray; //Field offset: 0x100

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct StartSimulationStepJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> jobColliderIndexList; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<CenterData> centerDataArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<ExBitFlag8> flagArray; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<float3> sizeArray; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<float3> framePositions; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<quaternion> frameRotations; //Field offset: 0x70
		[ReadOnly]
		public NativeArray<float3> frameScales; //Field offset: 0x80
		[ReadOnly]
		public NativeArray<float3> oldFramePositions; //Field offset: 0x90
		[ReadOnly]
		public NativeArray<quaternion> oldFrameRotations; //Field offset: 0xA0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> nowPositions; //Field offset: 0xB0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<quaternion> nowRotations; //Field offset: 0xC0
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> oldPositions; //Field offset: 0xD0
		[NativeDisableParallelForRestriction]
		public NativeArray<quaternion> oldRotations; //Field offset: 0xE0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<WorkData> workDataArray; //Field offset: 0xF0

		public override void Execute(int index) { }

	}

	public struct WorkData
	{
		public AABB aabb; //Field offset: 0x0
		public float2 radius; //Field offset: 0x18
		public float3x2 oldPos; //Field offset: 0x20
		public float3x2 nextPos; //Field offset: 0x38
		public quaternion inverseOldRot; //Field offset: 0x50
		public quaternion rot; //Field offset: 0x60

	}

	public const byte Flag_Valid = 16; //Field offset: 0x0
	public const byte Flag_Enable = 32; //Field offset: 0x0
	public const byte Flag_Reset = 64; //Field offset: 0x0
	public ExNativeArray<Int16> teamIdArray; //Field offset: 0x10
	public ExNativeArray<ExBitFlag8> flagArray; //Field offset: 0x18
	public ExNativeArray<float3> centerArray; //Field offset: 0x20
	public ExNativeArray<float3> sizeArray; //Field offset: 0x28
	public ExNativeArray<float3> framePositions; //Field offset: 0x30
	public ExNativeArray<quaternion> frameRotations; //Field offset: 0x38
	public ExNativeArray<float3> frameScales; //Field offset: 0x40
	public ExNativeArray<float3> oldFramePositions; //Field offset: 0x48
	public ExNativeArray<quaternion> oldFrameRotations; //Field offset: 0x50
	public ExNativeArray<float3> nowPositions; //Field offset: 0x58
	public ExNativeArray<quaternion> nowRotations; //Field offset: 0x60
	public ExNativeArray<float3> oldPositions; //Field offset: 0x68
	public ExNativeArray<quaternion> oldRotations; //Field offset: 0x70
	public HashSet<ColliderComponent> colliderSet; //Field offset: 0x78
	private bool isValid; //Field offset: 0x80
	internal ExNativeArray<WorkData> workDataArray; //Field offset: 0x88

	public int ColliderCount
	{
		 get { } //Length: 65
	}

	public int DataCount
	{
		 get { } //Length: 66
	}

	public ColliderManager() { }

	private void AddCollider(ClothProcess cprocess, ColliderComponent col) { }

	private void AddColliderInternal(ClothProcess cprocess, ColliderComponent col, int index, int arrayIndex, int transformIndex) { }

	internal JobHandle CreateUpdateColliderList(int updateIndex, JobHandle jobHandle) { }

	public override void Dispose() { }

	internal void EnableCollider(ColliderComponent col, int teamId, bool sw) { }

	internal void EnableTeamCollider(int teamId, bool sw) { }

	internal JobHandle EndSimulationStep(JobHandle jobHandle) { }

	public override void EnterdEditMode() { }

	public void Exit(ClothProcess cprocess) { }

	public int get_ColliderCount() { }

	public int get_DataCount() { }

	public override void InformationLog(StringBuilder allsb) { }

	internal void InitColliders(ClothProcess cprocess) { }

	public override void Initialize() { }

	public override bool IsValid() { }

	internal JobHandle PostSimulationUpdate(JobHandle jobHandle) { }

	internal JobHandle PreSimulationUpdate(JobHandle jobHandle) { }

	public void Register(ClothProcess cprocess) { }

	internal void RemoveCollider(ColliderComponent col, int teamId) { }

	internal JobHandle StartSimulationStep(JobHandle jobHandle) { }

	internal void UpdateColliders(ClothProcess cprocess) { }

	internal void UpdateParameters(ColliderComponent col, int teamId) { }

}

