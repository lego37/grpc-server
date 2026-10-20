namespace Uncapped.UI;

public class PlayerProfileIdModel : IObservableModel
{
	private AccountService _accountService; //Field offset: 0x10
	[CompilerGenerated]
	private string <ID>k__BackingField; //Field offset: 0x18
	private Action _profileIdChanged; //Field offset: 0x20

	public private string ID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public PlayerProfileIdModel(AccountService accountService) { }

	[CompilerGenerated]
	public string get_ID() { }

	public override void Observe(IModelObserver observer) { }

	private void OnProfileDataLoaded(ProfileData profileData) { }

	[CompilerGenerated]
	private void set_ID(string value) { }

	public override void Unobserve(IModelObserver observer) { }

}

