namespace Uncapped.UI;

[DisplayName("Select Cosmetic Screen")]
public class SelectCosmeticModel : ISerializableModel
{
	[FormerlySerializedAs("Category")]
	public IntKey<CosmeticSlot> Slot; //Field offset: 0x10
	public FilterCosmetics Filter; //Field offset: 0x14

	public SelectCosmeticModel(IntKey<CosmeticSlot> slot, FilterCosmetics filter = 0) { }

}

