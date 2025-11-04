namespace Steamworks.Data;

public struct LobbyQuery
{
	[CompilerGenerated]
	private struct <RequestAsync>d__19 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Lobby[]> <>t__builder; //Field offset: 0x8
		public LobbyQuery <>4__this; //Field offset: 0x20
		private CallResult<LobbyMatchList_t> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal Nullable<LobbyDistanceFilter> distance; //Field offset: 0x0
	internal Dictionary<String, String> stringFilters; //Field offset: 0x8
	internal List<NumericalFilter> numericalFilters; //Field offset: 0x10
	internal Dictionary<String, Int32> nearValFilters; //Field offset: 0x18
	internal Nullable<Int32> slotsAvailable; //Field offset: 0x20
	internal Nullable<Int32> maxResults; //Field offset: 0x28

	internal void AddNumericalFilter(string key, int value, LobbyComparison compare) { }

	private void ApplyFilters() { }

	public LobbyQuery FilterDistanceClose() { }

	public LobbyQuery FilterDistanceFar() { }

	public LobbyQuery FilterDistanceWorldwide() { }

	public LobbyQuery OrderByNear(string key, int value) { }

	[AsyncStateMachine(typeof(<RequestAsync>d__19))]
	public Task<Lobby[]> RequestAsync() { }

	public LobbyQuery WithEqual(string key, int value) { }

	public LobbyQuery WithHigher(string key, int value) { }

	public LobbyQuery WithKeyValue(string key, string value) { }

	public LobbyQuery WithLower(string key, int value) { }

	public LobbyQuery WithMaxResults(int max) { }

	public LobbyQuery WithNotEqual(string key, int value) { }

	public LobbyQuery WithSlotsAvailable(int minSlots) { }

}

