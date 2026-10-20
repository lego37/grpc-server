namespace UnityEngine.Rendering.HighDefinition;

internal class TextureCache2D : TextureCache
{
	private RenderTexture m_Cache; //Field offset: 0x48

	public TextureCache2D(string cacheName = "") { }

	public bool AllocTextureArray(int numTextures, int width, int height, GraphicsFormat format, bool isMipMapped) { }

	internal void ClearCache() { }

	internal static long GetApproxCacheSizeInByte(int nbElement, int resolution, int sliceSize) { }

	internal static int GetMaxCacheSizeForWeightInByte(int weight, int resolution, int sliceSize) { }

	public virtual Texture GetTexCache() { }

	public virtual bool IsCreated() { }

	public void Release() { }

	private bool TextureHasMipmaps(Texture texture) { }

	protected virtual bool TransferToSlice(CommandBuffer cmd, int sliceIndex, Texture[] textureArray) { }

}

