namespace Uncapped.UI;

public class MenuPlayerVM : ViewModel<MenuPlayerModel>, IInjectMenuDependencies
{
	private string _name; //Field offset: 0x58
	private int _rating; //Field offset: 0x60
	private MatchmakingLeague _league; //Field offset: 0x64
	private bool _isLocalPlayer; //Field offset: 0x68
	private bool _isSteamFriend; //Field offset: 0x69
	[SerializeField]
	private CosmeticItemVM[] _bannerVMs; //Field offset: 0x70
	[SerializeField]
	private CosmeticItemVM[] _portraitVMs; //Field offset: 0x78
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x80
	private FrontServerIntegration _frontServer; //Field offset: 0x88
	private UncappedSteamFriends _steamFriends; //Field offset: 0x90

	public private bool IsLocalPlayer
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool IsSteamFriend
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private MatchmakingLeague League
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private string Name
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public private int Rating
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public MenuPlayerVM() { }

	public bool get_IsLocalPlayer() { }

	public bool get_IsSteamFriend() { }

	public MatchmakingLeague get_League() { }

	public string get_Name() { }

	public int get_Rating() { }

	protected virtual void RefreshViewModel() { }

	private void set_IsLocalPlayer(bool value) { }

	private void set_IsSteamFriend(bool value) { }

	private void set_League(MatchmakingLeague value) { }

	private void set_Name(string value) { }

	private void set_Rating(int value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

}

