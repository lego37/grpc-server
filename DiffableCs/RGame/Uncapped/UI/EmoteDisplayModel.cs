namespace Uncapped.UI;

public class EmoteDisplayModel : IObservableModel
{
	[CompilerGenerated]
	private readonly ObservableValue<IntKey`1<CosmeticItem>> <EmoteCosmetic>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IntKey<CosmeticItem> <PortraitCosmetic>k__BackingField; //Field offset: 0x18

	public ObservableValue<IntKey`1<CosmeticItem>> EmoteCosmetic
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IntKey<CosmeticItem> PortraitCosmetic
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public EmoteDisplayModel(IntKey<CosmeticItem> emoteCosmetic, IntKey<CosmeticItem> portraitCosmetic) { }

	[CompilerGenerated]
	public ObservableValue<IntKey`1<CosmeticItem>> get_EmoteCosmetic() { }

	[CompilerGenerated]
	public IntKey<CosmeticItem> get_PortraitCosmetic() { }

	private override void Uncapped.UI.IObservableModel.Observe(IModelObserver observer) { }

	private override void Uncapped.UI.IObservableModel.Unobserve(IModelObserver observer) { }

}

