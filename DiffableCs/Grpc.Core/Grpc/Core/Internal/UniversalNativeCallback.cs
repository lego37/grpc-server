namespace Grpc.Core.Internal;

internal sealed class UniversalNativeCallback : MulticastDelegate
{

	public UniversalNativeCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(IntPtr arg0, IntPtr arg1, IntPtr arg2, IntPtr arg3, IntPtr arg4, IntPtr arg5, AsyncCallback callback, object object) { }

	public override int EndInvoke(IAsyncResult result) { }

	public override int Invoke(IntPtr arg0, IntPtr arg1, IntPtr arg2, IntPtr arg3, IntPtr arg4, IntPtr arg5) { }

}

