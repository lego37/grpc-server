namespace Grpc.Core;

public sealed class ServerStreamingServerMethod : MulticastDelegate
{

	public ServerStreamingServerMethod`2(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(TRequest request, IServerStreamWriter<TResponse> responseStream, ServerCallContext context, AsyncCallback callback, object object) { }

	public override Task EndInvoke(IAsyncResult result) { }

	public override Task Invoke(TRequest request, IServerStreamWriter<TResponse> responseStream, ServerCallContext context) { }

}

