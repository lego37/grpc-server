namespace Grpc.Core.Internal;

internal class UnaryServerCallHandler : IServerCallHandler
{
	[CompilerGenerated]
	private struct <HandleCall>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x0
		public UnaryServerCallHandler<TRequest, TResponse> <>4__this; //Field offset: 0x0
		public ServerRpcNew newRpc; //Field offset: 0x0
		public CompletionQueueSafeHandle cq; //Field offset: 0x0
		private AsyncCallServer<TRequest, TResponse> <asyncCall>5__2; //Field offset: 0x0
		private Task <finishedTask>5__3; //Field offset: 0x0
		private ServerRequestStream<TRequest, TResponse> <requestStream>5__4; //Field offset: 0x0
		private Nullable<ResponseWithFlags<TRequest, TResponse>> <responseWithFlags>5__5; //Field offset: 0x0
		private ServerCallContext <context>5__6; //Field offset: 0x0
		private ConfiguredTaskAwaiter<Boolean> <>u__1; //Field offset: 0x0
		private ConfiguredTaskAwaiter<TResponse> <>u__2; //Field offset: 0x0
		private ConfiguredTaskAwaiter <>u__3; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly ILogger Logger; //Field offset: 0x0
	private readonly Method<TRequest, TResponse> method; //Field offset: 0x0
	private readonly UnaryServerMethod<TRequest, TResponse> handler; //Field offset: 0x0

	private static UnaryServerCallHandler`2() { }

	public UnaryServerCallHandler`2(Method<TRequest, TResponse> method, UnaryServerMethod<TRequest, TResponse> handler) { }

	[AsyncStateMachine(typeof(<HandleCall>d__4))]
	public override Task HandleCall(ServerRpcNew newRpc, CompletionQueueSafeHandle cq) { }

}

