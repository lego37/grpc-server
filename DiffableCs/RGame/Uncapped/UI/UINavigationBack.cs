namespace Uncapped.UI;

public class UINavigationBack : UIObject, INavigationStackable, IInjectMenuDependencies
{
	private IUIObjectPool _pool; //Field offset: 0x38
	private NavigationStack _navigationStack; //Field offset: 0x40

	public UINavigationBack() { }

	public override void Back() { }

	public virtual void Initialize() { }

	public virtual void Release() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

