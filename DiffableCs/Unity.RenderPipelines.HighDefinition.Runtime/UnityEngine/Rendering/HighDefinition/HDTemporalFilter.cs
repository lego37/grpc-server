namespace UnityEngine.Rendering.HighDefinition;

internal class HDTemporalFilter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static RenderFunc<HistoryValidityPassData> <>9__17_0; //Field offset: 0x8
		public static RenderFunc<TemporalFilterPassData> <>9__19_0; //Field offset: 0x10
		public static RenderFunc<TemporalFilterArrayPassData> <>9__22_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <Denoise>b__19_0(TemporalFilterPassData data, RenderGraphContext ctx) { }

		internal void <DenoiseBuffer>b__22_0(TemporalFilterArrayPassData data, RenderGraphContext ctx) { }

		internal void <HistoryValidity>b__17_0(HistoryValidityPassData data, RenderGraphContext ctx) { }

	}

	[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\RenderPipeline\\Raytracing\\HDTemporalFilter.cs")]
	private enum HistoryRejectionFlags
	{
		Depth = 1,
		Reprojection = 2,
		PreviousDepth = 4,
		Position = 8,
		Normal = 16,
		Motion = 32,
		Combined = 63,
		CombinedNoMotion = 31,
	}

	private class HistoryValidityPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public Vector4 historySizeAndScale; //Field offset: 0x1C
		public float historyValidity; //Field offset: 0x2C
		public float pixelSpreadTangent; //Field offset: 0x30
		public int validateHistoryKernel; //Field offset: 0x34
		public ComputeShader temporalFilterCS; //Field offset: 0x38
		public TextureHandle depthStencilBuffer; //Field offset: 0x40
		public TextureHandle normalBuffer; //Field offset: 0x48
		public TextureHandle motionVectorBuffer; //Field offset: 0x50
		public TextureHandle historyDepthTexture; //Field offset: 0x58
		public TextureHandle historyNormalTexture; //Field offset: 0x60
		public TextureHandle validationBuffer; //Field offset: 0x68

		public HistoryValidityPassData() { }

	}

	public struct TemporalDenoiserArrayOutputData
	{
		public TextureHandle outputSignal; //Field offset: 0x0
		public TextureHandle outputSignalDistance; //Field offset: 0x8

	}

	private class TemporalFilterArrayPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public bool distanceBasedDenoiser; //Field offset: 0x1C
		public float historyValidity; //Field offset: 0x20
		public float pixelSpreadTangent; //Field offset: 0x24
		public int sliceIndex; //Field offset: 0x28
		public Vector4 channelMask; //Field offset: 0x2C
		public Vector4 distanceChannelMask; //Field offset: 0x3C
		public int temporalAccKernel; //Field offset: 0x4C
		public int blendHistoryKernel; //Field offset: 0x50
		public int temporalAccSingleKernel; //Field offset: 0x54
		public int blendHistoryNoValidityKernel; //Field offset: 0x58
		public int outputHistoryKernel; //Field offset: 0x5C
		public ComputeShader temporalFilterCS; //Field offset: 0x60
		public TextureHandle depthStencilBuffer; //Field offset: 0x68
		public TextureHandle normalBuffer; //Field offset: 0x70
		public TextureHandle motionVectorBuffer; //Field offset: 0x78
		public TextureHandle noisyBuffer; //Field offset: 0x80
		public TextureHandle distanceBuffer; //Field offset: 0x88
		public TextureHandle validationBuffer; //Field offset: 0x90
		public TextureHandle velocityBuffer; //Field offset: 0x98
		public TextureHandle inputHistoryBuffer; //Field offset: 0xA0
		public TextureHandle outputHistoryBuffer; //Field offset: 0xA8
		public TextureHandle validationHistoryBuffer; //Field offset: 0xB0
		public TextureHandle distanceHistorySignal; //Field offset: 0xB8
		public TextureHandle intermediateSignalOutput; //Field offset: 0xC0
		public TextureHandle intermediateValidityOutput; //Field offset: 0xC8
		public TextureHandle outputBuffer; //Field offset: 0xD0
		public TextureHandle outputDistanceSignal; //Field offset: 0xD8

		public TemporalFilterArrayPassData() { }

	}

	public struct TemporalFilterParameters
	{
		public bool singleChannel; //Field offset: 0x0
		public float historyValidity; //Field offset: 0x4
		public bool occluderMotionRejection; //Field offset: 0x8
		public bool receiverMotionRejection; //Field offset: 0x9
		public bool exposureControl; //Field offset: 0xA
		public float resolutionMultiplier; //Field offset: 0xC
		public float historyResolutionMultiplier; //Field offset: 0x10

	}

	private class TemporalFilterPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public float historyValidity; //Field offset: 0x1C
		public float pixelSpreadTangent; //Field offset: 0x20
		public bool occluderMotionRejection; //Field offset: 0x24
		public bool receiverMotionRejection; //Field offset: 0x25
		public int exposureControl; //Field offset: 0x28
		public float resolutionMultiplier; //Field offset: 0x2C
		public float historyResolutionMultiplier; //Field offset: 0x30
		public int temporalAccKernel; //Field offset: 0x34
		public int copyHistoryKernel; //Field offset: 0x38
		public ComputeShader temporalFilterCS; //Field offset: 0x40
		public TextureHandle depthStencilBuffer; //Field offset: 0x48
		public TextureHandle normalBuffer; //Field offset: 0x50
		public TextureHandle motionVectorBuffer; //Field offset: 0x58
		public TextureHandle velocityBuffer; //Field offset: 0x60
		public TextureHandle noisyBuffer; //Field offset: 0x68
		public TextureHandle validationBuffer; //Field offset: 0x70
		public TextureHandle historyBuffer; //Field offset: 0x78
		public TextureHandle outputBuffer; //Field offset: 0x80

		public TemporalFilterPassData() { }

	}

	private ComputeShader m_TemporalFilterCS; //Field offset: 0x10
	private int m_ValidateHistoryKernel; //Field offset: 0x18
	private int m_TemporalAccumulationSingleKernel; //Field offset: 0x1C
	private int m_TemporalAccumulationColorKernel; //Field offset: 0x20
	private int m_CopyHistoryKernel; //Field offset: 0x24
	private int m_TemporalAccumulationSingleArrayKernel; //Field offset: 0x28
	private int m_TemporalAccumulationColorArrayKernel; //Field offset: 0x2C
	private int m_BlendHistorySingleArrayKernel; //Field offset: 0x30
	private int m_BlendHistoryColorArrayKernel; //Field offset: 0x34
	private int m_BlendHistorySingleArrayNoValidityKernel; //Field offset: 0x38
	private int m_OutputHistoryArrayKernel; //Field offset: 0x3C

	public HDTemporalFilter() { }

	internal TextureHandle Denoise(RenderGraph renderGraph, HDCamera hdCamera, TemporalFilterParameters filterParams, TextureHandle noisyBuffer, TextureHandle velocityBuffer, TextureHandle historyBuffer, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectorBuffer, TextureHandle historyValidationBuffer) { }

	public TemporalDenoiserArrayOutputData DenoiseBuffer(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectorBuffer, TextureHandle historyValidationBuffer, TextureHandle noisyBuffer, RTHandle historyBuffer, TextureHandle distanceBuffer, RTHandle distanceHistorySignal, TextureHandle velocityBuffer, RTHandle validationHistoryBuffer, int sliceIndex, Vector4 channelMask, Vector4 distanceChannelMask, bool distanceBased, bool singleChannel, float historyValidity) { }

	public TextureHandle HistoryValidity(RenderGraph renderGraph, HDCamera hdCamera, float historyValidity, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectorBuffer) { }

	public void Init(HDRenderPipelineRuntimeResources rpResources) { }

	public void Release() { }

}

