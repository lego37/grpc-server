namespace Grpc.Core;

public sealed class ClientStreamingServerMethod : MulticastDelegate
{

	public ClientStreamingServerMethod`2(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(IAsyncStreamReader<TRequest> requestStream, ServerCallContext context, AsyncCallback callback, object object) { }

	public override Task<TResponse> EndInvoke(IAsyncResult result) { }

	public override Task<TResponse> Invoke(IAsyncStreamReader<TRequest> requestStream, ServerCallContext context) { }

}

