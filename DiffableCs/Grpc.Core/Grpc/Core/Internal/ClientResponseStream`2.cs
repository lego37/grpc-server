namespace Grpc.Core.Internal;

internal class ClientResponseStream : IAsyncStreamReader<TResponse>
{
	[CompilerGenerated]
	private struct <MoveNext>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x0
		public ClientResponseStream<TRequest, TResponse> <>4__this; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		private CancellationTokenRegistration <>7__wrap1; //Field offset: 0x0
		private ConfiguredTaskAwaiter<TResponse> <>u__1; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly AsyncCall<TRequest, TResponse> call; //Field offset: 0x0
	private TResponse current; //Field offset: 0x0

	public override TResponse Current
	{
		 get { } //Length: 94
	}

	public ClientResponseStream`2(AsyncCall<TRequest, TResponse> call) { }

	public void Dispose() { }

	public override TResponse get_Current() { }

	[AsyncStateMachine(typeof(<MoveNext>d__5))]
	public override Task<Boolean> MoveNext(CancellationToken token) { }

}

