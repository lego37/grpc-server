namespace Uncapped.UI;

public class CosmeticItemPreviewVM : ViewModel<CosmeticItem>, IInjectMenuDependencies
{
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x58
	private IUIObjectPool _pool; //Field offset: 0x60
	private Cosmetics _cosmetics; //Field offset: 0x68
	private IntKey<CosmeticItem> _selectedCosmeticItem; //Field offset: 0x70
	private SelectArmyColorPreviewUnitVM _armyColorPreviewVM; //Field offset: 0x78
	[SerializeField]
	private ShowUIObject<SelectArmyColorPreviewUnitVM> _showSelectArmyColorPreviewUnit; //Field offset: 0x80
	[SerializeField]
	private SelectUnitCosmeticPreviewVM _selectedUnitCosmeticPreviewVM; //Field offset: 0x88
	[SerializeField]
	private CosmeticItemVM _equippedBannerVM; //Field offset: 0x90
	[SerializeField]
	private CosmeticItemVM _selectedBannerVM; //Field offset: 0x98
	[SerializeField]
	private CosmeticItemVM _equippedPortraitVM; //Field offset: 0xA0
	[SerializeField]
	private CosmeticItemVM _selectedPortraitVM; //Field offset: 0xA8
	[SerializeField]
	private CosmeticItemVM _selectedSprayVM; //Field offset: 0xB0
	[SerializeField]
	private EmoteDisplayVM _selectedEmoteVM; //Field offset: 0xB8
	[SerializeField]
	private CosmeticVideoPreviewVM _videoPreviewVM; //Field offset: 0xC0
	[SerializeField]
	private EntitlementVM _entitlementVM; //Field offset: 0xC8
	private LocalizedString _cosmeticItemName; //Field offset: 0xD0
	private LocalizedString _cosmeticItemDesc; //Field offset: 0xD8
	private IntKey<CosmeticSlot> _category; //Field offset: 0xE0
	private IntKey<CosmeticSlotLabel> _slotLabel; //Field offset: 0xE4
	private bool _hasVideo; //Field offset: 0xE8
	private bool _hasEmote; //Field offset: 0xE9

	public private IntKey<CosmeticSlot> Category
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public LocalizedString CosmeticItemDesc
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public LocalizedString CosmeticItemName
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public bool HasEmote
	{
		 get { } //Length: 8
		 set { } //Length: 211
	}

	public bool HasPlayable
	{
		 get { } //Length: 19
	}

	public bool HasVideo
	{
		 get { } //Length: 8
		 set { } //Length: 211
	}

	public private IntKey<CosmeticSlotLabel> SlotLabel
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public CosmeticItemPreviewVM() { }

	public IntKey<CosmeticSlot> get_Category() { }

	public LocalizedString get_CosmeticItemDesc() { }

	public LocalizedString get_CosmeticItemName() { }

	public bool get_HasEmote() { }

	public bool get_HasPlayable() { }

	public bool get_HasVideo() { }

	public IntKey<CosmeticSlotLabel> get_SlotLabel() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void PlayPreview() { }

	public void PreviewCosmeticItem(CosmeticItem item) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void ReleaseArmyColorPreviewVM() { }

	private void set_Category(IntKey<CosmeticSlot> value) { }

	public void set_CosmeticItemDesc(LocalizedString value) { }

	public void set_CosmeticItemName(LocalizedString value) { }

	public void set_HasEmote(bool value) { }

	public void set_HasVideo(bool value) { }

	private void set_SlotLabel(IntKey<CosmeticSlotLabel> value) { }

	private void SetupArmyColorPreviewVM() { }

	private void SetupPortraitAndBannerPreviewVM() { }

	private void SetupSprayPreviewVM() { }

	private void UpdateEmoteCosmeticPreviewVM() { }

	private void UpdateUnitCosmeticPreviewVM() { }

	private void UpdateVideoPreviewVM() { }

}

