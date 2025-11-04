namespace Uncapped.UI;

[IsReadOnly]
public struct SelectUnitDeckSlotSignal
{
	[CompilerGenerated]
	private readonly int <DeckSlotIndex>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Deck <Deck>k__BackingField; //Field offset: 0x8

	public Deck Deck
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int DeckSlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public SelectUnitDeckSlotSignal(int deckSlotIndex, Deck deck) { }

	[CompilerGenerated]
	public Deck get_Deck() { }

	[CompilerGenerated]
	public int get_DeckSlotIndex() { }

}

