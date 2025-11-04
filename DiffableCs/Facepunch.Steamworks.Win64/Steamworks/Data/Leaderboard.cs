namespace Steamworks.Data;

public struct Leaderboard
{
	[CompilerGenerated]
	private struct <AttachUgc>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Result> <>t__builder; //Field offset: 0x8
		public Leaderboard <>4__this; //Field offset: 0x20
		public Ugc file; //Field offset: 0x28
		private CallResult<LeaderboardUGCSet_t> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetScoresAroundUserAsync>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LeaderboardEntry[]> <>t__builder; //Field offset: 0x8
		public Leaderboard <>4__this; //Field offset: 0x20
		public int start; //Field offset: 0x28
		public int end; //Field offset: 0x2C
		private CallResult<LeaderboardScoresDownloaded_t> <>u__1; //Field offset: 0x30
		private TaskAwaiter<LeaderboardEntry[]> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetScoresAsync>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LeaderboardEntry[]> <>t__builder; //Field offset: 0x8
		public int offset; //Field offset: 0x20
		public Leaderboard <>4__this; //Field offset: 0x28
		public int count; //Field offset: 0x30
		private CallResult<LeaderboardScoresDownloaded_t> <>u__1; //Field offset: 0x38
		private TaskAwaiter<LeaderboardEntry[]> <>u__2; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetScoresForUsersAsync>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LeaderboardEntry[]> <>t__builder; //Field offset: 0x8
		public SteamId[] users; //Field offset: 0x20
		public Leaderboard <>4__this; //Field offset: 0x28
		private CallResult<LeaderboardScoresDownloaded_t> <>u__1; //Field offset: 0x30
		private TaskAwaiter<LeaderboardEntry[]> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetScoresFromFriendsAsync>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LeaderboardEntry[]> <>t__builder; //Field offset: 0x8
		public Leaderboard <>4__this; //Field offset: 0x20
		private CallResult<LeaderboardScoresDownloaded_t> <>u__1; //Field offset: 0x28
		private TaskAwaiter<LeaderboardEntry[]> <>u__2; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LeaderboardResultToEntries>d__18 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LeaderboardEntry[]> <>t__builder; //Field offset: 0x8
		public LeaderboardScoresDownloaded_t r; //Field offset: 0x20
		public Leaderboard <>4__this; //Field offset: 0x38
		private LeaderboardEntry[] <output>5__2; //Field offset: 0x40
		private TaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReplaceScore>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<LeaderboardUpdate>> <>t__builder; //Field offset: 0x8
		public Int32[] details; //Field offset: 0x20
		public Leaderboard <>4__this; //Field offset: 0x28
		public int score; //Field offset: 0x30
		private CallResult<LeaderboardScoreUploaded_t> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SubmitScoreAsync>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<LeaderboardUpdate>> <>t__builder; //Field offset: 0x8
		public Int32[] details; //Field offset: 0x20
		public Leaderboard <>4__this; //Field offset: 0x28
		public int score; //Field offset: 0x30
		private CallResult<LeaderboardScoreUploaded_t> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <WaitForUserNames>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LeaderboardEntry[] entries; //Field offset: 0x20
		private bool <gotAll>5__2; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static Int32[] detailsBuffer; //Field offset: 0x0
	private static Int32[] noDetails; //Field offset: 0x8
	internal SteamLeaderboard_t Id; //Field offset: 0x0

	public LeaderboardDisplay Display
	{
		 get { } //Length: 161
	}

	public int EntryCount
	{
		 get { } //Length: 161
	}

	public string Name
	{
		 get { } //Length: 170
	}

	public LeaderboardSort Sort
	{
		 get { } //Length: 161
	}

	private static Leaderboard() { }

	[AsyncStateMachine(typeof(<AttachUgc>d__13))]
	public Task<Result> AttachUgc(Ugc file) { }

	public LeaderboardDisplay get_Display() { }

	public int get_EntryCount() { }

	public string get_Name() { }

	public LeaderboardSort get_Sort() { }

	[AsyncStateMachine(typeof(<GetScoresAroundUserAsync>d__16))]
	public Task<LeaderboardEntry[]> GetScoresAroundUserAsync(int start = -10, int end = 10) { }

	[AsyncStateMachine(typeof(<GetScoresAsync>d__15))]
	public Task<LeaderboardEntry[]> GetScoresAsync(int count, int offset = 1) { }

	[AsyncStateMachine(typeof(<GetScoresForUsersAsync>d__14))]
	public Task<LeaderboardEntry[]> GetScoresForUsersAsync(SteamId[] users) { }

	[AsyncStateMachine(typeof(<GetScoresFromFriendsAsync>d__17))]
	public Task<LeaderboardEntry[]> GetScoresFromFriendsAsync() { }

	[AsyncStateMachine(typeof(<LeaderboardResultToEntries>d__18))]
	internal Task<LeaderboardEntry[]> LeaderboardResultToEntries(LeaderboardScoresDownloaded_t r) { }

	[AsyncStateMachine(typeof(<ReplaceScore>d__11))]
	public Task<Nullable`1<LeaderboardUpdate>> ReplaceScore(int score, Int32[] details = null) { }

	[AsyncStateMachine(typeof(<SubmitScoreAsync>d__12))]
	public Task<Nullable`1<LeaderboardUpdate>> SubmitScoreAsync(int score, Int32[] details = null) { }

	[AsyncStateMachine(typeof(<WaitForUserNames>d__19))]
	internal static Task WaitForUserNames(LeaderboardEntry[] entries) { }

}

