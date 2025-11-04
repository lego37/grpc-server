namespace RewardPb;

public static class RewardService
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

		internal RewardServerConsumer <.cctor>b__13_0(DeserializationContext context) { }

		internal RewardClientConsumer <.cctor>b__13_1(DeserializationContext context) { }

	}

	[BindServiceMethod(typeof(RewardService), "BindService")]
	internal abstract class RewardServiceBase
	{

		protected RewardServiceBase() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override Task RewardConnection(IAsyncStreamReader<RewardServerConsumer> requestStream, IServerStreamWriter<RewardClientConsumer> responseStream, ServerCallContext context) { }

	}

	internal class RewardServiceClient : ClientBase<RewardServiceClient>
	{

		[GeneratedCode("grpc_csharp_plugin", null)]
		public RewardServiceClient(ChannelBase channel) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public RewardServiceClient(CallInvoker callInvoker) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected RewardServiceClient() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected RewardServiceClient(ClientBaseConfiguration configuration) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected virtual RewardServiceClient NewInstance(ClientBaseConfiguration configuration) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<RewardServerConsumer, RewardClientConsumer> RewardConnection(Metadata headers = null, Nullable<DateTime> deadline = null, CancellationToken cancellationToken = null) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<RewardServerConsumer, RewardClientConsumer> RewardConnection(CallOptions options) { }

	}

	private static readonly string __ServiceName; //Field offset: 0x0
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<RewardServerConsumer> __Marshaller_reward_pb_RewardServerConsumer; //Field offset: 0x8
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<RewardClientConsumer> __Marshaller_reward_pb_RewardClientConsumer; //Field offset: 0x10
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<RewardServerConsumer, RewardClientConsumer> __Method_RewardConnection; //Field offset: 0x18

	public static ServiceDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static T __Helper_DeserializeMessage(DeserializationContext context, MessageParser<T> parser) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static void __Helper_SerializeMessage(IMessage message, SerializationContext context) { }

	private static RewardService() { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static ServerServiceDefinition BindService(RewardServiceBase serviceImpl) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static void BindService(ServiceBinderBase serviceBinder, RewardServiceBase serviceImpl) { }

	public static ServiceDescriptor get_Descriptor() { }

}

