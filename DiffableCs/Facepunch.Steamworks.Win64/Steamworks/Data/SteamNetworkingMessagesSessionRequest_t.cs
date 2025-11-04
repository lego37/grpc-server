namespace Steamworks.Data;

internal struct SteamNetworkingMessagesSessionRequest_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal NetIdentity DentityRemote; //Field offset: 0x0

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SteamNetworkingMessagesSessionRequest_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

