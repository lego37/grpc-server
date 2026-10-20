namespace Steamworks.Ugc;

public struct UserItemVote
{
	public bool VotedUp; //Field offset: 0x0
	public bool VotedDown; //Field offset: 0x1
	public bool VoteSkipped; //Field offset: 0x2

	internal static Nullable<UserItemVote> From(GetUserItemVoteResult_t result) { }

}

