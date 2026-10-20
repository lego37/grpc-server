namespace Steamworks;

public class SteamFriends : SteamClientClass<SteamFriends>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<PersonaStateChange_t> <>9__4_0; //Field offset: 0x8
		public static Action<GameRichPresenceJoinRequested_t> <>9__4_1; //Field offset: 0x10
		public static Action<GameOverlayActivated_t> <>9__4_2; //Field offset: 0x18
		public static Action<GameServerChangeRequested_t> <>9__4_3; //Field offset: 0x20
		public static Action<GameLobbyJoinRequested_t> <>9__4_4; //Field offset: 0x28
		public static Action<FriendRichPresenceUpdate_t> <>9__4_5; //Field offset: 0x30
		public static Action<OverlayBrowserProtocolNavigation_t> <>9__4_6; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal void <InstallEvents>b__4_0(PersonaStateChange_t x) { }

		internal void <InstallEvents>b__4_1(GameRichPresenceJoinRequested_t x) { }

		internal void <InstallEvents>b__4_2(GameOverlayActivated_t x) { }

		internal void <InstallEvents>b__4_3(GameServerChangeRequested_t x) { }

		internal void <InstallEvents>b__4_4(GameLobbyJoinRequested_t x) { }

		internal void <InstallEvents>b__4_5(FriendRichPresenceUpdate_t x) { }

		internal void <InstallEvents>b__4_6(OverlayBrowserProtocolNavigation_t x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass64_0
	{
		public List<SteamId> steamIds; //Field offset: 0x10

		public <>c__DisplayClass64_0() { }

		internal void <GetFollowingList>b__0(ulong id) { }

	}

	[CompilerGenerated]
	private struct <CacheUserInformationAsync>d__51 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SteamId steamid; //Field offset: 0x20
		public bool nameonly; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <GetClans>d__43 : IEnumerable<Clan>, IEnumerable, IEnumerator<Clan>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private Clan <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x24

		private override Clan System.Collections.Generic.IEnumerator<Steamworks.Clan>.Current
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
		public <GetClans>d__43(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Clan> System.Collections.Generic.IEnumerable<Steamworks.Clan>.GetEnumerator() { }

		[DebuggerHidden]
		private override Clan System.Collections.Generic.IEnumerator<Steamworks.Clan>.get_Current() { }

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
	private struct <GetFollowerCount>d__63 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		public SteamId steamID; //Field offset: 0x20
		private CallResult<FriendsGetFollowerCount_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetFollowingList>d__64 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<SteamId[]> <>t__builder; //Field offset: 0x8
		private <>c__DisplayClass64_0 <>8__1; //Field offset: 0x20
		private int <resultCount>5__2; //Field offset: 0x28
		private CallResult<FriendsEnumerateFollowingList_t> <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <GetFriendsWithFlag>d__34 : IEnumerable<Friend>, IEnumerable, IEnumerator<Friend>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private Friend <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private FriendFlags flag; //Field offset: 0x24
		public FriendFlags <>3__flag; //Field offset: 0x28
		private int <i>5__2; //Field offset: 0x2C

		private override Friend System.Collections.Generic.IEnumerator<Steamworks.Friend>.Current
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
		public <GetFriendsWithFlag>d__34(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Friend> System.Collections.Generic.IEnumerable<Steamworks.Friend>.GetEnumerator() { }

		[DebuggerHidden]
		private override Friend System.Collections.Generic.IEnumerator<Steamworks.Friend>.get_Current() { }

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
	private sealed class <GetFromSource>d__42 : IEnumerable<Friend>, IEnumerable, IEnumerator<Friend>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private Friend <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private SteamId steamid; //Field offset: 0x28
		public SteamId <>3__steamid; //Field offset: 0x30
		private int <i>5__2; //Field offset: 0x38

		private override Friend System.Collections.Generic.IEnumerator<Steamworks.Friend>.Current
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
		public <GetFromSource>d__42(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Friend> System.Collections.Generic.IEnumerable<Steamworks.Friend>.GetEnumerator() { }

		[DebuggerHidden]
		private override Friend System.Collections.Generic.IEnumerator<Steamworks.Friend>.get_Current() { }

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
	private struct <GetLargeAvatarAsync>d__54 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Image>> <>t__builder; //Field offset: 0x8
		public SteamId steamid; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetMediumAvatarAsync>d__53 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Image>> <>t__builder; //Field offset: 0x8
		public SteamId steamid; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <GetPlayedWith>d__41 : IEnumerable<Friend>, IEnumerable, IEnumerator<Friend>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private Friend <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x24

		private override Friend System.Collections.Generic.IEnumerator<Steamworks.Friend>.Current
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
		public <GetPlayedWith>d__41(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Friend> System.Collections.Generic.IEnumerable<Steamworks.Friend>.GetEnumerator() { }

		[DebuggerHidden]
		private override Friend System.Collections.Generic.IEnumerator<Steamworks.Friend>.get_Current() { }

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
	private struct <GetSmallAvatarAsync>d__52 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Nullable`1<Image>> <>t__builder; //Field offset: 0x8
		public SteamId steamid; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <IsFollowing>d__62 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public SteamId steamID; //Field offset: 0x20
		private CallResult<FriendsIsFollowing_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <JoinClanChatRoom>d__66 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public SteamId chatId; //Field offset: 0x20
		private CallResult<JoinClanChatRoomCompletionResult_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static Dictionary<String, String> richPresence; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Friend, String, String> OnChatMessage; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<Friend, String, String> OnClanChatMessage; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<Friend> OnPersonaStateChange; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<Friend, String> OnGameRichPresenceJoinRequested; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<Boolean> OnGameOverlayActivated; //Field offset: 0x28
	[CompilerGenerated]
	private static Action<String, String> OnGameServerChangeRequested; //Field offset: 0x30
	[CompilerGenerated]
	private static Action<Lobby, SteamId> OnGameLobbyJoinRequested; //Field offset: 0x38
	[CompilerGenerated]
	private static Action<Friend> OnFriendRichPresenceUpdate; //Field offset: 0x40
	[CompilerGenerated]
	private static Action<String> OnOverlayBrowserProtocol; //Field offset: 0x48
	private static bool _listenForFriendsMessages; //Field offset: 0x50

	public static event Action<Friend, String, String> OnChatMessage
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Friend, String, String> OnClanChatMessage
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Friend> OnFriendRichPresenceUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Lobby, SteamId> OnGameLobbyJoinRequested
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Boolean> OnGameOverlayActivated
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Friend, String> OnGameRichPresenceJoinRequested
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<String, String> OnGameServerChangeRequested
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<String> OnOverlayBrowserProtocol
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	public static event Action<Friend> OnPersonaStateChange
	{
		[CompilerGenerated]
		 add { } //Length: 395
		[CompilerGenerated]
		 remove { } //Length: 395
	}

	internal static ISteamFriends Internal
	{
		internal get { } //Length: 153
	}

	public static bool ListenForFriendsMessages
	{
		 get { } //Length: 60
		 set { } //Length: 316
	}

	public SteamFriends() { }

	[CompilerGenerated]
	public static void add_OnChatMessage(Action<Friend, String, String> value) { }

	[CompilerGenerated]
	public static void add_OnClanChatMessage(Action<Friend, String, String> value) { }

	[CompilerGenerated]
	public static void add_OnFriendRichPresenceUpdate(Action<Friend> value) { }

	[CompilerGenerated]
	public static void add_OnGameLobbyJoinRequested(Action<Lobby, SteamId> value) { }

	[CompilerGenerated]
	public static void add_OnGameOverlayActivated(Action<Boolean> value) { }

	[CompilerGenerated]
	public static void add_OnGameRichPresenceJoinRequested(Action<Friend, String> value) { }

	[CompilerGenerated]
	public static void add_OnGameServerChangeRequested(Action<String, String> value) { }

	[CompilerGenerated]
	public static void add_OnOverlayBrowserProtocol(Action<String> value) { }

	[CompilerGenerated]
	public static void add_OnPersonaStateChange(Action<Friend> value) { }

	[AsyncStateMachine(typeof(<CacheUserInformationAsync>d__51))]
	internal static Task CacheUserInformationAsync(SteamId steamid, bool nameonly) { }

	public static void ClearRichPresence() { }

	internal static ISteamFriends get_Internal() { }

	public static bool get_ListenForFriendsMessages() { }

	public static IEnumerable<Friend> GetBlocked() { }

	[IteratorStateMachine(typeof(<GetClans>d__43))]
	public static IEnumerable<Clan> GetClans() { }

	[AsyncStateMachine(typeof(<GetFollowerCount>d__63))]
	public static Task<Int32> GetFollowerCount(SteamId steamID) { }

	[AsyncStateMachine(typeof(<GetFollowingList>d__64))]
	public static Task<SteamId[]> GetFollowingList() { }

	public static IEnumerable<Friend> GetFriends() { }

	public static IEnumerable<Friend> GetFriendsClanMembers() { }

	public static IEnumerable<Friend> GetFriendsOnGameServer() { }

	public static IEnumerable<Friend> GetFriendsRequested() { }

	public static IEnumerable<Friend> GetFriendsRequestingFriendship() { }

	[IteratorStateMachine(typeof(<GetFriendsWithFlag>d__34))]
	private static IEnumerable<Friend> GetFriendsWithFlag(FriendFlags flag) { }

	[IteratorStateMachine(typeof(<GetFromSource>d__42))]
	public static IEnumerable<Friend> GetFromSource(SteamId steamid) { }

	[AsyncStateMachine(typeof(<GetLargeAvatarAsync>d__54))]
	public static Task<Nullable`1<Image>> GetLargeAvatarAsync(SteamId steamid) { }

	[AsyncStateMachine(typeof(<GetMediumAvatarAsync>d__53))]
	public static Task<Nullable`1<Image>> GetMediumAvatarAsync(SteamId steamid) { }

	[IteratorStateMachine(typeof(<GetPlayedWith>d__41))]
	public static IEnumerable<Friend> GetPlayedWith() { }

	public static string GetRichPresence(string key) { }

	[AsyncStateMachine(typeof(<GetSmallAvatarAsync>d__52))]
	public static Task<Nullable`1<Image>> GetSmallAvatarAsync(SteamId steamid) { }

	internal virtual bool InitializeInterface(bool server) { }

	internal void InstallEvents() { }

	[AsyncStateMachine(typeof(<IsFollowing>d__62))]
	public static Task<Boolean> IsFollowing(SteamId steamID) { }

	[AsyncStateMachine(typeof(<JoinClanChatRoom>d__66))]
	public static Task<Boolean> JoinClanChatRoom(SteamId chatId) { }

	private static void OnFriendChatMessage(GameConnectedFriendChatMsg_t data) { }

	private static void OnGameConnectedClanChatMessage(GameConnectedClanChatMsg_t data) { }

	public static void OpenGameInviteOverlay(SteamId lobby) { }

	public static void OpenOverlay(string type) { }

	public static void OpenStoreOverlay(AppId id, OverlayToStoreFlag overlayToStoreFlag = 0) { }

	public static void OpenUserOverlay(SteamId id, string type) { }

	public static void OpenWebOverlay(string url, bool modal = false) { }

	public static bool RegisterProtocolInOverlayBrowser(string protocol) { }

	[CompilerGenerated]
	public static void remove_OnChatMessage(Action<Friend, String, String> value) { }

	[CompilerGenerated]
	public static void remove_OnClanChatMessage(Action<Friend, String, String> value) { }

	[CompilerGenerated]
	public static void remove_OnFriendRichPresenceUpdate(Action<Friend> value) { }

	[CompilerGenerated]
	public static void remove_OnGameLobbyJoinRequested(Action<Lobby, SteamId> value) { }

	[CompilerGenerated]
	public static void remove_OnGameOverlayActivated(Action<Boolean> value) { }

	[CompilerGenerated]
	public static void remove_OnGameRichPresenceJoinRequested(Action<Friend, String> value) { }

	[CompilerGenerated]
	public static void remove_OnGameServerChangeRequested(Action<String, String> value) { }

	[CompilerGenerated]
	public static void remove_OnOverlayBrowserProtocol(Action<String> value) { }

	[CompilerGenerated]
	public static void remove_OnPersonaStateChange(Action<Friend> value) { }

	public static bool RequestUserInformation(SteamId steamid, bool nameonly = true) { }

	public static bool SendClanChatRoomMessage(SteamId chatId, string message) { }

	public static void set_ListenForFriendsMessages(bool value) { }

	public static void SetPlayedWith(SteamId steamid) { }

	public static bool SetRichPresence(string key, string value) { }

}

