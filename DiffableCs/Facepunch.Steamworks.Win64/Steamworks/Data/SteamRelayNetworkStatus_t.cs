namespace Steamworks.Data;

internal struct SteamRelayNetworkStatus_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal SteamNetworkingAvailability Avail; //Field offset: 0x0
	internal int PingMeasurementInProgress; //Field offset: 0x4
	internal SteamNetworkingAvailability AvailNetworkConfig; //Field offset: 0x8
	internal SteamNetworkingAvailability AvailAnyRelay; //Field offset: 0xC
	internal Byte[] DebugMsg; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SteamRelayNetworkStatus_t() { }

	internal string DebugMsgUTF8() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

