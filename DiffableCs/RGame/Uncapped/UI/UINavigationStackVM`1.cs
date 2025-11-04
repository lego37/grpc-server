namespace Uncapped.UI;

public abstract class UINavigationStackVM : ViewModel<T>, INavigationStackable, IInjectMenuDependencies
{
	[SerializeField]
	private bool _acceptCloseInput; //Field offset: 0x0
	protected IUIObjectPool _pool; //Field offset: 0x0
	protected NavigationStack _navigationStack; //Field offset: 0x0

	private override bool Uncapped.INavigationStackable.AcceptCloseInput
	{
		private get { } //Length: 5
	}

	protected UINavigationStackVM`1() { }

	public override void Back() { }

	public virtual void Initialize() { }

	public virtual void Release() { }

	private override bool Uncapped.INavigationStackable.get_AcceptCloseInput() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

