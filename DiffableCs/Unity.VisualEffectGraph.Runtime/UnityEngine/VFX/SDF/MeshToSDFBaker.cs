namespace UnityEngine.VFX.SDF;

public class MeshToSDFBaker : IDisposable
{
	public class Kernels
	{
		internal int inBucketSum; //Field offset: 0x10
		internal int blockSums; //Field offset: 0x14
		internal int finalSum; //Field offset: 0x18
		internal int toTextureNormalized; //Field offset: 0x1C
		internal int copyTextures; //Field offset: 0x20
		internal int jfa; //Field offset: 0x24
		internal int distanceTransform; //Field offset: 0x28
		internal int copyBuffers; //Field offset: 0x2C
		internal int generateRayMapLocal; //Field offset: 0x30
		internal int rayMapScanX; //Field offset: 0x34
		internal int rayMapScanY; //Field offset: 0x38
		internal int rayMapScanZ; //Field offset: 0x3C
		internal int signPass6Rays; //Field offset: 0x40
		internal int signPassNeighbors; //Field offset: 0x44
		internal int toBlockSumBuffer; //Field offset: 0x48
		internal int clearTexturesAndBuffers; //Field offset: 0x4C
		internal int copyToBuffer; //Field offset: 0x50
		internal int generateTrianglesUV; //Field offset: 0x54
		internal int conservativeRasterization; //Field offset: 0x58
		internal int chooseDirectionTriangleOnly; //Field offset: 0x5C
		internal int surfaceClosing; //Field offset: 0x60

		internal Kernels(ComputeShader computeShader) { }

	}

	private static class ShaderProperties
	{
		internal static int indicesBuffer; //Field offset: 0x0
		internal static int verticesBuffer; //Field offset: 0x4
		internal static int vertexPositionOffset; //Field offset: 0x8
		internal static int vertexStride; //Field offset: 0xC
		internal static int indexStride; //Field offset: 0x10
		internal static int coordFlipBuffer; //Field offset: 0x14
		internal static int verticesOutBuffer; //Field offset: 0x18
		internal static int aabbBuffer; //Field offset: 0x1C
		internal static int worldToClip; //Field offset: 0x20
		internal static int currentAxis; //Field offset: 0x24
		internal static int voxelsBuffer; //Field offset: 0x28
		internal static int rw_trianglesUV; //Field offset: 0x2C
		internal static int trianglesUV; //Field offset: 0x30
		internal static int voxelsTexture; //Field offset: 0x34
		internal static int voxelsTmpTexture; //Field offset: 0x38
		internal static int rayMap; //Field offset: 0x3C
		internal static int nTriangles; //Field offset: 0x40
		internal static int minBoundsExtended; //Field offset: 0x44
		internal static int maxBoundsExtended; //Field offset: 0x48
		internal static int maxExtent; //Field offset: 0x4C
		internal static int upperBoundCount; //Field offset: 0x50
		internal static int counter; //Field offset: 0x54
		internal static int dimX; //Field offset: 0x58
		internal static int dimY; //Field offset: 0x5C
		internal static int dimZ; //Field offset: 0x60
		internal static int size; //Field offset: 0x64
		internal static int inputBuffer; //Field offset: 0x68
		internal static int inputCounter; //Field offset: 0x6C
		internal static int auxBuffer; //Field offset: 0x70
		internal static int resultBuffer; //Field offset: 0x74
		internal static int numElem; //Field offset: 0x78
		internal static int exclusive; //Field offset: 0x7C
		internal static int dispatchWidth; //Field offset: 0x80
		internal static int src; //Field offset: 0x84
		internal static int dest; //Field offset: 0x88
		internal static int signMap; //Field offset: 0x8C
		internal static int threshold; //Field offset: 0x90
		internal static int signMapTmp; //Field offset: 0x94
		internal static int normalizeFactor; //Field offset: 0x98
		internal static int numNeighbours; //Field offset: 0x9C
		internal static int passId; //Field offset: 0xA0
		internal static int needNormalize; //Field offset: 0xA4
		internal static int offset; //Field offset: 0xA8
		internal static int offsetRayMap; //Field offset: 0xAC
		internal static int triangleIDs; //Field offset: 0xB0
		internal static int accumCounter; //Field offset: 0xB4
		internal static int distanceTexture; //Field offset: 0xB8
		internal static int sdfOffset; //Field offset: 0xBC

		private static ShaderProperties() { }

	}

	internal static uint kMaxRecommandedGridSize; //Field offset: 0x0
	internal static uint kMaxAbsoluteGridSize; //Field offset: 0x4
	private static int kNbActualRT; //Field offset: 0x8
	private RenderTexture m_RayMap; //Field offset: 0x10
	private RenderTexture m_SignMap; //Field offset: 0x18
	private RenderTexture m_SignMapBis; //Field offset: 0x20
	private RenderTexture[] m_RenderTextureViews; //Field offset: 0x28
	private GraphicsBuffer m_CounterBuffer; //Field offset: 0x30
	private GraphicsBuffer m_AccumCounterBuffer; //Field offset: 0x38
	private GraphicsBuffer m_TrianglesInVoxels; //Field offset: 0x40
	private GraphicsBuffer m_TrianglesUV; //Field offset: 0x48
	private GraphicsBuffer m_TmpBuffer; //Field offset: 0x50
	private GraphicsBuffer m_AccumSumBlocks; //Field offset: 0x58
	private GraphicsBuffer m_SumBlocksBuffer; //Field offset: 0x60
	private GraphicsBuffer m_InSumBlocksBuffer; //Field offset: 0x68
	private GraphicsBuffer m_SumBlocksAdditional; //Field offset: 0x70
	private GraphicsBuffer m_IndicesBuffer; //Field offset: 0x78
	private GraphicsBuffer m_VerticesBuffer; //Field offset: 0x80
	private GraphicsBuffer m_VerticesOutBuffer; //Field offset: 0x88
	private GraphicsBuffer m_CoordFlipBuffer; //Field offset: 0x90
	private GraphicsBuffer m_AabbBuffer; //Field offset: 0x98
	private int m_VertexBufferOffset; //Field offset: 0xA0
	private int m_ThreadGroupSize; //Field offset: 0xA4
	private int m_SignPassesCount; //Field offset: 0xA8
	private float m_InOutThreshold; //Field offset: 0xAC
	private Material[] m_Material; //Field offset: 0xB0
	private Matrix4x4[] m_WorldToClip; //Field offset: 0xB8
	private Matrix4x4[] m_ProjMat; //Field offset: 0xC0
	private Matrix4x4[] m_ViewMat; //Field offset: 0xC8
	private int m_nStepsJFA; //Field offset: 0xD0
	private Kernels m_Kernels; //Field offset: 0xD8
	private Mesh m_Mesh; //Field offset: 0xE0
	private RenderTexture m_textureVoxel; //Field offset: 0xE8
	private RenderTexture m_textureVoxelBis; //Field offset: 0xF0
	private RenderTexture m_DistanceTexture; //Field offset: 0xF8
	private GraphicsBuffer m_bufferVoxel; //Field offset: 0x100
	private ComputeShader m_computeShader; //Field offset: 0x108
	private int m_maxResolution; //Field offset: 0x110
	private float m_MaxExtent; //Field offset: 0x114
	private float m_SdfOffset; //Field offset: 0x118
	private int nTriangles; //Field offset: 0x11C
	private Vector3 m_SizeBox; //Field offset: 0x120
	private Vector3 m_Center; //Field offset: 0x12C
	private CommandBuffer m_Cmd; //Field offset: 0x138
	private bool m_OwnsCommandBuffer; //Field offset: 0x140
	private bool m_IsDisposed; //Field offset: 0x141
	private Int32[] m_Dimensions; //Field offset: 0x148
	private Int32[] m_OffsetRayMap; //Field offset: 0x150
	private Single[] m_MinBoundsExtended; //Field offset: 0x158
	private Single[] m_MaxBoundsExtended; //Field offset: 0x160
	internal VFXRuntimeResources m_RuntimeResources; //Field offset: 0x168

	private RenderTexture RayMap
	{
		private get { } //Length: 5
	}

	public RenderTexture SdfTexture
	{
		 get { } //Length: 8
	}

	private static MeshToSDFBaker() { }

	public MeshToSDFBaker(Vector3 sizeBox, Vector3 center, int maxRes, Mesh mesh, int signPassesCount = 1, float threshold = 0,5, float sdfOffset = 0, CommandBuffer cmd = null) { }

	public MeshToSDFBaker(Vector3 sizeBox, Vector3 center, int maxRes, List<Mesh> meshes, List<Matrix4x4> transforms, int signPassesCount = 1, float threshold = 0,5, float sdfOffset = 0, CommandBuffer cmd = null) { }

	public void BakeSDF() { }

	private void BuildGeometry() { }

	private void ClearRenderTexturesAndBuffers() { }

	private Matrix4x4 ComputeOrthographicWorldToClip(Vector3 pos, Quaternion rot, float width, float height, float near, float far, out Matrix4x4 proj, out Matrix4x4 view) { }

	private void CreateGraphicsBufferIfNeeded(ref GraphicsBuffer gb, int length, int stride) { }

	private void CreateRenderTextureIfNeeded(ref RenderTexture rt, RenderTextureDescriptor rtDesc) { }

	public override void Dispose() { }

	protected virtual void Finalize() { }

	private void FirstDraw() { }

	private void GenerateRayMap() { }

	private RenderTexture get_RayMap() { }

	public RenderTexture get_SdfTexture() { }

	public Vector3 GetActualBoxSize() { }

	public Vector3Int GetGridSize() { }

	private RenderTexture GetSignMapBis(int step) { }

	private RenderTexture GetSignMapPrincipal(int step) { }

	private RenderTexture GetTextureVoxelBis(int step) { }

	private RenderTexture GetTextureVoxelPrincipal(int step) { }

	private Vector2Int GetThreadGroupsCount(int nbThreads, int threadCountPerGroup) { }

	private int GetTotalVoxelCount() { }

	private int iDivUp(int a, int b) { }

	private void Init() { }

	private void InitCommandBuffer() { }

	private void InitGeometryBuffers(int upperBoundCount) { }

	private void InitMeshBuffers() { }

	private static Mesh InitMeshFromList(List<Mesh> meshes, List<Matrix4x4> transforms) { }

	private void InitPrefixSumBuffers() { }

	private void InitSizeBox() { }

	private void InitTextures() { }

	private void JFA() { }

	private void LoadRuntimeResources() { }

	private void PerformDistanceTransformWinding() { }

	private void PrefixSumCount() { }

	public void Reinit(Vector3 sizeBox, Vector3 center, int maxRes, Mesh mesh, int signPassesCount = 1, float threshold = 0,5, float sdfOffset = 0) { }

	public void Reinit(Vector3 sizeBox, Vector3 center, int maxRes, List<Mesh> meshes, List<Matrix4x4> transforms, int signPassesCount = 1, float threshold = 0,5, float sdfOffset = 0) { }

	private void ReleaseBuffersAndTextures() { }

	private void ReleaseGraphicsBuffer(ref GraphicsBuffer gb) { }

	private void ReleaseRenderTexture(ref RenderTexture rt) { }

	private void SecondDraw() { }

	private void SetParameters(Vector3 sizeBox, Vector3 center, int maxRes, int signPassesCount, float threshold, float sdfOffset) { }

	private void SignPass() { }

	private void SurfaceClosing() { }

	private void UpdateCameras() { }

}

