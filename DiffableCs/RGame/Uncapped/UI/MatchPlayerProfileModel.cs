namespace Uncapped.UI;

public class MatchPlayerProfileModel
{
	public string PlayerName; //Field offset: 0x10
	public uint AllianceId; //Field offset: 0x18
	public ulong SteamId; //Field offset: 0x20
	public GameMode GameMode; //Field offset: 0x28
	public int Rating; //Field offset: 0x2C
	public MatchmakingLeague League; //Field offset: 0x30
	public IntKey<CosmeticItem> Portrait; //Field offset: 0x34
	public IntKey<CosmeticItem> Banner; //Field offset: 0x38
	public Deck PlayerDeck; //Field offset: 0x40
	public bool IsAlias; //Field offset: 0x48
	public bool IsAi; //Field offset: 0x49
	public bool IsReplay; //Field offset: 0x4A

	public MatchPlayerProfileModel() { }

}

