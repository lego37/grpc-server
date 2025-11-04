namespace UnityEngine.Rendering.HighDefinition;

internal class CloudLayerRenderer : CloudRenderer
{
	private class PrecomputationCache
	{
		private class RefCountedData
		{
			public int refCount; //Field offset: 0x10
			public PrecomputationData data; //Field offset: 0x18

			public RefCountedData() { }

		}

		private ObjectPool<RefCountedData> m_DataPool; //Field offset: 0x10
		private Dictionary<Int32, RefCountedData> m_CachedData; //Field offset: 0x18

		public PrecomputationCache() { }

		public PrecomputationData Get(CloudLayer cloudLayer, int currentHash) { }

		public void Release(int hash) { }

	}

	private class PrecomputationData
	{
		private struct TextureCache
		{
			private int width; //Field offset: 0x0
			private int height; //Field offset: 0x4
			private RTHandle rt; //Field offset: 0x8

			public void Cache(int textureWidth, int textureHeight, RTHandle texture) { }

			public bool TryGet(int textureWidth, int textureHeight, ref RTHandle texture) { }

		}

		private static TextureCache cloudTextureCache; //Field offset: 0x0
		private static TextureCache cloudShadowsCache; //Field offset: 0x10
		private bool initialized; //Field offset: 0x10
		private int cloudTextureWidth; //Field offset: 0x14
		private int cloudTextureHeight; //Field offset: 0x18
		private int cloudShadowsResolution; //Field offset: 0x1C
		public RTHandle cloudTextureRT; //Field offset: 0x20
		public RTHandle cloudShadowsRT; //Field offset: 0x28

		public PrecomputationData() { }

		public void Allocate(CloudLayer cloudLayer) { }

		public void BakeCloudShadows(CloudLayer cloudLayer, Light sunLight, HDCamera hdCamera, CommandBuffer cmd) { }

		public bool InitIfNeeded(CloudLayer cloudLayer, Light sunLight, CommandBuffer cmd) { }

		public void Release() { }

	}

	private static readonly int _CloudTexture; //Field offset: 0x0
	private static readonly int _CloudShadows; //Field offset: 0x4
	private static readonly int _FlowmapA; //Field offset: 0x8
	private static readonly int _FlowmapB; //Field offset: 0xC
	private static readonly int _CloudMapA; //Field offset: 0x10
	private static readonly int _CloudMapB; //Field offset: 0x14
	private static readonly int _AmbientProbeBuffer; //Field offset: 0x18
	private static ComputeShader s_BakeCloudTextureCS; //Field offset: 0x20
	private static ComputeShader s_BakeCloudShadowsCS; //Field offset: 0x28
	private static int s_BakeCloudTextureKernel; //Field offset: 0x30
	private static int s_BakeCloudShadowsKernel; //Field offset: 0x34
	private static readonly Vector4[] s_VectorArray; //Field offset: 0x38
	private static PrecomputationCache s_PrecomputationCache; //Field offset: 0x40
	private Material m_CloudLayerMaterial; //Field offset: 0x18
	private MaterialPropertyBlock m_PropertyBlock; //Field offset: 0x20
	private float lastTime; //Field offset: 0x28
	private int m_LastPrecomputationParamHash; //Field offset: 0x2C
	public RTHandle fullscreenOpacity; //Field offset: 0x30
	public RenderTargetIdentifier[] mrtToRenderCloudOcclusion; //Field offset: 0x38
	private PrecomputationData m_PrecomputedData; //Field offset: 0x40

	public RTHandle cloudTexture
	{
		 get { } //Length: 27
	}

	private static CloudLayerRenderer() { }

	public CloudLayerRenderer() { }

	public virtual void Build() { }

	public virtual void Cleanup() { }

	public RTHandle get_cloudTexture() { }

	public virtual bool GetSunLightCookieParameters(CloudSettings settings, ref CookieParameters cookieParams) { }

	public virtual void RenderClouds(BuiltinSkyParameters builtinParams, bool renderForCubemap) { }

	public virtual void RenderSunLightCookie(BuiltinSunCookieParameters builtinParams) { }

	protected virtual bool Update(BuiltinSkyParameters builtinParams) { }

	private bool UpdateCache(CloudLayer cloudLayer, Light sunLight) { }

}

