namespace Uncapped.UI;

public class FocusFireConfirmModalVM : ViewModel<FocusFireConfirmModel>, IInjectMenuDependencies
{
	private IUIObjectPool _uiPool; //Field offset: 0x58

	public FocusFireConfirmModalVM() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnDisableFocusFireClicked() { }

	public void OnEnableFocusFireClicked() { }

	protected virtual void RefreshViewModel() { }

}

