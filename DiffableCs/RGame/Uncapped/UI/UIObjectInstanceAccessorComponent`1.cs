namespace Uncapped.UI;

public class UIObjectInstanceAccessorComponent : MonoBehaviour, IInitializeHandler, IReleaseHandler, IInjectMenuDependencies
{
	[SerializeField]
	private T _instance; //Field offset: 0x0
	private SignalRouter _signalRouter; //Field offset: 0x0

	public UIObjectInstanceAccessorComponent`1() { }

	private void HandleUIObjectRequest(UIObjectRequestSignal<T> signal) { }

	protected void Register() { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	protected void Unregister() { }

}

