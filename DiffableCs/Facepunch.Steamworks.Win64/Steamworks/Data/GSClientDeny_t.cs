namespace Steamworks.Data;

internal struct GSClientDeny_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamID; //Field offset: 0x0
	internal DenyReason DenyReason; //Field offset: 0x8
	internal Byte[] OptionalText; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static GSClientDeny_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

	internal string OptionalTextUTF8() { }

}

