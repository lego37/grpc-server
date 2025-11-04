namespace UnityEngine.Rendering.HighDefinition;

internal class IBLFilterGGX : IBLFilterBSDF
{
	private static readonly int k_PlanarReflectionFilterTex0ID; //Field offset: 0x0
	private const int k_GgxIblMipCountMinusOne = 6; //Field offset: 0x0
	private const int k_DefaultPlanarResolution = 512; //Field offset: 0x0
	private static readonly int k_PlanarReflectionFilterTex1ID; //Field offset: 0x4
	private static readonly int k_PlanarReflectionFilterDepthTex0ID; //Field offset: 0x8
	private static readonly int k_PlanarReflectionFilterDepthTex1ID; //Field offset: 0xC
	private RenderTexture m_GgxIblSampleData; //Field offset: 0x30
	private int m_GgxIblMaxSampleCount; //Field offset: 0x38
	private ComputeShader m_ComputeGgxIblSampleDataCS; //Field offset: 0x40
	private int m_ComputeGgxIblSampleDataKernel; //Field offset: 0x48
	private ComputeShader m_BuildProbabilityTablesCS; //Field offset: 0x50
	private int m_ConditionalDensitiesKernel; //Field offset: 0x58
	private int m_MarginalRowDensitiesKernel; //Field offset: 0x5C
	private ComputeShader m_PlanarReflectionFilteringCS; //Field offset: 0x60
	private int m_PlanarReflectionDepthConversionKernel; //Field offset: 0x68
	private int m_PlanarReflectionDownScaleKernel; //Field offset: 0x6C
	private int m_PlanarReflectionFilteringKernel; //Field offset: 0x70
	private Vector4 currentScreenSize; //Field offset: 0x74
	private MaterialPropertyBlock m_MaterialPropertyBlock; //Field offset: 0x88

	private static IBLFilterGGX() { }

	public IBLFilterGGX(HDRenderPipelineRuntimeResources renderPipelineResources, MipGenerator mipGenerator) { }

	private void BuildColorAndDepthMipChain(CommandBuffer cmd, RenderTexture sourceColor, RenderTexture sourceDepth, ref PlanarTextureFilteringParameters planarTextureFilteringParameters) { }

	public virtual void Cleanup() { }

	private static void CreateIntermediateTextures(CommandBuffer cmd, int texWidth, int texHeight) { }

	public virtual void FilterCubemap(CommandBuffer cmd, Texture source, RenderTexture target) { }

	private void FilterCubemapCommon(CommandBuffer cmd, Texture source, RenderTexture target, Matrix4x4[] worldToViewMatrices) { }

	public virtual void FilterCubemapMIS(CommandBuffer cmd, Texture source, RenderTexture target, RenderTexture conditionalCdf, RenderTexture marginalRowCdf) { }

	public virtual void FilterPlanarTexture(CommandBuffer cmd, RenderTexture source, ref PlanarTextureFilteringParameters planarTextureFilteringParameters, RenderTexture target) { }

	public virtual void Initialize(CommandBuffer cmd) { }

	private void InitializeGgxIblSampleData(CommandBuffer cmd) { }

	public virtual bool IsInitialized() { }

	private static RenderTextureDescriptor MakeRenderTextureDescriptor(int texWidth, int texHeight, GraphicsFormat format, bool useMipMap) { }

	private static void ReleaseItrermediateTextures(CommandBuffer cmd) { }

}

