namespace AccountPb;

public static class AccountService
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

		internal AccountServerConsumer <.cctor>b__13_0(DeserializationContext context) { }

		internal AccountClientConsumer <.cctor>b__13_1(DeserializationContext context) { }

	}

	[BindServiceMethod(typeof(AccountService), "BindService")]
	internal abstract class AccountServiceBase
	{

		protected AccountServiceBase() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override Task AccountConnection(IAsyncStreamReader<AccountServerConsumer> requestStream, IServerStreamWriter<AccountClientConsumer> responseStream, ServerCallContext context) { }

	}

	internal class AccountServiceClient : ClientBase<AccountServiceClient>
	{

		[GeneratedCode("grpc_csharp_plugin", null)]
		public AccountServiceClient(ChannelBase channel) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public AccountServiceClient(CallInvoker callInvoker) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected AccountServiceClient() { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected AccountServiceClient(ClientBaseConfiguration configuration) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<AccountServerConsumer, AccountClientConsumer> AccountConnection(Metadata headers = null, Nullable<DateTime> deadline = null, CancellationToken cancellationToken = null) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		public override AsyncDuplexStreamingCall<AccountServerConsumer, AccountClientConsumer> AccountConnection(CallOptions options) { }

		[GeneratedCode("grpc_csharp_plugin", null)]
		protected virtual AccountServiceClient NewInstance(ClientBaseConfiguration configuration) { }

	}

	private static readonly string __ServiceName; //Field offset: 0x0
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AccountServerConsumer> __Marshaller_account_pb_AccountServerConsumer; //Field offset: 0x8
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Marshaller<AccountClientConsumer> __Marshaller_account_pb_AccountClientConsumer; //Field offset: 0x10
	[GeneratedCode("grpc_csharp_plugin", null)]
	private static readonly Method<AccountServerConsumer, AccountClientConsumer> __Method_AccountConnection; //Field offset: 0x18

	public static ServiceDescriptor Descriptor
	{
		 get { } //Length: 177
	}

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static T __Helper_DeserializeMessage(DeserializationContext context, MessageParser<T> parser) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	private static void __Helper_SerializeMessage(IMessage message, SerializationContext context) { }

	private static AccountService() { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static ServerServiceDefinition BindService(AccountServiceBase serviceImpl) { }

	[GeneratedCode("grpc_csharp_plugin", null)]
	public static void BindService(ServiceBinderBase serviceBinder, AccountServiceBase serviceImpl) { }

	public static ServiceDescriptor get_Descriptor() { }

}

