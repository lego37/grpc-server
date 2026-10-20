namespace UnityEngine.Rendering.HighDefinition;

internal abstract class MRTBufferManager
{
	protected int m_BufferCount; //Field offset: 0x10
	protected RenderTargetIdentifier[] m_RTIDs; //Field offset: 0x18
	protected RTHandle[] m_RTs; //Field offset: 0x20
	protected Int32[] m_TextureShaderIDs; //Field offset: 0x28

	public int bufferCount
	{
		 get { } //Length: 112
	}

	public MRTBufferManager(int maxBufferCount) { }

	public override void BindBufferAsTextures(CommandBuffer cmd) { }

	public abstract void CreateBuffers() { }

	public override void DestroyBuffers() { }

	public int get_bufferCount() { }

	public RTHandle GetBuffer(int index) { }

	public RTHandle[] GetBuffers() { }

	public RenderTargetIdentifier[] GetBuffersRTI() { }

}

