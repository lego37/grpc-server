namespace Steamworks.Data;

internal struct P2PSessionConnectFail_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDRemote; //Field offset: 0x0
	internal byte P2PSessionError; //Field offset: 0x8

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static P2PSessionConnectFail_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

