namespace Uncapped.UI;

public class ItemPreviewerVM : ViewModel<EntitlementModel>, IInjectMenuDependencies
{
	private SignalRouter _signalRouter; //Field offset: 0x58
	[SerializeField]
	private CosmeticItemPreviewVM _cosmticItemPreviewVM; //Field offset: 0x60
	[SerializeField]
	private UnitPreviewVM _unitPreviewVM; //Field offset: 0x68
	private RarityType _rarity; //Field offset: 0x70
	private IntKey<Entitlement> _itemIntKey; //Field offset: 0x74
	private EntitlementItemType _previewItemEntitlementType; //Field offset: 0x78

	public IntKey<Entitlement> ItemIntKey
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public EntitlementItemType PreviewItemEntitlementType
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public RarityType Rarity
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public ItemPreviewerVM() { }

	private void ChangePreviewSelection(ShopPreviewItemClickedSignal source) { }

	public IntKey<Entitlement> get_ItemIntKey() { }

	public EntitlementItemType get_PreviewItemEntitlementType() { }

	public RarityType get_Rarity() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_ItemIntKey(IntKey<Entitlement> value) { }

	public void set_PreviewItemEntitlementType(EntitlementItemType value) { }

	public void set_Rarity(RarityType value) { }

}

