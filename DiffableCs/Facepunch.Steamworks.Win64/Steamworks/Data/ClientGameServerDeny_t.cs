namespace Steamworks.Data;

internal struct ClientGameServerDeny_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal uint AppID; //Field offset: 0x0
	internal uint GameServerIP; //Field offset: 0x4
	internal ushort GameServerPort; //Field offset: 0x8
	internal ushort Secure; //Field offset: 0xA
	internal uint Reason; //Field offset: 0xC

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static ClientGameServerDeny_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

