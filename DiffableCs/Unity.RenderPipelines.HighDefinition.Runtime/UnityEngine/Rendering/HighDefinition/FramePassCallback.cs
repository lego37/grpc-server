namespace UnityEngine.Rendering.HighDefinition;

public sealed class FramePassCallback : MulticastDelegate
{

	public FramePassCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(CommandBuffer cmd, List<RTHandle> buffers, RenderOutputProperties outputProperties, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(CommandBuffer cmd, List<RTHandle> buffers, RenderOutputProperties outputProperties) { }

}

