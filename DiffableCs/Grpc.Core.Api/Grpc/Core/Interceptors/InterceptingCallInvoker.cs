namespace Grpc.Core.Interceptors;

internal class InterceptingCallInvoker : CallInvoker
{
	private readonly CallInvoker invoker; //Field offset: 0x10
	private readonly Interceptor interceptor; //Field offset: 0x18

	public InterceptingCallInvoker(CallInvoker invoker, Interceptor interceptor) { }

	[CompilerGenerated]
	private AsyncClientStreamingCall<TRequest, TResponse> <AsyncClientStreamingCall>b__6_0(ClientInterceptorContext<TRequest, TResponse> ctx) { }

	[CompilerGenerated]
	private AsyncDuplexStreamingCall<TRequest, TResponse> <AsyncDuplexStreamingCall>b__7_0(ClientInterceptorContext<TRequest, TResponse> ctx) { }

	[CompilerGenerated]
	private AsyncServerStreamingCall<TResponse> <AsyncServerStreamingCall>b__5_0(TRequest req, ClientInterceptorContext<TRequest, TResponse> ctx) { }

	[CompilerGenerated]
	private AsyncUnaryCall<TResponse> <AsyncUnaryCall>b__4_0(TRequest req, ClientInterceptorContext<TRequest, TResponse> ctx) { }

	[CompilerGenerated]
	private TResponse <BlockingUnaryCall>b__3_0(TRequest req, ClientInterceptorContext<TRequest, TResponse> ctx) { }

	public virtual AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall(Method<TRequest, TResponse> method, string host, CallOptions options) { }

	public virtual AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall(Method<TRequest, TResponse> method, string host, CallOptions options) { }

	public virtual AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	public virtual AsyncUnaryCall<TResponse> AsyncUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	public virtual TResponse BlockingUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

}

