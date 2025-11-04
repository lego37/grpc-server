namespace UnityEngine.Rendering.HighDefinition;

internal class CullingGroupManager
{
	private static CullingGroupManager m_Instance; //Field offset: 0x0
	private Stack<CullingGroup> m_FreeList; //Field offset: 0x10

	public static CullingGroupManager instance
	{
		 get { } //Length: 383
	}

	public CullingGroupManager() { }

	public CullingGroup Alloc() { }

	public void Cleanup() { }

	public void Free(CullingGroup group) { }

	public static CullingGroupManager get_instance() { }

}

