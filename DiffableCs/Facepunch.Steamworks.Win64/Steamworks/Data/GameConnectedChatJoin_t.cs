namespace Steamworks.Data;

internal struct GameConnectedChatJoin_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDClanChat; //Field offset: 0x0
	internal ulong SteamIDUser; //Field offset: 0x8

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static GameConnectedChatJoin_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

