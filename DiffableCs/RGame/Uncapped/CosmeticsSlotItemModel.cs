namespace Uncapped;

public class CosmeticsSlotItemModel : IObservableModel
{
	private Cosmetics _cosmetics; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IntKey<CosmeticSlot> <Category>k__BackingField; //Field offset: 0x18

	public IntKey<CosmeticSlot> Category
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CosmeticsSlotItemModel(Cosmetics cosmetics, IntKey<CosmeticSlot> category) { }

	[CompilerGenerated]
	public IntKey<CosmeticSlot> get_Category() { }

	private override void Uncapped.UI.IObservableModel.Observe(IModelObserver observer) { }

	private override void Uncapped.UI.IObservableModel.Unobserve(IModelObserver observer) { }

}

