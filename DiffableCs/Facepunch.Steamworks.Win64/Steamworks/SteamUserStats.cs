namespace Steamworks;

public class SteamUserStats : SteamClientClass<SteamUserStats>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UserStatsReceived_t> <>9__7_0; //Field offset: 0x8
		public static Action<UserStatsStored_t> <>9__7_1; //Field offset: 0x10
		public static Action<UserAchievementStored_t> <>9__7_2; //Field offset: 0x18
		public static Action<UserStatsUnloaded_t> <>9__7_3; //Field offset: 0x20
		public static Action<UserAchievementIconFetched_t> <>9__7_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal void <InstallEvents>b__7_0(UserStatsReceived_t x) { }

		internal void <InstallEvents>b__7_1(UserStatsStored_t x) { }

		internal void <InstallEvents>b__7_2(UserAchievementStored_t x) { }

		internal void <InstallEvents>b__7_3(UserStatsUnloaded_t x) { }

		internal void <InstallEvents>b__7_4(UserAchievementIconFetched_t x) { }

	}

	[CompilerGenerated]
	private struct <FindLeaderboardAsync>d__31 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Leaderboard>> <>t__builder; //Field offset: 0x8
		public string name; //Field offset: 0x20
		private CallResult<LeaderboardFindResult_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <FindOrCreateLeaderboardAsync>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Leaderboard>> <>t__builder; //Field offset: 0x8
		public string name; //Field offset: 0x20
		public LeaderboardSort sort; //Field offset: 0x28
		public LeaderboardDisplay display; //Field offset: 0x2C
		private CallResult<LeaderboardFindResult_t> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <get_Achievements>d__24 : IEnumerable<Achievement>, IEnumerable, IEnumerator<Achievement>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private Achievement <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x24

		private override Achievement System.Collections.Generic.IEnumerator<Steamworks.Data.Achievement>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 74
		}

		[DebuggerHidden]
		public <get_Achievements>d__24(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Achievement> System.Collections.Generic.IEnumerable<Steamworks.Data.Achievement>.GetEnumerator() { }

		[DebuggerHidden]
		private override Achievement System.Collections.Generic.IEnumerator<Steamworks.Data.Achievement>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <PlayerCountAsync>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		private CallResult<NumberOfCurrentPlayers_t> <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestGlobalStatsAsync>d__29 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Result> <>t__builder; //Field offset: 0x8
		public int days; //Field offset: 0x20
		private CallResult<GlobalStatsReceived_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static bool <StatsRecieved>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<String, Int32> OnAchievementIconFetched; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<SteamId, Result> OnUserStatsReceived; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<Result> OnUserStatsStored; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<Achievement, Int32, Int32> OnAchievementProgress; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<SteamId> OnUserStatsUnloaded; //Field offset: 0x28

	internal static event Action<String, Int32> OnAchievementIconFetched
	{
		[CompilerGenerated]
		internal add { } //Length: 395
		[CompilerGenerated]
		internal remove { } //Length: 395
	}

	public static event Action<Achievement, Int32, Int32> OnAchievementProgress
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<SteamId, Result> OnUserStatsReceived
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Result> OnUserStatsStored
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<SteamId> OnUserStatsUnloaded
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static IEnumerable<Achievement> Achievements
	{
		[IteratorStateMachine(typeof(<get_Achievements>d__24))]
		 get { } //Length: 80
	}

	internal static ISteamUserStats Internal
	{
		internal get { } //Length: 153
	}

	public internal static bool StatsRecieved
	{
		[CompilerGenerated]
		 get { } //Length: 59
		[CompilerGenerated]
		internal set { } //Length: 64
	}

	public SteamUserStats() { }

	[CompilerGenerated]
	internal static void add_OnAchievementIconFetched(Action<String, Int32> value) { }

	[CompilerGenerated]
	public static void add_OnAchievementProgress(Action<Achievement, Int32, Int32> value) { }

	[CompilerGenerated]
	public static void add_OnUserStatsReceived(Action<SteamId, Result> value) { }

	[CompilerGenerated]
	public static void add_OnUserStatsStored(Action<Result> value) { }

	[CompilerGenerated]
	public static void add_OnUserStatsUnloaded(Action<SteamId> value) { }

	public static bool AddStat(string name, float amount = 1) { }

	public static bool AddStat(string name, int amount = 1) { }

	[AsyncStateMachine(typeof(<FindLeaderboardAsync>d__31))]
	public static Task<Nullable`1<Leaderboard>> FindLeaderboardAsync(string name) { }

	[AsyncStateMachine(typeof(<FindOrCreateLeaderboardAsync>d__30))]
	public static Task<Nullable`1<Leaderboard>> FindOrCreateLeaderboardAsync(string name, LeaderboardSort sort, LeaderboardDisplay display) { }

	[IteratorStateMachine(typeof(<get_Achievements>d__24))]
	public static IEnumerable<Achievement> get_Achievements() { }

	internal static ISteamUserStats get_Internal() { }

	[CompilerGenerated]
	public static bool get_StatsRecieved() { }

	public static float GetStatFloat(string name) { }

	public static int GetStatInt(string name) { }

	public static bool IndicateAchievementProgress(string achName, int curProg, int maxProg) { }

	internal virtual bool InitializeInterface(bool server) { }

	internal static void InstallEvents() { }

	[AsyncStateMachine(typeof(<PlayerCountAsync>d__26))]
	public static Task<Int32> PlayerCountAsync() { }

	[CompilerGenerated]
	internal static void remove_OnAchievementIconFetched(Action<String, Int32> value) { }

	[CompilerGenerated]
	public static void remove_OnAchievementProgress(Action<Achievement, Int32, Int32> value) { }

	[CompilerGenerated]
	public static void remove_OnUserStatsReceived(Action<SteamId, Result> value) { }

	[CompilerGenerated]
	public static void remove_OnUserStatsStored(Action<Result> value) { }

	[CompilerGenerated]
	public static void remove_OnUserStatsUnloaded(Action<SteamId> value) { }

	public static bool RequestCurrentStats() { }

	[AsyncStateMachine(typeof(<RequestGlobalStatsAsync>d__29))]
	public static Task<Result> RequestGlobalStatsAsync(int days) { }

	public static bool ResetAll(bool includeAchievements) { }

	[CompilerGenerated]
	internal static void set_StatsRecieved(bool value) { }

	public static bool SetStat(string name, int value) { }

	public static bool SetStat(string name, float value) { }

	public static bool StoreStats() { }

}

