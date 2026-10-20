namespace Grpc.Core.Internal;

internal sealed class NativeCallbackTestDelegate : MulticastDelegate
{

	public NativeCallbackTestDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(bool success, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(bool success) { }

}

