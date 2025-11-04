namespace MagicaCloth2;

public class SimpleDistanceReduction : StepReductionBase
{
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
	private struct SearchJoinEdgeJob : IJob
	{
		public int vcnt; //Field offset: 0x0
		public float gridSize; //Field offset: 0x4
		public float radius; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Int32> joinIndices; //Field offset: 0x20
		[ReadOnly]
		public NativeParallelMultiHashMap<UInt16, UInt16> vertexToVertexMap; //Field offset: 0x30
		[ReadOnly]
		public NativeParallelMultiHashMap<int3, Int32> gridMap; //Field offset: 0x40
		[WriteOnly]
		public NativeList<JoinEdge> joinEdgeList; //Field offset: 0x50

		public override void Execute() { }

	}

	private GridMap<Int32> gridMap; //Field offset: 0x80

	public SimpleDistanceReduction(string name, VirtualMesh mesh, ReductionWorkData workingData, float startMergeLength, float endMergeLength, int maxStep, bool dontMakeLine, float joinPositionAdjustment) { }

	protected virtual void CustomReductionStep() { }

	public virtual void Dispose() { }

	protected virtual void StepInitialize() { }

}

