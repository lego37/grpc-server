namespace DataPb;

public static class DataService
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

		internal DataServerConsumer <.cctor>b__13_0(DeserializationContext context) { }

		internal DataClientConsumer <.cctor>b__13_1(DeserializationContext context) { }

	}

	[BindServiceMethod(typeof(DataService), "BindService")]
	internal abstract class DataServiceBase
	{

		protected DataServiceBase() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override Task DataConnection(IAsyncStreamReader<DataServerConsumer> requestStream, IServerStreamWriter<DataClientConsumer> responseStream, ServerCallContext context) { }

	}

	internal class DataServiceClient : ClientBase<DataServiceClient>
	{

		[GeneratedCode("grpc_csharp_plugin", null)]
		public DataServiceClient(ChannelBase channel) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public DataServiceClient(CallInvoker callInvoker) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected DataServiceClient() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected DataServiceClient(ClientBaseConfiguration configuration) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<DataServerConsumer, DataClientConsumer> DataConnection(Metadata headers = null, Nullable<DateTime> deadline = null, CancellationToken cancellationToken = null) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<DataServerConsumer, DataClientConsumer> DataConnection(CallOptions options) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected virtual DataServiceClient NewInstance(ClientBaseConfiguration configuration) { }

	}

	private static readonly string __ServiceName; //Field offset: 0x0
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<DataServerConsumer> __Marshaller_data_pb_DataServerConsumer; //Field offset: 0x8
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<DataClientConsumer> __Marshaller_data_pb_DataClientConsumer; //Field offset: 0x10
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<DataServerConsumer, DataClientConsumer> __Method_DataConnection; //Field offset: 0x18

	public static ServiceDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static T __Helper_DeserializeMessage(DeserializationContext context, MessageParser<T> parser) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static void __Helper_SerializeMessage(IMessage message, SerializationContext context) { }

	private static DataService() { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static ServerServiceDefinition BindService(DataServiceBase serviceImpl) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static void BindService(ServiceBinderBase serviceBinder, DataServiceBase serviceImpl) { }

	public static ServiceDescriptor get_Descriptor() { }

}

