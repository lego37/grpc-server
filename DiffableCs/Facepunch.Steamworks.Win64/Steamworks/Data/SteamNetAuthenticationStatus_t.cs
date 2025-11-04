namespace Steamworks.Data;

internal struct SteamNetAuthenticationStatus_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal SteamNetworkingAvailability Avail; //Field offset: 0x0
	internal Byte[] DebugMsg; //Field offset: 0x8

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SteamNetAuthenticationStatus_t() { }

	internal string DebugMsgUTF8() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

