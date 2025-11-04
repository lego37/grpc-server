namespace Steamworks.Data;

internal struct GetUserItemVoteResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal PublishedFileId PublishedFileId; //Field offset: 0x0
	internal Result Result; //Field offset: 0x8
	internal bool VotedUp; //Field offset: 0xC
	internal bool VotedDown; //Field offset: 0xD
	internal bool VoteSkipped; //Field offset: 0xE

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static GetUserItemVoteResult_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

