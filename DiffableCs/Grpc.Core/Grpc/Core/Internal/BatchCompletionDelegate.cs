namespace Grpc.Core.Internal;

internal sealed class BatchCompletionDelegate : MulticastDelegate
{

	public BatchCompletionDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(bool success, BatchContextSafeHandle ctx, object state, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(bool success, BatchContextSafeHandle ctx, object state) { }

}

