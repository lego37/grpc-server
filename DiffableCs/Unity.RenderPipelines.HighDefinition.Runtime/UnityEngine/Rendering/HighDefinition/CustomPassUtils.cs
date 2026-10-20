namespace UnityEngine.Rendering.HighDefinition;

public static class CustomPassUtils
{
	internal struct DisableSinglePassRendering : IDisposable
	{
		private CustomPassContext m_Context; //Field offset: 0x0

		public DisableSinglePassRendering(in CustomPassContext ctx) { }

		private override void System.IDisposable.Dispose() { }

	}

	internal struct OverrideCameraRendering : IDisposable
	{
		private static Stack<HDCamera> overrideCameraStack; //Field offset: 0x0
		private CustomPassContext ctx; //Field offset: 0x0
		private Camera overrideCamera; //Field offset: 0x78
		private HDCamera overrideHDCamera; //Field offset: 0x80
		private float originalAspect; //Field offset: 0x88

		private static OverrideCameraRendering() { }

		public OverrideCameraRendering(CustomPassContext ctx, Camera overrideCamera) { }

		public OverrideCameraRendering(CustomPassContext ctx, Camera overrideCamera, float overrideAspectRatio) { }

		private void Init(CustomPassContext ctx, Camera overrideCamera, float overrideAspectRatio) { }

		private static bool IsContextValid(CustomPassContext ctx, Camera overrideCamera) { }

		private override void System.IDisposable.Dispose() { }

	}

	private struct OverrideRTHandleScale : IDisposable
	{
		private static int overrideCounter; //Field offset: 0x0
		private CustomPassInjectionPoint injectionPoint; //Field offset: 0x0

		public OverrideRTHandleScale(in CustomPassContext ctx) { }

		public override void Dispose() { }

	}

	public static Vector4 fullScreenScaleBias; //Field offset: 0x0
	private static ShaderTagId[] litForwardTags; //Field offset: 0x10
	private static ShaderTagId[] depthTags; //Field offset: 0x18
	private static ProfilingSampler downSampleSampler; //Field offset: 0x20
	private static ProfilingSampler verticalBlurSampler; //Field offset: 0x28
	private static ProfilingSampler horizontalBlurSampler; //Field offset: 0x30
	private static ProfilingSampler gaussianblurSampler; //Field offset: 0x38
	private static ProfilingSampler copySampler; //Field offset: 0x40
	private static ProfilingSampler renderFromCameraSampler; //Field offset: 0x48
	private static ProfilingSampler renderDepthFromCameraSampler; //Field offset: 0x50
	private static ProfilingSampler renderNormalFromCameraSampler; //Field offset: 0x58
	private static ProfilingSampler renderTangentFromCameraSampler; //Field offset: 0x60
	private static MaterialPropertyBlock propertyBlock; //Field offset: 0x68
	private static Material customPassUtilsMaterial; //Field offset: 0x70
	private static Material customPassRenderersUtilsMaterial; //Field offset: 0x78
	private static Dictionary<Int32, ComputeBuffer> gaussianWeightsCache; //Field offset: 0x80
	private static int downSamplePassIndex; //Field offset: 0x88
	private static int verticalBlurPassIndex; //Field offset: 0x8C
	private static int horizontalBlurPassIndex; //Field offset: 0x90
	private static int copyPassIndex; //Field offset: 0x94
	private static int copyDepthPassIndex; //Field offset: 0x98
	private static int depthToColorPassIndex; //Field offset: 0x9C
	private static int depthPassIndex; //Field offset: 0xA0
	private static int normalToColorPassIndex; //Field offset: 0xA4
	private static int tangentToColorPassIndex; //Field offset: 0xA8

	private static CustomPassUtils() { }

	[CompilerGenerated]
	internal static float <GetGaussianWeights>g__Gaussian|39_0(float x, float sigma = 1) { }

	internal static void Cleanup() { }

	public static void Copy(in CustomPassContext ctx, RTHandle source, RTHandle destination, int sourceMip = 0, int destMip = 0) { }

	public static void Copy(in CustomPassContext ctx, RTHandle source, RTHandle destination, Vector4 sourceScaleBias, Vector4 destScaleBias, int sourceMip = 0, int destMip = 0) { }

	public static void DownSample(in CustomPassContext ctx, RTHandle source, RTHandle destination, int sourceMip = 0, int destMip = 0) { }

	public static void DownSample(in CustomPassContext ctx, RTHandle source, RTHandle destination, Vector4 sourceScaleBias, Vector4 destScaleBias, int sourceMip = 0, int destMip = 0) { }

	public static void DrawRenderers(in CustomPassContext ctx, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, Material overrideMaterial = null, int overrideMaterialIndex = 0, RenderStateBlock overrideRenderState = null, SortingCriteria sorting = 51) { }

	public static void DrawRenderers(in CustomPassContext ctx, ShaderTagId[] shaderTags, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, Material overrideMaterial = null, int overrideMaterialIndex = 0, RenderStateBlock overrideRenderState = null, SortingCriteria sorting = 51) { }

	public static void GaussianBlur(in CustomPassContext ctx, RTHandle source, RTHandle destination, RTHandle tempTarget, int sampleCount = 9, float radius = 5, int sourceMip = 0, int destMip = 0, bool downSample = true) { }

	public static void GaussianBlur(in CustomPassContext ctx, RTHandle source, RTHandle destination, RTHandle tempTarget, Vector4 sourceScaleBias, Vector4 destScaleBias, int sampleCount = 9, float radius = 5, int sourceMip = 0, int destMip = 0, bool downSample = true) { }

	internal static ComputeBuffer GetGaussianWeights(int weightCount) { }

	public static RenderQueueRange GetRenderQueueRangeFromRenderQueueType(RenderQueueType type) { }

	public static void HorizontalGaussianBlur(in CustomPassContext ctx, RTHandle source, RTHandle destination, int sampleCount = 8, float radius = 5, int sourceMip = 0, int destMip = 0) { }

	public static void HorizontalGaussianBlur(in CustomPassContext ctx, RTHandle source, RTHandle destination, Vector4 sourceScaleBias, Vector4 destScaleBias, int sampleCount = 8, float radius = 5, int sourceMip = 0, int destMip = 0) { }

	internal static void Initialize() { }

	public static void RenderDepthFromCamera(in CustomPassContext ctx, Camera view, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, RenderStateBlock overrideRenderState = null) { }

	public static void RenderDepthFromCamera(in CustomPassContext ctx, Camera view, RTHandle targetColor, RTHandle targetDepth, ClearFlag clearFlag, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, RenderStateBlock overrideRenderState = null) { }

	public static void RenderDepthFromCamera(in CustomPassContext ctx, Camera view, RenderTexture targetRenderTexture, ClearFlag clearFlag, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, RenderStateBlock overrideRenderState = null) { }

	public static void RenderFromCamera(in CustomPassContext ctx, Camera view, RenderTexture targetRenderTexture, ClearFlag clearFlag, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, Material overrideMaterial = null, int overrideMaterialIndex = 0, RenderStateBlock overrideRenderState = null) { }

	public static void RenderFromCamera(in CustomPassContext ctx, Camera view, RTHandle targetColor, RTHandle targetDepth, ClearFlag clearFlag, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, Material overrideMaterial = null, int overrideMaterialIndex = 0, RenderStateBlock overrideRenderState = null) { }

	public static void RenderFromCamera(in CustomPassContext ctx, Camera view, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, Material overrideMaterial = null, int overrideMaterialIndex = 0, RenderStateBlock overrideRenderState = null) { }

	public static void RenderNormalFromCamera(in CustomPassContext ctx, Camera view, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, RenderStateBlock overrideRenderState = null) { }

	public static void RenderNormalFromCamera(in CustomPassContext ctx, Camera view, RTHandle targetColor, RTHandle targetDepth, ClearFlag clearFlag, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, RenderStateBlock overrideRenderState = null) { }

	public static void RenderNormalFromCamera(in CustomPassContext ctx, Camera view, RenderTexture targetRenderTexture, ClearFlag clearFlag, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, RenderStateBlock overrideRenderState = null) { }

	public static void RenderTangentFromCamera(in CustomPassContext ctx, Camera view, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, RenderStateBlock overrideRenderState = null) { }

	public static void RenderTangentFromCamera(in CustomPassContext ctx, Camera view, RTHandle targetColor, RTHandle targetDepth, ClearFlag clearFlag, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, RenderStateBlock overrideRenderState = null) { }

	public static void RenderTangentFromCamera(in CustomPassContext ctx, Camera view, RenderTexture targetRenderTexture, ClearFlag clearFlag, LayerMask layerMask, RenderQueueType renderQueueFilter = 10, RenderStateBlock overrideRenderState = null) { }

	internal static void SetRenderTargetWithScaleBias(in CustomPassContext ctx, MaterialPropertyBlock block, RTHandle destination, Vector4 destScaleBias, ClearFlag clearFlag, int miplevel) { }

	private static void SetSourceSize(MaterialPropertyBlock block, RTHandle source) { }

	public static void VerticalGaussianBlur(in CustomPassContext ctx, RTHandle source, RTHandle destination, int sampleCount = 8, float radius = 5, int sourceMip = 0, int destMip = 0) { }

	public static void VerticalGaussianBlur(in CustomPassContext ctx, RTHandle source, RTHandle destination, Vector4 sourceScaleBias, Vector4 destScaleBias, int sampleCount = 8, float radius = 5, int sourceMip = 0, int destMip = 0) { }

}

