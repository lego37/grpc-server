namespace Steamworks.ServerList;

public abstract class Base : IDisposable
{
	[CompilerGenerated]
	private struct <RunQueryAsync>d__15 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public Base <>4__this; //Field offset: 0x20
		public float timeoutSeconds; //Field offset: 0x28
		private Stopwatch <stopwatch>5__2; //Field offset: 0x30
		private HServerListRequest <thisRequest>5__3; //Field offset: 0x38
		private TaskAwaiter <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private AppId <AppId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Action OnChanges; //Field offset: 0x18
	[CompilerGenerated]
	private Action<ServerInfo> OnResponsiveServer; //Field offset: 0x20
	public List<ServerInfo> Responsive; //Field offset: 0x28
	public List<ServerInfo> Unresponsive; //Field offset: 0x30
	internal HServerListRequest request; //Field offset: 0x38
	internal List<MatchMakingKeyValuePair> filters; //Field offset: 0x40
	internal List<Int32> watchList; //Field offset: 0x48
	internal int LastCount; //Field offset: 0x50

	public event Action OnChanges
	{
		[CompilerGenerated]
		 add { } //Length: 235
		[CompilerGenerated]
		 remove { } //Length: 235
	}

	public event Action<ServerInfo> OnResponsiveServer
	{
		[CompilerGenerated]
		 add { } //Length: 358
		[CompilerGenerated]
		 remove { } //Length: 358
	}

	public AppId AppId
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		 set { } //Length: 876
	}

	internal int Count
	{
		internal get { } //Length: 162
	}

	internal static ISteamMatchmakingServers Internal
	{
		internal get { } //Length: 153
	}

	internal bool IsRefreshing
	{
		internal get { } //Length: 182
	}

	public Base() { }

	[CompilerGenerated]
	private bool <MovePendingToUnresponsive>b__34_0(int x) { }

	[CompilerGenerated]
	private bool <UpdateResponsive>b__33_0(int x) { }

	[CompilerGenerated]
	public void add_OnChanges(Action value) { }

	[CompilerGenerated]
	public void add_OnResponsiveServer(Action<ServerInfo> value) { }

	public void AddFilter(string key, string value) { }

	public override void Cancel() { }

	public override void Dispose() { }

	[CompilerGenerated]
	public AppId get_AppId() { }

	internal int get_Count() { }

	internal static ISteamMatchmakingServers get_Internal() { }

	internal bool get_IsRefreshing() { }

	internal override MatchMakingKeyValuePair[] GetFilters() { }

	internal void InvokeChanges() { }

	internal abstract void LaunchQuery() { }

	private void MovePendingToUnresponsive() { }

	private void OnServer(ServerInfo serverInfo, bool responded) { }

	private void ReleaseQuery() { }

	[CompilerGenerated]
	public void remove_OnChanges(Action value) { }

	[CompilerGenerated]
	public void remove_OnResponsiveServer(Action<ServerInfo> value) { }

	private void Reset() { }

	[AsyncStateMachine(typeof(<RunQueryAsync>d__15))]
	public override Task<Boolean> RunQueryAsync(float timeoutSeconds = 10) { }

	[CompilerGenerated]
	public void set_AppId(AppId value) { }

	private void UpdatePending() { }

	public void UpdateResponsive() { }

}

