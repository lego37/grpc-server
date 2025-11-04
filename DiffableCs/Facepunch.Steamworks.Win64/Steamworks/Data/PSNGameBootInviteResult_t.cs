namespace Steamworks.Data;

internal struct PSNGameBootInviteResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal bool GameBootInviteExists; //Field offset: 0x0
	internal ulong SteamIDLobby; //Field offset: 0x4

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static PSNGameBootInviteResult_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

