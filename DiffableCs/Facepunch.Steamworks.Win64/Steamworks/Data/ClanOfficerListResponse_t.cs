namespace Steamworks.Data;

internal struct ClanOfficerListResponse_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDClan; //Field offset: 0x0
	internal int COfficers; //Field offset: 0x8
	internal byte Success; //Field offset: 0xC

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static ClanOfficerListResponse_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

