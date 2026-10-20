namespace Grpc.Core;

public class Server
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ServerPort, Boolean> <>9__37_0; //Field offset: 0x8
		public static Action<Server, CompletionQueueSafeHandle> <>9__40_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <CheckPortsBoundSuccessfully>b__37_0(ServerPort port) { }

		internal void <HandleNewServerRpc>b__40_0(Server server, CompletionQueueSafeHandle state) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0
	{
		public Server <>4__this; //Field offset: 0x10
		public CompletionQueueSafeHandle cq; //Field offset: 0x18

		public <>c__DisplayClass36_0() { }

		internal void <AllowOneRpc>b__0(bool success, RequestCallContextSafeHandle ctx) { }

	}

	[CompilerGenerated]
	private struct <HandleCallAsync>d__39 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Server <>4__this; //Field offset: 0x20
		public ServerRpcNew newRpc; //Field offset: 0x28
		public CompletionQueueSafeHandle cq; //Field offset: 0x60
		public Action<Server, CompletionQueueSafeHandle> continuation; //Field offset: 0x68
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x70

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShutdownCompleteOrEnvironmentDeadAsync>d__33 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Server <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShutdownInternalAsync>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Server <>4__this; //Field offset: 0x20
		public bool kill; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal class ServerPortCollection : IEnumerable<ServerPort>, IEnumerable
	{
		private readonly Server server; //Field offset: 0x10

		internal ServerPortCollection(Server server) { }

		public int Add(ServerPort serverPort) { }

		public int Add(string host, int port, ServerCredentials credentials) { }

		public override IEnumerator<ServerPort> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	internal class ServiceDefinitionCollection : IEnumerable<ServerServiceDefinition>, IEnumerable
	{
		private readonly Server server; //Field offset: 0x10

		internal ServiceDefinitionCollection(Server server) { }

		public void Add(ServerServiceDefinition serviceDefinition) { }

		public override IEnumerator<ServerServiceDefinition> GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private const int DefaultRequestCallTokensPerCq = 2000; //Field offset: 0x0
	private static readonly ILogger Logger; //Field offset: 0x0
	private readonly AtomicCounter activeCallCounter; //Field offset: 0x10
	private readonly ServiceDefinitionCollection serviceDefinitions; //Field offset: 0x18
	private readonly ServerPortCollection ports; //Field offset: 0x20
	private readonly GrpcEnvironment environment; //Field offset: 0x28
	private readonly List<ChannelOption> options; //Field offset: 0x30
	private readonly ServerSafeHandle handle; //Field offset: 0x38
	private readonly object myLock; //Field offset: 0x40
	private readonly List<ServerServiceDefinition> serviceDefinitionsList; //Field offset: 0x48
	private readonly List<ServerPort> serverPortList; //Field offset: 0x50
	private readonly Dictionary<String, IServerCallHandler> callHandlers; //Field offset: 0x58
	private readonly TaskCompletionSource<Object> shutdownTcs; //Field offset: 0x60
	private bool startRequested; //Field offset: 0x68
	private bool shutdownRequested; //Field offset: 0x69
	private int requestCallTokensPerCq; //Field offset: 0x6C

	public ServerPortCollection Ports
	{
		 get { } //Length: 5
	}

	public int RequestCallTokensPerCompletionQueue
	{
		 get { } //Length: 4
		 set { } //Length: 464
	}

	public ServiceDefinitionCollection Services
	{
		 get { } //Length: 5
	}

	public Task ShutdownTask
	{
		 get { } //Length: 66
	}

	private static Server() { }

	public Server() { }

	public Server(IEnumerable<ChannelOption> options) { }

	internal void AddCallReference(object call) { }

	private int AddPortInternal(ServerPort serverPort) { }

	private void AddServiceDefinitionInternal(ServerServiceDefinition serviceDefinition) { }

	private void AllowOneRpc(CompletionQueueSafeHandle cq) { }

	private void CheckPortsBoundSuccessfully() { }

	private void DisposeHandle() { }

	public ServerPortCollection get_Ports() { }

	public int get_RequestCallTokensPerCompletionQueue() { }

	public ServiceDefinitionCollection get_Services() { }

	public Task get_ShutdownTask() { }

	[AsyncStateMachine(typeof(<HandleCallAsync>d__39))]
	private Task HandleCallAsync(ServerRpcNew newRpc, CompletionQueueSafeHandle cq, Action<Server, CompletionQueueSafeHandle> continuation) { }

	private void HandleNewServerRpc(bool success, RequestCallContextSafeHandle ctx, CompletionQueueSafeHandle cq) { }

	private void HandleServerShutdown(bool success, BatchContextSafeHandle ctx, object state) { }

	public Task KillAsync() { }

	internal void RemoveCallReference(object call) { }

	public void set_RequestCallTokensPerCompletionQueue(int value) { }

	public Task ShutdownAsync() { }

	[AsyncStateMachine(typeof(<ShutdownCompleteOrEnvironmentDeadAsync>d__33))]
	private Task ShutdownCompleteOrEnvironmentDeadAsync() { }

	[AsyncStateMachine(typeof(<ShutdownInternalAsync>d__32))]
	private Task ShutdownInternalAsync(bool kill) { }

	public void Start() { }

}

