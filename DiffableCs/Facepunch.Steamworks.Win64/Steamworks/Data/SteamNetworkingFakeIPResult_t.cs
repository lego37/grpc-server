namespace Steamworks.Data;

internal struct SteamNetworkingFakeIPResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal NetIdentity Dentity; //Field offset: 0x4
	internal uint IP; //Field offset: 0x8C
	internal UInt16[] Ports; //Field offset: 0x90

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SteamNetworkingFakeIPResult_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

