namespace Steamworks.Data;

internal struct SearchForGameProgressCallback_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong LSearchID; //Field offset: 0x0
	internal Result Result; //Field offset: 0x8
	internal ulong LobbyID; //Field offset: 0xC
	internal ulong SteamIDEndedSearch; //Field offset: 0x14
	internal int SecondsRemainingEstimate; //Field offset: 0x1C
	internal int CPlayersSearching; //Field offset: 0x20

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SearchForGameProgressCallback_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

