namespace Grpc.Core.Internal;

internal class ServerRequestStream : IAsyncStreamReader<TRequest>
{
	[CompilerGenerated]
	private struct <MoveNext>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x0
		public ServerRequestStream<TRequest, TResponse> <>4__this; //Field offset: 0x0
		public CancellationToken token; //Field offset: 0x0
		private CancellationTokenRegistration <>7__wrap1; //Field offset: 0x0
		private ConfiguredTaskAwaiter<TRequest> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly AsyncCallServer<TRequest, TResponse> call; //Field offset: 0x0
	private TRequest current; //Field offset: 0x0

	public override TRequest Current
	{
		 get { } //Length: 94
	}

	public ServerRequestStream`2(AsyncCallServer<TRequest, TResponse> call) { }

	public void Dispose() { }

	public override TRequest get_Current() { }

	[AsyncStateMachine(typeof(<MoveNext>d__5))]
	public override Task<Boolean> MoveNext(CancellationToken token) { }

}

