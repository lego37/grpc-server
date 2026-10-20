namespace Uncapped.UI;

public class SelectDeckUnitItemModel
{
	[CompilerGenerated]
	private readonly Deck <Deck>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <ReplaceSlotIndex>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IntKey<UnitType> <Unit>k__BackingField; //Field offset: 0x1C

	public Deck Deck
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int ReplaceSlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IntKey<UnitType> Unit
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public SelectDeckUnitItemModel(Deck deck, int replaceSlotIndex, IntKey<UnitType> unit) { }

	[CompilerGenerated]
	public Deck get_Deck() { }

	[CompilerGenerated]
	public int get_ReplaceSlotIndex() { }

	[CompilerGenerated]
	public IntKey<UnitType> get_Unit() { }

}

