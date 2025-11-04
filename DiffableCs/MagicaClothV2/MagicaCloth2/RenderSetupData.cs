namespace MagicaCloth2;

public class RenderSetupData : IDisposable, ITransform
{
	internal enum BoneConnectionMode
	{
		Line = 0,
		AutomaticMesh = 1,
		SequentialLoopMesh = 2,
		SequentialNonLoopMesh = 3,
	}

	[BurstCompile]
	private struct GetBoneWeightJos : IJob
	{
		public int vcnt; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Byte> bonesPerVertexArray; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<BoneWeight1> boneWeightArray; //Field offset: 0x18
		[WriteOnly]
		public NativeArray<BoneWeight> boneWeights; //Field offset: 0x28

		public override void Execute() { }

	}

	[BurstCompile]
	private struct ReadTransformJob : IJobParallelForTransform
	{
		[WriteOnly]
		public NativeArray<float3> positions; //Field offset: 0x0
		[WriteOnly]
		public NativeArray<quaternion> rotations; //Field offset: 0x10
		[WriteOnly]
		public NativeArray<float3> scales; //Field offset: 0x20
		[WriteOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x30
		[WriteOnly]
		public NativeArray<quaternion> localRotations; //Field offset: 0x40
		[WriteOnly]
		public NativeArray<quaternion> inverseRotations; //Field offset: 0x50

		public override void Execute(int index, TransformAccess transform) { }

	}

	internal enum SetupType
	{
		Mesh = 0,
		Bone = 1,
	}

	[BurstCompile]
	private struct VertexWeight5BoneCheckJob : IJob
	{
		public int vcnt; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Byte> bonesPerVertexArray; //Field offset: 0x8
		[WriteOnly]
		public NativeReference<Result> result; //Field offset: 0x18

		public override void Execute() { }

	}

	public ResultCode result; //Field offset: 0x10
	public string name; //Field offset: 0x18
	public SetupType setupType; //Field offset: 0x20
	public Renderer renderer; //Field offset: 0x28
	public SkinnedMeshRenderer skinRenderer; //Field offset: 0x30
	public MeshFilter meshFilter; //Field offset: 0x38
	public Mesh originalMesh; //Field offset: 0x40
	public int vertexCount; //Field offset: 0x48
	public bool hasSkinnedMesh; //Field offset: 0x4C
	public bool hasBoneWeight; //Field offset: 0x4D
	public MeshDataArray meshDataArray; //Field offset: 0x50
	public int skinRootBoneIndex; //Field offset: 0x60
	public int skinBoneCount; //Field offset: 0x64
	public List<Matrix4x4> bindPoseList; //Field offset: 0x68
	public NativeArray<Byte> bonesPerVertexArray; //Field offset: 0x70
	public NativeArray<BoneWeight1> boneWeightArray; //Field offset: 0x80
	public List<Int32> rootTransformIdList; //Field offset: 0x90
	public BoneConnectionMode boneConnectionMode; //Field offset: 0x98
	public List<Transform> transformList; //Field offset: 0xA0
	public List<Int32> transformIdList; //Field offset: 0xA8
	public List<Int32> transformParentIdList; //Field offset: 0xB0
	public List<FixedList512Bytes`1<Int32>> transformChildIdList; //Field offset: 0xB8
	public NativeArray<float3> transformPositions; //Field offset: 0xC0
	public NativeArray<quaternion> transformRotations; //Field offset: 0xD0
	public NativeArray<float3> transformLocalPositins; //Field offset: 0xE0
	public NativeArray<quaternion> transformLocalRotations; //Field offset: 0xF0
	public NativeArray<float3> transformScales; //Field offset: 0x100
	public NativeArray<quaternion> transformInverseRotations; //Field offset: 0x110
	public int renderTransformIndex; //Field offset: 0x120
	public float4x4 initRenderLocalToWorld; //Field offset: 0x124
	public float4x4 initRenderWorldtoLocal; //Field offset: 0x164
	public quaternion initRenderRotation; //Field offset: 0x1A4
	public float3 initRenderScale; //Field offset: 0x1B4

	public int TransformCount
	{
		 get { } //Length: 69
	}

	public RenderSetupData(Renderer ren) { }

	public RenderSetupData(Transform renderTransform, List<Transform> rootTransforms, BoneConnectionMode connectionMode = 0, string name = "(no name)") { }

	public override void Dispose() { }

	public int get_TransformCount() { }

	public void GetBoneWeightsRun(NativeArray<BoneWeight> weights) { }

	public int GetParentTransformIndex(int index, bool centerExcluded) { }

	public float4x4 GetRendeerLocalToWorldMatrix() { }

	public Transform GetRendeerTransform() { }

	public int GetRenderTransformId() { }

	public Transform GetSkinRootTransform() { }

	public int GetSkinRootTransformId() { }

	public int GetTransformIndexFromId(int id) { }

	public override void GetUsedTransform(HashSet<Transform> transformSet) { }

	public bool IsFaild() { }

	public bool IsSuccess() { }

	private void ReadTransformInformation(bool includeChilds) { }

	public override void ReplaceTransform(Dictionary<Int32, Transform> replaceDict) { }

}

