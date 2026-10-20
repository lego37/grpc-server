namespace Uncapped.UI;

public class MatchPlayerProfileVM : ViewModel<MatchPlayerProfileModel>, IInjectMenuDependencies
{
	[SerializeField]
	private DeckVM _playerDeck; //Field offset: 0x58
	[SerializeField]
	private CosmeticItemVM[] _portraits; //Field offset: 0x60
	[SerializeField]
	private CosmeticItemVM[] _banners; //Field offset: 0x68
	private SignalRouter _signalRouter; //Field offset: 0x70
	private AccountService _accountService; //Field offset: 0x78
	private FrontServerIntegration _frontServer; //Field offset: 0x80
	private IGameSettingController _gameSettingsController; //Field offset: 0x88
	private UncappedSteamFriends _uncappedSteamFriends; //Field offset: 0x90
	private ClientGlobalConfigDefinition _clientGlobalConfigDefinition; //Field offset: 0x98
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0xA0
	private string _playerName; //Field offset: 0xA8
	private GameMode _gameMode; //Field offset: 0xB0
	private int _playerRating; //Field offset: 0xB4
	private MatchmakingLeague _playerLeague; //Field offset: 0xB8
	private bool _canShowLeagueAndRating; //Field offset: 0xBC
	private bool _isFriend; //Field offset: 0xBD
	private bool _isReplay; //Field offset: 0xBE
	private bool _isAi; //Field offset: 0xBF
	private bool _isLocalPlayer; //Field offset: 0xC0
	private bool _canShowContextMenu; //Field offset: 0xC1
	private bool _canAddFriend; //Field offset: 0xC2
	private bool _canInviteToParty; //Field offset: 0xC3

	public private bool CanAddFriend
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool CanInviteToParty
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool CanShowContextMenu
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool CanShowLeagueAndRating
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private GameMode GameMode
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private bool IsAI
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsFriend
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsLocalPlayer
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsReplay
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public DeckVM PlayerDeckVM
	{
		 get { } //Length: 5
	}

	public private MatchmakingLeague PlayerLeague
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private string PlayerName
	{
		 get { } //Length: 8
		private set { } //Length: 148
	}

	public private int PlayerRating
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public MatchPlayerProfileVM() { }

	public void AddFriend() { }

	public void CopyDeck() { }

	public bool get_CanAddFriend() { }

	public bool get_CanInviteToParty() { }

	public bool get_CanShowContextMenu() { }

	public bool get_CanShowLeagueAndRating() { }

	public GameMode get_GameMode() { }

	public bool get_IsAI() { }

	public bool get_IsFriend() { }

	public bool get_IsLocalPlayer() { }

	public bool get_IsReplay() { }

	public DeckVM get_PlayerDeckVM() { }

	public MatchmakingLeague get_PlayerLeague() { }

	public string get_PlayerName() { }

	public int get_PlayerRating() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	private void InviteTo2PlayerParty(GameMode gameMode) { }

	public void InviteTo2v2() { }

	public void InviteTo2vAI() { }

	protected virtual void RefreshViewModel() { }

	private void set_CanAddFriend(bool value) { }

	private void set_CanInviteToParty(bool value) { }

	private void set_CanShowContextMenu(bool value) { }

	private void set_CanShowLeagueAndRating(bool value) { }

	private void set_GameMode(GameMode value) { }

	private void set_IsAI(bool value) { }

	private void set_IsFriend(bool value) { }

	private void set_IsLocalPlayer(bool value) { }

	private void set_IsReplay(bool value) { }

	private void set_PlayerLeague(MatchmakingLeague value) { }

	private void set_PlayerName(string value) { }

	private void set_PlayerRating(int value) { }

	public void ViewProfile() { }

}

