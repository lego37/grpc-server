namespace MagicaCloth2;

public class SelectionData : IValid
{
	[BurstCompile]
	private struct ConvertSelectionJob : IJobParallelFor
	{
		public float gridSize; //Field offset: 0x0
		public float radius; //Field offset: 0x4
		[ReadOnly]
		public NativeArray<float3> toPositions; //Field offset: 0x8
		[WriteOnly]
		public NativeArray<VertexAttribute> toAttributes; //Field offset: 0x18
		[ReadOnly]
		public NativeParallelMultiHashMap<int3, Int32> gridMap; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<float3> fromPositions; //Field offset: 0x38
		[ReadOnly]
		public NativeArray<VertexAttribute> fromAttributes; //Field offset: 0x48

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct CreateGridMapJob : IJob
	{
		public bool move; //Field offset: 0x0
		public bool fix; //Field offset: 0x1
		public bool ignore; //Field offset: 0x2
		public bool invalid; //Field offset: 0x3
		public NativeParallelMultiHashMap<int3, Int32> gridMap; //Field offset: 0x8
		public float gridSize; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<float3> positions; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<VertexAttribute> attribute; //Field offset: 0x30

		public override void Execute() { }

	}

	[BurstCompile]
	private struct TransformPositionJob : IJobParallelFor
	{
		public float4x4 transformMatrix; //Field offset: 0x0
		public NativeArray<float3> localPositions; //Field offset: 0x40

		public override void Execute(int index) { }

	}

	public float3[] positions; //Field offset: 0x10
	public VertexAttribute[] attributes; //Field offset: 0x18
	public float maxConnectionDistance; //Field offset: 0x20
	public bool userEdit; //Field offset: 0x24

	public int Count
	{
		 get { } //Length: 14
	}

	public SelectionData() { }

	public SelectionData(int cnt) { }

	public SelectionData(VirtualMesh vmesh, float4x4 transformMatrix) { }

	public void AddRange(float3[] addPositions, VertexAttribute[] addAttributes = null) { }

	public SelectionData Clone() { }

	public bool Compare(SelectionData sdata) { }

	public void ConvertFrom(SelectionData from) { }

	public static GridMap<Int32> CreateGridMapRun(float gridSize, in NativeArray<float3>& positions, in NativeArray<VertexAttribute>& attributes, bool move = true, bool fix = true, bool ignore = true, bool invalid = true) { }

	public void Fill(VertexAttribute attr) { }

	public int get_Count() { }

	public NativeArray<VertexAttribute> GetAttributeNativeArray() { }

	public NativeArray<float3> GetPositionNativeArray() { }

	public NativeArray<float3> GetPositionNativeArray(float4x4 transformMatrix) { }

	public bool IsUserEdit() { }

	public override bool IsValid() { }

	public void Merge(SelectionData from) { }

}

