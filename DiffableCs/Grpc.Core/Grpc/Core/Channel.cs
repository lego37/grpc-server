namespace Grpc.Core;

public class Channel : ChannelBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__37_0(bool success, BatchContextSafeHandle ctx, object state) { }

	}

	[CompilerGenerated]
	private struct <ConnectAsync>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Channel <>4__this; //Field offset: 0x20
		public Nullable<DateTime> deadline; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShutdownAsyncCore>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Channel <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForStateChangedAsync>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Channel <>4__this; //Field offset: 0x20
		public ChannelState lastObservedState; //Field offset: 0x28
		public Nullable<DateTime> deadline; //Field offset: 0x30
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly ILogger Logger; //Field offset: 0x0
	private static readonly BatchCompletionDelegate WatchConnectivityStateHandler; //Field offset: 0x8
	private readonly object myLock; //Field offset: 0x18
	private readonly AtomicCounter activeCallCounter; //Field offset: 0x20
	private readonly CancellationTokenSource shutdownTokenSource; //Field offset: 0x28
	private readonly GrpcEnvironment environment; //Field offset: 0x30
	private readonly CompletionQueueSafeHandle completionQueue; //Field offset: 0x38
	private readonly ChannelSafeHandle handle; //Field offset: 0x40
	private readonly Dictionary<String, ChannelOption> options; //Field offset: 0x48
	private bool shutdownRequested; //Field offset: 0x50

	internal CompletionQueueSafeHandle CompletionQueue
	{
		internal get { } //Length: 5
	}

	internal GrpcEnvironment Environment
	{
		internal get { } //Length: 5
	}

	internal ChannelSafeHandle Handle
	{
		internal get { } //Length: 5
	}

	public string ResolvedTarget
	{
		 get { } //Length: 29
	}

	public CancellationToken ShutdownToken
	{
		 get { } //Length: 29
	}

	public ChannelState State
	{
		 get { } //Length: 10
	}

	private static Channel() { }

	public Channel(string host, int port, ChannelCredentials credentials, IEnumerable<ChannelOption> options) { }

	public Channel(string target, ChannelCredentials credentials) { }

	public Channel(string target, ChannelCredentials credentials, IEnumerable<ChannelOption> options) { }

	public Channel(string host, int port, ChannelCredentials credentials) { }

	internal void AddCallReference(object call) { }

	[AsyncStateMachine(typeof(<ConnectAsync>d__22))]
	public Task ConnectAsync(Nullable<DateTime> deadline = null) { }

	public virtual CallInvoker CreateCallInvoker() { }

	private static Dictionary<String, ChannelOption> CreateOptionsDictionary(IEnumerable<ChannelOption> options) { }

	private static void EnsureUserAgentChannelOption(Dictionary<String, ChannelOption> options) { }

	internal CompletionQueueSafeHandle get_CompletionQueue() { }

	internal GrpcEnvironment get_Environment() { }

	internal ChannelSafeHandle get_Handle() { }

	public string get_ResolvedTarget() { }

	public CancellationToken get_ShutdownToken() { }

	public ChannelState get_State() { }

	internal long GetCallReferenceCount() { }

	private ChannelState GetConnectivityState(bool tryToConnect) { }

	internal void RemoveCallReference(object call) { }

	[AsyncStateMachine(typeof(<ShutdownAsyncCore>d__23))]
	protected virtual Task ShutdownAsyncCore() { }

	public Task<Boolean> TryWaitForStateChangedAsync(ChannelState lastObservedState, Nullable<DateTime> deadline = null) { }

	[AsyncStateMachine(typeof(<WaitForStateChangedAsync>d__16))]
	public Task WaitForStateChangedAsync(ChannelState lastObservedState, Nullable<DateTime> deadline = null) { }

}

