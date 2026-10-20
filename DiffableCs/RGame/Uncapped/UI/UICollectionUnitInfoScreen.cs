namespace Uncapped.UI;

public class UICollectionUnitInfoScreen : ViewModel<CollectionUnitInfoModel>, IInjectMenuDependencies, ISerializableModelReceiver
{
	[SerializeField]
	private UnitVM _unitViewModel; //Field offset: 0x58
	[SerializeField]
	private AbilityVM _abilityVM; //Field offset: 0x60
	[SerializeField]
	private UIFunds _cost; //Field offset: 0x68
	[SerializeField]
	private UIUnitDetailsToggleField[] _toggles; //Field offset: 0x70
	private Sprite _slotSprite; //Field offset: 0x78
	private LocalizedString _slotName; //Field offset: 0x80
	private EntityConfig _currentUnit; //Field offset: 0x88
	private IUIObjectPool _uiObjectPool; //Field offset: 0x90
	private SignalRouter _signalRouter; //Field offset: 0x98
	private IMenuSceneManager _menuSceneManager; //Field offset: 0xA0
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0xA8
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0xB0

	public private LocalizedString SlotName
	{
		 get { } //Length: 8
		private set { } //Length: 128
	}

	public private Sprite SlotSprite
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public UICollectionUnitInfoScreen() { }

	public LocalizedString get_SlotName() { }

	public Sprite get_SlotSprite() { }

	public virtual void Initialize() { }

	private void OnSelectedCollectionUnit(SelectedCollectionUnitSignal signal) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void SelectNextUnit() { }

	private void SelectNextUnit(bool isPrevious) { }

	public void SelectPreviousUnit() { }

	private void set_SlotName(LocalizedString value) { }

	private void set_SlotSprite(Sprite value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private override void Uncapped.UI.ISerializableModelReceiver.UpdateModel(ISerializableModel iModel) { }

	public void UpdateUnitInfo() { }

}

