namespace Uncapped.UI;

[RequireComponent(typeof(AbstractBindButtonToInputAction))]
public class BoundButtonHotkeyVM : ViewModel, IInjectMenuDependencies
{
	private SignalRouter _signalRouter; //Field offset: 0x50
	private AbstractBindButtonToInputAction _bindButtonToInputAction; //Field offset: 0x58
	private string _hotkeyText; //Field offset: 0x60

	public private string HotkeyText
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public BoundButtonHotkeyVM() { }

	public virtual void Create() { }

	public string get_HotkeyText() { }

	public virtual void Initialize() { }

	private void OnKeybindResult(HotkeyBindingResultModel _) { }

	public virtual void Release() { }

	private void set_HotkeyText(string value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private void UpdateHotkeyText() { }

}

