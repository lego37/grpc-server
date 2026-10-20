namespace MagicaCloth2;

public class ShapeDistanceReduction : StepReductionBase
{
	[BurstCompile]
	private struct SearchJoinEdgeJob : IJob
	{
		public int vcnt; //Field offset: 0x0
		public float radius; //Field offset: 0x4
		public bool dontMakeLine; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Int32> joinIndices; //Field offset: 0x20
		[ReadOnly]
		public NativeParallelMultiHashMap<UInt16, UInt16> vertexToVertexMap; //Field offset: 0x30
		public NativeList<JoinEdge> joinEdgeList; //Field offset: 0x40

		public override void Execute() { }

	}


	public ShapeDistanceReduction(string name, VirtualMesh mesh, ReductionWorkData workingData, float startMergeLength, float endMergeLength, int maxStep, bool dontMakeLine, float joinPositionAdjustment) { }

	protected virtual void CustomReductionStep() { }

	public virtual void Dispose() { }

	protected virtual void StepInitialize() { }

}

