namespace UnityEngine.Rendering.HighDefinition;

public sealed class FramePassCallbackEx : MulticastDelegate
{

	public FramePassCallbackEx(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(CommandBuffer cmd, List<RTHandle> buffers, List<RTHandle> customPassbuffers, RenderOutputProperties outputProperties, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(CommandBuffer cmd, List<RTHandle> buffers, List<RTHandle> customPassbuffers, RenderOutputProperties outputProperties) { }

}

