namespace DiscoveryPb;

public static class DiscoveryService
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

		internal DiscoveryServerConsumer <.cctor>b__13_0(DeserializationContext context) { }

		internal DiscoveryClientConsumer <.cctor>b__13_1(DeserializationContext context) { }

	}

	[BindServiceMethod(typeof(DiscoveryService), "BindService")]
	internal abstract class DiscoveryServiceBase
	{

		protected DiscoveryServiceBase() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override Task DiscoveryConnection(IAsyncStreamReader<DiscoveryServerConsumer> requestStream, IServerStreamWriter<DiscoveryClientConsumer> responseStream, ServerCallContext context) { }

	}

	internal class DiscoveryServiceClient : ClientBase<DiscoveryServiceClient>
	{

		[GeneratedCode("grpc_csharp_plugin", null)]
		public DiscoveryServiceClient(ChannelBase channel) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public DiscoveryServiceClient(CallInvoker callInvoker) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected DiscoveryServiceClient() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected DiscoveryServiceClient(ClientBaseConfiguration configuration) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<DiscoveryServerConsumer, DiscoveryClientConsumer> DiscoveryConnection(Metadata headers = null, Nullable<DateTime> deadline = null, CancellationToken cancellationToken = null) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<DiscoveryServerConsumer, DiscoveryClientConsumer> DiscoveryConnection(CallOptions options) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected virtual DiscoveryServiceClient NewInstance(ClientBaseConfiguration configuration) { }

	}

	private static readonly string __ServiceName; //Field offset: 0x0
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<DiscoveryServerConsumer> __Marshaller_discovery_pb_DiscoveryServerConsumer; //Field offset: 0x8
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<DiscoveryClientConsumer> __Marshaller_discovery_pb_DiscoveryClientConsumer; //Field offset: 0x10
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<DiscoveryServerConsumer, DiscoveryClientConsumer> __Method_DiscoveryConnection; //Field offset: 0x18

	public static ServiceDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static T __Helper_DeserializeMessage(DeserializationContext context, MessageParser<T> parser) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static void __Helper_SerializeMessage(IMessage message, SerializationContext context) { }

	private static DiscoveryService() { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static ServerServiceDefinition BindService(DiscoveryServiceBase serviceImpl) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static void BindService(ServiceBinderBase serviceBinder, DiscoveryServiceBase serviceImpl) { }

	public static ServiceDescriptor get_Descriptor() { }

}

