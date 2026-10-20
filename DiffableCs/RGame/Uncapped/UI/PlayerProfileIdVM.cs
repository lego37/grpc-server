namespace Uncapped.UI;

public class PlayerProfileIdVM : ViewModel<PlayerProfileIdModel>, IInjectMenuDependencies
{
	private AccountService _accountService; //Field offset: 0x58
	private string _profileId; //Field offset: 0x60

	public private string ProfileID
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public PlayerProfileIdVM() { }

	public string get_ProfileID() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	private void set_ProfileID(string value) { }

}

