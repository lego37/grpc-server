namespace Steamworks.Data;

internal struct LobbyChatMsg_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDLobby; //Field offset: 0x0
	internal ulong SteamIDUser; //Field offset: 0x8
	internal byte ChatEntryType; //Field offset: 0x10
	internal uint ChatID; //Field offset: 0x14

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static LobbyChatMsg_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

