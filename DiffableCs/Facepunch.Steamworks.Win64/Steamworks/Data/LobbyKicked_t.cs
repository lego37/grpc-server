namespace Steamworks.Data;

internal struct LobbyKicked_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDLobby; //Field offset: 0x0
	internal ulong SteamIDAdmin; //Field offset: 0x8
	internal byte KickedDueToDisconnect; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static LobbyKicked_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

