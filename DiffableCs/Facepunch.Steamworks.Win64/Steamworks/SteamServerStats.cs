namespace Steamworks;

public class SteamServerStats : SteamServerClass<SteamServerStats>
{
	[CompilerGenerated]
	private struct <RequestUserStatsAsync>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Result> <>t__builder; //Field offset: 0x8
		public SteamId steamid; //Field offset: 0x20
		private CallResult<GSStatsReceived_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StoreUserStats>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Result> <>t__builder; //Field offset: 0x8
		public SteamId steamid; //Field offset: 0x20
		private CallResult<GSStatsStored_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	internal static ISteamGameServerStats Internal
	{
		internal get { } //Length: 153
	}

	public SteamServerStats() { }

	public static bool ClearAchievement(SteamId steamid, string name) { }

	internal static ISteamGameServerStats get_Internal() { }

	public static bool GetAchievement(SteamId steamid, string name) { }

	public static float GetFloat(SteamId steamid, string name, float defaultValue = 0) { }

	public static int GetInt(SteamId steamid, string name, int defaultValue = 0) { }

	internal virtual bool InitializeInterface(bool server) { }

	[AsyncStateMachine(typeof(<RequestUserStatsAsync>d__3))]
	public static Task<Result> RequestUserStatsAsync(SteamId steamid) { }

	public static bool SetAchievement(SteamId steamid, string name) { }

	public static bool SetFloat(SteamId steamid, string name, float stat) { }

	public static bool SetInt(SteamId steamid, string name, int stat) { }

	[AsyncStateMachine(typeof(<StoreUserStats>d__11))]
	public static Task<Result> StoreUserStats(SteamId steamid) { }

}

