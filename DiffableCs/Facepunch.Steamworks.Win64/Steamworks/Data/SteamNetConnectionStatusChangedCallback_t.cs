namespace Steamworks.Data;

internal struct SteamNetConnectionStatusChangedCallback_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Connection Conn; //Field offset: 0x0
	internal ConnectionInfo Nfo; //Field offset: 0x8
	internal ConnectionState OldState; //Field offset: 0x2C0

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SteamNetConnectionStatusChangedCallback_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

