namespace Steamworks.Data;

internal struct LobbyDataUpdate_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDLobby; //Field offset: 0x0
	internal ulong SteamIDMember; //Field offset: 0x8
	internal byte Success; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static LobbyDataUpdate_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

