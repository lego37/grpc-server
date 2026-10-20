namespace Uncapped.UI;

public class HotkeyBindingItemVM : ViewModel<HotkeyBindingItemModel>, IInjectMenuDependencies
{
	[SerializeField]
	private IntKey<InputActionPanelMapping> _inputKey; //Field offset: 0x58
	[SerializeField]
	private InputActionLocalizationVM _inputActionLocalizationVM; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68
	private IntKey<InputActionPanelMapping> _hotkeyInputActionIntKey; //Field offset: 0x70
	private bool _hasProperBinding; //Field offset: 0x74

	public private bool HasProperBinding
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private IntKey<InputActionPanelMapping> HotkeyInputActionIntKey
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public HotkeyBindingItemVM() { }

	public bool get_HasProperBinding() { }

	public IntKey<InputActionPanelMapping> get_HotkeyInputActionIntKey() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnHotkeyBindRequested() { }

	protected virtual void RefreshViewModel() { }

	private void set_HasProperBinding(bool value) { }

	private void set_HotkeyInputActionIntKey(IntKey<InputActionPanelMapping> value) { }

}

