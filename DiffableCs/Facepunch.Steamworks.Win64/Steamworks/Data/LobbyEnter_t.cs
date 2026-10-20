namespace Steamworks.Data;

internal struct LobbyEnter_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDLobby; //Field offset: 0x0
	internal uint GfChatPermissions; //Field offset: 0x8
	internal bool Locked; //Field offset: 0xC
	internal uint EChatRoomEnterResponse; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static LobbyEnter_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

