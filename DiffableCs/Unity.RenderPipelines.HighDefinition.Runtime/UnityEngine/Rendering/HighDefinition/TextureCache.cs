namespace UnityEngine.Rendering.HighDefinition;

internal abstract class TextureCache
{
	private struct SliceEntry
	{
		public uint texId; //Field offset: 0x0
		public uint countLRU; //Field offset: 0x4
		public uint sliceEntryHash; //Field offset: 0x8

	}

	private static uint g_MaxFrameCount; //Field offset: 0x0
	protected const int k_FP16SizeInByte = 2; //Field offset: 0x0
	protected const int k_NbChannel = 4; //Field offset: 0x0
	protected const float k_MipmapFactorApprox = 1,33; //Field offset: 0x0
	internal const int k_MaxSupported = 250; //Field offset: 0x0
	private static uint g_InvalidTexID; //Field offset: 0x4
	private static List<Int32> s_TempIntList; //Field offset: 0x8
	protected string m_CacheName; //Field offset: 0x10
	protected int m_NumMipLevels; //Field offset: 0x18
	protected int m_SliceSize; //Field offset: 0x1C
	private int m_NumTextures; //Field offset: 0x20
	private Dictionary<UInt32, Int32> m_LocatorInSliceDictionnary; //Field offset: 0x28
	private SliceEntry[] m_SliceArray; //Field offset: 0x30
	private Int32[] m_SortedIdxArray; //Field offset: 0x38
	private Texture[] m_autoContentArray; //Field offset: 0x40

	public static bool isMobileBuildTarget
	{
		 get { } //Length: 286
	}

	public static bool supportsCubemapArrayTextures
	{
		 get { } //Length: 208
	}

	private static TextureCache() { }

	protected TextureCache(string cacheName, int sliceSize = 1) { }

	protected bool AllocTextureArray(int numTextures) { }

	public int FetchSlice(CommandBuffer cmd, Texture texture, uint textureHash, bool forceReinject = false) { }

	public static bool get_isMobileBuildTarget() { }

	public static bool get_supportsCubemapArrayTextures() { }

	public string GetCacheName() { }

	public int GetNumMipLevels() { }

	protected int GetNumMips(int dim) { }

	protected int GetNumMips(int width, int height) { }

	public abstract Texture GetTexCache() { }

	public override bool IsCreated() { }

	public void NewFrame() { }

	public void RemoveEntryFromSlice(Texture texture) { }

	public int ReserveSlice(Texture texture, uint textureHash, out bool needUpdate) { }

	public void SetSliceHash(int sliceIndex, uint hash) { }

	protected abstract bool TransferToSlice(CommandBuffer cmd, int sliceIndex, Texture[] textureArray) { }

	public bool UpdateSlice(CommandBuffer cmd, int sliceIndex, Texture texture, uint textureHash) { }

	public bool UpdateSlice(CommandBuffer cmd, int sliceIndex, Texture[] contentArray, uint textureHash) { }

}

