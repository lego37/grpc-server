namespace UnityEngine.Rendering.HighDefinition;

internal class LightCookieManager
{
	internal static readonly int s_texSource; //Field offset: 0x0
	internal const int k_MinCookieSize = 2; //Field offset: 0x0
	internal static readonly int s_texCubeSource; //Field offset: 0x4
	internal static readonly int s_sourceMipLevel; //Field offset: 0x8
	internal static readonly int s_sourceSize; //Field offset: 0xC
	internal static readonly int s_uvLimits; //Field offset: 0x10
	private HDRenderPipelineAsset m_RenderPipelineAsset; //Field offset: 0x10
	private readonly Material m_MaterialFilterAreaLights; //Field offset: 0x18
	private MaterialPropertyBlock m_MPBFilterAreaLights; //Field offset: 0x20
	private RenderTexture m_TempRenderTexture0; //Field offset: 0x28
	private RenderTexture m_TempRenderTexture1; //Field offset: 0x30
	private PowerOfTwoTextureAtlas m_CookieAtlas; //Field offset: 0x38
	private bool m_2DCookieAtlasNeedsLayouting; //Field offset: 0x40
	private bool m_NoMoreSpace; //Field offset: 0x41
	private readonly int cookieAtlasLastValidMip; //Field offset: 0x44
	private readonly GraphicsFormat cookieFormat; //Field offset: 0x48

	public PowerOfTwoTextureAtlas atlas
	{
		 get { } //Length: 5
	}

	public RTHandle atlasTexture
	{
		 get { } //Length: 27
	}

	private static LightCookieManager() { }

	public LightCookieManager(HDRenderPipelineAsset hdAsset, int maxCacheSize) { }

	public void ClearAtlasTexture(CommandBuffer cmd) { }

	public Vector4 Fetch2DCookie(CommandBuffer cmd, Texture cookie, Texture ies) { }

	public Vector4 Fetch2DCookie(CommandBuffer cmd, Texture cookie) { }

	public Vector4 FetchAreaCookie(CommandBuffer cmd, Texture cookie) { }

	public Vector4 FetchAreaCookie(CommandBuffer cmd, Texture cookie, Texture ies) { }

	public Vector4 FetchCubeCookie(CommandBuffer cmd, Texture cookie) { }

	public Vector4 FetchCubeCookie(CommandBuffer cmd, Texture cookie, Texture ies) { }

	private Texture FilterAreaLightTexture(CommandBuffer cmd, Texture source, int finalWidth, int finalHeight) { }

	public PowerOfTwoTextureAtlas get_atlas() { }

	public RTHandle get_atlasTexture() { }

	public Vector4 GetCookieAtlasDatas() { }

	public Vector4 GetCookieAtlasSize() { }

	public void LayoutIfNeeded() { }

	public void NewFrame() { }

	public void Release() { }

	public void ReserveSpace(Texture cookie) { }

	public void ReserveSpace(Texture cookieA, Texture cookieB) { }

	public void ReserveSpaceCube(Texture cookieA, Texture cookieB) { }

	public void ReserveSpaceCube(Texture cookie) { }

	private void ReserveTempTextureIfNeeded(CommandBuffer cmd, int mipMapCount) { }

	public void ResetAllocator() { }

}

