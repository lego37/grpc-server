namespace Uncapped.UI;

public class UnitPreviewVM : ViewModel<UnitPreviewModel>, IInjectMenuDependencies
{
	private IUIObjectPool _uiObjectPool; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60
	private IMenuSceneManager _menuSceneManager; //Field offset: 0x68
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x70
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x78
	private Cosmetics _cosmetics; //Field offset: 0x80
	[SerializeField]
	private UnitVM _unitViewModel; //Field offset: 0x88
	[SerializeField]
	private AbilityVM _abilityVM; //Field offset: 0x90
	[SerializeField]
	private UIFunds _cost; //Field offset: 0x98
	[SerializeField]
	private UIUnitDetailsToggleField[] _toggles; //Field offset: 0xA0
	[SerializeField]
	[Tooltip("If false will use UnitDefinition.FactoryArmyColors")]
	private bool _useEquippedArmyColor; //Field offset: 0xA8
	private EntityConfig _currentUnit; //Field offset: 0xB0
	private Sprite _slotSprite; //Field offset: 0xB8
	private LocalizedString _slotName; //Field offset: 0xC0

	public private LocalizedString SlotName
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private Sprite SlotSprite
	{
		 get { } //Length: 8
		private set { } //Length: 148
	}

	public UnitPreviewVM() { }

	public LocalizedString get_SlotName() { }

	public Sprite get_SlotSprite() { }

	public void PreviewUnit(IntKey<UnitType> unit) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_SlotName(LocalizedString value) { }

	private void set_SlotSprite(Sprite value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	public void UpdateUnitInfo() { }

}

