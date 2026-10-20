namespace Uncapped.UI;

public class GameFeatureUnlockVM : ViewModel<GameFeatureUnlockModel>, IInjectMenuDependencies
{
	[SerializeField]
	private GameFeatureFlags[] _requiredFeatureFlags; //Field offset: 0x58
	private AccountService _accountService; //Field offset: 0x60
	private bool _isFeatureUnlocked; //Field offset: 0x68

	public bool IsFeatureUnlocked
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public GameFeatureUnlockVM() { }

	public bool get_IsFeatureUnlocked() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public void set_IsFeatureUnlocked(bool value) { }

}

