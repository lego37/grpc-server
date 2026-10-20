namespace Grpc.Core;

public abstract class ChannelBase
{
	[CompilerGenerated]
	private struct <ShutdownAsyncCore>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly string target; //Field offset: 0x10

	public string Target
	{
		 get { } //Length: 5
	}

	protected ChannelBase(string target) { }

	public abstract CallInvoker CreateCallInvoker() { }

	public string get_Target() { }

	public Task ShutdownAsync() { }

	[AsyncStateMachine(typeof(<ShutdownAsyncCore>d__6))]
	protected override Task ShutdownAsyncCore() { }

}

