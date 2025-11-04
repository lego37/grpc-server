namespace Steamworks;

public class SteamMatchmaking : SteamClientClass<SteamMatchmaking>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<LobbyInvite_t> <>9__5_0; //Field offset: 0x8
		public static Action<LobbyEnter_t> <>9__5_1; //Field offset: 0x10
		public static Action<LobbyCreated_t> <>9__5_2; //Field offset: 0x18
		public static Action<LobbyGameCreated_t> <>9__5_3; //Field offset: 0x20
		public static Action<LobbyDataUpdate_t> <>9__5_4; //Field offset: 0x28
		public static Action<LobbyChatUpdate_t> <>9__5_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal void <InstallEvents>b__5_0(LobbyInvite_t x) { }

		internal void <InstallEvents>b__5_1(LobbyEnter_t x) { }

		internal void <InstallEvents>b__5_2(LobbyCreated_t x) { }

		internal void <InstallEvents>b__5_3(LobbyGameCreated_t x) { }

		internal void <InstallEvents>b__5_4(LobbyDataUpdate_t x) { }

		internal void <InstallEvents>b__5_5(LobbyChatUpdate_t x) { }

	}

	[CompilerGenerated]
	private struct <CreateLobbyAsync>d__45 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Lobby>> <>t__builder; //Field offset: 0x8
		public int maxMembers; //Field offset: 0x20
		private CallResult<LobbyCreated_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <GetFavoriteServers>d__47 : IEnumerable<ServerInfo>, IEnumerable, IEnumerator<ServerInfo>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private ServerInfo <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x90
		private int <count>5__2; //Field offset: 0x94
		private int <i>5__3; //Field offset: 0x98

		private override ServerInfo System.Collections.Generic.IEnumerator<Steamworks.Data.ServerInfo>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 72
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 154
		}

		[DebuggerHidden]
		public <GetFavoriteServers>d__47(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ServerInfo> System.Collections.Generic.IEnumerable<Steamworks.Data.ServerInfo>.GetEnumerator() { }

		[DebuggerHidden]
		private override ServerInfo System.Collections.Generic.IEnumerator<Steamworks.Data.ServerInfo>.get_Current() { }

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
	private sealed class <GetHistoryServers>d__48 : IEnumerable<ServerInfo>, IEnumerable, IEnumerator<ServerInfo>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private ServerInfo <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x90
		private int <count>5__2; //Field offset: 0x94
		private int <i>5__3; //Field offset: 0x98

		private override ServerInfo System.Collections.Generic.IEnumerator<Steamworks.Data.ServerInfo>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 72
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 154
		}

		[DebuggerHidden]
		public <GetHistoryServers>d__48(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ServerInfo> System.Collections.Generic.IEnumerable<Steamworks.Data.ServerInfo>.GetEnumerator() { }

		[DebuggerHidden]
		private override ServerInfo System.Collections.Generic.IEnumerator<Steamworks.Data.ServerInfo>.get_Current() { }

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
	private struct <JoinLobbyAsync>d__46 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Lobby>> <>t__builder; //Field offset: 0x8
		public SteamId lobbyId; //Field offset: 0x20
		private CallResult<LobbyEnter_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private static Action<Friend, Lobby> OnLobbyInvite; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Lobby> OnLobbyEntered; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<Result, Lobby> OnLobbyCreated; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<Lobby, UInt32, UInt16, SteamId> OnLobbyGameCreated; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<Lobby> OnLobbyDataChanged; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<Lobby, Friend> OnLobbyMemberDataChanged; //Field offset: 0x28
	[CompilerGenerated]
	private static Action<Lobby, Friend> OnLobbyMemberJoined; //Field offset: 0x30
	[CompilerGenerated]
	private static Action<Lobby, Friend> OnLobbyMemberLeave; //Field offset: 0x38
	[CompilerGenerated]
	private static Action<Lobby, Friend> OnLobbyMemberDisconnected; //Field offset: 0x40
	[CompilerGenerated]
	private static Action<Lobby, Friend, Friend> OnLobbyMemberKicked; //Field offset: 0x48
	[CompilerGenerated]
	private static Action<Lobby, Friend, Friend> OnLobbyMemberBanned; //Field offset: 0x50
	[CompilerGenerated]
	private static Action<Lobby, Friend, String> OnChatMessage; //Field offset: 0x58

	public static event Action<Lobby, Friend, String> OnChatMessage
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Result, Lobby> OnLobbyCreated
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Lobby> OnLobbyDataChanged
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Lobby> OnLobbyEntered
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Lobby, UInt32, UInt16, SteamId> OnLobbyGameCreated
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Friend, Lobby> OnLobbyInvite
	{
		[CompilerGenerated]
		 add { } //Length: 391
		[CompilerGenerated]
		 remove { } //Length: 391
	}

	public static event Action<Lobby, Friend, Friend> OnLobbyMemberBanned
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Lobby, Friend> OnLobbyMemberDataChanged
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Lobby, Friend> OnLobbyMemberDisconnected
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Lobby, Friend> OnLobbyMemberJoined
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Lobby, Friend, Friend> OnLobbyMemberKicked
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Lobby, Friend> OnLobbyMemberLeave
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	internal static ISteamMatchmaking Internal
	{
		internal get { } //Length: 153
	}

	public static LobbyQuery LobbyList
	{
		 get { } //Length: 18
	}

	internal static int MaxLobbyKeyLength
	{
		internal get { } //Length: 6
	}

	public SteamMatchmaking() { }

	[CompilerGenerated]
	public static void add_OnChatMessage(Action<Lobby, Friend, String> value) { }

	[CompilerGenerated]
	public static void add_OnLobbyCreated(Action<Result, Lobby> value) { }

	[CompilerGenerated]
	public static void add_OnLobbyDataChanged(Action<Lobby> value) { }

	[CompilerGenerated]
	public static void add_OnLobbyEntered(Action<Lobby> value) { }

	[CompilerGenerated]
	public static void add_OnLobbyGameCreated(Action<Lobby, UInt32, UInt16, SteamId> value) { }

	[CompilerGenerated]
	public static void add_OnLobbyInvite(Action<Friend, Lobby> value) { }

	[CompilerGenerated]
	public static void add_OnLobbyMemberBanned(Action<Lobby, Friend, Friend> value) { }

	[CompilerGenerated]
	public static void add_OnLobbyMemberDataChanged(Action<Lobby, Friend> value) { }

	[CompilerGenerated]
	public static void add_OnLobbyMemberDisconnected(Action<Lobby, Friend> value) { }

	[CompilerGenerated]
	public static void add_OnLobbyMemberJoined(Action<Lobby, Friend> value) { }

	[CompilerGenerated]
	public static void add_OnLobbyMemberKicked(Action<Lobby, Friend, Friend> value) { }

	[CompilerGenerated]
	public static void add_OnLobbyMemberLeave(Action<Lobby, Friend> value) { }

	[AsyncStateMachine(typeof(<CreateLobbyAsync>d__45))]
	public static Task<Nullable`1<Lobby>> CreateLobbyAsync(int maxMembers = 100) { }

	internal static ISteamMatchmaking get_Internal() { }

	public static LobbyQuery get_LobbyList() { }

	internal static int get_MaxLobbyKeyLength() { }

	[IteratorStateMachine(typeof(<GetFavoriteServers>d__47))]
	public static IEnumerable<ServerInfo> GetFavoriteServers() { }

	[IteratorStateMachine(typeof(<GetHistoryServers>d__48))]
	public static IEnumerable<ServerInfo> GetHistoryServers() { }

	internal virtual bool InitializeInterface(bool server) { }

	internal static void InstallEvents() { }

	[AsyncStateMachine(typeof(<JoinLobbyAsync>d__46))]
	public static Task<Nullable`1<Lobby>> JoinLobbyAsync(SteamId lobbyId) { }

	private static void OnLobbyChatMessageRecievedAPI(LobbyChatMsg_t callback) { }

	[CompilerGenerated]
	public static void remove_OnChatMessage(Action<Lobby, Friend, String> value) { }

	[CompilerGenerated]
	public static void remove_OnLobbyCreated(Action<Result, Lobby> value) { }

	[CompilerGenerated]
	public static void remove_OnLobbyDataChanged(Action<Lobby> value) { }

	[CompilerGenerated]
	public static void remove_OnLobbyEntered(Action<Lobby> value) { }

	[CompilerGenerated]
	public static void remove_OnLobbyGameCreated(Action<Lobby, UInt32, UInt16, SteamId> value) { }

	[CompilerGenerated]
	public static void remove_OnLobbyInvite(Action<Friend, Lobby> value) { }

	[CompilerGenerated]
	public static void remove_OnLobbyMemberBanned(Action<Lobby, Friend, Friend> value) { }

	[CompilerGenerated]
	public static void remove_OnLobbyMemberDataChanged(Action<Lobby, Friend> value) { }

	[CompilerGenerated]
	public static void remove_OnLobbyMemberDisconnected(Action<Lobby, Friend> value) { }

	[CompilerGenerated]
	public static void remove_OnLobbyMemberJoined(Action<Lobby, Friend> value) { }

	[CompilerGenerated]
	public static void remove_OnLobbyMemberKicked(Action<Lobby, Friend, Friend> value) { }

	[CompilerGenerated]
	public static void remove_OnLobbyMemberLeave(Action<Lobby, Friend> value) { }

}

