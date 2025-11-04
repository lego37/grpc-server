namespace Steamworks.Data;

internal struct ComputeNewPlayerCompatibilityResult_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal int CPlayersThatDontLikeCandidate; //Field offset: 0x4
	internal int CPlayersThatCandidateDoesntLike; //Field offset: 0x8
	internal int CClanPlayersThatDontLikeCandidate; //Field offset: 0xC
	internal ulong SteamIDCandidate; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static ComputeNewPlayerCompatibilityResult_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

