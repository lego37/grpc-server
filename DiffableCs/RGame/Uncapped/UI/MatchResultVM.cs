namespace Uncapped.UI;

public class MatchResultVM : ViewModel<MatchResultModel>, IInjectMenuDependencies, IInjectGameDependencies
{
	internal enum RatingChangeStatus
	{
		Increase = 0,
		NoChange = 1,
		Decrease = 2,
	}

	[SerializeField]
	private GameObject _winnerIconPlayer; //Field offset: 0x58
	[SerializeField]
	private GameObject _winnerIconOpponent; //Field offset: 0x60
	[SerializeField]
	private MatchPlayerProfileVM[] _players; //Field offset: 0x68
	private GameMode _gameModeEnum; //Field offset: 0x70
	private bool _isFakePracticeVSAI; //Field offset: 0x74
	private bool _showRating; //Field offset: 0x75
	private bool _showRatingChange; //Field offset: 0x76
	private MatchmakingLeague _league; //Field offset: 0x78
	private int _rating; //Field offset: 0x7C
	private int _ratingChange; //Field offset: 0x80
	private RatingChangeStatus _ratingChangeType; //Field offset: 0x84
	private bool _showSCReward; //Field offset: 0x88
	private bool _showSCRewardEarned; //Field offset: 0x89
	private int _scRewardAmount; //Field offset: 0x8C
	private int _scAmountChange; //Field offset: 0x90
	private Simulation _simulation; //Field offset: 0x98
	private ServiceManager _serviceManager; //Field offset: 0xA0
	private SignalRouter _signalRouter; //Field offset: 0xA8
	private NavigationStack _navigationStack; //Field offset: 0xB0
	private UnitCounterClientConfig _unitCountersConfig; //Field offset: 0xB8
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0xC0

	public private GameMode GameModeEnum
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public bool IsFakePracticeVSAI
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public private MatchmakingLeague League
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private int Rating
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private int RatingChange
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private RatingChangeStatus RatingChangeType
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private int SCAmountChange
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private int SCReward
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private bool ShowRating
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool ShowRatingChange
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public private bool ShowSCReward
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool ShowSCRewardEarned
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public MatchResultVM() { }

	private int FindLocalPlayerIndex() { }

	public GameMode get_GameModeEnum() { }

	public bool get_IsFakePracticeVSAI() { }

	public MatchmakingLeague get_League() { }

	public int get_Rating() { }

	public int get_RatingChange() { }

	public RatingChangeStatus get_RatingChangeType() { }

	public int get_SCAmountChange() { }

	public int get_SCReward() { }

	public bool get_ShowRating() { }

	public bool get_ShowRatingChange() { }

	public bool get_ShowSCReward() { }

	public bool get_ShowSCRewardEarned() { }

	public virtual void Initialize() { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnContinue() { }

	private void OnPointerStartHoverUnitDeckSlot(PointerStartHoverUnitDeckSlotSignal signal) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_GameModeEnum(GameMode value) { }

	public void set_IsFakePracticeVSAI(bool value) { }

	private void set_League(MatchmakingLeague value) { }

	private void set_Rating(int value) { }

	private void set_RatingChange(int value) { }

	private void set_RatingChangeType(RatingChangeStatus value) { }

	private void set_SCAmountChange(int value) { }

	private void set_SCReward(int value) { }

	private void set_ShowRating(bool value) { }

	private void set_ShowRatingChange(bool value) { }

	private void set_ShowSCReward(bool value) { }

	private void set_ShowSCRewardEarned(bool value) { }

	private void UpdateDisplay() { }

}

