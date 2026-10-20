namespace ExternalPb;

public static class ExternalService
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

		internal ExternalServerConsumer <.cctor>b__13_0(DeserializationContext context) { }

		internal ExternalClientConsumer <.cctor>b__13_1(DeserializationContext context) { }

	}

	[BindServiceMethod(typeof(ExternalService), "BindService")]
	internal abstract class ExternalServiceBase
	{

		protected ExternalServiceBase() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override Task ExternalConnection(IAsyncStreamReader<ExternalServerConsumer> requestStream, IServerStreamWriter<ExternalClientConsumer> responseStream, ServerCallContext context) { }

	}

	internal class ExternalServiceClient : ClientBase<ExternalServiceClient>
	{

		[GeneratedCode("grpc_csharp_plugin", null)]
		public ExternalServiceClient(ChannelBase channel) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public ExternalServiceClient(CallInvoker callInvoker) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected ExternalServiceClient() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected ExternalServiceClient(ClientBaseConfiguration configuration) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<ExternalServerConsumer, ExternalClientConsumer> ExternalConnection(Metadata headers = null, Nullable<DateTime> deadline = null, CancellationToken cancellationToken = null) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<ExternalServerConsumer, ExternalClientConsumer> ExternalConnection(CallOptions options) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected virtual ExternalServiceClient NewInstance(ClientBaseConfiguration configuration) { }

	}

	private static readonly string __ServiceName; //Field offset: 0x0
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ExternalServerConsumer> __Marshaller_external_pb_ExternalServerConsumer; //Field offset: 0x8
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<ExternalClientConsumer> __Marshaller_external_pb_ExternalClientConsumer; //Field offset: 0x10
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<ExternalServerConsumer, ExternalClientConsumer> __Method_ExternalConnection; //Field offset: 0x18

	public static ServiceDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static T __Helper_DeserializeMessage(DeserializationContext context, MessageParser<T> parser) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static void __Helper_SerializeMessage(IMessage message, SerializationContext context) { }

	private static ExternalService() { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static ServerServiceDefinition BindService(ExternalServiceBase serviceImpl) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static void BindService(ServiceBinderBase serviceBinder, ExternalServiceBase serviceImpl) { }

	public static ServiceDescriptor get_Descriptor() { }

}

