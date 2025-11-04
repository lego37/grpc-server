namespace Uncapped;

[DisplayName("Select Cosmetic Item")]
public class SelectCosmeticItemModel : ISerializableModel
{
	public IntKey<CosmeticItem> Item; //Field offset: 0x10
	[CompilerGenerated]
	private bool <Owned>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private RarityType <Rarity>k__BackingField; //Field offset: 0x18

	public private bool Owned
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private RarityType Rarity
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public SelectCosmeticItemModel(IntKey<CosmeticItem> item) { }

	private void CacheEntitlementData() { }

	[CompilerGenerated]
	public bool get_Owned() { }

	[CompilerGenerated]
	public RarityType get_Rarity() { }

	[CompilerGenerated]
	private void set_Owned(bool value) { }

	[CompilerGenerated]
	private void set_Rarity(RarityType value) { }

}

