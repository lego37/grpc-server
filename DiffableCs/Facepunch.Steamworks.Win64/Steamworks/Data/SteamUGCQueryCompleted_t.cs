namespace Steamworks.Data;

internal struct SteamUGCQueryCompleted_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong Handle; //Field offset: 0x0
	internal Result Result; //Field offset: 0x8
	internal uint NumResultsReturned; //Field offset: 0xC
	internal uint TotalMatchingResults; //Field offset: 0x10
	internal bool CachedData; //Field offset: 0x14
	internal Byte[] NextCursor; //Field offset: 0x18

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SteamUGCQueryCompleted_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

	internal string NextCursorUTF8() { }

}

