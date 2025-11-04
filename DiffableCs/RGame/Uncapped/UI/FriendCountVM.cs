namespace Uncapped.UI;

public class FriendCountVM : ViewModel<FriendCountModel>, IInjectMenuDependencies
{
	private UncappedSteamFriends _steamFriends; //Field offset: 0x58
	private FrontServerIntegration _frontServerIntegration; //Field offset: 0x60
	private int _friendCountOnline; //Field offset: 0x68
	private int _friendCountPlaying; //Field offset: 0x6C

	public private int FriendCountOnline
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private int FriendCountPlaying
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public FriendCountVM() { }

	public int get_FriendCountOnline() { }

	public int get_FriendCountPlaying() { }

	public virtual void Initialize() { }

	protected virtual void RefreshViewModel() { }

	private void set_FriendCountOnline(int value) { }

	private void set_FriendCountPlaying(int value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

