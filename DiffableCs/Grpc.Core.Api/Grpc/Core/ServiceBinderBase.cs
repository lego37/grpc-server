namespace Grpc.Core;

public class ServiceBinderBase
{

	public ServiceBinderBase() { }

	public override void AddMethod(Method<TRequest, TResponse> method, UnaryServerMethod<TRequest, TResponse> handler) { }

	public override void AddMethod(Method<TRequest, TResponse> method, ClientStreamingServerMethod<TRequest, TResponse> handler) { }

	public override void AddMethod(Method<TRequest, TResponse> method, ServerStreamingServerMethod<TRequest, TResponse> handler) { }

	public override void AddMethod(Method<TRequest, TResponse> method, DuplexStreamingServerMethod<TRequest, TResponse> handler) { }

}

