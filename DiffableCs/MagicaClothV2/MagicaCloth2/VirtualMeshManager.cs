namespace MagicaCloth2;

public class VirtualMeshManager : IManager, IDisposable, IValid
{
	[BurstCompile]
	private struct CalcBaseLineNormalTangentJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> jobBaseLineList; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<float3> positions; //Field offset: 0x40
		[NativeDisableParallelForRestriction]
		public NativeArray<quaternion> rotations; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<float3> vertexLocalPositions; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<quaternion> vertexLocalRotations; //Field offset: 0x70
		[ReadOnly]
		public NativeArray<Int32> parentIndices; //Field offset: 0x80
		[ReadOnly]
		public NativeArray<UInt32> childIndexArray; //Field offset: 0x90
		[ReadOnly]
		public NativeArray<UInt16> childDataArray; //Field offset: 0xA0
		[ReadOnly]
		public NativeArray<ExBitFlag8> baseLineFlags; //Field offset: 0xB0
		[ReadOnly]
		public NativeArray<Int16> baseLineTeamIds; //Field offset: 0xC0
		[ReadOnly]
		public NativeArray<UInt16> baseLineStartIndices; //Field offset: 0xD0
		[ReadOnly]
		public NativeArray<UInt16> baseLineCounts; //Field offset: 0xE0
		[ReadOnly]
		public NativeArray<UInt16> baseLineIndices; //Field offset: 0xF0

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct CalcMeshConvertMatrixJob : IJobParallelFor
	{
		public NativeArray<MappingData> mappingDataArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<float3> transformPositionArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<quaternion> transformRotationArray; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<float3> transformScaleArray; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<quaternion> transformInverseRotationArray; //Field offset: 0x50

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct CalcProxySkinningJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<MappingData> mappingDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Int16> mappingIdArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<VertexAttribute> mappingAttributes; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<float3> mappingLocalPositions; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<float3> mappingLocalNormals; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<VirtualMeshBoneWeight> mappingBoneWeights; //Field offset: 0x60
		[WriteOnly]
		public NativeArray<float3> mappingPositions; //Field offset: 0x70
		[WriteOnly]
		public NativeArray<float3> mappingNormals; //Field offset: 0x80
		[ReadOnly]
		public NativeArray<float3> proxyPositions; //Field offset: 0x90
		[ReadOnly]
		public NativeArray<quaternion> proxyRotations; //Field offset: 0xA0
		[ReadOnly]
		public NativeArray<float3> proxyVertexBindPosePositions; //Field offset: 0xB0
		[ReadOnly]
		public NativeArray<quaternion> proxyVertexBindPoseRotations; //Field offset: 0xC0

		public override void Execute(int mvindex) { }

	}

	[BurstCompile]
	private struct CalcTransformOnlySkinningJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> jobVertexIndexList; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Int16> teamIds; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<float3> localNormals; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<float3> localTangents; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0x70
		[ReadOnly]
		public NativeArray<Int32> skinBoneTransformIndices; //Field offset: 0x80
		[ReadOnly]
		public NativeArray<float4x4> skinBoneBindPoses; //Field offset: 0x90
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> positions; //Field offset: 0xA0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<quaternion> rotations; //Field offset: 0xB0
		[ReadOnly]
		public NativeArray<float3> transformPositionArray; //Field offset: 0xC0
		[ReadOnly]
		public NativeArray<quaternion> transformRotationArray; //Field offset: 0xD0
		[ReadOnly]
		public NativeArray<float3> transformScaleArray; //Field offset: 0xE0

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct CalcTriangleNormalTangentJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> jobTriangleList; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Int16> triangleTeamIdArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<int3> triangles; //Field offset: 0x30
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> outTriangleNormals; //Field offset: 0x40
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> outTriangleTangents; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<float3> positions; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<float2> uv; //Field offset: 0x70

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct CalcVertexNormalTangentFromTriangleJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> jobVertexIndexList; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Int16> teamIds; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<float3> triangleNormals; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<float3> triangleTangents; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<FixedList32Bytes`1<UInt32>> vertexToTriangles; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<quaternion> normalAdjustmentRotations; //Field offset: 0x60
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<quaternion> outRotations; //Field offset: 0x70

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct ClearProxyMeshUpdateBufferJob : IJob
	{
		public NativeReference<Int32> processingCounter0; //Field offset: 0x0
		public NativeReference<Int32> processingCounter1; //Field offset: 0x10
		public NativeReference<Int32> processingCounter2; //Field offset: 0x20
		public NativeReference<Int32> processingCounter3; //Field offset: 0x30

		public override void Execute() { }

	}

	[BurstCompile]
	private struct CreatePostProxyMeshUpdateListJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> processingCounter0; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Int32> processingList0; //Field offset: 0x20
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> processingCounter1; //Field offset: 0x30
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Int32> processingList1; //Field offset: 0x40
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> processingCounter2; //Field offset: 0x50
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Int32> processingList2; //Field offset: 0x60
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> processingCounter3; //Field offset: 0x70
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Int32> processingList3; //Field offset: 0x80

		public override void Execute(int teamId) { }

	}

	[BurstCompile]
	private struct CreateProxyMeshUpdateVertexList : IJobParallelFor
	{
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> processingCounter1; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Int32> processingList1; //Field offset: 0x20

		public override void Execute(int teamId) { }

	}

	[BurstCompile]
	private struct WriteTransformDataJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> jobVertexIndexList; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> transformPositionArray; //Field offset: 0x20
		[NativeDisableParallelForRestriction]
		public NativeArray<quaternion> transformRotationArray; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<Int16> teamIds; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<float3> positions; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<quaternion> rotations; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<quaternion> vertexToTransformRotations; //Field offset: 0x70

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct WriteTransformLocalDataJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> jobVertexIndexList; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Int16> teamIds; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x30
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> vertexParentIndices; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<float3> transformPositionArray; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<quaternion> transformRotationArray; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<float3> transformScaleArray; //Field offset: 0x70
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> transformLocalPositionArray; //Field offset: 0x80
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<quaternion> transformLocalRotationArray; //Field offset: 0x90

		public override void Execute(int index) { }

	}

	public ExNativeArray<Int16> teamIds; //Field offset: 0x10
	public ExNativeArray<VertexAttribute> attributes; //Field offset: 0x18
	public ExNativeArray<FixedList32Bytes`1<UInt32>> vertexToTriangles; //Field offset: 0x20
	public ExNativeArray<float3> vertexBindPosePositions; //Field offset: 0x28
	public ExNativeArray<quaternion> vertexBindPoseRotations; //Field offset: 0x30
	public ExNativeArray<Single> vertexDepths; //Field offset: 0x38
	public ExNativeArray<Int32> vertexRootIndices; //Field offset: 0x40
	public ExNativeArray<float3> vertexLocalPositions; //Field offset: 0x48
	public ExNativeArray<quaternion> vertexLocalRotations; //Field offset: 0x50
	public ExNativeArray<Int32> vertexParentIndices; //Field offset: 0x58
	public ExNativeArray<UInt32> vertexChildIndexArray; //Field offset: 0x60
	public ExNativeArray<UInt16> vertexChildDataArray; //Field offset: 0x68
	public ExNativeArray<quaternion> normalAdjustmentRotations; //Field offset: 0x70
	public ExNativeArray<float2> uv; //Field offset: 0x78
	public ExNativeArray<Int16> triangleTeamIdArray; //Field offset: 0x80
	public ExNativeArray<int3> triangles; //Field offset: 0x88
	public ExNativeArray<float3> triangleNormals; //Field offset: 0x90
	public ExNativeArray<float3> triangleTangents; //Field offset: 0x98
	public ExNativeArray<Int16> edgeTeamIdArray; //Field offset: 0xA0
	public ExNativeArray<int2> edges; //Field offset: 0xA8
	public ExNativeArray<ExBitFlag8> edgeFlags; //Field offset: 0xB0
	public ExNativeArray<ExBitFlag8> baseLineFlags; //Field offset: 0xB8
	public ExNativeArray<Int16> baseLineTeamIds; //Field offset: 0xC0
	public ExNativeArray<UInt16> baseLineStartDataIndices; //Field offset: 0xC8
	public ExNativeArray<UInt16> baseLineDataCounts; //Field offset: 0xD0
	public ExNativeArray<UInt16> baseLineData; //Field offset: 0xD8
	public ExNativeArray<float3> localPositions; //Field offset: 0xE0
	public ExNativeArray<float3> localNormals; //Field offset: 0xE8
	public ExNativeArray<float3> localTangents; //Field offset: 0xF0
	public ExNativeArray<VirtualMeshBoneWeight> boneWeights; //Field offset: 0xF8
	public ExNativeArray<Int32> skinBoneTransformIndices; //Field offset: 0x100
	public ExNativeArray<float4x4> skinBoneBindPoses; //Field offset: 0x108
	public ExNativeArray<quaternion> vertexToTransformRotations; //Field offset: 0x110
	public ExNativeArray<float3> positions; //Field offset: 0x118
	public ExNativeArray<quaternion> rotations; //Field offset: 0x120
	public ExNativeArray<Int16> mappingIdArray; //Field offset: 0x128
	public ExNativeArray<Int32> mappingReferenceIndices; //Field offset: 0x130
	public ExNativeArray<VertexAttribute> mappingAttributes; //Field offset: 0x138
	public ExNativeArray<float3> mappingLocalPositins; //Field offset: 0x140
	public ExNativeArray<float3> mappingLocalNormals; //Field offset: 0x148
	public ExNativeArray<VirtualMeshBoneWeight> mappingBoneWeights; //Field offset: 0x150
	public ExNativeArray<float3> mappingPositions; //Field offset: 0x158
	public ExNativeArray<float3> mappingNormals; //Field offset: 0x160
	private bool isValid; //Field offset: 0x168

	public int BaseLineCount
	{
		 get { } //Length: 69
	}

	public int EdgeCount
	{
		 get { } //Length: 69
	}

	public int MappingVertexCount
	{
		 get { } //Length: 69
	}

	public int MeshClothVertexCount
	{
		 get { } //Length: 69
	}

	public int TriangleCount
	{
		 get { } //Length: 69
	}

	public int VertexCount
	{
		 get { } //Length: 66
	}

	public VirtualMeshManager() { }

	public override void Dispose() { }

	public override void EnterdEditMode() { }

	public void ExitMappingMesh(int teamId, int mappingIndex) { }

	public void ExitProxyMesh(int teamId) { }

	public int get_BaseLineCount() { }

	public int get_EdgeCount() { }

	public int get_MappingVertexCount() { }

	public int get_MeshClothVertexCount() { }

	public int get_TriangleCount() { }

	public int get_VertexCount() { }

	public override void InformationLog(StringBuilder allsb) { }

	public override void Initialize() { }

	public override bool IsValid() { }

	internal JobHandle PostMappingMeshUpdate(JobHandle jobHandle) { }

	internal JobHandle PostProxyMeshUpdate(JobHandle jobHandle) { }

	internal JobHandle PreProxyMeshUpdate(JobHandle jobHandle) { }

	public DataChunk RegisterMappingMesh(int teamId, VirtualMesh mappingMesh) { }

	public void RegisterProxyMesh(int teamId, VirtualMesh proxyMesh) { }

}

