namespace MagicaCloth2;

public class ReductionWorkData : IDisposable
{
	public VirtualMesh vmesh; //Field offset: 0x10
	public NativeArray<Int32> vertexJoinIndices; //Field offset: 0x18
	public NativeParallelMultiHashMap<UInt16, UInt16> vertexToVertexMap; //Field offset: 0x28
	public NativeArray<Int32> vertexRemapIndices; //Field offset: 0x38
	public NativeParallelHashMap<Int32, Int32> useSkinBoneMap; //Field offset: 0x48
	public NativeParallelMultiHashMap<UInt16, UInt16> newVertexToVertexMap; //Field offset: 0x58
	public NativeParallelHashSet<int2> edgeSet; //Field offset: 0x68
	public NativeParallelHashSet<int3> triangleSet; //Field offset: 0x78
	public int oldVertexCount; //Field offset: 0x88
	public int newVertexCount; //Field offset: 0x8C
	public int removeVertexCount; //Field offset: 0x90
	public ExSimpleNativeArray<VertexAttribute> newAttributes; //Field offset: 0x98
	public ExSimpleNativeArray<float3> newLocalPositions; //Field offset: 0xA0
	public ExSimpleNativeArray<float3> newLocalNormals; //Field offset: 0xA8
	public ExSimpleNativeArray<float3> newLocalTangents; //Field offset: 0xB0
	public ExSimpleNativeArray<float2> newUv; //Field offset: 0xB8
	public ExSimpleNativeArray<VirtualMeshBoneWeight> newBoneWeights; //Field offset: 0xC0
	public NativeReference<Int32> newSkinBoneCount; //Field offset: 0xC8
	public NativeList<Int32> newSkinBoneTransformIndices; //Field offset: 0xD8
	public NativeList<float4x4> newSkinBoneBindPoseList; //Field offset: 0xE0
	public NativeList<int2> newLineList; //Field offset: 0xE8
	public NativeList<int3> newTriangleList; //Field offset: 0xF0

	public ReductionWorkData(VirtualMesh vmesh) { }

	public override void Dispose() { }

}

