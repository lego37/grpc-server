namespace Steamworks;

public struct PartyBeacon
{
	[CompilerGenerated]
	private struct <JoinAsync>d__7 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public PartyBeacon <>4__this; //Field offset: 0x20
		private CallResult<JoinPartyCallback_t> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal PartyBeaconID_t Id; //Field offset: 0x0

	private static ISteamParties Internal
	{
		private get { } //Length: 7
	}

	public string MetaData
	{
		 get { } //Length: 103
	}

	public SteamId Owner
	{
		 get { } //Length: 103
	}

	public void CancelReservation(SteamId steamid) { }

	public bool Destroy() { }

	private static ISteamParties get_Internal() { }

	public string get_MetaData() { }

	public SteamId get_Owner() { }

	[AsyncStateMachine(typeof(<JoinAsync>d__7))]
	public Task<String> JoinAsync() { }

	public void OnReservationCompleted(SteamId steamid) { }

}

