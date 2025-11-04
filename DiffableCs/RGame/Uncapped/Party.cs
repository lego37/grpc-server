namespace Uncapped;

public class Party
{
	public bool IsCreator; //Field offset: 0x10
	public List<PlayerHandleWithName> Members; //Field offset: 0x18
	public PlayerHandleWithName PendingPlayerInvite; //Field offset: 0x20
	public PartyType PartyType; //Field offset: 0x28
	public DateTime PendingInviteExpiry; //Field offset: 0x30
	public int ExternalTeamRating; //Field offset: 0x38
	public bool HasPlayedMatch; //Field offset: 0x3C

	public Party(bool isCreator, PlayerHandleWithName host, PartyType partyType) { }

	public Party(bool isCreator, IEnumerable<PlayerHandleWithName> members, PartyType partyType) { }

	public void AddMember(PlayerHandleWithName member) { }

	public void AddPendingInvite(PlayerHandleWithName playerHandle, PartyType partyType, long unixTimeMilliseconds) { }

}

