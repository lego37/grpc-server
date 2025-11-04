namespace Uncapped.UI;

public class UIObjectAccessorComponent : UIObject, IInjectMenuDependencies
{
	private SignalRouter _signalRouter; //Field offset: 0x0

	public UIObjectAccessorComponent`1() { }

	private void HandleUIObjectRequest(UIObjectRequestSignal<T> signal) { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public virtual void Release() { }

}

