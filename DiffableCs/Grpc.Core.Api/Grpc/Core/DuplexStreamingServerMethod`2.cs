namespace Grpc.Core;

public sealed class DuplexStreamingServerMethod : MulticastDelegate
{

	public DuplexStreamingServerMethod`2(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(IAsyncStreamReader<TRequest> requestStream, IServerStreamWriter<TResponse> responseStream, ServerCallContext context, AsyncCallback callback, object object) { }

	public override Task EndInvoke(IAsyncResult result) { }

	public override Task Invoke(IAsyncStreamReader<TRequest> requestStream, IServerStreamWriter<TResponse> responseStream, ServerCallContext context) { }

}

