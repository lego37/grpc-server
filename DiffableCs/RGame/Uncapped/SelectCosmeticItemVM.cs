namespace Uncapped;

public class SelectCosmeticItemVM : ViewModel<SelectCosmeticItemModel>, IInjectMenuDependencies
{
	[SerializeField]
	[Tooltip("Optional VM when cosmetic item data is necessary")]
	private CosmeticItemVM _cosmeticItemVM; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Optional VM when you want entitlement bindables unique from cosmetic item bindables (useful for prefab overrides)")]
	private EntitlementVM _entitlementVM; //Field offset: 0x60
	[SerializeField]
	[Tooltip("Responses to trigger when this cosmetic is equipped.")]
	[UIEventConfig]
	private UIEventConfigList _onEquipCosmetic; //Field offset: 0x68
	private SignalRouter _signalRouter; //Field offset: 0x70
	private Cosmetics _cosmetics; //Field offset: 0x78
	private bool _isSelected; //Field offset: 0x80
	private bool _isEquipped; //Field offset: 0x81

	public bool IsEquipped
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public bool IsSelected
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public SelectCosmeticItemVM() { }

	public bool get_IsEquipped() { }

	public bool get_IsSelected() { }

	public virtual void Initialize() { }

	private void OnCosmeticsChanged(CosmeticChangedEvent changedEvent) { }

	public void OnSelect() { }

	public void OnSelectAndConfirm() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_IsEquipped(bool value) { }

	public void set_IsSelected(bool value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

