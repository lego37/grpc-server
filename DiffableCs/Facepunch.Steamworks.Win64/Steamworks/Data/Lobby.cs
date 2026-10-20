namespace Steamworks.Data;

public struct Lobby
{
	[CompilerGenerated]
	private sealed class <get_Data>d__16 : IEnumerable<KeyValuePair`2<String, String>>, IEnumerable, IEnumerator<KeyValuePair`2<String, String>>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<String, String> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		public Lobby <>4__this; //Field offset: 0x30
		public Lobby <>3__<>4__this; //Field offset: 0x38
		private int <cnt>5__2; //Field offset: 0x40
		private int <i>5__3; //Field offset: 0x44

		private override KeyValuePair<String, String> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 11
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 74
		}

		[DebuggerHidden]
		public <get_Data>d__16(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<KeyValuePair`2<String, String>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.String>>.GetEnumerator() { }

		[DebuggerHidden]
		private override KeyValuePair<String, String> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.get_Current() { }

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
	private sealed class <get_Members>d__11 : IEnumerable<Friend>, IEnumerable, IEnumerator<Friend>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private Friend <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Lobby <>4__this; //Field offset: 0x28
		public Lobby <>3__<>4__this; //Field offset: 0x30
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
		public <get_Members>d__11(int <>1__state) { }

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
	private struct <Join>d__5 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<RoomEnter> <>t__builder; //Field offset: 0x8
		public Lobby <>4__this; //Field offset: 0x20
		private CallResult<LobbyEnter_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private SteamId <Id>k__BackingField; //Field offset: 0x0

	public IEnumerable<KeyValuePair`2<String, String>> Data
	{
		[IteratorStateMachine(typeof(<get_Data>d__16))]
		 get { } //Length: 99
	}

	public internal SteamId Id
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public int MaxMembers
	{
		 get { } //Length: 161
		 set { } //Length: 175
	}

	public int MemberCount
	{
		 get { } //Length: 161
	}

	public IEnumerable<Friend> Members
	{
		[IteratorStateMachine(typeof(<get_Members>d__11))]
		 get { } //Length: 99
	}

	public Friend Owner
	{
		 get { } //Length: 161
		 set { } //Length: 176
	}

	public Lobby(SteamId id) { }

	public bool DeleteData(string key) { }

	[IteratorStateMachine(typeof(<get_Data>d__16))]
	public IEnumerable<KeyValuePair`2<String, String>> get_Data() { }

	[CompilerGenerated]
	[IsReadOnly]
	public SteamId get_Id() { }

	public int get_MaxMembers() { }

	public int get_MemberCount() { }

	[IteratorStateMachine(typeof(<get_Members>d__11))]
	public IEnumerable<Friend> get_Members() { }

	public Friend get_Owner() { }

	public string GetData(string key) { }

	public bool GetGameServer(ref uint ip, ref ushort port, ref SteamId serverId) { }

	public string GetMemberData(Friend member, string key) { }

	public bool InviteFriend(SteamId steamid) { }

	public bool IsOwnedBy(SteamId k) { }

	[AsyncStateMachine(typeof(<Join>d__5))]
	public Task<RoomEnter> Join() { }

	public void Leave() { }

	public bool Refresh() { }

	public bool SendChatBytes(Byte[] data) { }

	public bool SendChatBytesUnsafe(Byte* ptr, int length) { }

	public bool SendChatString(string message) { }

	[CompilerGenerated]
	internal void set_Id(SteamId value) { }

	public void set_MaxMembers(int value) { }

	public void set_Owner(Friend value) { }

	public bool SetData(string key, string value) { }

	public bool SetFriendsOnly() { }

	public void SetGameServer(SteamId steamServer) { }

	public void SetGameServer(string ip, ushort port) { }

	public bool SetInvisible() { }

	public bool SetJoinable(bool b) { }

	public void SetMemberData(string key, string value) { }

	public bool SetPrivate() { }

	public bool SetPublic() { }

}

