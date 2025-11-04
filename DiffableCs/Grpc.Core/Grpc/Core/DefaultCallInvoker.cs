namespace Grpc.Core;

public class DefaultCallInvoker : CallInvoker
{
	private readonly Channel channel; //Field offset: 0x10

	public DefaultCallInvoker(Channel channel) { }

	public virtual AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall(Method<TRequest, TResponse> method, string host, CallOptions options) { }

	public virtual AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall(Method<TRequest, TResponse> method, string host, CallOptions options) { }

	public virtual AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	public virtual AsyncUnaryCall<TResponse> AsyncUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	public virtual TResponse BlockingUnaryCall(Method<TRequest, TResponse> method, string host, CallOptions options, TRequest request) { }

	protected override CallInvocationDetails<TRequest, TResponse> CreateCall(Method<TRequest, TResponse> method, string host, CallOptions options) { }

}

