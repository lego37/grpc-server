namespace Uncapped.UI;

public class FriendExtension
{
	public bool AliasedVersion; //Field offset: 0x10
	public FriendModel AliasedFriendModel; //Field offset: 0x18
	public bool IsAliased; //Field offset: 0x20
	public PlayerPartyStatus PartyStatus; //Field offset: 0x24
	public Region Region; //Field offset: 0x28
	public PlayerHandleWithName PlayerHandle; //Field offset: 0x30
	public ServiceHandle FrontHandle; //Field offset: 0x38
	public string Environment; //Field offset: 0x40
	public string SteamDisplayRichPresence; //Field offset: 0x48
	public GameConnectionInfo GameConnectionInfo; //Field offset: 0x50
	public IntKey<CosmeticItem> BannerId; //Field offset: 0x58
	public IntKey<CosmeticItem> PortraitId; //Field offset: 0x5C
	public GameMode GameMode; //Field offset: 0x60
	public int ExternalRating; //Field offset: 0x64
	public MatchmakingLeague League; //Field offset: 0x68

	public FriendExtension() { }

}

