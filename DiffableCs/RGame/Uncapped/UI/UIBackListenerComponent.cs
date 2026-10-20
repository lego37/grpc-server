namespace Uncapped.UI;

public class UIBackListenerComponent : UIObject, IInjectMenuDependencies, ICreateHandler
{
	[SerializeField]
	private UnityEvent _backEventReceived; //Field offset: 0x38
	private SignalRouter _signalRouter; //Field offset: 0x40
	private SignalReceiver _receiver; //Field offset: 0x48

	public UIBackListenerComponent() { }

	public virtual void Initialize() { }

	private void OnNavigationBack(UIBackSignal signal) { }

	private void ProcessSignal(Signal signal) { }

	public virtual void Release() { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

