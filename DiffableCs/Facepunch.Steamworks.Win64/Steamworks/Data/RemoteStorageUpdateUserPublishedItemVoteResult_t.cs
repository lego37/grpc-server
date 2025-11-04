namespace Steamworks.Data;

internal struct RemoteStorageUpdateUserPublishedItemVoteResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal PublishedFileId PublishedFileId; //Field offset: 0x8

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static RemoteStorageUpdateUserPublishedItemVoteResult_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

