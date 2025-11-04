namespace Steamworks.Data;

public struct Stat
{
	[CompilerGenerated]
	private struct <GetGlobalFloatDays>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Double[]> <>t__builder; //Field offset: 0x8
		public int days; //Field offset: 0x20
		public Stat <>4__this; //Field offset: 0x28
		private CallResult<GlobalStatsReceived_t> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetGlobalIntDaysAsync>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Int64[]> <>t__builder; //Field offset: 0x8
		public int days; //Field offset: 0x20
		public Stat <>4__this; //Field offset: 0x28
		private CallResult<GlobalStatsReceived_t> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private SteamId <UserId>k__BackingField; //Field offset: 0x8

	public internal string Name
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	public internal SteamId UserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 5
	}

	public Stat(string name) { }

	public Stat(string name, SteamId user) { }

	public bool Add(float val) { }

	public bool Add(int val) { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Name() { }

	[CompilerGenerated]
	[IsReadOnly]
	public SteamId get_UserId() { }

	public float GetFloat() { }

	public double GetGlobalFloat() { }

	[AsyncStateMachine(typeof(<GetGlobalFloatDays>d__14))]
	public Task<Double[]> GetGlobalFloatDays(int days) { }

	public long GetGlobalInt() { }

	[AsyncStateMachine(typeof(<GetGlobalIntDaysAsync>d__13))]
	public Task<Int64[]> GetGlobalIntDaysAsync(int days) { }

	public int GetInt() { }

	internal void LocalUserOnly(string caller = null) { }

	public bool Set(int val) { }

	public bool Set(float val) { }

	[CompilerGenerated]
	internal void set_Name(string value) { }

	[CompilerGenerated]
	internal void set_UserId(SteamId value) { }

	public bool Store() { }

	public bool UpdateAverageRate(float count, float sessionlength) { }

}

