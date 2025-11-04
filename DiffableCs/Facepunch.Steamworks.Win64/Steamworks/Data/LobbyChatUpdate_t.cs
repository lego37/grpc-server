namespace Steamworks.Data;

internal struct LobbyChatUpdate_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDLobby; //Field offset: 0x0
	internal ulong SteamIDUserChanged; //Field offset: 0x8
	internal ulong SteamIDMakingChange; //Field offset: 0x10
	internal uint GfChatMemberStateChange; //Field offset: 0x18

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static LobbyChatUpdate_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

