namespace Uncapped.UI;

public class MatchmakingButtonVM : ViewModel<MatchmakingButtonModel>, IInjectMenuDependencies
{
	internal enum LockedReasonEnum
	{
		None = 0,
		InMatchmakingQueue = 1,
		InMatchmakingParty = 2,
		InCustomGameLobby = 3,
	}

	private ServiceManager _serverManager; //Field offset: 0x58
	private AccountService _accountService; //Field offset: 0x60
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x68
	private IGameSettingController _gameSettingController; //Field offset: 0x70
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0x78
	private bool _isMatching; //Field offset: 0x80
	private LockedReasonEnum _lockedReason; //Field offset: 0x84
	private bool _interactable; //Field offset: 0x88
	private int _rating; //Field offset: 0x8C
	private int _externalTeamRating; //Field offset: 0x90
	private MatchmakingLeague _league; //Field offset: 0x94
	private bool _showRatingAndLeague; //Field offset: 0x98

	public private int ExternalTeamRating
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public bool Interactable
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public bool IsLocked
	{
		 get { } //Length: 11
	}

	public bool IsMatching
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public private MatchmakingLeague League
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public LockedReasonEnum LockedReason
	{
		 get { } //Length: 7
		 set { } //Length: 209
	}

	public private int Rating
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public bool ShowRatingAndLeague
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public MatchmakingButtonVM() { }

	public int get_ExternalTeamRating() { }

	public bool get_Interactable() { }

	public bool get_IsLocked() { }

	public bool get_IsMatching() { }

	public MatchmakingLeague get_League() { }

	public LockedReasonEnum get_LockedReason() { }

	public int get_Rating() { }

	public bool get_ShowRatingAndLeague() { }

	private void JoinQueue() { }

	public void OnMapSelected() { }

	protected virtual void RefreshViewModel() { }

	private void set_ExternalTeamRating(int value) { }

	public void set_Interactable(bool value) { }

	public void set_IsMatching(bool value) { }

	private void set_League(MatchmakingLeague value) { }

	public void set_LockedReason(LockedReasonEnum value) { }

	private void set_Rating(int value) { }

	public void set_ShowRatingAndLeague(bool value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

}

