namespace Uncapped;

public class DeckRecommendationDefinition
{
	public const int NUMBER_OF_TIPS = 3; //Field offset: 0x0
	public LocalizedString DeckName; //Field offset: 0x10
	public Deck Deck; //Field offset: 0x18
	public LocalizedString PlayStyleTip; //Field offset: 0x20
	public DeckTip[] Tips; //Field offset: 0x28

	public DeckRecommendationDefinition() { }

}

