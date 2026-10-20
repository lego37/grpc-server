namespace Steamworks;

internal struct CallResult : INotifyCompletion
{
	private SteamAPICall_t call; //Field offset: 0x0
	private ISteamUtils utils; //Field offset: 0x0
	private bool server; //Field offset: 0x0

	public bool IsCompleted
	{
		 get { } //Length: 180
	}

	public CallResult`1(SteamAPICall_t call, bool server) { }

	public bool get_IsCompleted() { }

	internal CallResult<T> GetAwaiter() { }

	public Nullable<T> GetResult() { }

	public override void OnCompleted(Action continuation) { }

}

