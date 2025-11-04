namespace UnityEngine.Rendering.HighDefinition;

internal class ReflectionProbeTextureCache
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"textureId", "scaleOffset"}])]
		public static Comparison<ValueTuple`2<Int32, Vector4>> <>9__51_0; //Field offset: 0x8
		public static Comparison<ValueTuple`2<Int32, UInt32>> <>9__64_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <NewRender>b__64_0(ValueTuple<Int32, UInt32> a, ValueTuple<Int32, UInt32> b) { }

		internal int <RelayoutTextureAtlas>b__51_0(ValueTuple<Int32, Vector4> a, ValueTuple<Int32, Vector4> b) { }

	}

	private const int k_MaxFramesTmpUsage = 60; //Field offset: 0x0
	private IBLFilterBSDF[] m_IBLFiltersBSDF; //Field offset: 0x10
	private int m_AtlasWidth; //Field offset: 0x18
	private int m_AtlasHeight; //Field offset: 0x1C
	private GraphicsFormat m_AtlasFormat; //Field offset: 0x20
	private int m_AtlasMipCount; //Field offset: 0x24
	private int m_AtlasSlicesCount; //Field offset: 0x28
	private RTHandle m_AtlasTexture; //Field offset: 0x30
	private Texture2DAtlasDynamic m_Atlas; //Field offset: 0x38
	private int m_CubeMipPadding; //Field offset: 0x40
	private int m_CubeTexelPadding; //Field offset: 0x44
	private int m_PlanarMipPadding; //Field offset: 0x48
	private int m_PlanarTexelPadding; //Field offset: 0x4C
	private bool m_DecreaseResToFit; //Field offset: 0x50
	private int m_CubeFrameFetchIndex; //Field offset: 0x54
	private int m_PlanarFrameFetchIndex; //Field offset: 0x58
	private Dictionary<Int32, ValueTuple`2<UInt32, UInt32>> m_TextureLRUAndHash; //Field offset: 0x60
	private List<ValueTuple`2<Int32, UInt32>> m_TextureLRUSorted; //Field offset: 0x68
	private Material m_ConvertTextureMaterial; //Field offset: 0x70
	private MaterialPropertyBlock m_ConvertTexturePropertyBlock; //Field offset: 0x78
	private uint m_CurrentRender; //Field offset: 0x80
	private bool m_NoMoreSpaceErrorLogged; //Field offset: 0x84
	private RenderTexture m_ConvolvedPlanarReflectionTexture; //Field offset: 0x88
	private int m_TempCubeTexturesLastFrameUsed; //Field offset: 0x90
	private int m_TmpTextureConvertedSize; //Field offset: 0x94
	private int m_TmpTextureConvolvedWidth; //Field offset: 0x98
	private int m_TmpTextureConvolvedHeight; //Field offset: 0x9C
	private FilterMode m_TmpConvolvedFilterMode; //Field offset: 0xA0
	private GraphicsFormat m_TmpTextureConvertedFormat; //Field offset: 0xA4
	private GraphicsFormat m_TmpTextureConvolvedFormat; //Field offset: 0xA8
	private FilterMode m_TmpTextureConvertedFilterMode; //Field offset: 0xAC
	private FilterMode m_TmpTextureConvolvedFilterMode; //Field offset: 0xB0
	private RenderTexture m_TempConvertedReflectionProbeTexture; //Field offset: 0xB8
	private RenderTexture m_TempConvolvedReflectionProbeTexture; //Field offset: 0xC0

	public ReflectionProbeTextureCache(HDRenderPipelineRuntimeResources defaultResources, IBLFilterBSDF[] iblFiltersBSDF, int width, int height, GraphicsFormat format, bool decreaseResToFit, int lastValidCubeMip, int lastValidPlanarMip) { }

	private void BlitTexture2D(CommandBuffer cmd, Vector4 scaleOffset, Vector4 sourceScaleOffset, Texture texture, int arraySlice) { }

	private void BlitTextureCube(CommandBuffer cmd, Vector4 scaleOffset, Texture texture, int arraySlice) { }

	public void Clear(CommandBuffer cmd) { }

	public void ClearAtlasAllocator() { }

	private RenderTexture ConvolveCubeReflectionProbeTexture(CommandBuffer cmd, Texture texture, IBLFilterBSDF filter) { }

	private RenderTexture ConvolvePlanarReflectionProbeTexture(CommandBuffer cmd, Texture texture, ref PlanarTextureFilteringParameters planarTextureFilteringParameters) { }

	private RenderTexture EnsureConvolvedPlanarReflectionTexture(int textureSize) { }

	public Vector4 FetchCubeReflectionProbe(CommandBuffer cmd, HDProbe probe, out int fetchIndex) { }

	public Vector4 FetchPlanarReflectionProbe(CommandBuffer cmd, HDProbe probe, ref PlanarTextureFilteringParameters planarTextureFilteringParameters, out int fetchIndex) { }

	public void GarbageCollectTmpResources() { }

	internal static long GetApproxCacheSizeInByte(int elementsCount, int width, int height, GraphicsFormat format) { }

	public Texture GetAtlasTexture() { }

	public int GetEnvSliceSize() { }

	public static int GetReflectionProbeSizeInAtlas(int textureSize) { }

	private RenderTexture GetTempConvertedReflectionProbeTexture(Texture texture, int cubeSize) { }

	private RenderTexture GetTempConvolveReflectionProbeTexture(Texture texture) { }

	public Vector4 GetTextureAtlasCubeData() { }

	public Vector4 GetTextureAtlasPlanarData() { }

	private static int GetTextureID(HDProbe probe) { }

	private static int GetTextureIDAndSize(HDProbe probe, out int textureSize) { }

	private static int GetTextureSizeInAtlas(HDProbe probe) { }

	private static Vector2 GetTextureSizeWithoutPadding(int textureWidth, int textureHeight, int texelPadding) { }

	private void LogErrorNoMoreSpaceOnce() { }

	private bool NeedsUpdate(int textureId, uint textureHash, ref Vector4 scaleOffset) { }

	public void NewFrame() { }

	public void NewRender() { }

	private RenderTexture PrepareCubeReflectionProbeTexture(CommandBuffer cmd, Texture texture, int textureSize) { }

	private bool RelayoutTextureAtlas() { }

	public void Release() { }

	public void ReserveReflectionProbeSlot(HDProbe probe) { }

	private bool TryAllocateTexture(int textureId, int textureSize, ref Vector4 scaleOffset) { }

	private bool UpdateTexture(CommandBuffer cmd, HDProbe probe, ref Vector4 scaleOffset) { }

	private bool UpdateTexture(CommandBuffer cmd, HDProbe probe, ref PlanarTextureFilteringParameters planarTextureFilteringParameters, ref Vector4 scaleOffset) { }

}

