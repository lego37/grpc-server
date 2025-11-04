namespace GameManagerPb;

public static class GameManagerService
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

		internal GameManagerServerConsumer <.cctor>b__13_0(DeserializationContext context) { }

		internal GameManagerClientConsumer <.cctor>b__13_1(DeserializationContext context) { }

	}

	[BindServiceMethod(typeof(GameManagerService), "BindService")]
	internal abstract class GameManagerServiceBase
	{

		protected GameManagerServiceBase() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override Task GameManagerConnection(IAsyncStreamReader<GameManagerServerConsumer> requestStream, IServerStreamWriter<GameManagerClientConsumer> responseStream, ServerCallContext context) { }

	}

	internal class GameManagerServiceClient : ClientBase<GameManagerServiceClient>
	{

		[GeneratedCode("grpc_csharp_plugin", null)]
		public GameManagerServiceClient(ChannelBase channel) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public GameManagerServiceClient(CallInvoker callInvoker) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected GameManagerServiceClient() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected GameManagerServiceClient(ClientBaseConfiguration configuration) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<GameManagerServerConsumer, GameManagerClientConsumer> GameManagerConnection(Metadata headers = null, Nullable<DateTime> deadline = null, CancellationToken cancellationToken = null) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<GameManagerServerConsumer, GameManagerClientConsumer> GameManagerConnection(CallOptions options) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected virtual GameManagerServiceClient NewInstance(ClientBaseConfiguration configuration) { }

	}

	private static readonly string __ServiceName; //Field offset: 0x0
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<GameManagerServerConsumer> __Marshaller_game_manager_pb_GameManagerServerConsumer; //Field offset: 0x8
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<GameManagerClientConsumer> __Marshaller_game_manager_pb_GameManagerClientConsumer; //Field offset: 0x10
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<GameManagerServerConsumer, GameManagerClientConsumer> __Method_GameManagerConnection; //Field offset: 0x18

	public static ServiceDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static T __Helper_DeserializeMessage(DeserializationContext context, MessageParser<T> parser) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static void __Helper_SerializeMessage(IMessage message, SerializationContext context) { }

	private static GameManagerService() { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static ServerServiceDefinition BindService(GameManagerServiceBase serviceImpl) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static void BindService(ServiceBinderBase serviceBinder, GameManagerServiceBase serviceImpl) { }

	public static ServiceDescriptor get_Descriptor() { }

}

