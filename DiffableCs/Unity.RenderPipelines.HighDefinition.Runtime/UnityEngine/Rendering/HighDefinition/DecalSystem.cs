namespace UnityEngine.Rendering.HighDefinition;

internal class DecalSystem
{
	[DefaultMember("Item")]
	internal class CullRequest : IDisposable
	{
		internal class Set : IDisposable
		{
			private CullingGroup m_CullingGroup; //Field offset: 0x10

			public CullingGroup cullingGroup
			{
				 get { } //Length: 5
			}

			public Set() { }

			public void Clear() { }

			public override void Dispose() { }

			private void Dispose(bool disposing) { }

			public CullingGroup get_cullingGroup() { }

			public void Initialize(CullingGroup cullingGroup) { }

		}

		private Dictionary<Int32, Set> m_Requests; //Field offset: 0x10

		public Set Item
		{
			 get { } //Length: 255
		}

		public CullRequest() { }

		public void Clear() { }

		public override void Dispose() { }

		private void Dispose(bool disposing) { }

		public Set get_Item(int index) { }

	}

	[DefaultMember("Item")]
	internal class CullResult : IDisposable
	{
		internal class Set : IDisposable
		{
			private int m_NumResults; //Field offset: 0x10
			private Int32[] m_ResultIndices; //Field offset: 0x18

			public int numResults
			{
				 get { } //Length: 112
			}

			public Int32[] resultIndices
			{
				 get { } //Length: 5
			}

			public Set() { }

			public void Clear() { }

			public override void Dispose() { }

			private void Dispose(bool disposing) { }

			public int get_numResults() { }

			public Int32[] get_resultIndices() { }

			public int QueryIndices(int maxLength, CullingGroup cullingGroup) { }

		}

		private int m_NumResults; //Field offset: 0x10
		private Dictionary<Int32, Set> m_Requests; //Field offset: 0x18

		public Set Item
		{
			 get { } //Length: 255
		}

		public int numResults
		{
			 get { } //Length: 112
			 set { } //Length: 876
		}

		public Dictionary<Int32, Set> requests
		{
			 get { } //Length: 5
		}

		public CullResult() { }

		public void Clear() { }

		public override void Dispose() { }

		private void Dispose(bool disposing) { }

		public Set get_Item(int index) { }

		public int get_numResults() { }

		public Dictionary<Int32, Set> get_requests() { }

		public void set_numResults(int value) { }

	}

	internal class DecalHandle
	{
		public int m_MaterialID; //Field offset: 0x10
		public int m_Index; //Field offset: 0x14

		public DecalHandle(int index, int materialID) { }

		public static bool IsValid(DecalHandle handle) { }

	}

	private class DecalSet : IDisposable
	{
		private List<Matrix4x4[]> m_DecalToWorld; //Field offset: 0x10
		private List<Matrix4x4[]> m_NormalToWorld; //Field offset: 0x18
		private List<Single[]> m_DecalLayerMasks; //Field offset: 0x20
		private DecalHandle[] m_Handles; //Field offset: 0x28
		private Int32[] m_ResultIndices; //Field offset: 0x30
		private int m_NumResults; //Field offset: 0x38
		private int m_InstanceCount; //Field offset: 0x3C
		private int m_DecalsCount; //Field offset: 0x40
		private int m_CachedDrawOrder; //Field offset: 0x44
		private Vector2[] m_CachedDrawDistances; //Field offset: 0x48
		private Vector2[] m_CachedAngleFade; //Field offset: 0x50
		private Vector4[] m_CachedUVScaleBias; //Field offset: 0x58
		private Boolean[] m_CachedAffectsTransparency; //Field offset: 0x60
		private Int32[] m_CachedLayerMask; //Field offset: 0x68
		private DecalLayerEnum[] m_CachedDecalLayerMask; //Field offset: 0x70
		private UInt64[] m_CachedSceneLayerMask; //Field offset: 0x78
		private Single[] m_CachedFadeFactor; //Field offset: 0x80
		private Material m_Material; //Field offset: 0x88
		private MaterialPropertyBlock m_PropertyBlock; //Field offset: 0x90
		private float m_Blend; //Field offset: 0x98
		private Vector4 m_BaseColor; //Field offset: 0x9C
		private Vector4 m_RemappingAOS; //Field offset: 0xAC
		private Vector4 m_ScalingBAndRemappingM; //Field offset: 0xBC
		private Vector3 m_BlendParams; //Field offset: 0xCC
		private bool m_IsHDRenderPipelineDecal; //Field offset: 0xD8
		private int m_cachedProjectorPassValue; //Field offset: 0xDC
		private int m_cachedProjectorEmissivePassValue; //Field offset: 0xE0
		private TextureScaleBias m_Diffuse; //Field offset: 0xE8
		private TextureScaleBias m_Normal; //Field offset: 0xF0
		private TextureScaleBias m_Mask; //Field offset: 0xF8
		private JobHandle m_UpdateJobHandle; //Field offset: 0x100
		private TransformAccessArray m_CachedTransforms; //Field offset: 0x110
		private NativeArray<float3> m_Positions; //Field offset: 0x118
		private NativeArray<quaternion> m_Rotations; //Field offset: 0x128
		private NativeArray<float3> m_Scales; //Field offset: 0x138
		private NativeArray<float3> m_Sizes; //Field offset: 0x148
		private NativeArray<float3> m_Offsets; //Field offset: 0x158
		private NativeArray<quaternion> m_ResolvedRotations; //Field offset: 0x168
		private NativeArray<float3> m_ResolvedScales; //Field offset: 0x178
		private NativeArray<float4x4> m_ResolvedSizeOffsets; //Field offset: 0x188
		private NativeArray<DecalScaleMode> m_ScaleModes; //Field offset: 0x198
		private NativeArray<float4x4> m_NormalToWorlds; //Field offset: 0x1A8
		private NativeArray<float4x4> m_DecalToWorlds; //Field offset: 0x1B8
		private NativeArray<BoundingSphere> m_BoundingSpheres; //Field offset: 0x1C8
		private NativeArray<Boolean> m_Dirty; //Field offset: 0x1D8
		private BoundingSphere[] m_CachedBoundingSpheres; //Field offset: 0x1E8

		public int Count
		{
			 get { } //Length: 4
		}

		public int DrawOrder
		{
			 get { } //Length: 4
		}

		public bool HasEmissivePass
		{
			 get { } //Length: 11
		}

		public Material KeyMaterial
		{
			 get { } //Length: 8
		}

		internal JobHandle updateJobHandle
		{
			internal get { } //Length: 14
		}

		public DecalSet(Material material) { }

		public DecalHandle AddDecal(int materialID, DecalProjector decalProjector) { }

		public void AddToTextureList(ref List<TextureScaleBias>& textureList) { }

		private void AssignCurrentBatches(ref Matrix4x4[] decalToWorldBatch, ref Matrix4x4[] normalToWorldBatch, ref Single[] decalLayerMaskBatch, int batchCount) { }

		public void BeginCull(Set cullRequest) { }

		public void CreateDrawData() { }

		public override void Dispose() { }

		private void Dispose(bool disposing) { }

		private void DisposeJobArrays() { }

		public void EndCull(Set request) { }

		public int get_Count() { }

		public int get_DrawOrder() { }

		public bool get_HasEmissivePass() { }

		public Material get_KeyMaterial() { }

		internal JobHandle get_updateJobHandle() { }

		private void GetDecalVolumeDataAndBound(Matrix4x4 decalToWorld, Matrix4x4 worldToView) { }

		private float GetDrawDistance(float projectorDrawDistance) { }

		private void GrowJobArrays(int growByAmount) { }

		public void InitializeMaterialValues() { }

		public bool IsDrawn() { }

		public int QueryCullResults(Set cullRequest, Set cullResult) { }

		public void RemoveDecal(DecalHandle handle) { }

		private void RemoveFromJobArrays(int removeAtIndex) { }

		public void RenderForwardEmissive(CommandBuffer cmd) { }

		public void RenderIntoDBuffer(CommandBuffer cmd) { }

		internal void ResetCachedDrawDistance(DecalHandle handle, DecalProjector decalProjector) { }

		public void ResolveUpdateJob() { }

		internal void SetCullResult(Set value) { }

		internal void StartUpdateJob() { }

		public void UpdateCachedData(DecalHandle handle, DecalProjector decalProjector) { }

		public void UpdateCachedDrawOrder() { }

		private void UpdateJobArrays(int index, DecalProjector decalProjector) { }

	}

	internal enum MaterialDecalPass
	{
		DBufferProjector = 0,
		DecalProjectorForwardEmissive = 1,
		DBufferMesh = 2,
		DecalMeshForwardEmissive = 3,
	}

	internal class TextureScaleBias : IComparable
	{
		public Texture m_Texture; //Field offset: 0x10
		public Vector4 m_ScaleBias; //Field offset: 0x18

		public TextureScaleBias() { }

		public override int CompareTo(object obj) { }

		public void Initialize(Texture texture, Vector4 scaleBias) { }

	}

	[BurstCompile]
	public struct UpdateJob : IJobParallelForTransform
	{
		private static readonly quaternion k_MinusYtoZRotation; //Field offset: 0x0
		private static readonly quaternion k_YtoZRotation; //Field offset: 0x10
		private static readonly float3 sFloat3One; //Field offset: 0x20
		public float minDistance; //Field offset: 0x0
		public NativeArray<float3> positions; //Field offset: 0x8
		public NativeArray<quaternion> rawRotations; //Field offset: 0x18
		public NativeArray<float3> rawScales; //Field offset: 0x28
		public NativeArray<float3> resolvedScales; //Field offset: 0x38
		public NativeArray<quaternion> resolvedRotations; //Field offset: 0x48
		public NativeArray<float4x4> resolvedSizesOffsets; //Field offset: 0x58
		public NativeArray<Boolean> dirty; //Field offset: 0x68
		[ReadOnly]
		public NativeArray<float3> rawSizes; //Field offset: 0x78
		[ReadOnly]
		public NativeArray<float3> rawOffsets; //Field offset: 0x88
		[ReadOnly]
		public NativeArray<DecalScaleMode> scaleModes; //Field offset: 0x98
		[WriteOnly]
		public NativeArray<float4x4> normalToWorlds; //Field offset: 0xA8
		[WriteOnly]
		public NativeArray<float4x4> decalToWorlds; //Field offset: 0xB8
		[WriteOnly]
		public NativeArray<BoundingSphere> boundingSpheres; //Field offset: 0xC8

		private static UpdateJob() { }

		private float DistanceBetweenQuaternions(quaternion a, quaternion b) { }

		private float3 effectiveScale(int index, in TransformAccess transform) { }

		public override void Execute(int index, TransformAccess transform) { }

		private BoundingSphere GetDecalProjectBoundingSphere(Matrix4x4 decalToWorld) { }

		private float3 resolveDecalOffset(int index, float3 scale, in TransformAccess transform) { }

		private float3 resolveDecalSize(int index, float3 scale, in TransformAccess transform) { }

		private quaternion resolveRotation(int index, in float3 scale, in TransformAccess transform) { }

	}

	public static readonly String[] s_MaterialDecalPassNames; //Field offset: 0x0
	private const int kDrawIndexedBatchSize = 250; //Field offset: 0x0
	private const int kDecalMaxBlockSize = 2048; //Field offset: 0x0
	private const int kDecalBlockGrowthPercentage = 20; //Field offset: 0x0
	private const int kDecalBlockSize = 128; //Field offset: 0x0
	private const int kDefaultDrawDistance = 1000; //Field offset: 0x0
	private const string kIdentifyHDRPDecal = "_Unity_Identify_HDRP_Decal"; //Field offset: 0x0
	public const int kNullMaterialIndex = 2147483647; //Field offset: 0x0
	public const int kInvalidIndex = -1; //Field offset: 0x0
	public static readonly string s_AtlasSizeWarningMessage; //Field offset: 0x8
	public static readonly string s_GlobalDrawDistanceWarning; //Field offset: 0x10
	private static DecalSystem m_Instance; //Field offset: 0x18
	private static Vector4 kMin; //Field offset: 0x20
	private static Vector4 kMax; //Field offset: 0x30
	public static Mesh m_DecalMesh; //Field offset: 0x40
	public static DecalData[] m_DecalDatas; //Field offset: 0x48
	public static SFiniteLightBound[] m_Bounds; //Field offset: 0x50
	public static LightVolumeData[] m_LightVolumes; //Field offset: 0x58
	public static TextureScaleBias[] m_DiffuseTextureScaleBias; //Field offset: 0x60
	public static TextureScaleBias[] m_NormalTextureScaleBias; //Field offset: 0x68
	public static TextureScaleBias[] m_MaskTextureScaleBias; //Field offset: 0x70
	public static Vector4[] m_BaseColor; //Field offset: 0x78
	public static int m_DecalDatasCount; //Field offset: 0x80
	public static Single[] m_BoundingDistances; //Field offset: 0x88
	public static int m_DecalsVisibleThisFrame; //Field offset: 0x90
	private Dictionary<Int32, DecalSet> m_DecalSets; //Field offset: 0x10
	private List<DecalSet> m_DecalSetsRenderList; //Field offset: 0x18
	private Camera m_Camera; //Field offset: 0x20
	private Texture2DAtlas m_Atlas; //Field offset: 0x28
	public bool m_AllocationSuccess; //Field offset: 0x30
	public bool m_PrevAllocationSuccess; //Field offset: 0x31
	private int m_GlobalDrawDistance; //Field offset: 0x34
	private List<TextureScaleBias> m_TextureList; //Field offset: 0x38

	public Texture2DAtlas Atlas
	{
		 get { } //Length: 622
	}

	public Camera CurrentCamera
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public int DrawDistance
	{
		 get { } //Length: 415
	}

	public static DecalSystem instance
	{
		 get { } //Length: 301
	}

	public bool perChannelMask
	{
		 get { } //Length: 413
	}

	private static DecalSystem() { }

	public DecalSystem() { }

	public DecalHandle AddDecal(DecalProjector decalProjector) { }

	public void AddTexture(CommandBuffer cmd, TextureScaleBias textureScaleBias) { }

	public void BeginCull(CullRequest request) { }

	public void Cleanup() { }

	public void CreateDrawData() { }

	public void EndCull(CullRequest cullRequest, CullResult cullResults) { }

	public Texture2DAtlas get_Atlas() { }

	public Camera get_CurrentCamera() { }

	public int get_DrawDistance() { }

	public static DecalSystem get_instance() { }

	public bool get_perChannelMask() { }

	private DecalSet GetDecalSet(DecalHandle handle) { }

	public bool HasAnyForwardEmissive() { }

	internal void Initialize() { }

	public bool IsAtlasAllocatedSuccessfully() { }

	public static bool IsDecalMaterial(Material material) { }

	public static bool IsHDRenderPipelineDecal(Shader shader) { }

	public static bool IsHDRenderPipelineDecal(Material material) { }

	public void LoadCullResults(CullResult cullResult) { }

	private int QueryCullResults(CullRequest decalCullRequest, CullResult cullResults) { }

	public void RemoveDecal(DecalHandle handle) { }

	public void RenderDebugOverlay(HDCamera hdCamera, CommandBuffer cmd, int mipLevel, DebugOverlay debugOverlay) { }

	public void RenderForwardEmissive(CommandBuffer cmd) { }

	public void RenderIntoDBuffer(CommandBuffer cmd) { }

	private void ResetCachedDrawDistance(DecalProjector decalProjector) { }

	public void set_CurrentCamera(Camera value) { }

	public void SetAtlas(CommandBuffer cmd) { }

	private void SetupMipStreamingSettings(Material material, bool allMips) { }

	private void SetupMipStreamingSettings(Texture texture, bool allMips) { }

	public void StartDecalUpdateJobs() { }

	public void UpdateCachedData(DecalHandle handle, DecalProjector decalProjector) { }

	public void UpdateCachedMaterialData() { }

	private void UpdateDecalDatasWithAtlasInfo() { }

	public void UpdateTextureAtlas(CommandBuffer cmd) { }

}

