namespace UnityEngine.Rendering.HighDefinition;

internal class HDDiffuseDenoiser
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static RenderFunc<DiffuseDenoiserPassData> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Denoise>b__12_0(DiffuseDenoiserPassData data, RenderGraphContext ctx) { }

	}

	public struct DiffuseDenoiserParameters
	{
		public bool singleChannel; //Field offset: 0x0
		public float kernelSize; //Field offset: 0x4
		public bool halfResolutionFilter; //Field offset: 0x8
		public bool jitterFilter; //Field offset: 0x9
		public float resolutionMultiplier; //Field offset: 0xC

	}

	private class DiffuseDenoiserPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public bool needInit; //Field offset: 0x1C
		public float pixelSpreadTangent; //Field offset: 0x20
		public float kernelSize; //Field offset: 0x24
		public bool halfResolutionFilter; //Field offset: 0x28
		public bool jitterFilter; //Field offset: 0x29
		public int frameIndex; //Field offset: 0x2C
		public float resolutionMultiplier; //Field offset: 0x30
		public int bilateralFilterKernel; //Field offset: 0x34
		public int gatherKernel; //Field offset: 0x38
		public ComputeBufferHandle pointDistribution; //Field offset: 0x3C
		public ComputeShader diffuseDenoiserCS; //Field offset: 0x48
		public Texture2D owenScrambledTexture; //Field offset: 0x50
		public TextureHandle depthStencilBuffer; //Field offset: 0x58
		public TextureHandle normalBuffer; //Field offset: 0x60
		public TextureHandle noisyBuffer; //Field offset: 0x68
		public TextureHandle intermediateBuffer; //Field offset: 0x70
		public TextureHandle outputBuffer; //Field offset: 0x78

		public DiffuseDenoiserPassData() { }

	}

	private ComputeShader m_DiffuseDenoiser; //Field offset: 0x10
	private bool m_DenoiserInitialized; //Field offset: 0x18
	private Texture2D m_OwnenScrambledTexture; //Field offset: 0x20
	private ComputeBuffer m_PointDistribution; //Field offset: 0x28
	private int m_BilateralFilterSingleKernel; //Field offset: 0x30
	private int m_BilateralFilterColorKernel; //Field offset: 0x34
	private int m_GatherSingleKernel; //Field offset: 0x38
	private int m_GatherColorKernel; //Field offset: 0x3C

	public HDDiffuseDenoiser() { }

	public TextureHandle Denoise(RenderGraph renderGraph, HDCamera hdCamera, DiffuseDenoiserParameters denoiserParams, TextureHandle noisyBuffer, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle outputBuffer) { }

	public void Init(HDRenderPipelineRuntimeResources rpResources, HDRenderPipeline renderPipeline) { }

	public void Release() { }

}

