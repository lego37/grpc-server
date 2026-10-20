namespace Steamworks.Data;

internal struct LobbyGameCreated_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDLobby; //Field offset: 0x0
	internal ulong SteamIDGameServer; //Field offset: 0x8
	internal uint IP; //Field offset: 0x10
	internal ushort Port; //Field offset: 0x14

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static LobbyGameCreated_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

