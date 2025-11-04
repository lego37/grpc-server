namespace Steamworks.Data;

internal struct RequestPlayersForGameResultCallback_t : ICallbackData
{
	public enum PlayerAcceptState_t
	{
		Unknown = 0,
		PlayerAccepted = 1,
		PlayerDeclined = 2,
	}

	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal ulong LSearchID; //Field offset: 0x4
	internal ulong SteamIDPlayerFound; //Field offset: 0xC
	internal ulong SteamIDLobby; //Field offset: 0x14
	internal PlayerAcceptState_t PlayerAcceptState; //Field offset: 0x1C
	internal int PlayerIndex; //Field offset: 0x20
	internal int TotalPlayersFound; //Field offset: 0x24
	internal int TotalPlayersAcceptedGame; //Field offset: 0x28
	internal int SuggestedTeamIndex; //Field offset: 0x2C
	internal ulong LUniqueGameID; //Field offset: 0x30

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static RequestPlayersForGameResultCallback_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

