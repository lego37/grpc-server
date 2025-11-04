namespace Uncapped.UI;

public class DeckRecommendationModel
{
	[CompilerGenerated]
	private LocalizedString <DeckName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Deck <Deck>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private LocalizedString <PlayStyleTip>k__BackingField; //Field offset: 0x20
	public DeckTip[] DeckTips; //Field offset: 0x28

	public private Deck Deck
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private LocalizedString DeckName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private LocalizedString PlayStyleTip
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public DeckRecommendationModel(DeckRecommendationDefinition definition) { }

	[CompilerGenerated]
	public Deck get_Deck() { }

	[CompilerGenerated]
	public LocalizedString get_DeckName() { }

	[CompilerGenerated]
	public LocalizedString get_PlayStyleTip() { }

	[CompilerGenerated]
	private void set_Deck(Deck value) { }

	[CompilerGenerated]
	private void set_DeckName(LocalizedString value) { }

	[CompilerGenerated]
	private void set_PlayStyleTip(LocalizedString value) { }

}

