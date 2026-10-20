namespace Grpc.Core.Interceptors;

[Extension]
public static class CallInvokerExtensions
{
	private class MetadataInterceptor : Interceptor
	{
		private readonly Func<Metadata, Metadata> interceptor; //Field offset: 0x10

		public MetadataInterceptor(Func<Metadata, Metadata> interceptor) { }

		public virtual AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall(ClientInterceptorContext<TRequest, TResponse> context, AsyncClientStreamingCallContinuation<TRequest, TResponse> continuation) { }

		public virtual AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall(ClientInterceptorContext<TRequest, TResponse> context, AsyncDuplexStreamingCallContinuation<TRequest, TResponse> continuation) { }

		public virtual AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, AsyncServerStreamingCallContinuation<TRequest, TResponse> continuation) { }

		public virtual AsyncUnaryCall<TResponse> AsyncUnaryCall(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, AsyncUnaryCallContinuation<TRequest, TResponse> continuation) { }

		public virtual TResponse BlockingUnaryCall(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, BlockingUnaryCallContinuation<TRequest, TResponse> continuation) { }

		private ClientInterceptorContext<TRequest, TResponse> GetNewContext(ClientInterceptorContext<TRequest, TResponse> context) { }

	}


	[Extension]
	public static CallInvoker Intercept(CallInvoker invoker, Interceptor interceptor) { }

	[Extension]
	public static CallInvoker Intercept(CallInvoker invoker, Interceptor[] interceptors) { }

	[Extension]
	public static CallInvoker Intercept(CallInvoker invoker, Func<Metadata, Metadata> interceptor) { }

}

