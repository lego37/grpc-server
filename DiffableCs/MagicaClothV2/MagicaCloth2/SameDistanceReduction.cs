namespace MagicaCloth2;

public class SameDistanceReduction : IDisposable
{
	[BurstCompile]
	private struct FinalMergeVertexJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<Int32> joinIndices; //Field offset: 0x0
		public NativeArray<float3> localNormals; //Field offset: 0x10
		public NativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0x20

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct InitGridJob : IJob
	{
		public int vcnt; //Field offset: 0x0
		public float gridSize; //Field offset: 0x4
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<Int32> joinIndices; //Field offset: 0x18
		public NativeParallelMultiHashMap<int3, Int32> gridMap; //Field offset: 0x28

		public override void Execute() { }

	}

	[BurstCompile]
	private struct JoinJob : IJob
	{
		[ReadOnly]
		public NativeParallelHashSet<int2> joinPairSet; //Field offset: 0x0
		public NativeArray<Int32> joinIndices; //Field offset: 0x10
		public NativeParallelMultiHashMap<UInt16, UInt16> vertexToVertexMap; //Field offset: 0x20
		public NativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0x30
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x40
		public NativeReference<Int32> result; //Field offset: 0x50

		public override void Execute() { }

	}

	[BurstCompile]
	private struct SearchJoinJob : IJob
	{
		public int vcnt; //Field offset: 0x0
		public float gridSize; //Field offset: 0x4
		public float radius; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Int32> joinIndices; //Field offset: 0x20
		[ReadOnly]
		public NativeParallelMultiHashMap<int3, Int32> gridMap; //Field offset: 0x30
		public NativeParallelHashSet<int2> joinPairSet; //Field offset: 0x40

		public override void Execute() { }

	}

	[BurstCompile]
	private struct UpdateJoinIndexJob : IJobParallelFor
	{
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> joinIndices; //Field offset: 0x0

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct UpdateLinkIndexJob : IJobParallelFor
	{
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> joinIndices; //Field offset: 0x0
		public NativeParallelMultiHashMap<UInt16, UInt16> vertexToVertexMap; //Field offset: 0x10

		public override void Execute(int vindex) { }

	}

	private string name; //Field offset: 0x10
	private VirtualMesh vmesh; //Field offset: 0x18
	private ReductionWorkData workData; //Field offset: 0x20
	private ResultCode result; //Field offset: 0x28
	private float mergeLength; //Field offset: 0x30
	private GridMap<Int32> gridMap; //Field offset: 0x38
	private NativeParallelHashSet<int2> joinPairSet; //Field offset: 0x40
	private NativeReference<Int32> resultRef; //Field offset: 0x50

	public ResultCode Result
	{
		 get { } //Length: 5
	}

	public SameDistanceReduction() { }

	public SameDistanceReduction(string name, VirtualMesh mesh, ReductionWorkData workingData, float mergeLength) { }

	public override void Dispose() { }

	public ResultCode get_Result() { }

	public ResultCode Reduction() { }

	private void UpdateJoinAndLink() { }

	private void UpdateReductionResultJob() { }

}

