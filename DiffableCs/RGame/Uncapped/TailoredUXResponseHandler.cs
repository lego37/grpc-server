namespace Uncapped;

public class TailoredUXResponseHandler : UIObject, IInjectMenuDependencies
{
	private SignalRouter _signalRouter; //Field offset: 0x38
	private TailoredUXManager _tailoredUXManager; //Field offset: 0x40
	[SerializeField]
	private UXTailoringType _handledType; //Field offset: 0x48
	[SerializeField]
	private UnityEvent _activeResponse; //Field offset: 0x50
	[SerializeField]
	private UnityEvent _inactiveResponse; //Field offset: 0x58

	public TailoredUXResponseHandler() { }

	public virtual void Initialize() { }

	private void OnUXTailoringRequestReceived(UXTailoringStatusChangedSignal signal) { }

	public virtual void Release() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

