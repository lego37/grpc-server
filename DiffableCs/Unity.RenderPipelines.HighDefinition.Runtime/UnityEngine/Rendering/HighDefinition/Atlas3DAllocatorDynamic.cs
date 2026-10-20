namespace UnityEngine.Rendering.HighDefinition;

internal class Atlas3DAllocatorDynamic
{
	private struct Atlas3DNode
	{
		private enum Atlas3DNodeFlags
		{
			IsOccupied = 1,
		}

		public short m_Self; //Field offset: 0x0
		public short m_Parent; //Field offset: 0x2
		public short m_LeftChild; //Field offset: 0x4
		public short m_RightChild; //Field offset: 0x6
		public short m_FreelistNext; //Field offset: 0x8
		public ushort m_Flags; //Field offset: 0xA
		public Vector3 m_RectSize; //Field offset: 0xC
		public Vector3 m_RectOffset; //Field offset: 0x18

		public Atlas3DNode(short self, short parent) { }

		public short Allocate(Atlas3DNodePool pool, int width, int height, int depth) { }

		public void ClearIsOccupied() { }

		public bool IsLeafNode() { }

		public bool IsMergeNeeded(Atlas3DNodePool pool) { }

		public bool IsOccupied() { }

		public void ReleaseAndMerge(Atlas3DNodePool pool) { }

		public void ReleaseChildren(Atlas3DNodePool pool) { }

		public void SetIsOccupied() { }

	}

	private class Atlas3DNodePool
	{
		public Atlas3DNode[] m_Nodes; //Field offset: 0x10
		private short m_Next; //Field offset: 0x18
		private short m_FreelistHead; //Field offset: 0x1A

		public Atlas3DNodePool(short capacity) { }

		public short Atlas3DNodeCreate(short parent) { }

		public void Atlas3DNodeFree(short index) { }

		public void Clear() { }

		public void Dispose() { }

	}

	private int m_Width; //Field offset: 0x10
	private int m_Height; //Field offset: 0x14
	private int m_Depth; //Field offset: 0x18
	private Atlas3DNodePool m_Pool; //Field offset: 0x20
	private short m_Root; //Field offset: 0x28
	private Dictionary<Int32, Int16> m_NodeFromID; //Field offset: 0x30

	public Atlas3DAllocatorDynamic(int width, int height, int depth, int capacityAllocations) { }

	public bool Allocate(out Vector3 resultSize, out Vector3 resultOffset, int key, int width, int height, int depth) { }

	private void DebugStringFromNode(ref string res, short n, int depthCurrent = 0, int depthMax = -1) { }

	public string DebugStringFromRoot(int depthMax = -1) { }

	public void Release(int key) { }

	public void Release() { }

}

