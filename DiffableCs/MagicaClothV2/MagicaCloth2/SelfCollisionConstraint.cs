namespace MagicaCloth2;

public class SelfCollisionConstraint : IDisposable
{
	[BurstCompile]
	private struct ClearBufferJob : IJob
	{
		[WriteOnly]
		public NativeQueue<EdgeEdgeContact> edgeEdgeContactQueue; //Field offset: 0x0
		[WriteOnly]
		public NativeQueue<PointTriangleContact> pointTriangleContactQueue; //Field offset: 0x8

		public override void Execute() { }

	}

	[BurstCompile]
	private struct EdgeEdgeBroadPhaseJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Primitive> primitiveArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<SortData> sortAndSweepArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<UInt32> processingEdgeEdgeArray; //Field offset: 0x30
		[WriteOnly]
		public ParallelWriter<EdgeEdgeContact> edgeEdgeContactQueue; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<Byte> intersectFlagArray; //Field offset: 0x58

		private void BroadEdgeEdge(ref Primitive pri0, ref Primitive pri1, float thickness, float scr) { }

		public override void Execute(int index) { }

		private void SweepTest(int sortIndex, ref Primitive primitive0, in SortData sd0, in DataChunk subChunk, bool connectionCheck) { }

	}

	public struct EdgeEdgeContact
	{
		public uint flagAndTeamId0; //Field offset: 0x0
		public uint flagAndTeamId1; //Field offset: 0x4
		public half thickness; //Field offset: 0x8
		public half s; //Field offset: 0xA
		public half t; //Field offset: 0xC
		public half3 n; //Field offset: 0xE
		public half2 edgeInvMass0; //Field offset: 0x14
		public half2 edgeInvMass1; //Field offset: 0x18
		public int2 edgeParticleIndex0; //Field offset: 0x1C
		public int2 edgeParticleIndex1; //Field offset: 0x24

		public virtual string ToString() { }

	}

	[BurstCompile]
	private struct EdgeEdgeToListJob : IJob
	{
		[ReadOnly]
		public NativeQueue<EdgeEdgeContact> edgeEdgeContactQueue; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		public NativeList<EdgeEdgeContact> edgeEdgeContactList; //Field offset: 0x8

		public override void Execute() { }

	}

	[BurstCompile]
	private struct InitPrimitiveJob : IJobParallelFor
	{
		public int teamId; //Field offset: 0x0
		public TeamData tdata; //Field offset: 0x8
		public uint kind; //Field offset: 0x188
		public int startPrimitive; //Field offset: 0x18C
		public int startSort; //Field offset: 0x190
		[ReadOnly]
		public NativeArray<int2> edges; //Field offset: 0x198
		[ReadOnly]
		public NativeArray<int3> triangles; //Field offset: 0x1A8
		[NativeDisableParallelForRestriction]
		public NativeArray<Primitive> primitiveArray; //Field offset: 0x1B8
		[NativeDisableParallelForRestriction]
		public NativeArray<SortData> sortArray; //Field offset: 0x1C8

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct IntersectEdgeTriangleJob : IJobParallelForDefer
	{
		public uint mainKind; //Field offset: 0x0
		public int execNumber; //Field offset: 0x4
		public int div; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Primitive> primitiveArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<SortData> sortAndSweepArray; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<UInt32> processingEdgeEdgeArray; //Field offset: 0x40
		[NativeDisableParallelForRestriction]
		public NativeArray<Byte> intersectFlagArray; //Field offset: 0x50

		public override void Execute(int index) { }

		private void IntersectTest(ref Primitive epri, ref Primitive tpri) { }

		private void SweepTest(ref Primitive primitive0, in SortData sd0, in DataChunk subChunk, bool connectionCheck) { }

	}

	[BurstCompile]
	private struct IntersectUpdatePrimitiveJob : IJobParallelForDefer
	{
		public uint kind; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<float3> nextPosArray; //Field offset: 0x18
		[NativeDisableParallelForRestriction]
		public NativeArray<Primitive> primitiveArray; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<UInt32> processingArray; //Field offset: 0x38

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct PointTriangleBroadPhaseJob : IJobParallelForDefer
	{
		public uint mainKind; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<int3> triangles; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<float3> nextPosArray; //Field offset: 0x38
		[ReadOnly]
		public NativeArray<float3> oldPosArray; //Field offset: 0x48
		[ReadOnly]
		public NativeArray<Single> frictionArray; //Field offset: 0x58
		[ReadOnly]
		public NativeArray<Primitive> primitiveArray; //Field offset: 0x68
		[ReadOnly]
		public NativeArray<SortData> sortAndSweepArray; //Field offset: 0x78
		[ReadOnly]
		public NativeArray<UInt32> processingPointTriangleArray; //Field offset: 0x88
		[WriteOnly]
		public ParallelWriter<PointTriangleContact> pointTriangleContactQueue; //Field offset: 0x98
		[ReadOnly]
		public NativeArray<Byte> intersectFlagArray; //Field offset: 0xB0

		private void BroadPointTriangle(ref Primitive p_pri, ref Primitive t_pri, float thickness, float scr, float ang) { }

		public override void Execute(int index) { }

		private void SweepTest(int sortIndex, ref Primitive primitive0, in SortData sd0, in DataChunk subChunk, bool connectionCheck) { }

	}

	public struct PointTriangleContact
	{
		public uint flagAndTeamId0; //Field offset: 0x0
		public uint flagAndTeamId1; //Field offset: 0x4
		public half thickness; //Field offset: 0x8
		public half sign; //Field offset: 0xA
		public int pointParticleIndex; //Field offset: 0xC
		public int3 triangleParticleIndex; //Field offset: 0x10
		public half pointInvMass; //Field offset: 0x1C
		public half3 triangleInvMass; //Field offset: 0x1E

		public virtual string ToString() { }

	}

	[BurstCompile]
	private struct PointTriangleToListJob : IJob
	{
		[ReadOnly]
		public NativeQueue<PointTriangleContact> pointTriangleContactQueue; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		public NativeList<PointTriangleContact> pointTriangleContactList; //Field offset: 0x8

		public override void Execute() { }

	}

	private struct Primitive
	{
		public uint flagAndTeamId; //Field offset: 0x0
		public int sortIndex; //Field offset: 0x4
		public int3 particleIndices; //Field offset: 0x8
		public float3x3 nextPos; //Field offset: 0x14
		public float3x3 oldPos; //Field offset: 0x38
		public float3 invMass; //Field offset: 0x5C
		public float thickness; //Field offset: 0x68

		public bool AnyParticle(in Primitive pri) { }

		public uint GetKind() { }

		public float GetSolveThickness(in Primitive pri) { }

		public int GetTeamId() { }

		public bool HasParticle(int p) { }

		public bool IsIgnore() { }

	}

	internal struct SelfCollisionConstraintParams
	{
		public SelfCollisionMode selfMode; //Field offset: 0x0
		public float4x4 surfaceThicknessCurveData; //Field offset: 0x4
		public SelfCollisionMode syncMode; //Field offset: 0x44
		public float clothMass; //Field offset: 0x48

		public void Convert(SerializeData sdata) { }

	}

	internal enum SelfCollisionMode
	{
		None = 0,
		FullMesh = 2,
	}

	internal class SerializeData : IDataValidate
	{
		public SelfCollisionMode selfMode; //Field offset: 0x10
		public CurveSerializeData surfaceThickness; //Field offset: 0x18
		public SelfCollisionMode syncMode; //Field offset: 0x20
		public MagicaCloth syncPartner; //Field offset: 0x28
		[Range(0, 1)]
		public float clothMass; //Field offset: 0x30

		public SerializeData() { }

		public SerializeData Clone() { }

		public override void DataValidate() { }

		public MagicaCloth GetSyncPartner() { }

	}

	[BurstCompile]
	private struct SolverEdgeEdgeJob : IJobParallelForDefer
	{
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<EdgeEdgeContact> edgeEdgeContactArray; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> countArray; //Field offset: 0x20
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> sumArray; //Field offset: 0x30

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct SolverPointTriangleJob : IJobParallelForDefer
	{
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<PointTriangleContact> pointTriangleContactArray; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> countArray; //Field offset: 0x20
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> sumArray; //Field offset: 0x30

		public override void Execute(int index) { }

	}

	private struct SortData : IComparable<SortData>
	{
		public uint flagAndTeamId; //Field offset: 0x0
		public int primitiveIndex; //Field offset: 0x4
		public float2 firstMinMax; //Field offset: 0x8
		public float2 secondMinMax; //Field offset: 0x10
		public float2 thirdMinMax; //Field offset: 0x18

		public override int CompareTo(SortData other) { }

		public uint GetKind() { }

	}

	[BurstCompile]
	private struct SortJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		public NativeArray<Primitive> primitiveArray; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		public NativeArray<SortData> sortAndSweepArray; //Field offset: 0x20

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct UpdateEdgeEdgeBroadPhaseJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<float3> nextPosArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> oldPosArray; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		public NativeList<EdgeEdgeContact> edgeEdgeContactList; //Field offset: 0x20

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct UpdatePointTriangleBroadPhaseJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<float3> nextPosArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> oldPosArray; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		public NativeList<PointTriangleContact> pointTriangleContactList; //Field offset: 0x20

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct UpdatePrimitiveJob : IJobParallelForDefer
	{
		public uint kind; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<Single> depthArray; //Field offset: 0x38
		[ReadOnly]
		public NativeArray<float3> nextPosArray; //Field offset: 0x48
		[ReadOnly]
		public NativeArray<float3> oldPosArray; //Field offset: 0x58
		[ReadOnly]
		public NativeArray<Single> frictionArray; //Field offset: 0x68
		[NativeDisableParallelForRestriction]
		public NativeArray<Primitive> primitiveArray; //Field offset: 0x78
		[NativeDisableParallelForRestriction]
		public NativeArray<SortData> sortAndSweepArray; //Field offset: 0x88
		[ReadOnly]
		public NativeArray<UInt32> processingArray; //Field offset: 0x98

		public override void Execute(int index) { }

	}

	public const uint KindPoint = 0; //Field offset: 0x0
	public const uint KindEdge = 1; //Field offset: 0x0
	public const uint KindTriangle = 2; //Field offset: 0x0
	public const uint Flag_KindMask = 50331648; //Field offset: 0x0
	public const uint Flag_Fix0 = 67108864; //Field offset: 0x0
	public const uint Flag_Fix1 = 134217728; //Field offset: 0x0
	public const uint Flag_Fix2 = 268435456; //Field offset: 0x0
	public const uint Flag_AllFix = 536870912; //Field offset: 0x0
	public const uint Flag_Ignore = 1073741824; //Field offset: 0x0
	public const uint Flag_Enable = 2147483648; //Field offset: 0x0
	private ExNativeArray<Primitive> primitiveArray; //Field offset: 0x10
	private ExNativeArray<SortData> sortAndSweepArray; //Field offset: 0x18
	[CompilerGenerated]
	private int <PointPrimitiveCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <EdgePrimitiveCount>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private int <TrianglePrimitiveCount>k__BackingField; //Field offset: 0x28
	private NativeQueue<EdgeEdgeContact> edgeEdgeContactQueue; //Field offset: 0x30
	private NativeList<EdgeEdgeContact> edgeEdgeContactList; //Field offset: 0x38
	private NativeQueue<PointTriangleContact> pointTriangleContactQueue; //Field offset: 0x40
	private NativeList<PointTriangleContact> pointTriangleContactList; //Field offset: 0x48
	private NativeArray<Byte> intersectFlagArray; //Field offset: 0x50
	[CompilerGenerated]
	private int <IntersectCount>k__BackingField; //Field offset: 0x60

	public private int EdgePrimitiveCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int IntersectCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int PointPrimitiveCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int TrianglePrimitiveCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public SelfCollisionConstraint() { }

	private static int BinarySearchSortAndlSweep(ref NativeArray<SortData>& sortAndSweepArray, in SortData sd, in DataChunk chunk) { }

	public override void Dispose() { }

	internal void Exit(ClothProcess cprocess) { }

	[CompilerGenerated]
	public int get_EdgePrimitiveCount() { }

	[CompilerGenerated]
	public int get_IntersectCount() { }

	[CompilerGenerated]
	public int get_PointPrimitiveCount() { }

	[CompilerGenerated]
	public int get_TrianglePrimitiveCount() { }

	public bool HasPrimitive() { }

	private void InitPrimitive(int teamId, TeamData tdata, uint kind, int startPrimitive, int startSort, int length) { }

	internal void Register(ClothProcess cprocess) { }

	[CompilerGenerated]
	private void set_EdgePrimitiveCount(int value) { }

	[CompilerGenerated]
	private void set_IntersectCount(int value) { }

	[CompilerGenerated]
	private void set_PointPrimitiveCount(int value) { }

	[CompilerGenerated]
	private void set_TrianglePrimitiveCount(int value) { }

	private JobHandle SolveIntersect(JobHandle jobHandle) { }

	private JobHandle SolverBroadPhase(JobHandle jobHandle) { }

	internal JobHandle SolverConstraint(int updateIndex, JobHandle jobHandle) { }

	private JobHandle SolverRuntimeSelfCollision(int updateIndex, JobHandle jobHandle) { }

	public virtual string ToString() { }

	private JobHandle UpdateBroadPhase(JobHandle jobHandle) { }

	internal void UpdateTeam(int teamId) { }

	internal void WorkBufferUpdate() { }

}

