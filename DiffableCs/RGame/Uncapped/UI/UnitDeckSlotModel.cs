namespace Uncapped.UI;

public class UnitDeckSlotModel : IObservableModel
{
	[CompilerGenerated]
	private readonly int <SlotIndex>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Deck <Deck>k__BackingField; //Field offset: 0x18

	public Deck Deck
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int SlotIndex
	{
		[CompilerGenerated]
		 get { } //Length: 112
	}

	public IntKey<UnitType> UnitType
	{
		 get { } //Length: 51
	}

	public UnitDeckSlotModel(int slotIndex, Deck deck) { }

	[CompilerGenerated]
	public Deck get_Deck() { }

	[CompilerGenerated]
	public int get_SlotIndex() { }

	public IntKey<UnitType> get_UnitType() { }

	private override void Uncapped.UI.IObservableModel.Observe(IModelObserver observer) { }

	private override void Uncapped.UI.IObservableModel.Unobserve(IModelObserver observer) { }

}

