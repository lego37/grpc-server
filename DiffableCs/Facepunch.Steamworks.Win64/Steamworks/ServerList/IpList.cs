namespace Steamworks.ServerList;

public class IpList : Internet
{
	[CompilerGenerated]
	private struct <RunQueryAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public IpList <>4__this; //Field offset: 0x20
		public float timeoutSeconds; //Field offset: 0x28
		private int <blockSize>5__2; //Field offset: 0x2C
		private int <pointer>5__3; //Field offset: 0x30
		private String[] <ips>5__4; //Field offset: 0x38
		private IEnumerable<String> <sublist>5__5; //Field offset: 0x40
		private Internet <list>5__6; //Field offset: 0x48
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public List<String> Ips; //Field offset: 0x58
	private bool wantsCancel; //Field offset: 0x60

	public IpList(IEnumerable<String> list) { }

	public IpList(String[] list) { }

	public virtual void Cancel() { }

	[AsyncStateMachine(typeof(<RunQueryAsync>d__4))]
	public virtual Task<Boolean> RunQueryAsync(float timeoutSeconds = 10) { }

}

