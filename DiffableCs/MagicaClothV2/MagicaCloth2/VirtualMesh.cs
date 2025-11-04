namespace MagicaCloth2;

public class VirtualMesh : IDisposable, IValid
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass62_0
	{
		public int pid; //Field offset: 0x10

		public <>c__DisplayClass62_0() { }

		internal bool <CreateCustomSkinning>b__0(TransformRecord x) { }

	}

	[BurstCompile]
	private struct Add_CalcBindPoseJob : IJobParallelFor
	{
		public int skinBoneOffset; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Int32> srcSkinBoneTransformIndices; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<float3> srcTransformPositionArray; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<quaternion> srcTransformRotationArray; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<float3> srcTransformScaleArray; //Field offset: 0x38
		public float4x4 dstCenterLocalToWorldMatrix; //Field offset: 0x48
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float4x4> dstSkinBoneBindPoses; //Field offset: 0x88

		public override void Execute(int boneIndex) { }

	}

	[BurstCompile]
	private struct Add_CopyVerticesJob : IJobParallelFor
	{
		public int vertexOffset; //Field offset: 0x0
		public int skinBoneOffset; //Field offset: 0x4
		public float4x4 toM; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<VertexAttribute> srcAttributes; //Field offset: 0x48
		[ReadOnly]
		public NativeArray<float3> srclocalPositions; //Field offset: 0x58
		[ReadOnly]
		public NativeArray<float3> srclocalNormals; //Field offset: 0x68
		[ReadOnly]
		public NativeArray<float3> srclocalTangents; //Field offset: 0x78
		[ReadOnly]
		public NativeArray<float2> srcUV; //Field offset: 0x88
		[ReadOnly]
		public NativeArray<VirtualMeshBoneWeight> srcBoneWeights; //Field offset: 0x98
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<VertexAttribute> dstAttributes; //Field offset: 0xA8
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> dstlocalPositions; //Field offset: 0xB8
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> dstlocalNormals; //Field offset: 0xC8
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> dstlocalTangents; //Field offset: 0xD8
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float2> dstUV; //Field offset: 0xE8
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<VirtualMeshBoneWeight> dstBoneWeights; //Field offset: 0xF8
		[ReadOnly]
		public NativeArray<Int32> dstSkinBoneIndices; //Field offset: 0x108

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct BaseLine_Bone_CreateBoneChildInfoJob : IJob
	{
		public int vcnt; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Int32> parentIndices; //Field offset: 0x8
		public NativeParallelMultiHashMap<Int32, UInt16> childMap; //Field offset: 0x18

		public override void Execute() { }

	}

	[BurstCompile]
	private struct BaseLine_CalcLocalPositionRotationJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<Int32> parentIndices; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<float3> localNormals; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<float3> localTangents; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<UInt16> baseLineIndices; //Field offset: 0x40
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> vertexLocalPositions; //Field offset: 0x50
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<quaternion> vertexLocalRotations; //Field offset: 0x60

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct BaseLine_CalcMaxBaseLineLengthJob : IJob
	{
		public int vcnt; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<VertexAttribute> attribues; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<Int32> vertexParentIndices; //Field offset: 0x28
		[WriteOnly]
		public NativeArray<Single> vertexDepths; //Field offset: 0x38
		[WriteOnly]
		public NativeArray<Int32> vertexRootIndices; //Field offset: 0x48
		public NativeArray<Single> rootLengthArray; //Field offset: 0x58

		public override void Execute() { }

	}

	[BurstCompile]
	private struct BaseLine_Mesh_CareteFixedListJob : IJob
	{
		public int vcnt; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<VertexAttribute> attribues; //Field offset: 0x8
		public NativeList<Int32> fixedList; //Field offset: 0x18

		public override void Execute() { }

	}

	[BurstCompile]
	private struct BaseLine_Mesh_CreateParentJob2 : IJob
	{
		public int vcnt; //Field offset: 0x0
		public float avgDist; //Field offset: 0x4
		[ReadOnly]
		public NativeArray<VertexAttribute> attribues; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<UInt32> vertexToVertexIndexArray; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<UInt16> vertexToVertexDataArray; //Field offset: 0x38
		public NativeArray<Int32> vertexParentIndices; //Field offset: 0x48
		public NativeParallelMultiHashMap<Int32, UInt16> vertexChildMap; //Field offset: 0x58
		[ReadOnly]
		public NativeList<Int32> fixedList; //Field offset: 0x68
		public NativeList<BaseLineWork> nextList; //Field offset: 0x70
		public NativeArray<Byte> markBuff; //Field offset: 0x78
		public NativeParallelHashMap<Int32, BaseLineWork> vertexMap; //Field offset: 0x88

		public override void Execute() { }

	}

	private struct BaseLineWork : IComparable<BaseLineWork>
	{
		public int vindex; //Field offset: 0x0
		public float dist; //Field offset: 0x4

		public override int CompareTo(BaseLineWork other) { }

	}

	[BurstCompile]
	private struct Import_BoneVertexJob : IJobParallelFor
	{
		public float4x4 WtoL; //Field offset: 0x0
		public float4x4 LtoW; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<float3> transformPositions; //Field offset: 0x80
		[ReadOnly]
		public NativeArray<quaternion> transformRotations; //Field offset: 0x90
		[ReadOnly]
		public NativeArray<float3> transformScales; //Field offset: 0xA0
		[WriteOnly]
		public NativeArray<float3> localPositions; //Field offset: 0xB0
		[WriteOnly]
		public NativeArray<float3> localNormals; //Field offset: 0xC0
		[WriteOnly]
		public NativeArray<float3> localTangents; //Field offset: 0xD0
		[WriteOnly]
		public NativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0xE0
		[WriteOnly]
		public NativeArray<float4x4> skinBoneBindPoses; //Field offset: 0xF0

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Import_BoneWeightJob1 : IJob
	{
		public int vcnt; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Byte> bonesPerVertexArray; //Field offset: 0x8
		[WriteOnly]
		public NativeArray<Int32> startBoneWeightIndices; //Field offset: 0x18

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Import_BoneWeightJob2 : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<Int32> startBoneWeightIndices; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<BoneWeight1> boneWeightArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Byte> bonesPerVertexArray; //Field offset: 0x20
		[WriteOnly]
		public NativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0x30

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Import_CalcSkinningJob : IJobParallelFor
	{
		public NativeArray<float3> localPositions; //Field offset: 0x0
		public NativeArray<float3> localNormals; //Field offset: 0x10
		public NativeArray<float3> localTangents; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<Int32> skinBoneTransformIndices; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<float4x4> bindPoses; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<float3> transformPositionArray; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<quaternion> transformRotationArray; //Field offset: 0x70
		[ReadOnly]
		public NativeArray<float3> transformScaleArray; //Field offset: 0x80
		public float4x4 toM; //Field offset: 0x90

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Import_GenerateTangentJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3> localNormals; //Field offset: 0x0
		[WriteOnly]
		public NativeArray<float3> localTangents; //Field offset: 0x10

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Mapping_CalcConnectionVertexDataJob : IJob
	{
		public float gridSize; //Field offset: 0x0
		public float searchRadius; //Field offset: 0x4
		public float4x4 toP; //Field offset: 0x8
		public int vcnt; //Field offset: 0x48
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<Int32> transformIds; //Field offset: 0x70
		[WriteOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x80
		[ReadOnly]
		public NativeParallelMultiHashMap<int3, Int32> gridMap; //Field offset: 0x90
		[ReadOnly]
		public NativeArray<VertexAttribute> proxyAttributes; //Field offset: 0xA0
		[ReadOnly]
		public NativeArray<float3> proxyLocalPositions; //Field offset: 0xB0
		[ReadOnly]
		public NativeArray<VirtualMeshBoneWeight> proxyBoneWeights; //Field offset: 0xC0
		[ReadOnly]
		public NativeArray<Int32> proxyTransformIds; //Field offset: 0xD0
		[WriteOnly]
		public NativeArray<MappingWorkData> mappingWorkData; //Field offset: 0xE0

		public override void Execute() { }

	}

	private struct Mapping_CalcDirectWeightJob : IJob
	{
		public int vcnt; //Field offset: 0x0
		public float weightLength; //Field offset: 0x4
		[ReadOnly]
		public NativeArray<MappingWorkData> mappingWorkData; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x18
		[WriteOnly]
		public NativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<float3> proxyLocalPositions; //Field offset: 0x38
		[ReadOnly]
		public NativeArray<UInt32> proxyVertexToVertexIndexArray; //Field offset: 0x48
		[ReadOnly]
		public NativeArray<UInt16> proxyVertexToVertexDataArray; //Field offset: 0x58
		public NativeParallelHashSet<UInt16> useSet; //Field offset: 0x68

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Mapping_CalcWeightJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<MappingWorkData> mappingWorkData; //Field offset: 0x0
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x10
		[WriteOnly]
		public NativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<VertexAttribute> proxyAttributes; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<float3> proxyLocalPositions; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<float3> proxyLocalNormals; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<UInt32> proxyVertexToVertexIndexArray; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<UInt16> proxyVertexToVertexDataArray; //Field offset: 0x70

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Mapping_DirectConnectionVertexDataJob : IJob
	{
		public float4x4 toP; //Field offset: 0x0
		public int vcnt; //Field offset: 0x40
		public DataChunk mergeChunk; //Field offset: 0x44
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x50
		[WriteOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<Int32> joinIndices; //Field offset: 0x70
		[ReadOnly]
		public NativeArray<VertexAttribute> proxyAttributes; //Field offset: 0x80
		[ReadOnly]
		public NativeArray<float3> proxyLocalPositions; //Field offset: 0x90
		[WriteOnly]
		public NativeArray<MappingWorkData> mappingWorkData; //Field offset: 0xA0

		public override void Execute() { }

	}

	private struct MappingWorkData
	{
		public float3 position; //Field offset: 0x0
		public int vertexIndex; //Field offset: 0xC
		public int proxyVertexIndex; //Field offset: 0x10
		public float proxyVertexDistance; //Field offset: 0x14

	}

	internal enum MeshType
	{
		NormalMesh = 0,
		NormalBoneMesh = 1,
		ProxyMesh = 2,
		ProxyBoneMesh = 3,
		Mapping = 4,
	}

	[BurstCompile]
	private struct Optimize_EdgeToTrianlgeJob : IJob
	{
		public int tcnt; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<int3> triangles; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x18
		public NativeParallelHashMap<int2, FixedList128Bytes`1<Int32>> edgeToTriangleList; //Field offset: 0x28
		[WriteOnly]
		public NativeList<int3> newTriangles; //Field offset: 0x38
		public NativeParallelHashSet<int4> useQuadSet; //Field offset: 0x40
		public NativeParallelHashSet<int3> removeTriangleSet; //Field offset: 0x50

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Organize_CollectUseSkinBoneJob : IJob
	{
		public int oldVertexCount; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Int32> joinIndices; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<VirtualMeshBoneWeight> oldBoneWeights; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<float4x4> oldBindPoses; //Field offset: 0x28
		public NativeParallelHashMap<Int32, Int32> useSkinBoneMap; //Field offset: 0x38
		public NativeList<Int32> newSkinBoneTransformIndices; //Field offset: 0x48
		public NativeList<float4x4> newSkinBoneBindPoses; //Field offset: 0x50
		public NativeReference<Int32> newSkinBoneCount; //Field offset: 0x58
		public NativeList<Int32> useSkinBoneMapKeyList; //Field offset: 0x68

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Organize_CopyVertexJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<Int32> joinIndices; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Int32> vertexRemapIndices; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<VertexAttribute> oldAttributes; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<float3> oldLocalPositions; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<float3> oldLocalNormals; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<float3> oldLocalTangents; //Field offset: 0x50
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<VertexAttribute> newAttributes; //Field offset: 0x60
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> newLocalPositions; //Field offset: 0x70
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> newLocalNormals; //Field offset: 0x80
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> newLocalTangents; //Field offset: 0x90

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct Organize_CreateLineTriangleJob : IJob
	{
		public int newVertexCount; //Field offset: 0x0
		[ReadOnly]
		public NativeParallelMultiHashMap<UInt16, UInt16> newVertexToVertexMap; //Field offset: 0x8
		[WriteOnly]
		public NativeParallelHashSet<int2> edgeSet; //Field offset: 0x18

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Organize_CreateLineTriangleJob2 : IJob
	{
		[ReadOnly]
		public NativeParallelMultiHashMap<UInt16, UInt16> newVertexToVertexMap; //Field offset: 0x0
		[WriteOnly]
		public NativeList<int2> newLineList; //Field offset: 0x10
		[ReadOnly]
		public NativeParallelHashSet<int2> edgeSet; //Field offset: 0x18
		[WriteOnly]
		public NativeParallelHashSet<int3> triangleSet; //Field offset: 0x28

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Organize_CreateNewTriangleJob3 : IJob
	{
		[WriteOnly]
		public NativeList<int3> newTriangleList; //Field offset: 0x0
		[ReadOnly]
		public NativeParallelHashSet<int3> triangleSet; //Field offset: 0x8

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Organize_RemapBoneWeightJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<Int32> joinIndices; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Int32> vertexRemapIndices; //Field offset: 0x10
		[ReadOnly]
		public NativeParallelHashMap<Int32, Int32> useSkinBoneMap; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<Int32> oldSkinBoneIndices; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<VirtualMeshBoneWeight> oldBoneWeights; //Field offset: 0x40
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<VirtualMeshBoneWeight> newBoneWeights; //Field offset: 0x50

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Organize_RemapLinkPointArrayJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<Int32> joinIndices; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Int32> vertexRemapIndices; //Field offset: 0x10
		[ReadOnly]
		public NativeParallelMultiHashMap<UInt16, UInt16> oldVertexToVertexMap; //Field offset: 0x20
		[NativeDisableParallelForRestriction]
		public NativeParallelMultiHashMap<UInt16, UInt16> newVertexToVertexMap; //Field offset: 0x30

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Organize_RemapVertexJob : IJob
	{
		public int oldVertexCount; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Int32> joinIndices; //Field offset: 0x8
		public NativeArray<Int32> vertexRemapIndices; //Field offset: 0x18

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Proxy_ApplySelectionJob : IJobParallelFor
	{
		public float gridSize; //Field offset: 0x0
		public float radius; //Field offset: 0x4
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x8
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x18
		[ReadOnly]
		public NativeParallelMultiHashMap<int3, Int32> gridMap; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<float3> selectionPositions; //Field offset: 0x38
		[ReadOnly]
		public NativeArray<VertexAttribute> selectionAttributes; //Field offset: 0x48

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Proxy_BoneClothApplayTransformFlagJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x0
		public NativeArray<ExBitFlag8> transformFlags; //Field offset: 0x10

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Proxy_CalcCustomSkinningWeightsJob : IJobParallelFor
	{
		public bool isBoneCloth; //Field offset: 0x0
		public float angularAttenuation; //Field offset: 0x4
		public float distanceReduction; //Field offset: 0x8
		public float distancePow; //Field offset: 0xC
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x20
		[ReadOnly]
		public NativeList<SkinningBoneInfo> boneInfoList; //Field offset: 0x30
		[WriteOnly]
		public NativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0x38

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Proxy_CalcEdgeToTriangleJob : IJob
	{
		public int tcnt; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<int3> triangles; //Field offset: 0x8
		public NativeParallelMultiHashMap<int2, UInt16> edgeToTriangles; //Field offset: 0x18

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Proxy_CalcTriangleNormalJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<int3> triangles; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> localPositins; //Field offset: 0x10
		[WriteOnly]
		public NativeArray<float3> triangleNormals; //Field offset: 0x20

		public override void Execute(int tindex) { }

	}

	[BurstCompile]
	private struct Proxy_CalcTriangleTangentJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<int3> triangles; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> localPositins; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<float2> uv; //Field offset: 0x20
		[WriteOnly]
		public NativeArray<float3> triangleTangents; //Field offset: 0x30

		public override void Execute(int tindex) { }

	}

	[BurstCompile]
	private struct Proxy_CalcVertexBindPoseJob2 : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> localNormals; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<float3> localTangents; //Field offset: 0x20
		[WriteOnly]
		public NativeArray<float3> vertexBindPosePositions; //Field offset: 0x30
		[WriteOnly]
		public NativeArray<quaternion> vertexBindPoseRotations; //Field offset: 0x40

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Proxy_CalcVertexNormalTangentFromTriangleJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3> triangleNormals; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> triangleTangents; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<FixedList32Bytes`1<UInt32>> vertexToTriangles; //Field offset: 0x20
		public NativeArray<float3> localNormals; //Field offset: 0x30
		public NativeArray<float3> localTangents; //Field offset: 0x40

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Proxy_CalcVertexToTransformJob : IJobParallelFor
	{
		public quaternion invRot; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> localNormals; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<float3> localTangents; //Field offset: 0x20
		[WriteOnly]
		public NativeArray<quaternion> vertexToTransformRotations; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<quaternion> transformRotations; //Field offset: 0x40

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Proxy_CalcVertexToVertexFromLineJob : IJob
	{
		public int lineCount; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<int2> lines; //Field offset: 0x8
		public NativeParallelMultiHashMap<Int32, UInt16> vertexToVertexMap; //Field offset: 0x18
		public NativeParallelHashSet<int2> edgeSet; //Field offset: 0x28

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Proxy_CalcVertexToVertexFromTriangleJob : IJob
	{
		public int triangleCount; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<int3> triangles; //Field offset: 0x8
		public NativeParallelMultiHashMap<Int32, UInt16> vertexToVertexMap; //Field offset: 0x18
		public NativeParallelHashSet<int2> edgeSet; //Field offset: 0x28

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Proxy_CreateEdgeFlagJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<int2> edges; //Field offset: 0x0
		[ReadOnly]
		public NativeParallelMultiHashMap<int2, UInt16> edgeToTriangles; //Field offset: 0x10
		[WriteOnly]
		public NativeArray<ExBitFlag8> edgeFlags; //Field offset: 0x20

		public override void Execute(int eindex) { }

	}

	[BurstCompile]
	private struct Proxy_CreateVertexToTrianglesJob : IJob
	{
		[ReadOnly]
		public NativeArray<int3> triangles; //Field offset: 0x0
		public NativeArray<FixedList32Bytes`1<UInt32>> vertexToTriangles; //Field offset: 0x10

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Proxy_OrganizeVertexToTrianglsJob : IJobParallelFor
	{
		public NativeArray<FixedList32Bytes`1<UInt32>> vertexToTriangles; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> triangleNormals; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<float3> triangleTangents; //Field offset: 0x20
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x30

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct ProxyCreateFixedListAndAABBJob : IJob
	{
		public int vcnt; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<UInt32> vertexToVertexIndexArray; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<UInt16> vertexToVertexDataArray; //Field offset: 0x38
		[WriteOnly]
		public NativeReference<AABB> outAABB; //Field offset: 0x48
		[WriteOnly]
		public NativeList<UInt16> fixedList; //Field offset: 0x58
		[WriteOnly]
		public NativeReference<float3> localCenterPosition; //Field offset: 0x60

		public override void Execute() { }

	}

	[BurstCompile]
	private struct ProxyNormalRadiationAdjustmentJob : IJobParallelFor
	{
		public float3 center; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Int32> vertexParentIndices; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<UInt32> vertexChildIndexArray; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<UInt16> vertexChildDataArray; //Field offset: 0x40
		public NativeArray<float3> localNormals; //Field offset: 0x50
		public NativeArray<float3> localTangents; //Field offset: 0x60
		[WriteOnly]
		public NativeArray<quaternion> normalAdjustmentRotations; //Field offset: 0x70

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Reduction_InitVertexToVertexJob2 : IJob
	{
		public int triangleCount; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<int3> triangles; //Field offset: 0x8
		public NativeParallelMultiHashMap<UInt16, UInt16> vertexToVertexMap; //Field offset: 0x18

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Select_GridJob : IJob
	{
		public float gridSize; //Field offset: 0x0
		[ReadOnly]
		public NativeParallelMultiHashMap<int3, Int32> gridMap; //Field offset: 0x8
		public int selectionCount; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<float3> selectionPositions; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<VertexAttribute> selectionAttributes; //Field offset: 0x30
		public int vertexCount; //Field offset: 0x40
		public int triangleCount; //Field offset: 0x44
		public float searchRadius; //Field offset: 0x48
		[ReadOnly]
		public NativeArray<float3> meshPositions; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<int3> meshTriangles; //Field offset: 0x60
		public NativeList<int3> newTriangles; //Field offset: 0x70
		public NativeArray<Int32> newVertexRemapIndices; //Field offset: 0x78
		[WriteOnly]
		public NativeReference<Int32> newVertexCount; //Field offset: 0x88

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Select_PackVertexJob : IJob
	{
		public int vertexCount; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Int32> newVertexRemapIndices; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<float3> localNormals; //Field offset: 0x38
		[ReadOnly]
		public NativeArray<float3> localTangents; //Field offset: 0x48
		[ReadOnly]
		public NativeArray<float2> uv; //Field offset: 0x58
		[ReadOnly]
		public NativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0x68
		[WriteOnly]
		public NativeArray<Int32> newReferenceIndices; //Field offset: 0x78
		[WriteOnly]
		public NativeArray<VertexAttribute> newAttributes; //Field offset: 0x88
		[WriteOnly]
		public NativeArray<float3> newLocalPositions; //Field offset: 0x98
		[WriteOnly]
		public NativeArray<float3> newLocalNormals; //Field offset: 0xA8
		[WriteOnly]
		public NativeArray<float3> newLocalTangents; //Field offset: 0xB8
		[WriteOnly]
		public NativeArray<float2> newUv; //Field offset: 0xC8
		[WriteOnly]
		public NativeArray<VirtualMeshBoneWeight> newBoneWeights; //Field offset: 0xD8

		public override void Execute() { }

	}

	private struct SkinningBoneInfo
	{
		public int startTransformIndex; //Field offset: 0x0
		public float3 startPos; //Field offset: 0x4
		public int endTransformIndex; //Field offset: 0x10
		public float3 endPos; //Field offset: 0x14

	}

	[BurstCompile]
	private struct Work_AddVertexIndexGirdMapJob : IJob
	{
		public float gridSize; //Field offset: 0x0
		public int vcnt; //Field offset: 0x4
		[ReadOnly]
		public NativeArray<float3> positins; //Field offset: 0x8
		[WriteOnly]
		public NativeParallelMultiHashMap<int3, Int32> gridMap; //Field offset: 0x18

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Work_AverageLineDistanceJob : IJob
	{
		public int vcnt; //Field offset: 0x0
		public int lcnt; //Field offset: 0x4
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<int2> lines; //Field offset: 0x18
		public NativeReference<Single> averageVertexDistance; //Field offset: 0x28
		public NativeReference<Int32> averageCount; //Field offset: 0x38
		public NativeReference<Single> maxVertexDistance; //Field offset: 0x48

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Work_AverageTriangleDistanceJob : IJob
	{
		public int vcnt; //Field offset: 0x0
		public int tcnt; //Field offset: 0x4
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<int3> triangles; //Field offset: 0x18
		public NativeReference<Single> averageVertexDistance; //Field offset: 0x28
		public NativeReference<Int32> averageCount; //Field offset: 0x38
		public NativeReference<Single> maxVertexDistance; //Field offset: 0x48

		public override void Execute() { }

	}

	[BurstCompile]
	private struct Work_IntersectEdgeJob : IJobParallelFor
	{
		public float3 localRayPos; //Field offset: 0x0
		public float3 localRayDir; //Field offset: 0xC
		public float3 localRayEndPos; //Field offset: 0x18
		public float3 rayDir; //Field offset: 0x24
		public float localEdgeRadius; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x38
		[ReadOnly]
		public NativeArray<int2> edges; //Field offset: 0x48
		[ReadOnly]
		public NativeParallelMultiHashMap<int2, UInt16> edgeToTriangles; //Field offset: 0x58
		[WriteOnly]
		public ParallelWriter<VirtualMeshRaycastHit> hitList; //Field offset: 0x68

		public override void Execute(int eindex) { }

	}

	[BurstCompile]
	private struct Work_IntersectPointJob : IJobParallelFor
	{
		public float3 localRayPos; //Field offset: 0x0
		public float3 localRayDir; //Field offset: 0xC
		public float3 rayDir; //Field offset: 0x18
		public float localPointRadius; //Field offset: 0x24
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<FixedList32Bytes`1<Int32>> vertexToTriangles; //Field offset: 0x38
		[WriteOnly]
		public ParallelWriter<VirtualMeshRaycastHit> hitList; //Field offset: 0x48

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	private struct Work_IntersectTriangleJob : IJobParallelFor
	{
		public float3 localRayPos; //Field offset: 0x0
		public float3 localRayDir; //Field offset: 0xC
		public float3 localRayEndPos; //Field offset: 0x18
		public bool doubleSide; //Field offset: 0x24
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<int3> triangles; //Field offset: 0x38
		[WriteOnly]
		public ParallelWriter<VirtualMeshRaycastHit> hitList; //Field offset: 0x48

		public override void Execute(int tindex) { }

	}

	[BurstCompile]
	private struct Work_IntersetcSortJob : IJob
	{
		public NativeList<VirtualMeshRaycastHit> hitList; //Field offset: 0x0

		public override void Execute() { }

	}

	public const byte EdgeFlag_Cut = 1; //Field offset: 0x0
	public const byte BaseLineFlag_IncludeLine = 1; //Field offset: 0x0
	public string name; //Field offset: 0x10
	public ResultCode result; //Field offset: 0x18
	public MeshType meshType; //Field offset: 0x20
	public bool isBoneCloth; //Field offset: 0x24
	public ExSimpleNativeArray<Int32> referenceIndices; //Field offset: 0x28
	public ExSimpleNativeArray<VertexAttribute> attributes; //Field offset: 0x30
	public ExSimpleNativeArray<float3> localPositions; //Field offset: 0x38
	public ExSimpleNativeArray<float3> localNormals; //Field offset: 0x40
	public ExSimpleNativeArray<float3> localTangents; //Field offset: 0x48
	public ExSimpleNativeArray<float2> uv; //Field offset: 0x50
	public ExSimpleNativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0x58
	public ExSimpleNativeArray<int3> triangles; //Field offset: 0x60
	public ExSimpleNativeArray<int2> lines; //Field offset: 0x68
	public int centerTransformIndex; //Field offset: 0x70
	public float4x4 initLocalToWorld; //Field offset: 0x74
	public float4x4 initWorldToLocal; //Field offset: 0xB4
	public quaternion initRotation; //Field offset: 0xF4
	public quaternion initInverseRotation; //Field offset: 0x104
	public float3 initScale; //Field offset: 0x114
	public int skinRootIndex; //Field offset: 0x120
	public ExSimpleNativeArray<Int32> skinBoneTransformIndices; //Field offset: 0x128
	public ExSimpleNativeArray<float4x4> skinBoneBindPoses; //Field offset: 0x130
	public TransformData transformData; //Field offset: 0x138
	public NativeReference<AABB> boundingBox; //Field offset: 0x140
	public NativeReference<Single> averageVertexDistance; //Field offset: 0x150
	public NativeReference<Single> maxVertexDistance; //Field offset: 0x160
	public DataChunk mergeChunk; //Field offset: 0x170
	public NativeArray<Int32> joinIndices; //Field offset: 0x178
	public NativeArray<FixedList32Bytes`1<UInt32>> vertexToTriangles; //Field offset: 0x188
	public NativeArray<UInt32> vertexToVertexIndexArray; //Field offset: 0x198
	public NativeArray<UInt16> vertexToVertexDataArray; //Field offset: 0x1A8
	public NativeArray<int2> edges; //Field offset: 0x1B8
	public NativeArray<ExBitFlag8> edgeFlags; //Field offset: 0x1C8
	public NativeParallelMultiHashMap<int2, UInt16> edgeToTriangles; //Field offset: 0x1D8
	public NativeArray<float3> vertexBindPosePositions; //Field offset: 0x1E8
	public NativeArray<quaternion> vertexBindPoseRotations; //Field offset: 0x1F8
	public NativeArray<quaternion> vertexToTransformRotations; //Field offset: 0x208
	public NativeArray<Single> vertexDepths; //Field offset: 0x218
	public NativeArray<Int32> vertexRootIndices; //Field offset: 0x228
	public NativeArray<Int32> vertexParentIndices; //Field offset: 0x238
	public NativeArray<UInt32> vertexChildIndexArray; //Field offset: 0x248
	public NativeArray<UInt16> vertexChildDataArray; //Field offset: 0x258
	public NativeArray<float3> vertexLocalPositions; //Field offset: 0x268
	public NativeArray<quaternion> vertexLocalRotations; //Field offset: 0x278
	public NativeArray<quaternion> normalAdjustmentRotations; //Field offset: 0x288
	public NativeArray<ExBitFlag8> baseLineFlags; //Field offset: 0x298
	public NativeArray<UInt16> baseLineStartDataIndices; //Field offset: 0x2A8
	public NativeArray<UInt16> baseLineDataCounts; //Field offset: 0x2B8
	public NativeArray<UInt16> baseLineData; //Field offset: 0x2C8
	public Int32[] customSkinningBoneIndices; //Field offset: 0x2D8
	public UInt16[] centerFixedList; //Field offset: 0x2E0
	public NativeReference<float3> localCenterPosition; //Field offset: 0x2E8
	public VirtualMesh mappingProxyMesh; //Field offset: 0x2F8
	public float3 centerWorldPosition; //Field offset: 0x300
	public quaternion centerWorldRotation; //Field offset: 0x30C
	public float3 centerWorldScale; //Field offset: 0x31C
	public float4x4 toProxyMatrix; //Field offset: 0x328
	public quaternion toProxyRotation; //Field offset: 0x368
	public int mappingId; //Field offset: 0x378

	public int BaseLineCount
	{
		 get { } //Length: 72
	}

	public int CenterFixedPointCount
	{
		 get { } //Length: 17
	}

	public int CustomSkinningBoneCount
	{
		 get { } //Length: 17
	}

	public int EdgeCount
	{
		 get { } //Length: 72
	}

	public float InitCalcScale
	{
		 get { } //Length: 9
	}

	public bool IsError
	{
		 get { } //Length: 17
	}

	public bool IsMapping
	{
		 get { } //Length: 8
	}

	public bool IsProcess
	{
		 get { } //Length: 15
	}

	public bool IsProxy
	{
		 get { } //Length: 18
	}

	public bool IsSuccess
	{
		 get { } //Length: 15
	}

	public int LineCount
	{
		 get { } //Length: 65
	}

	public int NormalAdjustmentRotationCount
	{
		 get { } //Length: 72
	}

	public int SkinBoneCount
	{
		 get { } //Length: 68
	}

	public int TransformCount
	{
		 get { } //Length: 82
	}

	public int TriangleCount
	{
		 get { } //Length: 65
	}

	public int VertexCount
	{
		 get { } //Length: 65
	}

	public VirtualMesh(string name) { }

	public VirtualMesh() { }

	public void AddMesh(VirtualMesh cmesh) { }

	public void ApplySelectionAttribute(SelectionData selectionData) { }

	internal void CalcAverageAndMaxVertexDistanceRun() { }

	public float CalcSelectionMergin(ReductionSettings settings) { }

	private float CalcTwoTriangleAngle(in int3 tri1, in int3 tri2, in int2 edge) { }

	private static float4 CalcVertexWeights(float4 distances) { }

	public float4x4 CenterTransformTo(VirtualMesh to) { }

	private bool CheckTwoTriangleOpen(in int3 tri1, in int3 tri2, in int2 edge, in float3 tri1n) { }

	public bool CompareSpace(VirtualMesh target) { }

	public void ConvertProxyMesh(ClothSerializeData sdata, TransformRecord clothTransformRecord, List<TransformRecord> customSkinningBoneRecords, TransformRecord normalAdjustmentTransformRecord) { }

	private void CreateBaseLinePose() { }

	private void CreateCustomSkinning(CustomSkinningSettings setting, List<TransformRecord> bones) { }

	private void CreateMeshBaseLine() { }

	private void CreateTransformBaseLine() { }

	internal GridMap<Int32> CreateVertexIndexGridMapRun(float gridSize) { }

	private void CreateVertexRootAndDepth() { }

	public override void Dispose() { }

	public Transform ExportCenterTransform() { }

	public List<Transform> ExportSkinningBones() { }

	public Transform ExportSkinRootBone() { }

	public Mesh ExportToMesh(bool buildSkinning = false, bool recalculationNormals = false, bool recalculationBounds = true) { }

	public int get_BaseLineCount() { }

	public int get_CenterFixedPointCount() { }

	public int get_CustomSkinningBoneCount() { }

	public int get_EdgeCount() { }

	public float get_InitCalcScale() { }

	public bool get_IsError() { }

	public bool get_IsMapping() { }

	public bool get_IsProcess() { }

	public bool get_IsProxy() { }

	public bool get_IsSuccess() { }

	public int get_LineCount() { }

	public int get_NormalAdjustmentRotationCount() { }

	public int get_SkinBoneCount() { }

	public int get_TransformCount() { }

	public int get_TriangleCount() { }

	public int get_VertexCount() { }

	public float4x4 GetCenterLocalToWorldMatrix() { }

	public Transform GetCenterTransform() { }

	public float4x4 GetCenterWorldToLocalMatrix() { }

	private void ImportBoneType(RenderSetupData rsetup, Int32[] transformIndices) { }

	public void ImportFrom(RenderSetupData rsetup) { }

	public void ImportFrom(RenderData renderData) { }

	private void ImportMeshSkinning() { }

	private void ImportMeshType(RenderSetupData rsetup, Int32[] transformIndices) { }

	private void InitReductionWorkData(ReductionWorkData workData) { }

	public VirtualMeshRaycastHit IntersectRayMesh(float3 rayPos, float3 rayDir, bool doubleSide, float pointRadius) { }

	public override bool IsValid() { }

	public void Mapping(VirtualMesh proxyMesh) { }

	public void Optimization() { }

	private void OptimizeTriangleDirection(NativeArray<float3> triangleNormals, float sameSurfaceAngle) { }

	private void Organization(ReductionSettings setting, ReductionWorkData workData) { }

	private void OrganizationCreateBasicData(ReductionWorkData workData) { }

	private void OrganizationCreateLineTriangle(ReductionWorkData workData) { }

	private void OrganizationCreateRemapData(ReductionWorkData workData) { }

	private void OrganizationInit(ReductionSettings setting, ReductionWorkData workData) { }

	private void OrganizeStoreVirtualMesh(ReductionWorkData workData) { }

	private void ProxyCreateFixedListAndAABB() { }

	private void ProxyNormalAdjustment(ClothSerializeData sdata, TransformRecord normalAdjustmentTransformRecord) { }

	public void Reduction(ReductionSettings settings, CancellationToken ct) { }

	private void RemoveDuplicateTriangles() { }

	public void SelectionMesh(SelectionData selectionData, float4x4 selectionLocalToWorldMatrix, float mergin) { }

	public void SetCenterTransform(Transform t, int tid = 0) { }

	public void SetCustomSkinningBones(TransformRecord clothTransformRecord, List<TransformRecord> bones) { }

	public void SetName(string newName) { }

	public void SetSkinRoot(Transform t, int tid = 0) { }

	public void SetTransform(TransformRecord centerRecord, TransformRecord skinRootRecord = null) { }

	public void SetTransform(Transform center, Transform skinRoot = null, int centerId = 0, int skinRootId = 0) { }

	public Mesh ToRenderer(Renderer ren) { }

	public virtual string ToString() { }

}

