namespace Grpc.Core.Internal;

internal sealed class RequestCallCompletionDelegate : MulticastDelegate
{

	public RequestCallCompletionDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(bool success, RequestCallContextSafeHandle ctx, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(bool success, RequestCallContextSafeHandle ctx) { }

}

