namespace Steamworks.Data;

internal struct FriendsGetFollowerCount_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal ulong SteamID; //Field offset: 0x4
	internal int Count; //Field offset: 0xC

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static FriendsGetFollowerCount_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

