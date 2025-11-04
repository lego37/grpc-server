namespace MagicaCloth2;

public abstract class StepReductionBase : IDisposable
{
	[BurstCompile]
	private struct DeterminJoinEdgeJob : IJob
	{
		public int stepIndex; //Field offset: 0x0
		public float mergeLength; //Field offset: 0x4
		[ReadOnly]
		public NativeList<JoinEdge> joinEdgeList; //Field offset: 0x8
		public NativeParallelHashSet<Int32> completeVertexSet; //Field offset: 0x10
		public NativeList<int2> removePairList; //Field offset: 0x20
		public NativeArray<Int32> resultArray; //Field offset: 0x28

		public override void Execute() { }

	}

	[BurstCompile]
	private struct FinalMergeVertexJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<Int32> joinIndices; //Field offset: 0x0
		public NativeArray<float3> localNormals; //Field offset: 0x10
		public NativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0x20

		public override void Execute(int vindex) { }

	}

	internal struct JoinEdge : IComparable<JoinEdge>
	{
		public int2 vertexPair; //Field offset: 0x0
		public float cost; //Field offset: 0x8

		public override int CompareTo(JoinEdge other) { }

		public bool Contains(in int2 pair) { }

	}

	[BurstCompile]
	private struct JoinPairJob : IJob
	{
		public float joinPositionAdjustment; //Field offset: 0x0
		[ReadOnly]
		public NativeList<int2> removePairList; //Field offset: 0x8
		public NativeArray<float3> localPositions; //Field offset: 0x10
		public NativeArray<float3> localNormals; //Field offset: 0x20
		public NativeParallelMultiHashMap<UInt16, UInt16> vertexToVertexMap; //Field offset: 0x30
		public NativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0x40
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x50
		public NativeArray<Int32> joinIndices; //Field offset: 0x60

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

	protected string name; //Field offset: 0x10
	protected VirtualMesh vmesh; //Field offset: 0x18
	protected ReductionWorkData workData; //Field offset: 0x20
	protected ResultCode result; //Field offset: 0x28
	protected float startMergeLength; //Field offset: 0x30
	protected float endMergeLength; //Field offset: 0x34
	protected int maxStep; //Field offset: 0x38
	protected bool dontMakeLine; //Field offset: 0x3C
	protected float joinPositionAdjustment; //Field offset: 0x40
	protected int nowStepIndex; //Field offset: 0x44
	protected float nowMergeLength; //Field offset: 0x48
	protected float nowStepScale; //Field offset: 0x4C
	protected NativeList<JoinEdge> joinEdgeList; //Field offset: 0x50
	private NativeParallelHashSet<Int32> completeVertexSet; //Field offset: 0x58
	private NativeList<int2> removePairList; //Field offset: 0x68
	private NativeArray<Int32> resultArray; //Field offset: 0x70

	public ResultCode Result
	{
		 get { } //Length: 5
	}

	public StepReductionBase() { }

	public StepReductionBase(string name, VirtualMesh mesh, ReductionWorkData workingData, float startMergeLength, float endMergeLength, int maxStep, bool dontMakeLine, float joinPositionAdjustment) { }

	protected static bool CheckJoin(in NativeArray<FixedList128Bytes`1<UInt16>>& vertexToVertexArray, int vindex, int tvindex, in FixedList128Bytes<UInt16>& vlist, in FixedList128Bytes<UInt16>& tvlist, bool dontMakeLine) { }

	protected static bool CheckJoin2(in NativeParallelMultiHashMap<UInt16, UInt16>& vertexToVertexMap, int vindex, int tvindex, bool dontMakeLine) { }

	protected override void CustomReductionStep() { }

	private void DetermineJoinEdge() { }

	public override void Dispose() { }

	public ResultCode get_Result() { }

	private void InitStep() { }

	private bool IsEndStep() { }

	private void NextStep() { }

	private void PostReductionStep() { }

	private void PreReductionStep() { }

	public ResultCode Reduction() { }

	private void ReductionStep() { }

	private void RunJoinEdge() { }

	private void SortJoinEdge() { }

	protected override void StepInitialize() { }

	private void UpdateJoinAndLink() { }

	private void UpdateReductionResultJob() { }

}

