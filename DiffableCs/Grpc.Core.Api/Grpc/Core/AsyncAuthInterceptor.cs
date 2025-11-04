namespace Grpc.Core;

public sealed class AsyncAuthInterceptor : MulticastDelegate
{

	public AsyncAuthInterceptor(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(AuthInterceptorContext context, Metadata metadata, AsyncCallback callback, object object) { }

	public override Task EndInvoke(IAsyncResult result) { }

	public override Task Invoke(AuthInterceptorContext context, Metadata metadata) { }

}

