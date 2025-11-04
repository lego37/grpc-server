namespace Steamworks.Data;

internal struct RemoteStorageDownloadUGCResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal ulong File; //Field offset: 0x8
	internal AppId AppID; //Field offset: 0x10
	internal int SizeInBytes; //Field offset: 0x14
	internal Byte[] PchFileName; //Field offset: 0x18
	internal ulong SteamIDOwner; //Field offset: 0x20

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static RemoteStorageDownloadUGCResult_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

	internal string PchFileNameUTF8() { }

}

