namespace Uncapped.UI;

public class SteamIdModel : IObservableModel
{
	private AccountService _accountService; //Field offset: 0x10
	[CompilerGenerated]
	private SteamId <ID>k__BackingField; //Field offset: 0x18
	private Action _steamIdChanged; //Field offset: 0x20

	public private SteamId ID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public SteamIdModel(AccountService accountService) { }

	[CompilerGenerated]
	public SteamId get_ID() { }

	public override void Observe(IModelObserver observer) { }

	private void OnProfileDataLoaded(ProfileData profileData) { }

	[CompilerGenerated]
	private void set_ID(SteamId value) { }

	public override void Unobserve(IModelObserver observer) { }

}

