namespace Steamworks.Data;

internal struct P2PSessionRequest_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDRemote; //Field offset: 0x0

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static P2PSessionRequest_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

