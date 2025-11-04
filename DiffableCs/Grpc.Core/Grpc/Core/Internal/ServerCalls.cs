namespace Grpc.Core.Internal;

internal static class ServerCalls
{

	public static IServerCallHandler ClientStreamingCall(Method<TRequest, TResponse> method, ClientStreamingServerMethod<TRequest, TResponse> handler) { }

	public static IServerCallHandler DuplexStreamingCall(Method<TRequest, TResponse> method, DuplexStreamingServerMethod<TRequest, TResponse> handler) { }

	public static IServerCallHandler ServerStreamingCall(Method<TRequest, TResponse> method, ServerStreamingServerMethod<TRequest, TResponse> handler) { }

	public static IServerCallHandler UnaryCall(Method<TRequest, TResponse> method, UnaryServerMethod<TRequest, TResponse> handler) { }

}

