namespace MagicaCloth2;

public class RenderData : IDisposable, ITransform
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClothProcess, Boolean> <>9__47_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <UpdateUse>b__47_0(ClothProcess x) { }

	}

	[BurstCompile]
	private struct UpdateBoneWeightJob2 : IJobParallelFor
	{
		public int startIndex; //Field offset: 0x0
		public BoneWeight centerBoneWeight; //Field offset: 0x4
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<BoneWeight> meshBoneWeights; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<Int32> mappingReferenceIndices; //Field offset: 0x38
		[ReadOnly]
		public NativeArray<VertexAttribute> mappingAttributes; //Field offset: 0x48

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct UpdatePositionNormalJob2 : IJobParallelFor
	{
		public int startIndex; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> meshLocalPositions; //Field offset: 0x8
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> meshLocalNormals; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<Int32> mappingReferenceIndices; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<VertexAttribute> mappingAttributes; //Field offset: 0x38
		[ReadOnly]
		public NativeArray<float3> mappingPositions; //Field offset: 0x48
		[ReadOnly]
		public NativeArray<float3> mappingNormals; //Field offset: 0x58

		public override void Execute(int index) { }

	}

	[CompilerGenerated]
	private int <ReferenceCount>k__BackingField; //Field offset: 0x10
	private HashSet<ClothProcess> useProcessSet; //Field offset: 0x18
	internal RenderSetupData setupData; //Field offset: 0x20
	private Mesh customMesh; //Field offset: 0x28
	private NativeArray<Vector3> localPositions; //Field offset: 0x30
	private NativeArray<Vector3> localNormals; //Field offset: 0x40
	private NativeArray<BoneWeight> boneWeights; //Field offset: 0x50
	private BoneWeight centerBoneWeight; //Field offset: 0x60
	[CompilerGenerated]
	private bool <UseCustomMesh>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private bool <ChangeCustomMesh>k__BackingField; //Field offset: 0x81
	[CompilerGenerated]
	private bool <ChangePositionNormal>k__BackingField; //Field offset: 0x82
	[CompilerGenerated]
	private bool <ChangeBoneWeight>k__BackingField; //Field offset: 0x83

	public private bool ChangeBoneWeight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool ChangeCustomMesh
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool ChangePositionNormal
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool HasBoneWeight
	{
		internal get { } //Length: 15
	}

	internal bool HasSkinnedMesh
	{
		internal get { } //Length: 15
	}

	internal string Name
	{
		internal get { } //Length: 73
	}

	public private int ReferenceCount
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	internal ResultCode Result
	{
		internal get { } //Length: 31
	}

	public private bool UseCustomMesh
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public RenderData() { }

	internal int AddReferenceCount() { }

	public override void Dispose() { }

	public void EndUse(ClothProcess cprocess) { }

	[CompilerGenerated]
	public bool get_ChangeBoneWeight() { }

	[CompilerGenerated]
	public bool get_ChangeCustomMesh() { }

	[CompilerGenerated]
	public bool get_ChangePositionNormal() { }

	internal bool get_HasBoneWeight() { }

	internal bool get_HasSkinnedMesh() { }

	internal string get_Name() { }

	[CompilerGenerated]
	public int get_ReferenceCount() { }

	internal ResultCode get_Result() { }

	[CompilerGenerated]
	public bool get_UseCustomMesh() { }

	public override void GetUsedTransform(HashSet<Transform> transformSet) { }

	internal void Initialize(Renderer ren) { }

	internal int RemoveReferenceCount() { }

	public override void ReplaceTransform(Dictionary<Int32, Transform> replaceDict) { }

	private void ResetCustomMeshWorkData() { }

	[CompilerGenerated]
	private void set_ChangeBoneWeight(bool value) { }

	[CompilerGenerated]
	private void set_ChangeCustomMesh(bool value) { }

	[CompilerGenerated]
	private void set_ChangePositionNormal(bool value) { }

	[CompilerGenerated]
	private void set_ReferenceCount(int value) { }

	[CompilerGenerated]
	private void set_UseCustomMesh(bool value) { }

	private void SetMesh(Mesh mesh) { }

	public void StartUse(ClothProcess cprocess) { }

	private void SwapCustomMesh() { }

	private void SwapOriginalMesh() { }

	public virtual string ToString() { }

	internal JobHandle UpdateBoneWeight(DataChunk mappingChunk, JobHandle jobHandle = null) { }

	internal JobHandle UpdatePositionNormal(DataChunk mappingChunk, JobHandle jobHandle = null) { }

	internal void UpdateUse(ClothProcess cprocess, int add) { }

	internal void WriteMesh() { }

}

