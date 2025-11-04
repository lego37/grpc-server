namespace Grpc.Core.Internal;

[Extension]
internal static class ServerServiceDefinitionExtensions
{
	private class DefaultServiceBinder : ServiceBinderBase
	{
		private readonly Dictionary<String, IServerCallHandler> callHandlers; //Field offset: 0x10

		public DefaultServiceBinder() { }

		public virtual void AddMethod(Method<TRequest, TResponse> method, UnaryServerMethod<TRequest, TResponse> handler) { }

		public virtual void AddMethod(Method<TRequest, TResponse> method, ClientStreamingServerMethod<TRequest, TResponse> handler) { }

		public virtual void AddMethod(Method<TRequest, TResponse> method, ServerStreamingServerMethod<TRequest, TResponse> handler) { }

		public virtual void AddMethod(Method<TRequest, TResponse> method, DuplexStreamingServerMethod<TRequest, TResponse> handler) { }

		internal ReadOnlyDictionary<String, IServerCallHandler> GetCallHandlers() { }

	}


	[Extension]
	internal static ReadOnlyDictionary<String, IServerCallHandler> GetCallHandlers(ServerServiceDefinition serviceDefinition) { }

}

