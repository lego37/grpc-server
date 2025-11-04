namespace UnityEngine.Rendering.HighDefinition;

internal class TextureCacheCubemap : TextureCache
{
	private const int k_NbFace = 6; //Field offset: 0x0
	private RenderTexture m_Cache; //Field offset: 0x48
	private Texture2DArray m_CacheNoCubeArray; //Field offset: 0x50
	private RenderTexture[] m_StagingRTs; //Field offset: 0x58
	private int m_NumPanoMipLevels; //Field offset: 0x60
	private Material m_CubeBlitMaterial; //Field offset: 0x68
	private int m_CubeMipLevelPropName; //Field offset: 0x70
	private int m_cubeSrcTexPropName; //Field offset: 0x74
	private Material m_BlitCubemapFaceMaterial; //Field offset: 0x78
	private MaterialPropertyBlock m_BlitCubemapFaceProperties; //Field offset: 0x80

	public TextureCacheCubemap(string cacheName = "", int sliceSize = 1) { }

	public bool AllocTextureArray(int numCubeMaps, int width, GraphicsFormat format, bool isMipMapped, Material cubeBlitMaterial) { }

	internal void ClearCache() { }

	internal static long GetApproxCacheSizeInByte(int nbElement, int resolution, int sliceSize) { }

	internal static int GetMaxCacheSizeForWeightInByte(long weight, int resolution, int sliceSize) { }

	public virtual Texture GetTexCache() { }

	public virtual bool IsCreated() { }

	public void Release() { }

	private bool TransferToPanoCache(CommandBuffer cmd, int sliceIndex, Texture[] textureArray) { }

	protected virtual bool TransferToSlice(CommandBuffer cmd, int sliceIndex, Texture[] textureArray) { }

}

