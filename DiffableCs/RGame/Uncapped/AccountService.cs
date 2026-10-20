namespace Uncapped;

public class AccountService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GrantedNewReward, Boolean> <>9__57_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <HandleNewRewards>b__57_0(GrantedNewReward r) { }

	}

	[CompilerGenerated]
	private ProfileData <ProfileCache>k__BackingField; //Field offset: 0x10
	private MatchmakingRating _matchmakingRating1v1; //Field offset: 0x18
	private MatchmakingRating _matchmakingRating2v2; //Field offset: 0x20
	private MatchmakingRating _matchmakingRating2vAI; //Field offset: 0x28
	[CompilerGenerated]
	private ServerFlags <ServerFlags>k__BackingField; //Field offset: 0x30
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0x38
	private NewPlayerDailyRewardsRuntime _newPlayerDailyRewardsRuntime; //Field offset: 0x40
	private SeasonRuntime _seasonRuntime; //Field offset: 0x48
	private SocialLinkRewardRuntime _socialLinkRewardRuntime; //Field offset: 0x50
	private StatSourceCollections _statSourceCollections; //Field offset: 0x58
	private FrontServerIntegration _frontServer; //Field offset: 0x60
	private GameServerIntegration _gameServer; //Field offset: 0x68
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x70
	private IDeckSelector _deckSelector; //Field offset: 0x78
	private FreeUnitRotationRuntime _freeUnitRotation; //Field offset: 0x80
	private Cosmetics _cosmetics; //Field offset: 0x88
	private LocalDeckStorage _localDeckStorage; //Field offset: 0x90
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x98
	private TailoredUXManager _tailoredUXManager; //Field offset: 0xA0
	private SignalRouter _signalRouter; //Field offset: 0xA8
	private ServiceEventInformation _serviceEventInformation; //Field offset: 0xB0
	private AIS_JudgeLoginData _aisJudgeLoginData; //Field offset: 0xB8
	private ABetterChoiceExperiments _experiments; //Field offset: 0xC0
	private QuestManager _questManager; //Field offset: 0xC8
	public Action<ProfileData> OnProfileDataLoaded; //Field offset: 0xD0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"oldFlags", "newFlags"}])]
	public Action<ValueTuple`2<UInt64, UInt64>> OnFeatureFlagsUpdated; //Field offset: 0xD8
	public Action<ServerFlags> OnServerFlagsUpdated; //Field offset: 0xE0
	public Action ServiceEvent; //Field offset: 0xE8
	public Action SurveyStateUpdated; //Field offset: 0xF0
	[CompilerGenerated]
	private bool <IsFirstTimeReturningPlayerLogin>k__BackingField; //Field offset: 0xF8

	public AIS_JudgeLoginData AISJudgeLoginData
	{
		 get { } //Length: 8
	}

	public ABetterChoiceExperiments Experiments
	{
		 get { } //Length: 8
	}

	public private bool IsFirstTimeReturningPlayerLogin
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private ProfileData ProfileCache
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public QuestManager QuestManager
	{
		 get { } //Length: 8
	}

	public private ServerFlags ServerFlags
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public ServiceEventInformation ServiceEventInformation
	{
		 get { } //Length: 8
	}

	public AccountService() { }

	public void ClearFirstTimeReturningPlayerLogin() { }

	public void DebugClearProgression() { }

	private void FrontServer_OnDebugClearFeatureFlags() { }

	private void FrontServer_OnDebugSetExternalRating(GameMode gameMode, int externalRating) { }

	private void FrontServer_OnFreeUnitRotationChanged(FreeUnitRotationChangedNotification message) { }

	private void FrontServer_OnLoginResponseSuccess(LoginResponse message) { }

	private void FrontServer_OnReconcileProgression(ReconcileProgressionResponse message) { }

	private void FrontServer_OnServiceEvent(ServiceEventNotification message) { }

	private void GameServer_EndOfGameResponse(EndOfGameResponse message, Error error) { }

	public AIS_JudgeLoginData get_AISJudgeLoginData() { }

	public ABetterChoiceExperiments get_Experiments() { }

	[CompilerGenerated]
	public bool get_IsFirstTimeReturningPlayerLogin() { }

	[CompilerGenerated]
	public ProfileData get_ProfileCache() { }

	public QuestManager get_QuestManager() { }

	[CompilerGenerated]
	public ServerFlags get_ServerFlags() { }

	public ServiceEventInformation get_ServiceEventInformation() { }

	public ulong GetGlobalStatValue(CriterionStat stat) { }

	public MatchmakingRating GetHighestMatchmakingRating() { }

	public UnitUnlockedFlags GetUnitUnlockedFlags(IntKey<UnitType> unitKey) { }

	private void HandleNewRewards(RepeatedField<GrantedNewReward> newRewards) { }

	private void HandleProgressionUpdate(PlayerProgression progression, ulong newFeatureFlags, StateUpdateSource updateSource) { }

	public bool HasFeatureFlag(ulong featureFlags, FeatureUnlockBit feature) { }

	public bool HasFeatureFlag(FeatureUnlockBit feature) { }

	public void Init(IMenuDependenciesProvider deps) { }

	public bool IsFeatureUnlocked(ulong featureFlags, GameFeatureFlags _) { }

	public bool IsFeatureUnlocked(GameFeatureFlags _) { }

	public bool IsUnitInFreeRotation(IntKey<UnitType> unitKey) { }

	public bool IsUnitUnlocked(IntKey<UnitType> unitKey) { }

	private void LoadProfileData(ProfileData payload) { }

	private void OnConnectionStatusChanged(ConnectionStatusSignal signal) { }

	public void SaveDeckAtIndex(Deck deck, uint index) { }

	public void SaveDecks(Deck selectedDeck, List<Deck> decks) { }

	public void SaveSelectedDeck() { }

	[CompilerGenerated]
	private void set_IsFirstTimeReturningPlayerLogin(bool value) { }

	[CompilerGenerated]
	private void set_ProfileCache(ProfileData value) { }

	[CompilerGenerated]
	private void set_ServerFlags(ServerFlags value) { }

	public bool TryGetMatchmakingRatingForGameMode(GameMode gameMode, out MatchmakingRating matchmakingRating) { }

}

