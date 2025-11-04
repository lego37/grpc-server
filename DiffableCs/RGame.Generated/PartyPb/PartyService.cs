namespace PartyPb;

public static class PartyService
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

		internal PartyServerConsumer <.cctor>b__13_0(DeserializationContext context) { }

		internal PartyClientConsumer <.cctor>b__13_1(DeserializationContext context) { }

	}

	[BindServiceMethod(typeof(PartyService), "BindService")]
	internal abstract class PartyServiceBase
	{

		protected PartyServiceBase() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override Task PartyConnection(IAsyncStreamReader<PartyServerConsumer> requestStream, IServerStreamWriter<PartyClientConsumer> responseStream, ServerCallContext context) { }

	}

	internal class PartyServiceClient : ClientBase<PartyServiceClient>
	{

		[GeneratedCode("grpc_csharp_plugin", null)]
		public PartyServiceClient(ChannelBase channel) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public PartyServiceClient(CallInvoker callInvoker) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected PartyServiceClient() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected PartyServiceClient(ClientBaseConfiguration configuration) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected virtual PartyServiceClient NewInstance(ClientBaseConfiguration configuration) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<PartyServerConsumer, PartyClientConsumer> PartyConnection(Metadata headers = null, Nullable<DateTime> deadline = null, CancellationToken cancellationToken = null) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<PartyServerConsumer, PartyClientConsumer> PartyConnection(CallOptions options) { }

	}

	private static readonly string __ServiceName; //Field offset: 0x0
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<PartyServerConsumer> __Marshaller_party_pb_PartyServerConsumer; //Field offset: 0x8
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<PartyClientConsumer> __Marshaller_party_pb_PartyClientConsumer; //Field offset: 0x10
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<PartyServerConsumer, PartyClientConsumer> __Method_PartyConnection; //Field offset: 0x18

	public static ServiceDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static T __Helper_DeserializeMessage(DeserializationContext context, MessageParser<T> parser) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static void __Helper_SerializeMessage(IMessage message, SerializationContext context) { }

	private static PartyService() { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static ServerServiceDefinition BindService(PartyServiceBase serviceImpl) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static void BindService(ServiceBinderBase serviceBinder, PartyServiceBase serviceImpl) { }

	public static ServiceDescriptor get_Descriptor() { }

}

