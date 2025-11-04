namespace Uncapped.UI;

public class FriendVM : ViewModel<FriendModel>, IInjectMenuDependencies
{
	[SerializeField]
	private EnumToLocalizedStringTransformer _onlineStatusTolocalizedString; //Field offset: 0x58
	private string _playerName; //Field offset: 0x60
	private bool _online; //Field offset: 0x68
	private bool _inGame; //Field offset: 0x69
	private FriendOnlineStatus _onlineStatus; //Field offset: 0x6C
	private bool _isBusy; //Field offset: 0x70
	private string _playerStatus; //Field offset: 0x78
	private GameMode _gameMode; //Field offset: 0x80
	private MatchmakingLeague _league; //Field offset: 0x84
	private int _externalRating; //Field offset: 0x88
	private bool _cosmeticBannerAvailable; //Field offset: 0x8C
	private bool _cosmeticPortraitAvailable; //Field offset: 0x8D
	private Texture2D _portrait; //Field offset: 0x90
	private bool _canInvite2v2; //Field offset: 0x98
	private bool _canInvite2vAI; //Field offset: 0x99
	private bool _canInvite1v1CustomGame; //Field offset: 0x9A
	private bool _canSpectate; //Field offset: 0x9B
	private bool _canViewProfile; //Field offset: 0x9C
	private bool _shouldShowFriend; //Field offset: 0x9D
	[SerializeField]
	private CosmeticItemVM[] _bannerVMs; //Field offset: 0xA0
	[SerializeField]
	private CosmeticItemVM[] _portraitVMs; //Field offset: 0xA8
	private FrontServerIntegration _frontServerIntegration; //Field offset: 0xB0
	private GameServerIntegration _gameServerIntegration; //Field offset: 0xB8
	private AccountService _accountService; //Field offset: 0xC0
	private IGameSettingController _gameSettingsController; //Field offset: 0xC8
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0xD0
	private IDeckSelector _deckSelector; //Field offset: 0xD8
	private SignalRouter _signalRouter; //Field offset: 0xE0
	private FeatureToggles _featureToggles; //Field offset: 0xE8

	public private bool CanInvite1v1CustomGame
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool CanInvite2v2
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool CanInvite2vAI
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool CanSpectate
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool CanViewProfile
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool CosmeticBannerAvailable
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool CosmeticPortraitAvailable
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private int ExternalRating
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private GameMode GameMode
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private bool InGame
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool IsBusy
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private MatchmakingLeague League
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private bool Online
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private FriendOnlineStatus OnlineStatus
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private string PlayerName
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public private string PlayerStatus
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public private Texture2D Portrait
	{
		 get { } //Length: 8
		private set { } //Length: 148
	}

	public private bool ShouldShowFriend
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public FriendVM() { }

	public bool get_CanInvite1v1CustomGame() { }

	public bool get_CanInvite2v2() { }

	public bool get_CanInvite2vAI() { }

	public bool get_CanSpectate() { }

	public bool get_CanViewProfile() { }

	public bool get_CosmeticBannerAvailable() { }

	public bool get_CosmeticPortraitAvailable() { }

	public int get_ExternalRating() { }

	public GameMode get_GameMode() { }

	public bool get_InGame() { }

	public bool get_IsBusy() { }

	public MatchmakingLeague get_League() { }

	public bool get_Online() { }

	public FriendOnlineStatus get_OnlineStatus() { }

	public string get_PlayerName() { }

	public string get_PlayerStatus() { }

	public Texture2D get_Portrait() { }

	public bool get_ShouldShowFriend() { }

	public void OnInviteTo1v1CustomGame() { }

	public void OnInviteTo2v2() { }

	public void OnInviteTo2vAI() { }

	public void OnSpectate() { }

	public void OnViewProfile() { }

	protected virtual void RefreshViewModel() { }

	private void set_CanInvite1v1CustomGame(bool value) { }

	private void set_CanInvite2v2(bool value) { }

	private void set_CanInvite2vAI(bool value) { }

	private void set_CanSpectate(bool value) { }

	private void set_CanViewProfile(bool value) { }

	private void set_CosmeticBannerAvailable(bool value) { }

	private void set_CosmeticPortraitAvailable(bool value) { }

	private void set_ExternalRating(int value) { }

	private void set_GameMode(GameMode value) { }

	private void set_InGame(bool value) { }

	private void set_IsBusy(bool value) { }

	private void set_League(MatchmakingLeague value) { }

	private void set_Online(bool value) { }

	private void set_OnlineStatus(FriendOnlineStatus value) { }

	private void set_PlayerName(string value) { }

	private void set_PlayerStatus(string value) { }

	private void set_Portrait(Texture2D value) { }

	private void set_ShouldShowFriend(bool value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

}

