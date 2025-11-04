namespace Uncapped.UI;

public class ValidateDeckVM : ViewModel<ValidateDeckModel>, IInjectMenuDependencies
{
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x58
	private AccountService _accountService; //Field offset: 0x60
	private bool _isDeckValid; //Field offset: 0x68

	public bool IsDeckValid
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public ValidateDeckVM() { }

	public bool get_IsDeckValid() { }

	protected virtual void RefreshViewModel() { }

	public void set_IsDeckValid(bool value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

