namespace Grpc.Core.Interceptors;

public abstract class Interceptor
{
	internal sealed class AsyncClientStreamingCallContinuation : MulticastDelegate
	{

		public AsyncClientStreamingCallContinuation`2(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ClientInterceptorContext<TRequest, TResponse> context, AsyncCallback callback, object object) { }

		public override AsyncClientStreamingCall<TRequest, TResponse> EndInvoke(IAsyncResult result) { }

		public override AsyncClientStreamingCall<TRequest, TResponse> Invoke(ClientInterceptorContext<TRequest, TResponse> context) { }

	}

	internal sealed class AsyncDuplexStreamingCallContinuation : MulticastDelegate
	{

		public AsyncDuplexStreamingCallContinuation`2(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(ClientInterceptorContext<TRequest, TResponse> context, AsyncCallback callback, object object) { }

		public override AsyncDuplexStreamingCall<TRequest, TResponse> EndInvoke(IAsyncResult result) { }

		public override AsyncDuplexStreamingCall<TRequest, TResponse> Invoke(ClientInterceptorContext<TRequest, TResponse> context) { }

	}

	internal sealed class AsyncServerStreamingCallContinuation : MulticastDelegate
	{

		public AsyncServerStreamingCallContinuation`2(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, AsyncCallback callback, object object) { }

		public override AsyncServerStreamingCall<TResponse> EndInvoke(IAsyncResult result) { }

		public override AsyncServerStreamingCall<TResponse> Invoke(TRequest request, ClientInterceptorContext<TRequest, TResponse> context) { }

	}

	internal sealed class AsyncUnaryCallContinuation : MulticastDelegate
	{

		public AsyncUnaryCallContinuation`2(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, AsyncCallback callback, object object) { }

		public override AsyncUnaryCall<TResponse> EndInvoke(IAsyncResult result) { }

		public override AsyncUnaryCall<TResponse> Invoke(TRequest request, ClientInterceptorContext<TRequest, TResponse> context) { }

	}

	internal sealed class BlockingUnaryCallContinuation : MulticastDelegate
	{

		public BlockingUnaryCallContinuation`2(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, AsyncCallback callback, object object) { }

		public override TResponse EndInvoke(IAsyncResult result) { }

		public override TResponse Invoke(TRequest request, ClientInterceptorContext<TRequest, TResponse> context) { }

	}


	protected Interceptor() { }

	public override AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall(ClientInterceptorContext<TRequest, TResponse> context, AsyncClientStreamingCallContinuation<TRequest, TResponse> continuation) { }

	public override AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall(ClientInterceptorContext<TRequest, TResponse> context, AsyncDuplexStreamingCallContinuation<TRequest, TResponse> continuation) { }

	public override AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, AsyncServerStreamingCallContinuation<TRequest, TResponse> continuation) { }

	public override AsyncUnaryCall<TResponse> AsyncUnaryCall(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, AsyncUnaryCallContinuation<TRequest, TResponse> continuation) { }

	public override TResponse BlockingUnaryCall(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, BlockingUnaryCallContinuation<TRequest, TResponse> continuation) { }

	public override Task<TResponse> ClientStreamingServerHandler(IAsyncStreamReader<TRequest> requestStream, ServerCallContext context, ClientStreamingServerMethod<TRequest, TResponse> continuation) { }

	public override Task DuplexStreamingServerHandler(IAsyncStreamReader<TRequest> requestStream, IServerStreamWriter<TResponse> responseStream, ServerCallContext context, DuplexStreamingServerMethod<TRequest, TResponse> continuation) { }

	public override Task ServerStreamingServerHandler(TRequest request, IServerStreamWriter<TResponse> responseStream, ServerCallContext context, ServerStreamingServerMethod<TRequest, TResponse> continuation) { }

	public override Task<TResponse> UnaryServerHandler(TRequest request, ServerCallContext context, UnaryServerMethod<TRequest, TResponse> continuation) { }

}

