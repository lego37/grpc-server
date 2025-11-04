namespace FrontPb;

public static class FrontService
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

		internal FrontServerConsumer <.cctor>b__13_0(DeserializationContext context) { }

		internal FrontClientConsumer <.cctor>b__13_1(DeserializationContext context) { }

	}

	[BindServiceMethod(typeof(FrontService), "BindService")]
	internal abstract class FrontServiceBase
	{

		protected FrontServiceBase() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override Task FrontConnection(IAsyncStreamReader<FrontServerConsumer> requestStream, IServerStreamWriter<FrontClientConsumer> responseStream, ServerCallContext context) { }

	}

	internal class FrontServiceClient : ClientBase<FrontServiceClient>
	{

		[GeneratedCode("grpc_csharp_plugin", null)]
		public FrontServiceClient(ChannelBase channel) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public FrontServiceClient(CallInvoker callInvoker) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected FrontServiceClient() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected FrontServiceClient(ClientBaseConfiguration configuration) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<FrontServerConsumer, FrontClientConsumer> FrontConnection(Metadata headers = null, Nullable<DateTime> deadline = null, CancellationToken cancellationToken = null) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<FrontServerConsumer, FrontClientConsumer> FrontConnection(CallOptions options) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected virtual FrontServiceClient NewInstance(ClientBaseConfiguration configuration) { }

	}

	private static readonly string __ServiceName; //Field offset: 0x0
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<FrontServerConsumer> __Marshaller_front_pb_FrontServerConsumer; //Field offset: 0x8
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<FrontClientConsumer> __Marshaller_front_pb_FrontClientConsumer; //Field offset: 0x10
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<FrontServerConsumer, FrontClientConsumer> __Method_FrontConnection; //Field offset: 0x18

	public static ServiceDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static T __Helper_DeserializeMessage(DeserializationContext context, MessageParser<T> parser) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static void __Helper_SerializeMessage(IMessage message, SerializationContext context) { }

	private static FrontService() { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static ServerServiceDefinition BindService(FrontServiceBase serviceImpl) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static void BindService(ServiceBinderBase serviceBinder, FrontServiceBase serviceImpl) { }

	public static ServiceDescriptor get_Descriptor() { }

}

