namespace Grpc.Core.Internal;

internal class GrpcThreadPool
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Thread, Boolean> <>9__19_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <get_IsAlive>b__19_0(Thread t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		public GrpcThreadPool <>4__this; //Field offset: 0x10
		public CompletionQueueSafeHandle cq; //Field offset: 0x18
		public IProfiler optionalProfiler; //Field offset: 0x20

		public <>c__DisplayClass22_0() { }

		internal void <CreateAndStartThread>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public GrpcEnvironment environment; //Field offset: 0x10
		public Func<BatchContextSafeHandle> <>9__0; //Field offset: 0x18
		public Func<RequestCallContextSafeHandle> <>9__1; //Field offset: 0x20

		public <>c__DisplayClass24_0() { }

		internal BatchContextSafeHandle <CreateCompletionQueueList>b__0() { }

		internal RequestCallContextSafeHandle <CreateCompletionQueueList>b__1() { }

	}

	private static readonly ILogger Logger; //Field offset: 0x0
	private const int FinishContinuationsSleepMillis = 10; //Field offset: 0x0
	private const int MaxFinishContinuationsSleepTotalMillis = 10000; //Field offset: 0x0
	private readonly GrpcEnvironment environment; //Field offset: 0x10
	private readonly object myLock; //Field offset: 0x18
	private readonly List<Thread> threads; //Field offset: 0x20
	private readonly int poolSize; //Field offset: 0x28
	private readonly int completionQueueCount; //Field offset: 0x2C
	private readonly bool inlineHandlers; //Field offset: 0x30
	private readonly WaitCallback runCompletionQueueEventCallbackSuccess; //Field offset: 0x38
	private readonly WaitCallback runCompletionQueueEventCallbackFailure; //Field offset: 0x40
	private readonly AtomicCounter queuedContinuationCounter; //Field offset: 0x48
	private readonly List<BasicProfiler> threadProfilers; //Field offset: 0x50
	private bool stopRequested; //Field offset: 0x58
	private IReadOnlyCollection<CompletionQueueSafeHandle> completionQueues; //Field offset: 0x60

	internal IReadOnlyCollection<CompletionQueueSafeHandle> CompletionQueues
	{
		internal get { } //Length: 5
	}

	internal bool IsAlive
	{
		internal get { } //Length: 354
	}

	private static GrpcThreadPool() { }

	public GrpcThreadPool(GrpcEnvironment environment, int poolSize, int completionQueueCount, bool inlineHandlers) { }

	[CompilerGenerated]
	private void <.ctor>b__15_0(object callback) { }

	[CompilerGenerated]
	private void <.ctor>b__15_1(object callback) { }

	[CompilerGenerated]
	private void <StopAsync>b__17_0() { }

	private Thread CreateAndStartThread(int threadIndex, IProfiler optionalProfiler) { }

	private static IReadOnlyCollection<CompletionQueueSafeHandle> CreateCompletionQueueList(GrpcEnvironment environment, int completionQueueCount) { }

	internal IReadOnlyCollection<CompletionQueueSafeHandle> get_CompletionQueues() { }

	internal bool get_IsAlive() { }

	private void RunCompletionQueueEventCallback(IOpCompletionCallback callback, bool success) { }

	private void RunHandlerLoop(CompletionQueueSafeHandle cq, IProfiler optionalProfiler) { }

	public void Start() { }

	public Task StopAsync() { }

}

