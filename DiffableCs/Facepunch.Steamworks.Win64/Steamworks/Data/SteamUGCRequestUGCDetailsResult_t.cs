namespace Steamworks.Data;

internal struct SteamUGCRequestUGCDetailsResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal SteamUGCDetails_t Details; //Field offset: 0x0
	internal bool CachedData; //Field offset: 0x88

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SteamUGCRequestUGCDetailsResult_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

