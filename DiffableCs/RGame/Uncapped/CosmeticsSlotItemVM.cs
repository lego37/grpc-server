namespace Uncapped;

public class CosmeticsSlotItemVM : ViewModel<CosmeticsSlotItemModel>, IInjectMenuDependencies
{
	private IUIObjectPool _pool; //Field offset: 0x58
	private Cosmetics _cosmetics; //Field offset: 0x60
	private IMenuFlowController _menuFlowController; //Field offset: 0x68
	[SerializeField]
	private CosmeticItemVM _equippedItemVM; //Field offset: 0x70
	public UILinkWithModel SelectCosmeticScreenLink; //Field offset: 0x78
	private IntKey<CosmeticSlot> _category; //Field offset: 0x80

	public IntKey<CosmeticSlot> Category
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public CosmeticsSlotItemVM() { }

	public IntKey<CosmeticSlot> get_Category() { }

	public void GoToSelectCosmeticScreen() { }

	public virtual void Initialize() { }

	protected virtual void RefreshViewModel() { }

	public void set_Category(IntKey<CosmeticSlot> value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

