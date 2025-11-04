namespace Steamworks;

public struct Friend
{
	[CompilerGenerated]
	private sealed class <get_NameHistory>d__27 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Friend <>4__this; //Field offset: 0x28
		public Friend <>3__<>4__this; //Field offset: 0x30
		private int <i>5__2; //Field offset: 0x38

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <get_NameHistory>d__27(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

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
	private struct <GetLargeAvatarAsync>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Image>> <>t__builder; //Field offset: 0x8
		public Friend <>4__this; //Field offset: 0x20
		private TaskAwaiter<Nullable`1<Image>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetMediumAvatarAsync>d__35 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Image>> <>t__builder; //Field offset: 0x8
		public Friend <>4__this; //Field offset: 0x20
		private TaskAwaiter<Nullable`1<Image>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetSmallAvatarAsync>d__34 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Image>> <>t__builder; //Field offset: 0x8
		public Friend <>4__this; //Field offset: 0x20
		private TaskAwaiter<Nullable`1<Image>> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestInfoAsync>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Friend <>4__this; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RequestUserStatsAsync>d__40 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public Friend <>4__this; //Field offset: 0x20
		private CallResult<UserStatsReceived_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal struct FriendGameInfo
	{
		internal ulong GameID; //Field offset: 0x0
		internal uint GameIP; //Field offset: 0x8
		internal ulong SteamIDLobby; //Field offset: 0x10
		public int ConnectionPort; //Field offset: 0x18
		public int QueryPort; //Field offset: 0x1C

		public IPAddress IpAddress
		{
			 get { } //Length: 80
		}

		public uint IpAddressRaw
		{
			 get { } //Length: 4
		}

		public Nullable<Lobby> Lobby
		{
			 get { } //Length: 98
		}

		internal static FriendGameInfo From(FriendGameInfo_t i) { }

		public IPAddress get_IpAddress() { }

		public uint get_IpAddressRaw() { }

		public Nullable<Lobby> get_Lobby() { }

	}

	public SteamId Id; //Field offset: 0x0

	public Nullable<FriendGameInfo> GameInfo
	{
		 get { } //Length: 380
	}

	public bool IsAway
	{
		 get { } //Length: 22
	}

	public bool IsBlocked
	{
		 get { } //Length: 22
	}

	public bool IsBusy
	{
		 get { } //Length: 22
	}

	public bool IsFriend
	{
		 get { } //Length: 22
	}

	public bool IsMe
	{
		 get { } //Length: 85
	}

	public bool IsOnline
	{
		 get { } //Length: 21
	}

	public bool IsPlayingThisGame
	{
		 get { } //Length: 339
	}

	public bool IsSnoozing
	{
		 get { } //Length: 22
	}

	public string Name
	{
		 get { } //Length: 170
	}

	public IEnumerable<String> NameHistory
	{
		[IteratorStateMachine(typeof(<get_NameHistory>d__27))]
		 get { } //Length: 99
	}

	public Relationship Relationship
	{
		 get { } //Length: 161
	}

	public FriendState State
	{
		 get { } //Length: 161
	}

	public int SteamLevel
	{
		 get { } //Length: 161
	}

	public Friend(SteamId steamid) { }

	public Nullable<FriendGameInfo> get_GameInfo() { }

	public bool get_IsAway() { }

	public bool get_IsBlocked() { }

	public bool get_IsBusy() { }

	public bool get_IsFriend() { }

	public bool get_IsMe() { }

	public bool get_IsOnline() { }

	public bool get_IsPlayingThisGame() { }

	public bool get_IsSnoozing() { }

	public string get_Name() { }

	[IteratorStateMachine(typeof(<get_NameHistory>d__27))]
	public IEnumerable<String> get_NameHistory() { }

	public Relationship get_Relationship() { }

	public FriendState get_State() { }

	public int get_SteamLevel() { }

	public bool GetAchievement(string statName, bool defult = false) { }

	public DateTime GetAchievementUnlockTime(string statName) { }

	[AsyncStateMachine(typeof(<GetLargeAvatarAsync>d__36))]
	public Task<Nullable`1<Image>> GetLargeAvatarAsync() { }

	[AsyncStateMachine(typeof(<GetMediumAvatarAsync>d__35))]
	public Task<Nullable`1<Image>> GetMediumAvatarAsync() { }

	public string GetRichPresence(string key) { }

	[AsyncStateMachine(typeof(<GetSmallAvatarAsync>d__34))]
	public Task<Nullable`1<Image>> GetSmallAvatarAsync() { }

	public float GetStatFloat(string statName, float defult = 0) { }

	public int GetStatInt(string statName, int defult = 0) { }

	public bool InviteToGame(string Text) { }

	public bool IsIn(SteamId group_or_room) { }

	[AsyncStateMachine(typeof(<RequestInfoAsync>d__13))]
	public Task RequestInfoAsync() { }

	[AsyncStateMachine(typeof(<RequestUserStatsAsync>d__40))]
	public Task<Boolean> RequestUserStatsAsync() { }

	public bool SendMessage(string message) { }

	public virtual string ToString() { }

}

