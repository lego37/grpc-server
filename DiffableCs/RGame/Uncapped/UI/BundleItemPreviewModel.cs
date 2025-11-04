namespace Uncapped.UI;

public class BundleItemPreviewModel
{
	[CompilerGenerated]
	private bool <IsGameFeature>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private FeatureUnlockBit <FeatureItem>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private IntKey<Entitlement> <ItemEntitlement>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private uint <ItemAmount>k__BackingField; //Field offset: 0x1C

	public private FeatureUnlockBit FeatureItem
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsGameFeature
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private uint ItemAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private IntKey<Entitlement> ItemEntitlement
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public BundleItemPreviewModel(IntKey<Entitlement> entitlement, uint amount) { }

	public BundleItemPreviewModel(FeatureUnlockBit feature) { }

	[CompilerGenerated]
	public FeatureUnlockBit get_FeatureItem() { }

	[CompilerGenerated]
	public bool get_IsGameFeature() { }

	[CompilerGenerated]
	public uint get_ItemAmount() { }

	[CompilerGenerated]
	public IntKey<Entitlement> get_ItemEntitlement() { }

	[CompilerGenerated]
	private void set_FeatureItem(FeatureUnlockBit value) { }

	[CompilerGenerated]
	private void set_IsGameFeature(bool value) { }

	[CompilerGenerated]
	private void set_ItemAmount(uint value) { }

	[CompilerGenerated]
	private void set_ItemEntitlement(IntKey<Entitlement> value) { }

}

