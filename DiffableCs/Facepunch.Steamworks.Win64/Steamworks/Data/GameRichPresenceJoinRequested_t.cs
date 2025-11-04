namespace Steamworks.Data;

internal struct GameRichPresenceJoinRequested_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDFriend; //Field offset: 0x0
	internal Byte[] Connect; //Field offset: 0x8

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static GameRichPresenceJoinRequested_t() { }

	internal string ConnectUTF8() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

