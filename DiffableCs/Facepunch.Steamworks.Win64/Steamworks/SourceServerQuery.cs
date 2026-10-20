namespace Steamworks;

internal static class SourceServerQuery
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Byte[], Boolean> <>9__6_0; //Field offset: 0x8
		public static Func<Byte[], Int32> <>9__9_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <Combine>b__9_0(Byte[] a) { }

		internal bool <Receive>b__6_0(Byte[] p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public IPEndPoint endpoint; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal Task<Dictionary`2<String, String>> <GetRules>b__0(Task<Dictionary`2<String, String>> t) { }

	}

	[CompilerGenerated]
	private struct <GetChallengeData>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Byte[]> <>t__builder; //Field offset: 0x8
		public UdpClient client; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28
		private TaskAwaiter<Byte[]> <>u__2; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetRules>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Dictionary`2<String, String>> <>t__builder; //Field offset: 0x8
		public UdpClient client; //Field offset: 0x20
		private TaskAwaiter<Byte[]> <>u__1; //Field offset: 0x28
		private TaskAwaiter <>u__2; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetRulesImpl>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Dictionary`2<String, String>> <>t__builder; //Field offset: 0x8
		public IPEndPoint endpoint; //Field offset: 0x20
		private UdpClient <client>5__2; //Field offset: 0x28
		private TaskAwaiter<Dictionary`2<String, String>> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Receive>d__6 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Byte[]> <>t__builder; //Field offset: 0x8
		public UdpClient client; //Field offset: 0x20
		private Byte[][] <packets>5__2; //Field offset: 0x28
		private TaskAwaiter<UdpReceiveResult> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Send>d__8 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Byte[] message; //Field offset: 0x20
		public UdpClient client; //Field offset: 0x28
		private TaskAwaiter<Int32> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly Byte[] A2S_SERVERQUERY_GETCHALLENGE; //Field offset: 0x0
	private const byte A2S_RULES = 86; //Field offset: 0x0
	private static readonly Dictionary<IPEndPoint, Task`1<Dictionary`2<String, String>>> PendingQueries; //Field offset: 0x8

	private static SourceServerQuery() { }

	private static Byte[] Combine(Byte[][] arrays) { }

	[AsyncStateMachine(typeof(<GetChallengeData>d__7))]
	private static Task<Byte[]> GetChallengeData(UdpClient client) { }

	internal static Task<Dictionary`2<String, String>> GetRules(ServerInfo server) { }

	[AsyncStateMachine(typeof(<GetRules>d__5))]
	private static Task<Dictionary`2<String, String>> GetRules(UdpClient client) { }

	[AsyncStateMachine(typeof(<GetRulesImpl>d__4))]
	private static Task<Dictionary`2<String, String>> GetRulesImpl(IPEndPoint endpoint) { }

	[AsyncStateMachine(typeof(<Receive>d__6))]
	private static Task<Byte[]> Receive(UdpClient client) { }

	[AsyncStateMachine(typeof(<Send>d__8))]
	private static Task Send(UdpClient client, Byte[] message) { }

}

