namespace UnityEngine.Rendering.HighDefinition;

internal class Texture3DAtlas
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<AtlasElement, Boolean> <>9__19_1; //Field offset: 0x8
		public static Func<AtlasElement, Boolean> <>9__19_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryAddTextureToTree>b__19_1(AtlasElement e) { }

		internal bool <TryAddTextureToTree>b__19_2(AtlasElement e) { }

	}

	private class AtlasElement
	{
		public Vector3Int position; //Field offset: 0x10
		public int size; //Field offset: 0x1C
		public Texture texture; //Field offset: 0x20
		public int hash; //Field offset: 0x28
		public AtlasElement[] children; //Field offset: 0x30
		public AtlasElement parent; //Field offset: 0x38

		public AtlasElement(Vector3Int position, int size, Texture texture = null) { }

		public bool IsFree() { }

		public void PopulateChildren() { }

		public void RemoveChildrenIfEmpty() { }

		public virtual string ToString() { }

	}

	private struct MipGenerationSwapData
	{
		public RenderTexture target; //Field offset: 0x0
		public Vector3Int offset; //Field offset: 0x8
		public int mipOffset; //Field offset: 0x14

	}

	private const float k_MipmapFactorApprox = 1,33; //Field offset: 0x0
	private List<AtlasElement> m_Elements; //Field offset: 0x10
	private Dictionary<Texture, AtlasElement> m_TextureElementsMap; //Field offset: 0x18
	private RenderTexture m_Atlas; //Field offset: 0x20
	private RenderTexture m_MipMapGenerationTemp; //Field offset: 0x28
	private GraphicsFormat m_format; //Field offset: 0x30
	private ComputeShader m_Texture3DAtlasCompute; //Field offset: 0x38
	private int m_CopyKernel; //Field offset: 0x40
	private int m_GenerateMipKernel; //Field offset: 0x44
	private Vector3Int m_KernelGroupSize; //Field offset: 0x48
	private int m_MaxElementSize; //Field offset: 0x54
	private int m_MaxElementCount; //Field offset: 0x58
	private bool m_HasMipMaps; //Field offset: 0x5C

	public Texture3DAtlas(GraphicsFormat format, int maxElementSize, int maxElementCount, bool hasMipMaps = true) { }

	[CompilerGenerated]
	internal static AtlasElement <FindFreeElementWithSize>g__FindFreeElement|20_0(int size, AtlasElement elem) { }

	[CompilerGenerated]
	private void <TryAddTextureToTree>g__SetTextureToElem|19_0(AtlasElement element, Texture texture) { }

	public bool AddTexture(Texture tex) { }

	public void ClearTextures() { }

	private void CopyMip(CommandBuffer cmd, Texture source, int sourceMip, Texture destination, Vector3Int destinationOffset, int destinationMip) { }

	private void CopyMips(CommandBuffer cmd, Texture source, Texture destination, Vector3Int destinationOffset) { }

	private void CopyTexture(CommandBuffer cmd, AtlasElement element) { }

	private AtlasElement FindFreeElementWithSize(int size) { }

	private void GenerateMip(CommandBuffer cmd, Texture source, Vector3Int sourceOffset, int sourceMip, Texture destination, Vector3Int destinationOffset, int destinationMip) { }

	public static long GetApproxCacheSizeInByte(int elementSize, int elementCount, GraphicsFormat format, bool hasMipMaps) { }

	public RenderTexture GetAtlas() { }

	public static int GetMaxElementCountForWeightInByte(long weight, int elementSize, int elementCount, GraphicsFormat format, bool hasMipMaps) { }

	private int GetTextureDepth(Texture t) { }

	protected int GetTextureHash(Texture texture) { }

	public Vector3 GetTextureOffset(Texture tex) { }

	public bool IsTextureValid(Texture tex) { }

	public void Release() { }

	public void RemoveTexture(Texture tex) { }

	private bool TryAddTextureToTree(Texture tex) { }

	public void Update(CommandBuffer cmd) { }

}

