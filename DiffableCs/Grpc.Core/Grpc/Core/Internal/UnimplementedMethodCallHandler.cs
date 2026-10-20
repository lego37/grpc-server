namespace Grpc.Core.Internal;

internal class UnimplementedMethodCallHandler : IServerCallHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Byte[], Byte[]> <>9__2_0; //Field offset: 0x8
		public static Func<Byte[], Byte[]> <>9__2_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal Byte[] <.ctor>b__2_0(Byte[] payload) { }

		internal Byte[] <.ctor>b__2_1(Byte[] payload) { }

	}

	public static readonly UnimplementedMethodCallHandler Instance; //Field offset: 0x0
	private DuplexStreamingServerCallHandler<Byte[], Byte[]> callHandlerImpl; //Field offset: 0x10

	private static UnimplementedMethodCallHandler() { }

	public UnimplementedMethodCallHandler() { }

	public override Task HandleCall(ServerRpcNew newRpc, CompletionQueueSafeHandle cq) { }

	private Task UnimplementedMethod(IAsyncStreamReader<Byte[]> requestStream, IServerStreamWriter<Byte[]> responseStream, ServerCallContext ctx) { }

}

