namespace Uncapped;

public abstract class ServiceIntegration
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		private struct <<ProcessResponseStreamAsync>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
			public <>c__DisplayClass52_0<ClientConsumer, ServerConsumer, ServiceClient> <>4__this; //Field offset: 0x0
			private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x0

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public ServiceIntegration<ClientConsumer, ServerConsumer, ServiceClient> <>4__this; //Field offset: 0x0
		public AsyncDuplexStreamingCall<ServerConsumer, ClientConsumer> processConnection; //Field offset: 0x0

		public <>c__DisplayClass52_0() { }

		[AsyncStateMachine(typeof(<<ProcessResponseStreamAsync>b__0>d))]
		internal Task <ProcessResponseStreamAsync>b__0() { }

	}

	[CompilerGenerated]
	private struct <ProcessResponseStreamAsync>d__52 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x0
		public ServiceIntegration<ClientConsumer, ServerConsumer, ServiceClient> <>4__this; //Field offset: 0x0
		private <>c__DisplayClass52_0<ClientConsumer, ServerConsumer, ServiceClient> <>8__1; //Field offset: 0x0
		private TaskAwaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public const string EditorVersion = "0"; //Field offset: 0x0
	protected string _address; //Field offset: 0x0
	protected string _port; //Field offset: 0x0
	protected Channel _channel; //Field offset: 0x0
	protected ServiceClient _client; //Field offset: 0x0
	protected AsyncDuplexStreamingCall<ServerConsumer, ClientConsumer> _grpcConnection; //Field offset: 0x0
	protected bool _pendingConnectionClosure; //Field offset: 0x0
	protected Mutex _accessMutex; //Field offset: 0x0
	protected Queue<ClientConsumer> _queuedIncomingLoginMessages; //Field offset: 0x0
	protected Queue<ClientConsumer> _queuedIncomingMessages; //Field offset: 0x0
	protected Queue<ClientConsumer> _delayedProcessingIncomingMessages; //Field offset: 0x0
	protected Queue<ServerConsumer> _queuedOutgoingLoginMessages; //Field offset: 0x0
	protected Queue<ServerConsumer> _queuedOutgoingPriorityMessages; //Field offset: 0x0
	protected Task _outgoingMessageDispatchTask; //Field offset: 0x0
	[CompilerGenerated]
	private ClientConfig <ClientConfig>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private DisconnectContext <AdditionalDisconnectContext>k__BackingField; //Field offset: 0x0

	public private DisconnectContext AdditionalDisconnectContext
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public string Address
	{
		 get { } //Length: 5
	}

	public private ClientConfig ClientConfig
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public string ConnectionString
	{
		 get { } //Length: 70
	}

	public string Port
	{
		 get { } //Length: 5
	}

	public abstract string ServiceName
	{
		 get { } //Length: 0
	}

	protected abstract bool ShouldProcessDelayedMessages
	{
		 get { } //Length: 0
	}

	protected ServiceIntegration`3() { }

	public void CleanupConnection() { }

	protected abstract void CleanupServiceConnection() { }

	public void ClearConnectionMessages() { }

	protected abstract void ClearServiceMessages() { }

	public void CloseRequestStream() { }

	public void CommandSetServerAddress(CommandArg[] args) { }

	public void CommandSetServerPort(CommandArg[] args) { }

	protected abstract bool ConnectionRequirementsMet() { }

	public void ConnectToService() { }

	protected void EnqueueLoginMessage(ServerConsumer message) { }

	protected void EnqueueMessage(ServerConsumer message) { }

	[CompilerGenerated]
	public DisconnectContext get_AdditionalDisconnectContext() { }

	public string get_Address() { }

	[CompilerGenerated]
	public ClientConfig get_ClientConfig() { }

	public string get_ConnectionString() { }

	public string get_Port() { }

	public abstract string get_ServiceName() { }

	protected abstract bool get_ShouldProcessDelayedMessages() { }

	protected abstract bool GetConfigFileLocation(out string outFilePath) { }

	public string GetConnectionState() { }

	public override void HandleApplicationQuit() { }

	public void Init(bool playerConnection) { }

	public bool IsConnectionReady() { }

	public bool IsConnectionUsable() { }

	protected abstract void LoadServiceConfigFromFile(string filePath) { }

	protected abstract AsyncDuplexStreamingCall<ServerConsumer, ClientConsumer> NewGrpcConnection(ServiceClient client) { }

	protected abstract ServiceClient NewServiceClient(ChannelBase channel) { }

	protected abstract void OnConnectionEstablished() { }

	protected abstract void OnMessageQueued_NetworkThread(ClientConsumer clientMessage) { }

	protected void PrepareEnqueue() { }

	protected abstract void ProcessDelayedMessage(ClientConsumer message) { }

	public void ProcessDelayedMessages() { }

	public void ProcessIncomingMessageQueue() { }

	protected abstract bool ProcessIncomingMessageQueue_RequirementsMet() { }

	protected abstract void ProcessMessage(ClientConsumer message) { }

	protected abstract void ProcessRequestStream() { }

	[AsyncStateMachine(typeof(<ProcessResponseStreamAsync>d__52))]
	protected void ProcessResponseStreamAsync() { }

	public abstract void ProcessUpdate() { }

	public void RequestConnectionClosure() { }

	protected void SendMessage(ServerConsumer message) { }

	[CompilerGenerated]
	private void set_AdditionalDisconnectContext(DisconnectContext value) { }

	[CompilerGenerated]
	private void set_ClientConfig(ClientConfig value) { }

	public void SetServerAddress(string address, int overrideClientPort, bool connectToServer = true) { }

}

