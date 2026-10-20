namespace UnityEngine.Rendering.HighDefinition;

internal class HDShadowAtlas
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static RenderFunc<RenderShadowMapsPassData> <>9__48_0; //Field offset: 0x8
		public static RenderFunc<EVSMBlurMomentsPassData> <>9__50_0; //Field offset: 0x10
		public static RenderFunc<IMBlurMomentPassData> <>9__52_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <EVSMBlurMoments>b__50_0(EVSMBlurMomentsPassData data, RenderGraphContext ctx) { }

		internal void <IMBlurMoment>b__52_0(IMBlurMomentPassData data, RenderGraphContext ctx) { }

		internal void <RenderShadowMaps>b__48_0(RenderShadowMapsPassData data, RenderGraphContext ctx) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass50_0
	{
		public RTHandle[] momentAtlasRenderTextures; //Field offset: 0x0

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass50_1
	{
		public int currentAtlasMomentSurface; //Field offset: 0x0

	}

	internal enum BlurAlgorithm
	{
		None = 0,
		EVSM = 1,
		IM = 2,
	}

	private class EVSMBlurMomentsPassData
	{
		public TextureHandle atlasTexture; //Field offset: 0x10
		public TextureHandle momentAtlasTexture1; //Field offset: 0x18
		public TextureHandle momentAtlasTexture2; //Field offset: 0x20
		public ComputeShader evsmShadowBlurMomentsCS; //Field offset: 0x28
		public List<HDShadowRequest> shadowRequests; //Field offset: 0x30
		public bool isRenderingOnACache; //Field offset: 0x38

		public EVSMBlurMomentsPassData() { }

	}

	public struct HDShadowAtlasInitParameters
	{
		internal HDRenderPipelineRuntimeResources renderPipelineResources; //Field offset: 0x0
		internal RenderGraph renderGraph; //Field offset: 0x8
		internal bool useSharedTexture; //Field offset: 0x10
		internal int width; //Field offset: 0x14
		internal int height; //Field offset: 0x18
		internal int atlasShaderID; //Field offset: 0x1C
		internal int maxShadowRequests; //Field offset: 0x20
		internal string name; //Field offset: 0x28
		internal bool isShadowCache; //Field offset: 0x30
		internal Material clearMaterial; //Field offset: 0x38
		internal HDShadowInitParameters initParams; //Field offset: 0x40
		internal BlurAlgorithm blurAlgorithm; //Field offset: 0xA8
		internal FilterMode filterMode; //Field offset: 0xAC
		internal DepthBits depthBufferBits; //Field offset: 0xB0
		internal RenderTextureFormat format; //Field offset: 0xB4
		internal ConstantBuffer<ShaderVariablesGlobal> cb; //Field offset: 0xB8

		internal HDShadowAtlasInitParameters(HDRenderPipelineRuntimeResources renderPipelineResources, RenderGraph renderGraph, bool useSharedTexture, int width, int height, int atlasShaderID, Material clearMaterial, int maxShadowRequests, HDShadowInitParameters initParams, ConstantBuffer<ShaderVariablesGlobal> cb) { }

	}

	private class IMBlurMomentPassData
	{
		public TextureHandle atlasTexture; //Field offset: 0x10
		public TextureHandle momentAtlasTexture; //Field offset: 0x18
		public TextureHandle intermediateSummedAreaTexture; //Field offset: 0x20
		public TextureHandle summedAreaTexture; //Field offset: 0x28
		public List<HDShadowRequest> shadowRequests; //Field offset: 0x30
		public ComputeShader imShadowBlurMomentsCS; //Field offset: 0x38
		public bool isRenderingOnACache; //Field offset: 0x40

		public IMBlurMomentPassData() { }

	}

	private class RenderShadowMapsPassData
	{
		public TextureHandle atlasTexture; //Field offset: 0x10
		public ShaderVariablesGlobal globalCBData; //Field offset: 0x18
		public ConstantBuffer<ShaderVariablesGlobal> globalCB; //Field offset: 0xB88
		public ShadowDrawingSettings shadowDrawSettings; //Field offset: 0xB90
		public List<HDShadowRequest> shadowRequests; //Field offset: 0xCB0
		public Material clearMaterial; //Field offset: 0xCB8
		public bool debugClearAtlas; //Field offset: 0xCC0
		public bool isRenderingOnACache; //Field offset: 0xCC1

		public RenderShadowMapsPassData() { }

	}

	private static readonly Vector4[] evsmBlurWeights; //Field offset: 0x0
	protected List<HDShadowRequest> m_ShadowRequests; //Field offset: 0x10
	[CompilerGenerated]
	private int <width>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <height>k__BackingField; //Field offset: 0x1C
	private Material m_ClearMaterial; //Field offset: 0x20
	private LightingDebugSettings m_LightingDebugSettings; //Field offset: 0x28
	private FilterMode m_FilterMode; //Field offset: 0x30
	private DepthBits m_DepthBufferBits; //Field offset: 0x34
	private RenderTextureFormat m_Format; //Field offset: 0x38
	private string m_Name; //Field offset: 0x40
	private string m_MomentName; //Field offset: 0x48
	private string m_MomentCopyName; //Field offset: 0x50
	private string m_IntermediateSummedAreaName; //Field offset: 0x58
	private string m_SummedAreaName; //Field offset: 0x60
	private int m_AtlasShaderID; //Field offset: 0x68
	private HDRenderPipelineRuntimeResources m_RenderPipelineResources; //Field offset: 0x70
	private BlurAlgorithm m_BlurAlgorithm; //Field offset: 0x78
	private ConstantBuffer<ShaderVariablesGlobal> m_GlobalConstantBuffer; //Field offset: 0x80
	protected bool m_IsACacheForShadows; //Field offset: 0x88
	private bool m_UseSharedTexture; //Field offset: 0x89
	protected TextureHandle m_Output; //Field offset: 0x8C
	protected TextureHandle m_ShadowMapOutput; //Field offset: 0x94

	public private int height
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int width
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static HDShadowAtlas() { }

	public HDShadowAtlas() { }

	public HDShadowAtlas(HDShadowAtlasInitParameters initParams) { }

	[CompilerGenerated]
	internal static RTHandle <EVSMBlurMoments>g__GetMomentRT|50_1(ref <>c__DisplayClass50_0 unnamed_param_0, ref <>c__DisplayClass50_1 unnamed_param_1) { }

	[CompilerGenerated]
	internal static RTHandle <EVSMBlurMoments>g__GetMomentRTCopy|50_2(ref <>c__DisplayClass50_0 unnamed_param_0, ref <>c__DisplayClass50_1 unnamed_param_1) { }

	public void AddBlitRequestsForUpdatedShadows(HDDynamicShadowAtlas dynamicAtlas) { }

	internal void AddShadowRequest(HDShadowRequest shadowRequest) { }

	internal TextureHandle BlurShadows(RenderGraph renderGraph) { }

	internal void CleanupRenderGraphOutput(RenderGraph renderGraph) { }

	public override void Clear() { }

	public override void DisplayAtlas(RTHandle atlasTexture, CommandBuffer cmd, Material debugMaterial, Rect atlasViewport, float screenX, float screenY, float screenSizeX, float screenSizeY, float minValue, float maxValue, MaterialPropertyBlock mpb, float scaleFactor = 1) { }

	private TextureHandle EVSMBlurMoments(RenderGraph renderGraph, TextureHandle inputAtlas) { }

	[CompilerGenerated]
	public int get_height() { }

	[CompilerGenerated]
	public int get_width() { }

	internal TextureDesc GetAtlasDesc() { }

	private TextureDesc GetImprovedMomentAtlasDesc() { }

	private TextureDesc GetMomentAtlasDesc(string name) { }

	public TextureHandle GetOutputTexture(RenderGraph renderGraph) { }

	public TextureHandle GetShadowMapDepthTexture(RenderGraph renderGraph) { }

	public TextureDesc GetShadowMapTextureDesc() { }

	public bool HasBlurredEVSM() { }

	internal bool HasShadowRequests() { }

	private TextureHandle IMBlurMoment(RenderGraph renderGraph, TextureHandle atlasTexture) { }

	public override void InitAtlas(HDShadowAtlasInitParameters initParams) { }

	protected void InitializeRenderGraphOutput(RenderGraph renderGraph, bool useSharedTexture) { }

	public void InvalidateOutputIfNeeded() { }

	public void Release(RenderGraph renderGraph) { }

	internal TextureHandle RenderShadowMaps(RenderGraph renderGraph, CullingResults cullResults, in ShaderVariablesGlobal globalCBData, FrameSettings frameSettings, string shadowPassName) { }

	internal TextureHandle RenderShadows(RenderGraph renderGraph, CullingResults cullResults, in ShaderVariablesGlobal globalCB, FrameSettings frameSettings, string shadowPassName) { }

	[CompilerGenerated]
	private void set_height(int value) { }

	[CompilerGenerated]
	private void set_width(int value) { }

	public void UpdateDebugSettings(LightingDebugSettings lightingDebugSettings) { }

	public void UpdateSize(Vector2Int size) { }

}

