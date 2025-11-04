namespace UnityEngine.Rendering.HighDefinition;

internal class HDReflectionDenoiser
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static RenderFunc<ReflectionDenoiserPassData> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <DenoiseRTR>b__13_0(ReflectionDenoiserPassData data, RenderGraphContext ctx) { }

	}

	private class ReflectionDenoiserPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public int maxKernelSize; //Field offset: 0x1C
		public float historyValidity; //Field offset: 0x20
		public Vector4 historySizeAndScale; //Field offset: 0x24
		public Vector2 historyBufferSize; //Field offset: 0x34
		public Vector4 currentEffectResolution; //Field offset: 0x3C
		public float pixelSpreadTangent; //Field offset: 0x4C
		public int affectSmoothSurfaces; //Field offset: 0x50
		public int singleReflectionBounce; //Field offset: 0x54
		public float roughnessBasedDenoising; //Field offset: 0x58
		public ComputeShader reflectionDenoiserCS; //Field offset: 0x60
		public int temporalAccumulationKernel; //Field offset: 0x68
		public int copyHistoryKernel; //Field offset: 0x6C
		public int bilateralFilterHKernel; //Field offset: 0x70
		public int bilateralFilterVKernel; //Field offset: 0x74
		public Texture2D reflectionFilterMapping; //Field offset: 0x78
		public TextureHandle depthBuffer; //Field offset: 0x80
		public TextureHandle historyDepth; //Field offset: 0x88
		public TextureHandle normalBuffer; //Field offset: 0x90
		public TextureHandle motionVectorBuffer; //Field offset: 0x98
		public TextureHandle intermediateBuffer0; //Field offset: 0xA0
		public TextureHandle intermediateBuffer1; //Field offset: 0xA8
		public TextureHandle historySignal; //Field offset: 0xB0
		public TextureHandle noisyToOutputSignal; //Field offset: 0xB8

		public ReflectionDenoiserPassData() { }

	}

	private ComputeShader m_ReflectionDenoiserCS; //Field offset: 0x10
	private Texture2D m_ReflectionFilterMapping; //Field offset: 0x18
	private int s_TemporalAccumulationFullResKernel; //Field offset: 0x20
	private int s_TemporalAccumulationHalfResKernel; //Field offset: 0x24
	private int s_CopyHistoryKernel; //Field offset: 0x28
	private int s_BilateralFilterH_FRKernel; //Field offset: 0x2C
	private int s_BilateralFilterV_FRKernel; //Field offset: 0x30
	private int s_BilateralFilterH_HRKernel; //Field offset: 0x34
	private int s_BilateralFilterV_HRKernel; //Field offset: 0x38

	public HDReflectionDenoiser() { }

	public TextureHandle DenoiseRTR(RenderGraph renderGraph, HDCamera hdCamera, float historyValidity, int maxKernelSize, bool fullResolution, bool singleReflectionBounce, bool affectSmoothSurfaces, TextureHandle depthPyramid, TextureHandle normalBuffer, TextureHandle motionVectorBuffer, TextureHandle clearCoatTexture, TextureHandle lightingTexture, RTHandle historyBuffer) { }

	public void Init(HDRenderPipelineRayTracingResources rpRTResources) { }

	public void Release() { }

}

