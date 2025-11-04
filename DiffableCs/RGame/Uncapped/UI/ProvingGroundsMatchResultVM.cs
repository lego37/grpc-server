namespace Uncapped.UI;

public class ProvingGroundsMatchResultVM : ViewModel<ProvingGroundsMatchResultModel>, IInjectMenuDependencies, IInjectGameDependencies
{
	internal enum ProvingGroundsRewardSubtitleState
	{
		Tutorial01 = 0,
		Tutorial02 = 1,
		Normal = 2,
		NormalNextUnit = 3,
		NormalUnitAcquired = 4,
		CurrencyAcquired = 5,
		FeatureUnlocked = 6,
	}

	[SerializeField]
	private ProgressBarVM _levelProgressBar; //Field offset: 0x58
	[SerializeField]
	private UIPlayerFunds _cost; //Field offset: 0x60
	[SerializeField]
	private UnitPreviewVM _unitPreviewVM; //Field offset: 0x68
	[SerializeField]
	private UIUnitDetailsToggleField[] _toggles; //Field offset: 0x70
	[SerializeField]
	private LocalizedString _processingErrorTitle; //Field offset: 0x78
	[SerializeField]
	private LocalizedString _processingErrorText; //Field offset: 0x80
	[SerializeField]
	private LocalizedString _processingErrorButton; //Field offset: 0x88
	[SerializeField]
	[Tooltip("Responses to trigger when a new item is unlocked.")]
	[UIEventConfig]
	private UIEventConfigList _onAcquireItem; //Field offset: 0x90
	private uint _currentLevel; //Field offset: 0x98
	private uint _nextLevel; //Field offset: 0x9C
	private ulong _currentWins; //Field offset: 0xA0
	private ulong _requiredWins; //Field offset: 0xA8
	private bool _showProgressSection; //Field offset: 0xB0
	private EntitlementItemType _rewardItemEntitlementType; //Field offset: 0xB4
	private uint _softCurrencyAmount; //Field offset: 0xB8
	private bool _justAcquired; //Field offset: 0xBC
	private bool _inTutorial; //Field offset: 0xBD
	private ProvingGroundsRewardScreenState _rewardScreenState; //Field offset: 0xC0
	private ProvingGroundsRewardSubtitleState _subtitleState; //Field offset: 0xC4
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0xC8
	private Cosmetics _cosmetics; //Field offset: 0xD0
	private IMenuSceneManager _menuSceneManager; //Field offset: 0xD8
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0xE0
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0xE8
	private SignalRouter _signalRouter; //Field offset: 0xF0
	private NavigationStack _navigationStack; //Field offset: 0xF8
	private MatchDataManager _matchDataManager; //Field offset: 0x100
	private IAudioManager _audioManager; //Field offset: 0x108
	private TutorialConfig _tutorialConfig; //Field offset: 0x110
	private ProgressionRewardItemRuntime _rewardItem; //Field offset: 0x118
	private ulong _previousLevelWins; //Field offset: 0x120
	private ulong _previousRequiredWins; //Field offset: 0x128
	private AudioOwner _audioOwner; //Field offset: 0x130

	public private uint CurrentLevel
	{
		 get { } //Length: 7
		private set { } //Length: 135
	}

	public private ulong CurrentWins
	{
		 get { } //Length: 8
		private set { } //Length: 136
	}

	public private bool InTutorial
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool JustAcquired
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private uint NextLevel
	{
		 get { } //Length: 7
		private set { } //Length: 135
	}

	public private ulong RequiredWins
	{
		 get { } //Length: 8
		private set { } //Length: 136
	}

	public EntitlementItemType RewardItemEntitlementType
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public private ProvingGroundsRewardScreenState RewardScreenState
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private bool ShowProgressSection
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private uint SoftCurrencyAmount
	{
		 get { } //Length: 7
		private set { } //Length: 135
	}

	public private ProvingGroundsRewardSubtitleState SubtitleState
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public ProvingGroundsMatchResultVM() { }

	public uint get_CurrentLevel() { }

	public ulong get_CurrentWins() { }

	public bool get_InTutorial() { }

	public bool get_JustAcquired() { }

	public uint get_NextLevel() { }

	public ulong get_RequiredWins() { }

	public EntitlementItemType get_RewardItemEntitlementType() { }

	public ProvingGroundsRewardScreenState get_RewardScreenState() { }

	public bool get_ShowProgressSection() { }

	public uint get_SoftCurrencyAmount() { }

	public ProvingGroundsRewardSubtitleState get_SubtitleState() { }

	private void GetReward() { }

	public void OnContinue() { }

	public void OnProgressChange(float progress) { }

	protected virtual void RefreshViewModel() { }

	private void set_CurrentLevel(uint value) { }

	private void set_CurrentWins(ulong value) { }

	private void set_InTutorial(bool value) { }

	private void set_JustAcquired(bool value) { }

	private void set_NextLevel(uint value) { }

	private void set_RequiredWins(ulong value) { }

	public void set_RewardItemEntitlementType(EntitlementItemType value) { }

	private void set_RewardScreenState(ProvingGroundsRewardScreenState value) { }

	private void set_ShowProgressSection(bool value) { }

	private void set_SoftCurrencyAmount(uint value) { }

	private void set_SubtitleState(ProvingGroundsRewardSubtitleState value) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private void UpdateDisplay() { }

	private void UpdateProgress() { }

}

