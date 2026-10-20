namespace UnityEngine.Rendering.HighDefinition;

public struct AOVRequestData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static RenderFunc<PushCameraTexturePassData> <>9__21_0; //Field offset: 0x8
		public static RenderFunc<PushCustomPassTexturePassData> <>9__23_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <PushCameraTexture>b__21_0(PushCameraTexturePassData data, RenderGraphContext ctx) { }

		internal void <PushCustomPassTexture>b__23_0(PushCustomPassTexturePassData data, RenderGraphContext ctx) { }

	}

	private class PushCameraTexturePassData
	{
		public TextureHandle source; //Field offset: 0x10
		public RTHandle target; //Field offset: 0x18

		public PushCameraTexturePassData() { }

	}

	private class PushCustomPassTexturePassData
	{
		public TextureHandle source; //Field offset: 0x10
		public RTHandle customPassSource; //Field offset: 0x18
		public RTHandle target; //Field offset: 0x20

		public PushCustomPassTexturePassData() { }

	}

	[Obsolete("Since 2019.3, use AOVRequestData.NewDefault() instead.")]
	public static readonly AOVRequestData default; //Field offset: 0x0
	public static readonly AOVRequestData defaultAOVRequestDataNonAlloc; //Field offset: 0x50
	private AOVRequest m_Settings; //Field offset: 0x0
	private AOVBuffers[] m_RequestedAOVBuffers; //Field offset: 0x18
	private CustomPassAOVBuffers[] m_CustomPassAOVBuffers; //Field offset: 0x20
	private FramePassCallback m_Callback; //Field offset: 0x28
	private FramePassCallbackEx m_CallbackEx; //Field offset: 0x30
	private readonly AOVRequestBufferAllocator m_BufferAllocator; //Field offset: 0x38
	private readonly AOVRequestCustomPassBufferAllocator m_CustomPassBufferAllocator; //Field offset: 0x40
	private List<GameObject> m_LightFilter; //Field offset: 0x48

	internal bool hasLightFilter
	{
		internal get { } //Length: 9
	}

	public bool isValid
	{
		 get { } //Length: 36
	}

	public bool overrideRenderFormat
	{
		 get { } //Length: 73
	}

	private static AOVRequestData() { }

	public AOVRequestData(AOVRequest settings, AOVRequestBufferAllocator bufferAllocator, List<GameObject> lightFilter, AOVBuffers[] requestedAOVBuffers, FramePassCallback callback) { }

	public AOVRequestData(AOVRequest settings, AOVRequestBufferAllocator bufferAllocator, List<GameObject> lightFilter, AOVBuffers[] requestedAOVBuffers, CustomPassAOVBuffers[] customPassAOVBuffers, AOVRequestCustomPassBufferAllocator customPassBufferAllocator, FramePassCallbackEx callback) { }

	public void AllocateTargetTexturesIfRequired(ref List<RTHandle>& textures) { }

	public void AllocateTargetTexturesIfRequired(ref List<RTHandle>& textures, ref List<RTHandle>& customPassTextures) { }

	public void Execute(CommandBuffer cmd, List<RTHandle> framePassTextures, RenderOutputProperties outputProperties) { }

	public void Execute(CommandBuffer cmd, List<RTHandle> framePassTextures, List<RTHandle> customPassTextures, RenderOutputProperties outputProperties) { }

	internal bool get_hasLightFilter() { }

	public bool get_isValid() { }

	public bool get_overrideRenderFormat() { }

	internal int GetHash() { }

	internal bool HasSameSettings(AOVRequestData other) { }

	public bool IsLightEnabled(GameObject gameObject) { }

	public static AOVRequestData NewDefault() { }

	internal void OverrideBufferFormatForAOVs(ref GraphicsFormat format, List<RTHandle> aovBuffers) { }

	internal void PushCameraTexture(RenderGraph renderGraph, AOVBuffers aovBufferId, HDCamera camera, TextureHandle source, List<RTHandle> targets) { }

	internal void PushCustomPassTexture(RenderGraph renderGraph, CustomPassInjectionPoint injectionPoint, TextureHandle cameraSource, Lazy<RTHandle> customPassSource, List<RTHandle> targets) { }

	public void SetupDebugData(ref DebugDisplaySettings debugDisplaySettings) { }

}

