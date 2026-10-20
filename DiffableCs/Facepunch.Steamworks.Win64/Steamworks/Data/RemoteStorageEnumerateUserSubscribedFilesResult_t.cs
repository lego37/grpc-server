namespace Steamworks.Data;

internal struct RemoteStorageEnumerateUserSubscribedFilesResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal int ResultsReturned; //Field offset: 0x4
	internal int TotalResultCount; //Field offset: 0x8
	internal PublishedFileId[] GPublishedFileId; //Field offset: 0x10
	internal UInt32[] GRTimeSubscribed; //Field offset: 0x18

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static RemoteStorageEnumerateUserSubscribedFilesResult_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

