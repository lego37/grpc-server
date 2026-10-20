namespace Uncapped.UI;

[RequireComponent(typeof(AbstractBindButtonToInputAction))]
public class UIBoundButtonHotkeyText : UIObject, ICreateHandler, IInjectMenuDependencies
{
	[SerializeField]
	private TMP_Text _hotkeyText; //Field offset: 0x38
	private SignalRouter _signalRouter; //Field offset: 0x40
	private AbstractBindButtonToInputAction _bindButtonToInputAction; //Field offset: 0x48

	public UIBoundButtonHotkeyText() { }

	public virtual void Initialize() { }

	private void OnKeybindResult(HotkeyBindingResultModel _) { }

	public virtual void Release() { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private void UpdateHotkeyText() { }

}

