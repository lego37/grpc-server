namespace Steamworks.Data;

internal struct LobbyInvite_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDUser; //Field offset: 0x0
	internal ulong SteamIDLobby; //Field offset: 0x8
	internal ulong GameID; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static LobbyInvite_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

