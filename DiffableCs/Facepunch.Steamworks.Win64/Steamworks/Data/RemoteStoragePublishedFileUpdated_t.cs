namespace Steamworks.Data;

internal struct RemoteStoragePublishedFileUpdated_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal PublishedFileId PublishedFileId; //Field offset: 0x0
	internal AppId AppID; //Field offset: 0x8
	internal ulong Unused; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static RemoteStoragePublishedFileUpdated_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

