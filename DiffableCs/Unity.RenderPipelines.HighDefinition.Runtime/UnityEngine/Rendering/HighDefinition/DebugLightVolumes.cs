namespace UnityEngine.Rendering.HighDefinition;

internal class DebugLightVolumes
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public TextureHandle depthBuffer; //Field offset: 0x10
		public TextureHandle destination; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		internal void <RenderLightVolumes>b__0(RenderLightVolumesPassData data, RenderGraphContext ctx) { }

	}

	private class RenderLightVolumesPassData
	{
		public HDCamera hdCamera; //Field offset: 0x10
		public CullingResults cullResults; //Field offset: 0x18
		public Material debugLightVolumeMaterial; //Field offset: 0x28
		public ComputeShader debugLightVolumeCS; //Field offset: 0x30
		public int debugLightVolumeKernel; //Field offset: 0x38
		public int maxDebugLightCount; //Field offset: 0x3C
		public float borderRadius; //Field offset: 0x40
		public Texture2D colorGradientTexture; //Field offset: 0x48
		public bool lightOverlapEnabled; //Field offset: 0x50
		public TextureHandle lightCountBuffer; //Field offset: 0x54
		public TextureHandle colorAccumulationBuffer; //Field offset: 0x5C
		public TextureHandle debugLightVolumesTexture; //Field offset: 0x64
		public TextureHandle depthBuffer; //Field offset: 0x6C
		public TextureHandle destination; //Field offset: 0x74

		public RenderLightVolumesPassData() { }

	}

	public static readonly int _ColorShaderID; //Field offset: 0x0
	public static readonly int _OffsetShaderID; //Field offset: 0x4
	public static readonly int _RangeShaderID; //Field offset: 0x8
	public static readonly int _DebugLightCountBufferShaderID; //Field offset: 0xC
	public static readonly int _DebugColorAccumulationBufferShaderID; //Field offset: 0x10
	public static readonly int _DebugLightVolumesTextureShaderID; //Field offset: 0x14
	public static readonly int _ColorGradientTextureShaderID; //Field offset: 0x18
	public static readonly int _MaxDebugLightCountShaderID; //Field offset: 0x1C
	public static readonly int _BorderRadiusShaderID; //Field offset: 0x20
	private Material m_Blit; //Field offset: 0x10
	private Material m_DebugLightVolumeMaterial; //Field offset: 0x18
	private ComputeShader m_DebugLightVolumeCompute; //Field offset: 0x20
	private int m_DebugLightVolumeGradientKernel; //Field offset: 0x28
	private int m_DebugLightVolumeColorsKernel; //Field offset: 0x2C
	private Texture2D m_ColorGradientTexture; //Field offset: 0x30
	private MaterialPropertyBlock m_MaterialProperty; //Field offset: 0x38

	private static DebugLightVolumes() { }

	public DebugLightVolumes() { }

	public void InitData(HDRenderPipelineRuntimeResources renderPipelineResources) { }

	public void ReleaseData() { }

	private static void RenderLightVolume(CommandBuffer cmd, Material debugLightVolumeMaterial, HDAdditionalLightData currentHDRLight, Light currentLegacyLight, MaterialPropertyBlock mpb) { }

	public void RenderLightVolumes(RenderGraph renderGraph, LightingDebugSettings lightingDebugSettings, TextureHandle destination, TextureHandle depthBuffer, CullingResults cullResults, HDCamera hdCamera) { }

}

