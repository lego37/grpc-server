namespace UnityEngine.Rendering.HighDefinition;

internal class RayCountManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static RenderFunc<EvaluateRayCountPassData> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <EvaluateRayCount>b__13_0(EvaluateRayCountPassData data, RenderGraphContext ctx) { }

	}

	private class EvaluateRayCountPassData
	{
		public TextureHandle colorBuffer; //Field offset: 0x10
		public TextureHandle depthBuffer; //Field offset: 0x18
		public TextureHandle rayCountTexture; //Field offset: 0x20
		public ComputeBufferHandle reducedRayCountBuffer0; //Field offset: 0x28
		public ComputeBufferHandle reducedRayCountBuffer1; //Field offset: 0x30
		public ComputeBuffer reducedRayCountBufferOutput; //Field offset: 0x38
		public ComputeShader rayCountCS; //Field offset: 0x40
		public int rayCountKernel; //Field offset: 0x48
		public int clearKernel; //Field offset: 0x4C
		public int width; //Field offset: 0x50
		public int height; //Field offset: 0x54
		public Queue<AsyncGPUReadbackRequest> rayCountReadbacks; //Field offset: 0x58

		public EvaluateRayCountPassData() { }

	}

	private ComputeBuffer m_ReducedRayCountBufferOutput; //Field offset: 0x10
	private UInt32[] m_ReducedRayCountValues; //Field offset: 0x18
	private ComputeShader m_RayCountCS; //Field offset: 0x20
	private bool m_IsActive; //Field offset: 0x28
	private bool m_RayTracingSupported; //Field offset: 0x29
	private Queue<AsyncGPUReadbackRequest> m_RayCountReadbacks; //Field offset: 0x30

	public RayCountManager() { }

	public static TextureHandle CreateRayCountTexture(RenderGraph renderGraph) { }

	public void EvaluateRayCount(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthBuffer, TextureHandle rayCountTexture) { }

	public uint GetRaysPerFrame(RayCountValues rayCountValue) { }

	public void Init(HDRenderPipelineRayTracingResources rayTracingResources) { }

	private void PrepareEvaluateRayCountPassData(in RenderGraphBuilder builder, EvaluateRayCountPassData data, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthBuffer, TextureHandle rayCountTexture) { }

	public int RayCountIsEnabled() { }

	public void Release() { }

	internal void SetRayCountEnabled(bool value) { }

}

