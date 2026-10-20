namespace Steamworks;

public struct Clan
{
	[CompilerGenerated]
	private sealed class <GetOfficers>d__15 : IEnumerable<Friend>, IEnumerable, IEnumerator<Friend>, IDisposable, IEnumerator
	{
		private int <>1__state; //Field offset: 0x10
		private Friend <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public Clan <>4__this; //Field offset: 0x28
		public Clan <>3__<>4__this; //Field offset: 0x30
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
		public <GetOfficers>d__15(int <>1__state) { }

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
	private struct <RequestOfficerList>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public Clan <>4__this; //Field offset: 0x20
		private CallResult<ClanOfficerListResponse_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public SteamId Id; //Field offset: 0x0

	public int ChatMemberCount
	{
		 get { } //Length: 161
	}

	public string Name
	{
		 get { } //Length: 170
	}

	public bool Official
	{
		 get { } //Length: 166
	}

	public Friend Owner
	{
		 get { } //Length: 161
	}

	public bool Public
	{
		 get { } //Length: 166
	}

	public string Tag
	{
		 get { } //Length: 170
	}

	public Clan(SteamId id) { }

	public int get_ChatMemberCount() { }

	public string get_Name() { }

	public bool get_Official() { }

	public Friend get_Owner() { }

	public bool get_Public() { }

	public string get_Tag() { }

	[IteratorStateMachine(typeof(<GetOfficers>d__15))]
	public IEnumerable<Friend> GetOfficers() { }

	[AsyncStateMachine(typeof(<RequestOfficerList>d__14))]
	public Task<Boolean> RequestOfficerList() { }

}

