namespace Uncapped.UI;

public class MenuPlayerModel
{
	[CompilerGenerated]
	private readonly PlayerHandleWithName <PlayerHandle>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IntKey<CosmeticItem> <BannerId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IntKey<CosmeticItem> <PortraitId>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <Rating>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly MatchmakingLeague <League>k__BackingField; //Field offset: 0x24

	public IntKey<CosmeticItem> BannerId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public MatchmakingLeague League
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public PlayerHandleWithName PlayerHandle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IntKey<CosmeticItem> PortraitId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int Rating
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public MenuPlayerModel(PlayerHandleWithName playerHandle, IntKey<CosmeticItem> bannerId, IntKey<CosmeticItem> portraitId, int rating, MatchmakingLeague league) { }

	[CompilerGenerated]
	public IntKey<CosmeticItem> get_BannerId() { }

	[CompilerGenerated]
	public MatchmakingLeague get_League() { }

	[CompilerGenerated]
	public PlayerHandleWithName get_PlayerHandle() { }

	[CompilerGenerated]
	public IntKey<CosmeticItem> get_PortraitId() { }

	[CompilerGenerated]
	public int get_Rating() { }

}

