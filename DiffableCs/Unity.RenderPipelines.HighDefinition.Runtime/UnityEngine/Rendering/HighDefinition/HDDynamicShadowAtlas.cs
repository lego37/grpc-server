namespace UnityEngine.Rendering.HighDefinition;

internal class HDDynamicShadowAtlas : HDShadowAtlas
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static RenderFunc<BlitCachedShadowPassData> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <BlitCachedIntoAtlas>b__13_0(BlitCachedShadowPassData data, RenderGraphContext ctx) { }

	}

	private class BlitCachedShadowPassData
	{
		public List<HDShadowRequest> requestsWaitingBlits; //Field offset: 0x10
		public Material blitMaterial; //Field offset: 0x18
		public Vector2Int cachedShadowAtlasSize; //Field offset: 0x20
		public TextureHandle sourceCachedAtlas; //Field offset: 0x28
		public TextureHandle atlasTexture; //Field offset: 0x30

		public BlitCachedShadowPassData() { }

	}

	private readonly List<HDShadowResolutionRequest> m_ShadowResolutionRequests; //Field offset: 0xA0
	private readonly List<HDShadowRequest> m_MixedRequestsPendingBlits; //Field offset: 0xA8
	private float m_RcpScaleFactor; //Field offset: 0xB0
	private HDShadowResolutionRequest[] m_SortedRequestsCache; //Field offset: 0xB8

	public HDDynamicShadowAtlas(HDShadowAtlasInitParameters atlaInitParams) { }

	public void AddRequestToPendingBlitFromCache(HDShadowRequest request) { }

	private bool AtlasLayout(bool allowResize, HDShadowResolutionRequest[] fullShadowList, int requestsCount) { }

	public void BlitCachedIntoAtlas(RenderGraph renderGraph, TextureHandle cachedAtlasTexture, Vector2Int cachedAtlasSize, Material blitMaterial, string passName, HDProfileId profileID) { }

	public virtual void Clear() { }

	public void DisplayAtlas(RTHandle atlasTexture, CommandBuffer cmd, Material debugMaterial, Rect atlasViewport, float screenX, float screenY, float screenSizeX, float screenSizeY, float minValue, float maxValue, MaterialPropertyBlock mpb) { }

	private void InsertionSort(HDShadowResolutionRequest[] array, int startIndex, int lastIndex) { }

	internal bool Layout(bool allowResize = true) { }

	private void LayoutResize() { }

	internal void ReserveResolution(HDShadowResolutionRequest shadowRequest) { }

}

