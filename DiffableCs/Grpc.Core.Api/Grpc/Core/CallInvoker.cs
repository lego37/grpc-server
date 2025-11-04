namespace Grpc.Core;

public abstract class CallInvoker
{

	protected CallInvoker() { }

	public abstract AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall(Method<TRequest, TResponse> method, string host, CallOptions options) { }

	public abstract AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall(Method<TRequest, TResponse> method, string host, CallOptions options) { }

	public abstract AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	public abstract AsyncUnaryCall<TResponse> AsyncUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	public abstract TResponse BlockingUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

}

