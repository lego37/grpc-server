namespace Grpc.Core.Internal;

internal class UnimplementedCallInvoker : CallInvoker
{

	public UnimplementedCallInvoker() { }

	public virtual AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall(Method<TRequest, TResponse> method, string host, CallOptions options) { }

	public virtual AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall(Method<TRequest, TResponse> method, string host, CallOptions options) { }

	public virtual AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	public virtual AsyncUnaryCall<TResponse> AsyncUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	public virtual TResponse BlockingUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

}

