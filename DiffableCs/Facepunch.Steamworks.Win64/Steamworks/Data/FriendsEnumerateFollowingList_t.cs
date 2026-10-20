namespace Steamworks.Data;

internal struct FriendsEnumerateFollowingList_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal UInt64[] GSteamID; //Field offset: 0x8
	internal int ResultsReturned; //Field offset: 0x10
	internal int TotalResultCount; //Field offset: 0x14

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static FriendsEnumerateFollowingList_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

