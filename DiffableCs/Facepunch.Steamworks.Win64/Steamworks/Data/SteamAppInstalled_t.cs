namespace Steamworks.Data;

internal struct SteamAppInstalled_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal AppId AppID; //Field offset: 0x0
	internal int InstallFolderIndex; //Field offset: 0x4

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static SteamAppInstalled_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

