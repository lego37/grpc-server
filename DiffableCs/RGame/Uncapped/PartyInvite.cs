namespace Uncapped;

public class PartyInvite : IEquatable<PartyInvite>
{
	public PlayerHandleWithName Sender; //Field offset: 0x10
	public DateTime InviteExpiry; //Field offset: 0x18
	public PartyType PartyType; //Field offset: 0x20
	public GameMode GameMode; //Field offset: 0x24

	public PartyInvite(PlayerHandleWithName sender, PartyType partyType, GameMode gameMode, long unixTimeMilliseconds) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	private override bool System.IEquatable<Uncapped.PartyInvite>.Equals(PartyInvite other) { }

}

