namespace Grpc.Core;

public sealed class UnaryServerMethod : MulticastDelegate
{

	public UnaryServerMethod`2(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(TRequest request, ServerCallContext context, AsyncCallback callback, object object) { }

	public override Task<TResponse> EndInvoke(IAsyncResult result) { }

	public override Task<TResponse> Invoke(TRequest request, ServerCallContext context) { }

}

