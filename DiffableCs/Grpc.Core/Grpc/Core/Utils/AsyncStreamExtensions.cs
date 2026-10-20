namespace Grpc.Core.Utils;

[Extension]
public static class AsyncStreamExtensions
{
	[CompilerGenerated]
	private struct <ForEachAsync>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		public Func<T, Task> asyncAction; //Field offset: 0x0
		public IAsyncStreamReader<T> streamReader; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x0
		private ConfiguredTaskAwaiter<Boolean> <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ToListAsync>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<List`1<T>> <>t__builder; //Field offset: 0x0
		public IAsyncStreamReader<T> streamReader; //Field offset: 0x0
		private List<T> <result>5__2; //Field offset: 0x0
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteAllAsync>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		public IEnumerable<T> elements; //Field offset: 0x0
		public IClientStreamWriter<T> streamWriter; //Field offset: 0x0
		public bool complete; //Field offset: 0x0
		private IEnumerator<T> <>7__wrap1; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WriteAllAsync>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		public IEnumerable<T> elements; //Field offset: 0x0
		public IServerStreamWriter<T> streamWriter; //Field offset: 0x0
		private IEnumerator<T> <>7__wrap1; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[AsyncStateMachine(typeof(<ForEachAsync>d__0`1))]
	[Extension]
	public static Task ForEachAsync(IAsyncStreamReader<T> streamReader, Func<T, Task> asyncAction) { }

	[AsyncStateMachine(typeof(<ToListAsync>d__1`1))]
	[Extension]
	public static Task<List`1<T>> ToListAsync(IAsyncStreamReader<T> streamReader) { }

	[AsyncStateMachine(typeof(<WriteAllAsync>d__2`1))]
	[Extension]
	public static Task WriteAllAsync(IClientStreamWriter<T> streamWriter, IEnumerable<T> elements, bool complete = true) { }

	[AsyncStateMachine(typeof(<WriteAllAsync>d__3`1))]
	[Extension]
	public static Task WriteAllAsync(IServerStreamWriter<T> streamWriter, IEnumerable<T> elements) { }

}

