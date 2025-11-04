namespace GameManagerPb;

public static class GameManagerInternalGameService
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

		internal GameManagerInternalGameServerConsumer <.cctor>b__13_0(DeserializationContext context) { }

		internal GameManagerInternalGameClientConsumer <.cctor>b__13_1(DeserializationContext context) { }

	}

	[BindServiceMethod(typeof(GameManagerInternalGameService), "BindService")]
	internal abstract class GameManagerInternalGameServiceBase
	{

		protected GameManagerInternalGameServiceBase() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override Task GameManagerInternalGameConnection(IAsyncStreamReader<GameManagerInternalGameServerConsumer> requestStream, IServerStreamWriter<GameManagerInternalGameClientConsumer> responseStream, ServerCallContext context) { }

	}

	internal class GameManagerInternalGameServiceClient : ClientBase<GameManagerInternalGameServiceClient>
	{

		[GeneratedCode("grpc_csharp_plugin", null)]
		public GameManagerInternalGameServiceClient(ChannelBase channel) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public GameManagerInternalGameServiceClient(CallInvoker callInvoker) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected GameManagerInternalGameServiceClient() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected GameManagerInternalGameServiceClient(ClientBaseConfiguration configuration) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<GameManagerInternalGameServerConsumer, GameManagerInternalGameClientConsumer> GameManagerInternalGameConnection(Metadata headers = null, Nullable<DateTime> deadline = null, CancellationToken cancellationToken = null) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<GameManagerInternalGameServerConsumer, GameManagerInternalGameClientConsumer> GameManagerInternalGameConnection(CallOptions options) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected virtual GameManagerInternalGameServiceClient NewInstance(ClientBaseConfiguration configuration) { }

	}

	private static readonly string __ServiceName; //Field offset: 0x0
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<GameManagerInternalGameServerConsumer> __Marshaller_game_manager_pb_GameManagerInternalGameServerConsumer; //Field offset: 0x8
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<GameManagerInternalGameClientConsumer> __Marshaller_game_manager_pb_GameManagerInternalGameClientConsumer; //Field offset: 0x10
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<GameManagerInternalGameServerConsumer, GameManagerInternalGameClientConsumer> __Method_GameManagerInternalGameConnection; //Field offset: 0x18

	public static ServiceDescriptor Descriptor
	{
		 get { } //Length: 180
	}

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static T __Helper_DeserializeMessage(DeserializationContext context, MessageParser<T> parser) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static void __Helper_SerializeMessage(IMessage message, SerializationContext context) { }

	private static GameManagerInternalGameService() { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static ServerServiceDefinition BindService(GameManagerInternalGameServiceBase serviceImpl) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static void BindService(ServiceBinderBase serviceBinder, GameManagerInternalGameServiceBase serviceImpl) { }

	public static ServiceDescriptor get_Descriptor() { }

}

