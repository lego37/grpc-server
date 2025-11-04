namespace Uncapped.UI;

public class MatchmakingStatusPanelVM : ViewModel<MatchmakingStateModel>, IInjectMenuDependencies
{
	private ServiceManager _serverManager; //Field offset: 0x58
	private MapManager _mapManager; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68
	private IGameSettingController _gameSettingController; //Field offset: 0x70
	private UncappedSteamFriends _uncappedSteamFriends; //Field offset: 0x78
	private FrontServerIntegration _frontServerIntegration; //Field offset: 0x80
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0x88
	[SerializeField]
	private FriendVM _playerInviteFriendVM; //Field offset: 0x90
	[SerializeField]
	private FriendVM _partyMemberFriendVM; //Field offset: 0x98
	private bool _inQueue; //Field offset: 0xA0
	private GameMode _gameMode; //Field offset: 0xA4
	private bool _isFakePracticeVSAI; //Field offset: 0xA8
	private bool _showPlayerInvitePanel; //Field offset: 0xA9
	private bool _hasParty; //Field offset: 0xAA
	private MatchmakingStatus _matchmakingStatus; //Field offset: 0xAC
	private int _receivedInviteCount; //Field offset: 0xB0
	private int _inviteExpirationTime; //Field offset: 0xB4
	private int _currentSecondsInQueue; //Field offset: 0xB8
	private int _externalTeamRating; //Field offset: 0xBC

	public int CurrentSecondsInQueue
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public private int ExternalTeamRating
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public GameMode GameMode
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public bool HasParty
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public bool InQueue
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public int InviteExpirationTime
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public bool IsFakePracticeVSAI
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public MatchmakingStatus MatchmakingStatus
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public int ReceivedInviteCount
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public bool ShowPlayerInvitePanel
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public MatchmakingStatusPanelVM() { }

	public int get_CurrentSecondsInQueue() { }

	public int get_ExternalTeamRating() { }

	public GameMode get_GameMode() { }

	public bool get_HasParty() { }

	public bool get_InQueue() { }

	public int get_InviteExpirationTime() { }

	public bool get_IsFakePracticeVSAI() { }

	public MatchmakingStatus get_MatchmakingStatus() { }

	public int get_ReceivedInviteCount() { }

	public bool get_ShowPlayerInvitePanel() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnAccept() { }

	public void OnCancelClicked() { }

	public void OnDecline() { }

	protected virtual void RefreshViewModel() { }

	public void set_CurrentSecondsInQueue(int value) { }

	private void set_ExternalTeamRating(int value) { }

	public void set_GameMode(GameMode value) { }

	public void set_HasParty(bool value) { }

	public void set_InQueue(bool value) { }

	public void set_InviteExpirationTime(int value) { }

	public void set_IsFakePracticeVSAI(bool value) { }

	public void set_MatchmakingStatus(MatchmakingStatus value) { }

	public void set_ReceivedInviteCount(int value) { }

	public void set_ShowPlayerInvitePanel(bool value) { }

}

