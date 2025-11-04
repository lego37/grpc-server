namespace Uncapped.UI;

public class NavigationStackEventListenerVM : ViewModel, IInjectMenuDependencies
{
	private NavigationStack _navigationStack; //Field offset: 0x50
	private bool _isStackEmpty; //Field offset: 0x58

	public private bool IsStackEmpty
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public NavigationStackEventListenerVM() { }

	public bool get_IsStackEmpty() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	private void OnNavigationStackCountChanged(int stackCount) { }

	public virtual void Release() { }

	private void set_IsStackEmpty(bool value) { }

}

