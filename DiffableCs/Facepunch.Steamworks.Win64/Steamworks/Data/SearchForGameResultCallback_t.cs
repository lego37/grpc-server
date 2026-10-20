namespace Steamworks.Data;

internal struct SearchForGameResultCallback_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong LSearchID; //Field offset: 0x0
	internal Result Result; //Field offset: 0x8
	internal int CountPlayersInGame; //Field offset: 0xC
	internal int CountAcceptedGame; //Field offset: 0x10
	internal ulong SteamIDHost; //Field offset: 0x14
	internal bool FinalCallback; //Field offset: 0x1C

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SearchForGameResultCallback_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

