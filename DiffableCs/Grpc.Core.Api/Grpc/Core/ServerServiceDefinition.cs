namespace Grpc.Core;

public class ServerServiceDefinition
{
	internal class Builder
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public Method<TRequest, TResponse> method; //Field offset: 0x0
			public UnaryServerMethod<TRequest, TResponse> handler; //Field offset: 0x0

			public <>c__DisplayClass3_0`2() { }

			internal void <AddMethod>b__0(ServiceBinderBase serviceBinder) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public Method<TRequest, TResponse> method; //Field offset: 0x0
			public ClientStreamingServerMethod<TRequest, TResponse> handler; //Field offset: 0x0

			public <>c__DisplayClass4_0`2() { }

			internal void <AddMethod>b__0(ServiceBinderBase serviceBinder) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public Method<TRequest, TResponse> method; //Field offset: 0x0
			public ServerStreamingServerMethod<TRequest, TResponse> handler; //Field offset: 0x0

			public <>c__DisplayClass5_0`2() { }

			internal void <AddMethod>b__0(ServiceBinderBase serviceBinder) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public Method<TRequest, TResponse> method; //Field offset: 0x0
			public DuplexStreamingServerMethod<TRequest, TResponse> handler; //Field offset: 0x0

			public <>c__DisplayClass6_0`2() { }

			internal void <AddMethod>b__0(ServiceBinderBase serviceBinder) { }

		}

		private readonly Dictionary<String, Object> duplicateDetector; //Field offset: 0x10
		private readonly List<Action`1<ServiceBinderBase>> addMethodActions; //Field offset: 0x18

		public Builder() { }

		public Builder AddMethod(Method<TRequest, TResponse> method, UnaryServerMethod<TRequest, TResponse> handler) { }

		public Builder AddMethod(Method<TRequest, TResponse> method, ClientStreamingServerMethod<TRequest, TResponse> handler) { }

		public Builder AddMethod(Method<TRequest, TResponse> method, ServerStreamingServerMethod<TRequest, TResponse> handler) { }

		public Builder AddMethod(Method<TRequest, TResponse> method, DuplexStreamingServerMethod<TRequest, TResponse> handler) { }

		public ServerServiceDefinition Build() { }

	}

	private readonly IReadOnlyList<Action`1<ServiceBinderBase>> addMethodActions; //Field offset: 0x10

	internal ServerServiceDefinition(List<Action`1<ServiceBinderBase>> addMethodActions) { }

	internal void BindService(ServiceBinderBase serviceBinder) { }

	public static Builder CreateBuilder() { }

}

