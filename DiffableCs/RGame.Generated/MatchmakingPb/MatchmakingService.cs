namespace MatchmakingPb;

public static class MatchmakingService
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

		internal MatchmakingServerConsumer <.cctor>b__13_0(DeserializationContext context) { }

		internal MatchmakingClientConsumer <.cctor>b__13_1(DeserializationContext context) { }

	}

	[BindServiceMethod(typeof(MatchmakingService), "BindService")]
	internal abstract class MatchmakingServiceBase
	{

		protected MatchmakingServiceBase() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override Task MatchmakingConnection(IAsyncStreamReader<MatchmakingServerConsumer> requestStream, IServerStreamWriter<MatchmakingClientConsumer> responseStream, ServerCallContext context) { }

	}

	internal class MatchmakingServiceClient : ClientBase<MatchmakingServiceClient>
	{

		[GeneratedCode("grpc_csharp_plugin", null)]
		public MatchmakingServiceClient(ChannelBase channel) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public MatchmakingServiceClient(CallInvoker callInvoker) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected MatchmakingServiceClient() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected MatchmakingServiceClient(ClientBaseConfiguration configuration) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<MatchmakingServerConsumer, MatchmakingClientConsumer> MatchmakingConnection(Metadata headers = null, Nullable<DateTime> deadline = null, CancellationToken cancellationToken = null) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<MatchmakingServerConsumer, MatchmakingClientConsumer> MatchmakingConnection(CallOptions options) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected virtual MatchmakingServiceClient NewInstance(ClientBaseConfiguration configuration) { }

	}

	private static readonly string __ServiceName; //Field offset: 0x0
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<MatchmakingServerConsumer> __Marshaller_matchmaking_pb_MatchmakingServerConsumer; //Field offset: 0x8
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<MatchmakingClientConsumer> __Marshaller_matchmaking_pb_MatchmakingClientConsumer; //Field offset: 0x10
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<MatchmakingServerConsumer, MatchmakingClientConsumer> __Method_MatchmakingConnection; //Field offset: 0x18

	public static ServiceDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static T __Helper_DeserializeMessage(DeserializationContext context, MessageParser<T> parser) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static void __Helper_SerializeMessage(IMessage message, SerializationContext context) { }

	private static MatchmakingService() { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static ServerServiceDefinition BindService(MatchmakingServiceBase serviceImpl) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static void BindService(ServiceBinderBase serviceBinder, MatchmakingServiceBase serviceImpl) { }

	public static ServiceDescriptor get_Descriptor() { }

}

