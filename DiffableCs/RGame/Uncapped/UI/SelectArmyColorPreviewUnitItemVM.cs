namespace Uncapped.UI;

public class SelectArmyColorPreviewUnitItemVM : ViewModel<SelectArmyColorPreviewUnitItemModel>, IInjectMenuDependencies
{
	[SerializeField]
	private UnitVM _unitVM; //Field offset: 0x58
	[SerializeField]
	private InputActionLocalizationVM _inputActionLocalizationVM; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x70
	private InputActionReference _previousInputActionReference; //Field offset: 0x78
	private bool _isSelected; //Field offset: 0x80
	private IntKey<InputActionPanelMapping> _deckEquippedUnitInputAction; //Field offset: 0x84

	public private IntKey<InputActionPanelMapping> DeckEquippedUnitInputAction
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public bool IsSelected
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public SelectArmyColorPreviewUnitItemVM() { }

	public IntKey<InputActionPanelMapping> get_DeckEquippedUnitInputAction() { }

	public bool get_IsSelected() { }

	private void OnPerformedAction(CallbackContext context) { }

	public void OnSelect() { }

	protected virtual void RefreshViewModel() { }

	private void RegisterInputAction() { }

	public virtual void Release() { }

	private void set_DeckEquippedUnitInputAction(IntKey<InputActionPanelMapping> value) { }

	public void set_IsSelected(bool value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

	private void UnregisterPreviousInputAction() { }

}

