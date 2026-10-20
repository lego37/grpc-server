namespace Uncapped.UI;

public class SelectDeckUnitSlotGridModel
{
	[CompilerGenerated]
	private readonly int <ReplacingDeckSlotIndex>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Deck <Deck>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly DeckSlotFlags <SlotType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DeckSlotFlags <ParentSlotType>k__BackingField; //Field offset: 0x24

	public Deck Deck
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DeckSlotFlags ParentSlotType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ReplacingDeckSlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 112
	}

	public DeckSlotFlags SlotType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public SelectDeckUnitSlotGridModel(int index, Deck deck, DeckSlotFlags slotType, DeckSlotFlags parentSlotType) { }

	[CompilerGenerated]
	public Deck get_Deck() { }

	[CompilerGenerated]
	public DeckSlotFlags get_ParentSlotType() { }

	[CompilerGenerated]
	public int get_ReplacingDeckSlotIndex() { }

	[CompilerGenerated]
	public DeckSlotFlags get_SlotType() { }

}

