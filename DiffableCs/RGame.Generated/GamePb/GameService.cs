namespace GamePb;

public static class GameService
{
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static class __Helper_MessageCache
	{
		public static readonly bool IsBufferMessage; //Field offset: 0x0

		private static __Helper_MessageCache`1() { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal GameServerConsumer <.cctor>b__13_0(DeserializationContext context) { }

		internal GameClientConsumer <.cctor>b__13_1(DeserializationContext context) { }

	}

	[BindServiceMethod(typeof(GameService), "BindService")]
	internal abstract class GameServiceBase
	{

		protected GameServiceBase() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override Task GameConnection(IAsyncStreamReader<GameServerConsumer> requestStream, IServerStreamWriter<GameClientConsumer> responseStream, ServerCallContext context) { }

	}

	internal class GameServiceClient : ClientBase<GameServiceClient>
	{

		[GeneratedCode("grpc_csharp_plugin", null)]
		public GameServiceClient(ChannelBase channel) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public GameServiceClient(CallInvoker callInvoker) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected GameServiceClient() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected GameServiceClient(ClientBaseConfiguration configuration) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<GameServerConsumer, GameClientConsumer> GameConnection(Metadata headers = null, Nullable<DateTime> deadline = null, CancellationToken cancellationToken = null) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<GameServerConsumer, GameClientConsumer> GameConnection(CallOptions options) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected virtual GameServiceClient NewInstance(ClientBaseConfiguration configuration) { }

	}

	private static readonly string __ServiceName; //Field offset: 0x0
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<GameServerConsumer> __Marshaller_game_pb_GameServerConsumer; //Field offset: 0x8
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<GameClientConsumer> __Marshaller_game_pb_GameClientConsumer; //Field offset: 0x10
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<GameServerConsumer, GameClientConsumer> __Method_GameConnection; //Field offset: 0x18

	public static ServiceDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static T __Helper_DeserializeMessage(DeserializationContext context, MessageParser<T> parser) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static void __Helper_SerializeMessage(IMessage message, SerializationContext context) { }

	private static GameService() { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static ServerServiceDefinition BindService(GameServiceBase serviceImpl) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static void BindService(ServiceBinderBase serviceBinder, GameServiceBase serviceImpl) { }

	public static ServiceDescriptor get_Descriptor() { }

}

