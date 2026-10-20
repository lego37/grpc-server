namespace Grpc.Core.Internal;

internal sealed class GprLogDelegate : MulticastDelegate
{

	public GprLogDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(IntPtr fileStringPtr, int line, ulong threadId, IntPtr severityStringPtr, IntPtr msgPtr, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(IntPtr fileStringPtr, int line, ulong threadId, IntPtr severityStringPtr, IntPtr msgPtr) { }

}

