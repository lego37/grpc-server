namespace UnityEngine.Rendering.HighDefinition;

internal class Texture3DAtlasDynamic
{
	private struct Texture3DAtlasScaleBias
	{
		public Vector3 scale; //Field offset: 0x0
		public Vector3 bias; //Field offset: 0xC

	}

	private RTHandle m_AtlasTexture; //Field offset: 0x10
	private bool isAtlasTextureOwner; //Field offset: 0x18
	private int m_Width; //Field offset: 0x1C
	private int m_Height; //Field offset: 0x20
	private int m_Depth; //Field offset: 0x24
	private GraphicsFormat m_Format; //Field offset: 0x28
	private Atlas3DAllocatorDynamic m_AtlasAllocator; //Field offset: 0x30
	private Dictionary<Int32, Texture3DAtlasScaleBias> m_AllocationCache; //Field offset: 0x38

	public RTHandle AtlasTexture
	{
		 get { } //Length: 5
	}

	public Texture3DAtlasDynamic(int width, int height, int depth, int capacity, GraphicsFormat format) { }

	public Texture3DAtlasDynamic(int width, int height, int depth, int capacity, RTHandle atlasTexture) { }

	public string DebugStringFromRoot(int depthMax = -1) { }

	public bool EnsureTextureSlot(out bool isUploadNeeded, out Vector3 scale, out Vector3 bias, int key, int width, int height, int depth) { }

	public RTHandle get_AtlasTexture() { }

	public void Release() { }

	public void ReleaseTextureSlot(int key) { }

	public void ResetAllocator() { }

	public bool TryGetScaleBias(out Vector3 scale, out Vector3 bias, int key) { }

}

