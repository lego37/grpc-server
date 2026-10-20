namespace Steamworks.Data;

internal struct RemoteStorageGetPublishedItemVoteDetailsResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal PublishedFileId PublishedFileId; //Field offset: 0x8
	internal int VotesFor; //Field offset: 0x10
	internal int VotesAgainst; //Field offset: 0x14
	internal int Reports; //Field offset: 0x18
	internal float FScore; //Field offset: 0x1C

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static RemoteStorageGetPublishedItemVoteDetailsResult_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

