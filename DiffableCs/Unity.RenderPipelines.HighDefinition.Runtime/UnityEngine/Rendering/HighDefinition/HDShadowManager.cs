namespace UnityEngine.Rendering.HighDefinition;

internal class HDShadowManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static RenderFunc<BindShadowGlobalResourcesPassData> <>9__53_0; //Field offset: 0x8
		public static RenderFunc<BindShadowGlobalResourcesPassData> <>9__54_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <BindDefaultShadowGlobalResources>b__54_0(BindShadowGlobalResourcesPassData data, RenderGraphContext ctx) { }

		internal void <BindShadowGlobalResources>b__53_0(BindShadowGlobalResourcesPassData data, RenderGraphContext ctx) { }

	}

	private class BindShadowGlobalResourcesPassData
	{
		public ShadowResult shadowResult; //Field offset: 0x10

		public BindShadowGlobalResourcesPassData() { }

	}

	public const int k_DirectionalShadowCascadeCount = 4; //Field offset: 0x0
	public const int k_MinShadowMapResolution = 16; //Field offset: 0x0
	public const int k_MaxShadowMapResolution = 16384; //Field offset: 0x0
	private List<HDShadowData> m_ShadowDatas; //Field offset: 0x10
	private HDShadowRequest[] m_ShadowRequests; //Field offset: 0x18
	private HDShadowResolutionRequest[] m_ShadowResolutionRequests; //Field offset: 0x20
	private HDDirectionalShadowData[] m_CachedDirectionalShadowData; //Field offset: 0x28
	private HDDirectionalShadowData m_DirectionalShadowData; //Field offset: 0x30
	private ComputeBuffer m_ShadowDataBuffer; //Field offset: 0x90
	private ComputeBuffer m_DirectionalShadowDataBuffer; //Field offset: 0x98
	private HDDynamicShadowAtlas m_CascadeAtlas; //Field offset: 0xA0
	private HDDynamicShadowAtlas m_Atlas; //Field offset: 0xA8
	private HDDynamicShadowAtlas m_AreaLightShadowAtlas; //Field offset: 0xB0
	private int m_MaxShadowRequests; //Field offset: 0xB8
	private int m_ShadowRequestCount; //Field offset: 0xBC
	private int m_CascadeCount; //Field offset: 0xC0
	private int m_ShadowResolutionRequestCounter; //Field offset: 0xC4
	private Material m_ClearShadowMaterial; //Field offset: 0xC8
	private Material m_BlitShadowMaterial; //Field offset: 0xD0
	private ConstantBuffer<ShaderVariablesGlobal> m_GlobalShaderVariables; //Field offset: 0xD8

	public static HDCachedShadowManager cachedShadowManager
	{
		 get { } //Length: 147
	}

	public HDShadowManager() { }

	private static void BindAtlasTexture(RenderGraphContext ctx, TextureHandle texture, int shaderId) { }

	internal static void BindDefaultShadowGlobalResources(RenderGraph renderGraph) { }

	private void BindShadowGlobalResources(RenderGraph renderGraph, in ShadowResult shadowResult) { }

	private void BlitCachedShadows(RenderGraph renderGraph) { }

	private void BlitCachedShadows(RenderGraph renderGraph, ShadowMapType shadowAtlas) { }

	public void Cleanup(RenderGraph renderGraph) { }

	public void Clear() { }

	private HDShadowData CreateShadowData(HDShadowRequest shadowRequest, HDShadowAtlas atlas) { }

	public void DisplayAreaLightShadowAtlas(RTHandle atlasTexture, CommandBuffer cmd, Material debugMaterial, float screenX, float screenY, float screenSizeX, float screenSizeY, float minValue, float maxValue, MaterialPropertyBlock mpb) { }

	public void DisplayCachedAreaShadowAtlas(RTHandle atlasTexture, CommandBuffer cmd, Material debugMaterial, float screenX, float screenY, float screenSizeX, float screenSizeY, float minValue, float maxValue, MaterialPropertyBlock mpb) { }

	public void DisplayCachedPunctualShadowAtlas(RTHandle atlasTexture, CommandBuffer cmd, Material debugMaterial, float screenX, float screenY, float screenSizeX, float screenSizeY, float minValue, float maxValue, MaterialPropertyBlock mpb) { }

	public void DisplayShadowAtlas(RTHandle atlasTexture, CommandBuffer cmd, Material debugMaterial, float screenX, float screenY, float screenSizeX, float screenSizeY, float minValue, float maxValue, MaterialPropertyBlock mpb) { }

	public void DisplayShadowCascadeAtlas(RTHandle atlasTexture, CommandBuffer cmd, Material debugMaterial, float screenX, float screenY, float screenSizeX, float screenSizeY, float minValue, float maxValue, MaterialPropertyBlock mpb) { }

	public void DisplayShadowMap(in ShadowResult atlasTextures, int shadowIndex, CommandBuffer cmd, Material debugMaterial, float screenX, float screenY, float screenSizeX, float screenSizeY, float minValue, float maxValue, MaterialPropertyBlock mpb) { }

	public static HDCachedShadowManager get_cachedShadowManager() { }

	public static BlurAlgorithm GetAreaLightShadowBlurAlgorithm() { }

	private Vector4 GetCascadeSphereAtIndex(int index) { }

	public static DirectionalShadowAlgorithm GetDirectionalShadowAlgorithm() { }

	public Vector2 GetReservedResolution(int index) { }

	internal HDShadowResolutionRequest GetResolutionRequest(int index) { }

	public int GetShadowRequestCount() { }

	public void InitShadowManager(HDRenderPipelineRuntimeResources renderPipelineResources, HDShadowInitParameters initParams, RenderGraph renderGraph, Shader clearShader) { }

	private void InvalidateAtlasOutputsIfNeeded() { }

	public void LayoutShadowMaps(LightingDebugSettings lightingDebugSettings) { }

	public void PrepareGPUShadowDatas(CullingResults cullResults, HDCamera camera) { }

	public void PushGlobalParameters(CommandBuffer cmd) { }

	internal static ShadowResult ReadShadowResult(in ShadowResult shadowResult, RenderGraphBuilder builder) { }

	internal void ReleaseSharedShadowAtlases(RenderGraph renderGraph) { }

	internal void RenderShadows(RenderGraph renderGraph, in ShaderVariablesGlobal globalCB, HDCamera hdCamera, CullingResults cullResults, ref ShadowResult result) { }

	internal int ReserveShadowResolutions(Vector2 resolution, ShadowMapType shadowMapType, int lightID, int index, ShadowMapUpdateType updateType) { }

	public void UpdateCascade(int cascadeIndex, Vector4 cullingSphere, float border) { }

	public void UpdateCullingParameters(ref ScriptableCullingParameters cullingParams, float maxShadowDistance) { }

	public void UpdateDirectionalShadowResolution(int resolution, int cascadeCount) { }

	public void UpdateShaderVariablesGlobalCB(ref ShaderVariablesGlobal cb) { }

	internal void UpdateShadowRequest(int index, HDShadowRequest shadowRequest, ShadowMapUpdateType updateType) { }

}

