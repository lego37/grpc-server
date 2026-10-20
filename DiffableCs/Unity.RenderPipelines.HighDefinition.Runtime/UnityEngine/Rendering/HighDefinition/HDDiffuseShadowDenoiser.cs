namespace UnityEngine.Rendering.HighDefinition;

internal class HDDiffuseShadowDenoiser
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static RenderFunc<DiffuseShadowDenoiserDirectionalPassData> <>9__13_0; //Field offset: 0x8
		public static RenderFunc<DiffuseShadowDenoiserSpherePassData> <>9__15_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <DenoiseBufferDirectional>b__13_0(DiffuseShadowDenoiserDirectionalPassData data, RenderGraphContext ctx) { }

		internal void <DenoiseBufferSphere>b__15_0(DiffuseShadowDenoiserSpherePassData data, RenderGraphContext ctx) { }

	}

	private class DiffuseShadowDenoiserDirectionalPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public float lightAngle; //Field offset: 0x1C
		public float cameraFov; //Field offset: 0x20
		public int kernelSize; //Field offset: 0x24
		public int bilateralHKernel; //Field offset: 0x28
		public int bilateralVKernel; //Field offset: 0x2C
		public ComputeShader diffuseShadowDenoiserCS; //Field offset: 0x30
		public TextureHandle depthStencilBuffer; //Field offset: 0x38
		public TextureHandle normalBuffer; //Field offset: 0x40
		public TextureHandle distanceBuffer; //Field offset: 0x48
		public TextureHandle noisyBuffer; //Field offset: 0x50
		public TextureHandle intermediateBuffer; //Field offset: 0x58
		public TextureHandle outputBuffer; //Field offset: 0x60

		public DiffuseShadowDenoiserDirectionalPassData() { }

	}

	private class DiffuseShadowDenoiserSpherePassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public float cameraFov; //Field offset: 0x1C
		public PunctualShadowProperties properties; //Field offset: 0x20
		public int bilateralHKernel; //Field offset: 0x44
		public int bilateralVKernel; //Field offset: 0x48
		public ComputeShader diffuseShadowDenoiserCS; //Field offset: 0x50
		public TextureHandle depthStencilBuffer; //Field offset: 0x58
		public TextureHandle normalBuffer; //Field offset: 0x60
		public TextureHandle distanceBuffer; //Field offset: 0x68
		public TextureHandle noisyBuffer; //Field offset: 0x70
		public TextureHandle intermediateBuffer; //Field offset: 0x78
		public TextureHandle outputBuffer; //Field offset: 0x80

		public DiffuseShadowDenoiserSpherePassData() { }

	}

	private ComputeShader m_ShadowDenoiser; //Field offset: 0x10
	private int m_BilateralFilterHSingleDirectionalKernel; //Field offset: 0x18
	private int m_BilateralFilterVSingleDirectionalKernel; //Field offset: 0x1C
	private int m_BilateralFilterHColorDirectionalKernel; //Field offset: 0x20
	private int m_BilateralFilterVColorDirectionalKernel; //Field offset: 0x24
	private int m_BilateralFilterHSinglePointKernel; //Field offset: 0x28
	private int m_BilateralFilterVSinglePointKernel; //Field offset: 0x2C
	private int m_BilateralFilterHSingleSpotKernel; //Field offset: 0x30
	private int m_BilateralFilterVSingleSpotKernel; //Field offset: 0x34

	public HDDiffuseShadowDenoiser() { }

	public TextureHandle DenoiseBufferDirectional(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle noisyBuffer, TextureHandle distanceBuffer, int kernelSize, float angularDiameter, bool singleChannel = true) { }

	public TextureHandle DenoiseBufferSphere(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle noisyBuffer, TextureHandle distanceBuffer, PunctualShadowProperties properties) { }

	public void Init(HDRenderPipelineRayTracingResources rpRTResources) { }

	public void Release() { }

}

