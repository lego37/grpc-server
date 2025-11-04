namespace Grpc.Core.Interceptors;

[Extension]
public static class ServerServiceDefinitionExtensions
{
	private class InterceptingServiceBinder : ServiceBinderBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public InterceptingServiceBinder <>4__this; //Field offset: 0x0
			public UnaryServerMethod<TRequest, TResponse> handler; //Field offset: 0x0

			public <>c__DisplayClass4_0`2() { }

			internal Task<TResponse> <AddMethod>b__0(TRequest request, ServerCallContext context) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public InterceptingServiceBinder <>4__this; //Field offset: 0x0
			public ClientStreamingServerMethod<TRequest, TResponse> handler; //Field offset: 0x0

			public <>c__DisplayClass5_0`2() { }

			internal Task<TResponse> <AddMethod>b__0(IAsyncStreamReader<TRequest> requestStream, ServerCallContext context) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public InterceptingServiceBinder <>4__this; //Field offset: 0x0
			public ServerStreamingServerMethod<TRequest, TResponse> handler; //Field offset: 0x0

			public <>c__DisplayClass6_0`2() { }

			internal Task <AddMethod>b__0(TRequest request, IServerStreamWriter<TResponse> responseStream, ServerCallContext context) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public InterceptingServiceBinder <>4__this; //Field offset: 0x0
			public DuplexStreamingServerMethod<TRequest, TResponse> handler; //Field offset: 0x0

			public <>c__DisplayClass7_0`2() { }

			internal Task <AddMethod>b__0(IAsyncStreamReader<TRequest> requestStream, IServerStreamWriter<TResponse> responseStream, ServerCallContext context) { }

		}

		private readonly Builder builder; //Field offset: 0x10
		private readonly Interceptor interceptor; //Field offset: 0x18

		public InterceptingServiceBinder(Interceptor interceptor) { }

		public virtual void AddMethod(Method<TRequest, TResponse> method, UnaryServerMethod<TRequest, TResponse> handler) { }

		public virtual void AddMethod(Method<TRequest, TResponse> method, ClientStreamingServerMethod<TRequest, TResponse> handler) { }

		public virtual void AddMethod(Method<TRequest, TResponse> method, ServerStreamingServerMethod<TRequest, TResponse> handler) { }

		public virtual void AddMethod(Method<TRequest, TResponse> method, DuplexStreamingServerMethod<TRequest, TResponse> handler) { }

		internal ServerServiceDefinition GetInterceptedServerServiceDefinition() { }

	}


	[Extension]
	public static ServerServiceDefinition Intercept(ServerServiceDefinition serverServiceDefinition, Interceptor interceptor) { }

	[Extension]
	public static ServerServiceDefinition Intercept(ServerServiceDefinition serverServiceDefinition, Interceptor[] interceptors) { }

}

