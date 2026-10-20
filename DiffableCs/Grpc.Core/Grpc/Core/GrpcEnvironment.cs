namespace Grpc.Core;

public class GrpcEnvironment
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Channel, Task> <>9__32_0; //Field offset: 0x8
		public static Func<Server, Task> <>9__33_0; //Field offset: 0x10
		public static Func<BatchContextSafeHandle> <>9__45_0; //Field offset: 0x18
		public static Func<RequestCallContextSafeHandle> <>9__45_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal BatchContextSafeHandle <.ctor>b__45_0() { }

		internal RequestCallContextSafeHandle <.ctor>b__45_1() { }

		internal Task <KillServersAsync>b__33_0(Server server) { }

		internal Task <ShutdownChannelsAsync>b__32_0(Channel channel) { }

	}

	[CompilerGenerated]
	private struct <ReleaseAsync>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShutdownAsync>d__60 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public GrpcEnvironment <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static class ShutdownHooks
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static EventHandler <>9__2_0; //Field offset: 0x8
			public static EventHandler <>9__2_1; //Field offset: 0x10

			private static <>c() { }

			public <>c() { }

			internal void <Register>b__2_0(object sender, EventArgs eventArgs) { }

			internal void <Register>b__2_1(object sender, EventArgs eventArgs) { }

		}

		private static object staticLock; //Field offset: 0x0
		private static bool hooksRegistered; //Field offset: 0x8

		private static ShutdownHooks() { }

		private static void HandleShutdown() { }

		public static void Register() { }

	}

	private const int MinDefaultThreadPoolSize = 4; //Field offset: 0x0
	private const int DefaultBatchContextPoolSharedCapacity = 10000; //Field offset: 0x0
	private const int DefaultBatchContextPoolThreadLocalCapacity = 64; //Field offset: 0x0
	private const int DefaultRequestCallContextPoolSharedCapacity = 10000; //Field offset: 0x0
	private const int DefaultRequestCallContextPoolThreadLocalCapacity = 64; //Field offset: 0x0
	private static object staticLock; //Field offset: 0x0
	private static GrpcEnvironment instance; //Field offset: 0x8
	private static int refCount; //Field offset: 0x10
	private static Nullable<Int32> customThreadPoolSize; //Field offset: 0x14
	private static Nullable<Int32> customCompletionQueueCount; //Field offset: 0x1C
	private static bool inlineHandlers; //Field offset: 0x24
	private static int batchContextPoolSharedCapacity; //Field offset: 0x28
	private static int batchContextPoolThreadLocalCapacity; //Field offset: 0x2C
	private static int requestCallContextPoolSharedCapacity; //Field offset: 0x30
	private static int requestCallContextPoolThreadLocalCapacity; //Field offset: 0x34
	private static readonly HashSet<Channel> registeredChannels; //Field offset: 0x38
	private static readonly HashSet<Server> registeredServers; //Field offset: 0x40
	private static readonly AtomicCounter nativeInitCounter; //Field offset: 0x48
	private static ILogger logger; //Field offset: 0x50
	[CompilerGenerated]
	private static EventHandler ShuttingDown; //Field offset: 0x58
	private readonly IObjectPool<BatchContextSafeHandle> batchContextPool; //Field offset: 0x10
	private readonly IObjectPool<RequestCallContextSafeHandle> requestCallContextPool; //Field offset: 0x18
	private readonly GrpcThreadPool threadPool; //Field offset: 0x20
	private readonly DebugStats debugStats; //Field offset: 0x28
	private readonly AtomicCounter cqPickerCounter; //Field offset: 0x30
	private bool isShutdown; //Field offset: 0x38

	public static event EventHandler ShuttingDown
	{
		[CompilerGenerated]
		 add { } //Length: 335
		[CompilerGenerated]
		 remove { } //Length: 335
	}

	internal IObjectPool<BatchContextSafeHandle> BatchContextPool
	{
		internal get { } //Length: 5
	}

	internal IReadOnlyCollection<CompletionQueueSafeHandle> CompletionQueues
	{
		internal get { } //Length: 27
	}

	internal DebugStats DebugStats
	{
		internal get { } //Length: 5
	}

	internal bool IsAlive
	{
		internal get { } //Length: 375
	}

	private static bool IsNativeShutdownAllowed
	{
		private get { } //Length: 177
	}

	public static ILogger Logger
	{
		 get { } //Length: 84
	}

	internal IObjectPool<RequestCallContextSafeHandle> RequestCallContextPool
	{
		internal get { } //Length: 5
	}

	private static GrpcEnvironment() { }

	private GrpcEnvironment() { }

	[CompilerGenerated]
	private void <ShutdownAsync>b__60_0() { }

	[CompilerGenerated]
	public static void add_ShuttingDown(EventHandler value) { }

	internal static GrpcEnvironment AddRef() { }

	internal IObjectPool<BatchContextSafeHandle> get_BatchContextPool() { }

	internal IReadOnlyCollection<CompletionQueueSafeHandle> get_CompletionQueues() { }

	internal DebugStats get_DebugStats() { }

	internal bool get_IsAlive() { }

	private static bool get_IsNativeShutdownAllowed() { }

	public static ILogger get_Logger() { }

	internal IObjectPool<RequestCallContextSafeHandle> get_RequestCallContextPool() { }

	private int GetCompletionQueueCountOrDefault() { }

	internal static string GetCoreVersionString() { }

	internal static int GetRefCount() { }

	private int GetThreadPoolSizeOrDefault() { }

	internal static void GrpcNativeInit() { }

	internal static void GrpcNativeShutdown() { }

	public static Task KillServersAsync() { }

	internal CompletionQueueSafeHandle PickCompletionQueue() { }

	internal static void RegisterChannel(Channel channel) { }

	internal static void RegisterServer(Server server) { }

	[AsyncStateMachine(typeof(<ReleaseAsync>d__26))]
	internal static Task ReleaseAsync() { }

	[CompilerGenerated]
	public static void remove_ShuttingDown(EventHandler value) { }

	public static void SetBatchContextPoolParams(int sharedCapacity, int threadLocalCapacity) { }

	public static void SetCompletionQueueCount(int completionQueueCount) { }

	public static void SetHandlerInlining(bool inlineHandlers) { }

	public static void SetLogger(ILogger customLogger) { }

	public static void SetRequestCallContextPoolParams(int sharedCapacity, int threadLocalCapacity) { }

	public static void SetThreadPoolSize(int threadCount) { }

	[AsyncStateMachine(typeof(<ShutdownAsync>d__60))]
	private Task ShutdownAsync() { }

	public static Task ShutdownChannelsAsync() { }

	internal static void UnregisterChannel(Channel channel) { }

	internal static void UnregisterServer(Server server) { }

}

