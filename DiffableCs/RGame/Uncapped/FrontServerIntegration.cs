namespace Uncapped;

public class FrontServerIntegration : ServiceIntegration<FrontClientConsumer, FrontServerConsumer, FrontServiceClient>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<DynamicArmyConfig> <>9__209_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <CreateDebugGame>b__209_2(DynamicArmyConfig da1, DynamicArmyConfig da2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass209_0
	{
		public GameModeConfig gameModeConfig; //Field offset: 0x10
		public FrontServerIntegration <>4__this; //Field offset: 0x18
		public bool createLocalPlayer; //Field offset: 0x20
		public ArmyConfig[] aiArmyConfigs; //Field offset: 0x28
		public Action<AsyncOperationHandle`1<Object>> <>9__1; //Field offset: 0x30

		public <>c__DisplayClass209_0() { }

		internal void <CreateDebugGame>b__0() { }

		internal void <CreateDebugGame>b__1(AsyncOperationHandle<Object> handle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass210_0
	{
		public GameModeConfig gameModeConfig; //Field offset: 0x10
		public FrontServerIntegration <>4__this; //Field offset: 0x18
		public GameMode gameMode; //Field offset: 0x20
		public Action<AsyncOperationHandle`1<Object>> <>9__1; //Field offset: 0x28

		public <>c__DisplayClass210_0() { }

		internal void <CreateGame>b__0() { }

		internal void <CreateGame>b__1(AsyncOperationHandle<Object> _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass211_0
	{
		public GameModeConfig gameModeConfig; //Field offset: 0x10
		public FrontServerIntegration <>4__this; //Field offset: 0x18
		public GameMode gameMode; //Field offset: 0x20
		public Action<AsyncOperationHandle`1<Object>> <>9__1; //Field offset: 0x28

		public <>c__DisplayClass211_0() { }

		internal void <JoinMatchmakingQueue>b__0() { }

		internal void <JoinMatchmakingQueue>b__1(AsyncOperationHandle<Object> handle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass212_0
	{
		public GameModeConfig gameModeConfig; //Field offset: 0x10
		public FrontServerIntegration <>4__this; //Field offset: 0x18
		public PlayerHandle playerHandle; //Field offset: 0x20
		public ServiceHandle frontHandle; //Field offset: 0x28
		public Action<AsyncOperationHandle`1<Object>> <>9__1; //Field offset: 0x30

		public <>c__DisplayClass212_0() { }

		internal void <InvitePlayerTo1v1ChallengeGameRequest>b__0() { }

		internal void <InvitePlayerTo1v1ChallengeGameRequest>b__1(AsyncOperationHandle<Object> handle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass213_0
	{
		public GameModeConfig gameModeConfig; //Field offset: 0x10
		public FrontServerIntegration <>4__this; //Field offset: 0x18
		public ArmyConfig[] armyConfigs; //Field offset: 0x20
		public PlayerHandle playerHandle; //Field offset: 0x28
		public ServiceHandle frontHandle; //Field offset: 0x30
		public Action<AsyncOperationHandle`1<Object>> <>9__1; //Field offset: 0x38

		public <>c__DisplayClass213_0() { }

		internal void <InvitePlayerToDebug2VAIGameRequest>b__0() { }

		internal void <InvitePlayerToDebug2VAIGameRequest>b__1(AsyncOperationHandle<Object> handle) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass214_0
	{
		public GameModeConfig gameModeConfig; //Field offset: 0x10
		public FrontServerIntegration <>4__this; //Field offset: 0x18
		public GameMode gameMode; //Field offset: 0x20
		public Action<AsyncOperationHandle`1<Object>> <>9__1; //Field offset: 0x28

		public <>c__DisplayClass214_0() { }

		internal void <JoinMatchmakingQueueAsParty>b__0() { }

		internal void <JoinMatchmakingQueueAsParty>b__1(AsyncOperationHandle<Object> handle) { }

	}

	[CompilerGenerated]
	private struct <SteamLoginAsync>d__221 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public FrontServerIntegration <>4__this; //Field offset: 0x28
		public Deck deck; //Field offset: 0x30
		public StaticGameData staticGameData; //Field offset: 0x38
		public Cosmetics cosmetics; //Field offset: 0x40
		public ClientConfig clientConfig; //Field offset: 0x48
		private FrontServiceClient <clientConnectionDuringTicket>5__2; //Field offset: 0x50
		private Task<AuthTicket> <authTicket>5__3; //Field offset: 0x58
		private TaskAwaiter <>u__1; //Field offset: 0x60
		private TaskAwaiter<AuthTicket> <>u__2; //Field offset: 0x68

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly String[] _configFileLocations; //Field offset: 0x88
	private VersionResponse _frontVersionResponse; //Field offset: 0x90
	private List<EnvironmentConfig> _environmentList; //Field offset: 0x98
	private List<EnvironmentConfig> _inaccessibleEnvironments; //Field offset: 0xA0
	private bool _clientVersionOk; //Field offset: 0xA8
	private bool _gameVersionAvailable; //Field offset: 0xA9
	private ServiceHandle _frontHandle; //Field offset: 0xB0
	private string _environmentName; //Field offset: 0xB8
	private string _environmentNameWithRegion; //Field offset: 0xC0
	private int _steamLoginRetryBackoff; //Field offset: 0xC8
	private bool _isLoggedIn; //Field offset: 0xCC
	private bool _isLoggingIn; //Field offset: 0xCD
	[CompilerGenerated]
	private Error <LastLoginError>k__BackingField; //Field offset: 0xD0
	private bool _nameRestrictedRegion; //Field offset: 0xD4
	private GameServerIntegration _gameServerIntegration; //Field offset: 0xD8
	private string _currentPlayerName; //Field offset: 0xE0
	private string _inputGameName; //Field offset: 0xE8
	private PlayerGameHandle _playerGameHandle; //Field offset: 0xF0
	[CompilerGenerated]
	private PlayerSessionHandle <FrontSessionHandle>k__BackingField; //Field offset: 0xF8
	private LoginResponse _pendingLoginResponse; //Field offset: 0x100
	private bool _pendingJudgeLogin; //Field offset: 0x108
	public Action LoginSuccess; //Field offset: 0x110
	[CompilerGenerated]
	private ConnectionStatus <ConnectionStatus>k__BackingField; //Field offset: 0x118
	private List<MatchmakingPartyMember> _partyMembers; //Field offset: 0x120
	private bool _inMatchmakingQueue; //Field offset: 0x128
	public Action OnProcessEnvironmentList; //Field offset: 0x130
	private bool _matchmakingGame; //Field offset: 0x138
	private int _pendingInviteResponseRequests; //Field offset: 0x13C
	private int _pendingMatchmakingRequests; //Field offset: 0x140
	private int _pendingReconcileProgressionRequests; //Field offset: 0x144
	private GameMode _localMatchmakingGameMode; //Field offset: 0x148
	private bool _localIsInMatchmaking; //Field offset: 0x14C
	private GameMode _matchmakingGameMode; //Field offset: 0x150
	private DateTime _timeEnteredQueue; //Field offset: 0x158
	private DateTime _serverTimeAtLogin; //Field offset: 0x160
	private float _realtimeAtServerLogin; //Field offset: 0x168
	[CompilerGenerated]
	private GameConnectionInfo <CrossSessionGameConnectionInfo>k__BackingField; //Field offset: 0x170
	private Party _party; //Field offset: 0x178
	private LinkedList<PartyInvite> _partyInvites; //Field offset: 0x180
	private MatchmakingStatus _matchmakingStatus; //Field offset: 0x188
	[CompilerGenerated]
	private CustomGameLobby <CustomGameLobby>k__BackingField; //Field offset: 0x190
	private GameMode _lastCustomGameMode; //Field offset: 0x198
	public Action<Error> LobbyCreated; //Field offset: 0x1A0
	public Action<Error> UpdateLobbyStateResponse; //Field offset: 0x1A8
	public Action LobbyStateUpdated; //Field offset: 0x1B0
	public Action<InvitePlayerToPartyResponse, Error> InvitePlayerToPartyResponse; //Field offset: 0x1B8
	public Action<Error> CustomGameCreated; //Field offset: 0x1C0
	public Action<LobbyCloseType> LobbyClosed; //Field offset: 0x1C8
	public Action<GameConfig> MenuGameConfigUpdated; //Field offset: 0x1D0
	private DebugInfoUpdate _debugInfoUpdate; //Field offset: 0x1D8
	public Action<LoginResponse> ProcessLoginResponseSuccess; //Field offset: 0x1E0
	public Action MatchmakingStateChange; //Field offset: 0x1E8
	public Action<ServiceEventNotification> ServiceEvent; //Field offset: 0x1F0
	public Action<FreeUnitRotationChangedNotification> FreeUnitRotationChanged; //Field offset: 0x1F8
	public Action<ReconcileProgressionResponse> ReconcileProgression; //Field offset: 0x200
	public Action<JudgeLoginData> JudgeLogin; //Field offset: 0x208
	private SignalRouter _signalRouter; //Field offset: 0x210
	private SteamGameRichPresenceJoinRequestedSignal _lastPresenceJoinRequested; //Field offset: 0x218
	private IDeckSelector _deckSelector; //Field offset: 0x230
	private GlobalConfigDefinition _globalConfigDefinition; //Field offset: 0x238
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x240
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x248
	private Cosmetics _cosmetics; //Field offset: 0x250
	private AccountService _accountService; //Field offset: 0x258
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0x260
	private TelemetryDataProvider _telemetryDataProvider; //Field offset: 0x268
	private IMainStateProvider _mainStateProvider; //Field offset: 0x270
	public Action<GameMode, Int32> OnDebugSetExternalRating; //Field offset: 0x278
	private GameMode _lastPartyInviteRequestGameMode; //Field offset: 0x280

	public private ConnectionStatus ConnectionStatus
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private GameConnectionInfo CrossSessionGameConnectionInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public GameMode CurrentMatchmakingGameMode
	{
		 get { } //Length: 23
	}

	public private CustomGameLobby CustomGameLobby
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public string DisplayName
	{
		 get { } //Length: 44
	}

	public string EnvironmentName
	{
		 get { } //Length: 8
	}

	public string EnvironmentNameWithRegion
	{
		 get { } //Length: 8
	}

	public PartyInvite FirstPartyInvite
	{
		 get { } //Length: 126
	}

	public private PlayerSessionHandle FrontSessionHandle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public bool HasSentPendingCustomGameInvite
	{
		 get { } //Length: 138
	}

	public bool InMatchmakingQueue
	{
		 get { } //Length: 25
	}

	public bool IsLoggedIn
	{
		 get { } //Length: 8
	}

	public bool IsLoggingIn
	{
		 get { } //Length: 8
	}

	public bool IsMatchmakingGame
	{
		 get { } //Length: 8
	}

	public private Error LastLoginError
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public GameMode LastPartyInviteRequestGameMode
	{
		 get { } //Length: 7
	}

	public GameMode LastRecordedMatchmakingGameMode
	{
		 get { } //Length: 7
	}

	public LobbyStatus LobbyStatus
	{
		 get { } //Length: 43
	}

	public MatchmakingStatus MatchmakingStatus
	{
		 get { } //Length: 7
	}

	public bool NameRestrictedRegion
	{
		 get { } //Length: 8
	}

	public Party Party
	{
		 get { } //Length: 8
	}

	public List<MatchmakingPartyMember> PartyMembers
	{
		 get { } //Length: 8
	}

	public int PendingPartyInviteCount
	{
		 get { } //Length: 68
	}

	public Region Region
	{
		 get { } //Length: 84
	}

	public virtual string ServiceName
	{
		 get { } //Length: 49
	}

	private bool ShouldDeleteProfileBeforeLogin
	{
		private get { } //Length: 3
	}

	protected virtual bool ShouldProcessDelayedMessages
	{
		 get { } //Length: 88
	}

	public DateTime TimeEnteredQueue
	{
		 get { } //Length: 8
	}

	public FrontServerIntegration() { }

	[CompilerGenerated]
	private bool <ProcessLobbyStateNotification>b__344_0(LobbyMember member) { }

	[CompilerGenerated]
	private void <SubscribeToOptionChanges>b__204_0(bool value) { }

	[CompilerGenerated]
	private void <SubscribeToOptionChanges>b__204_1(bool value) { }

	private string BuildFrontAddressFromAPI() { }

	private GameData BuildGameData(GameModeConfig gameModeConfig, MapMeta mapMeta, GameSceneSO primarySceneOverride = null) { }

	private FrontServerConsumer BuildNewBIClientWalletTelemetryMessage(SteamDigitalCurrencyType currencyType, int prevCurrencyBalance, int currencyChange, WalletEventReason reason) { }

	public void CancelInviteToPartyRequest(PlayerHandle playerHandle) { }

	public void CheckClientVersion() { }

	protected virtual void CleanupServiceConnection() { }

	private void ClearABTestPracticeVsAIInitiationFlag() { }

	public void ClearCrossSessionGameConnectionInfo() { }

	public void ClearCrossSessionGameConnectionInfoFromServer() { }

	protected virtual void ClearServiceMessages() { }

	public void CommandCheckVersion(CommandArg[] _) { }

	public void CommandDebugABPGBotDifficultyGroup(CommandArg[] args) { }

	public void CommandDebugABPGProgressionGroup(CommandArg[] args) { }

	public void CommandDebugAddJudgeTiming(CommandArg[] args) { }

	public void CommandDebugAddStatSource(CommandArg[] args) { }

	public void CommandDebugClearFeatureFlags(CommandArg[] _) { }

	public void CommandDebugClearMatchmakingRating(CommandArg[] args) { }

	public void CommandDebugClearProgression(CommandArg[] _) { }

	public void CommandDebugClearSurveyStatus(CommandArg[] _) { }

	public void CommandDebugCompleteAllQuests(CommandArg[] _) { }

	public void CommandDebugForceABBattlePassXPMultiplier(CommandArg[] args) { }

	public void CommandDebugForceABLosingBotInPGProbability(CommandArg[] args) { }

	public void CommandDebugForceABLosingBotPostPGGroup(CommandArg[] args) { }

	public void CommandDebugForceABQuestGroup(CommandArg[] args) { }

	public void CommandDebugForceABShowIntelBarAtStart(CommandArg[] args) { }

	public void CommandDebugForceABShowPractice(CommandArg[] args) { }

	public void CommandDebugForceDailyLoginRewardGrant(CommandArg[] _) { }

	public void CommandDebugForceGrantQuests(CommandArg[] args) { }

	public void CommandDebugForceServerBasedDisconnect(CommandArg[] args) { }

	private void CommandDebugModifyStatSource(CommandArg[] args, DebugModifyStatType modificationType) { }

	public void CommandDebugResetTwitchDrops(CommandArg[] _) { }

	public void CommandDebugSetABTestPostGradLosingBotProb(CommandArg[] args) { }

	public void CommandDebugSetExternalRating(CommandArg[] args) { }

	public void CommandDebugSetFeatureFlag(CommandArg[] args) { }

	public void CommandDebugSetMatchmakingRating(CommandArg[] args) { }

	public void CommandDebugSetServerTimeTravel(CommandArg[] args) { }

	public void CommandDebugSetStatSource(CommandArg[] args) { }

	public void CommandFakeTwitchDrop(CommandArg[] args) { }

	public void CommandForceMatchmakingBatch(CommandArg[] _) { }

	public void CommandGetEnvironments(CommandArg[] _) { }

	public void CommandJudgePayRequest(CommandArg[] args) { }

	public void CommandReconcileProgression(CommandArg[] _) { }

	public void CommandReconnectToService(CommandArg[] _) { }

	public void CommandReportPayNotification(CommandArg[] args) { }

	public void CommandSendBISampleClientTelemetry(CommandArg[] _) { }

	public void CommandSetPlayerName(CommandArg[] args) { }

	public void CommandSetSteamAliased(CommandArg[] args) { }

	protected virtual bool ConnectionRequirementsMet() { }

	public void CreateAIHostedDebugGame(GameModeConfig gameModeConfig) { }

	public CreateLobbyRequest CreateCustomGameLobby(GameMode gameMode) { }

	public void CreateDebugAIGame(GameModeConfig gameModeConfig, ArmyConfig[] aiArmyConfigs) { }

	private void CreateDebugGame(GameModeConfig gameModeConfig, bool createLocalPlayer, ArmyConfig[] aiArmyConfigs) { }

	public void CreateGame(IGameSettingController gameSettingController, GameMode gameMode) { }

	public void CreateLocalDebugGame(GameModeConfig gameModeConfig) { }

	public void DeclineAllPartyInvites() { }

	public void DisbandParty() { }

	public void DispatchBIClientTelemetryFromReward(Reward grantedReward, ref int prevCurrencyBalance, WalletEventReason reason, SteamDigitalCurrencyType currencyType) { }

	public bool DoesVersionMatch() { }

	public void EnteredCustomLobby() { }

	public void FakeRandomErrors(CommandArg[] args) { }

	private void FinalizeLoginResponse() { }

	private PartyInvite FindExistingPartyInvite(PlayerHandleWithName player) { }

	public void ForceMatchmakingBatch() { }

	public bool GameVersionMatch() { }

	[CompilerGenerated]
	public ConnectionStatus get_ConnectionStatus() { }

	[CompilerGenerated]
	public GameConnectionInfo get_CrossSessionGameConnectionInfo() { }

	public GameMode get_CurrentMatchmakingGameMode() { }

	[CompilerGenerated]
	public CustomGameLobby get_CustomGameLobby() { }

	public string get_DisplayName() { }

	public string get_EnvironmentName() { }

	public string get_EnvironmentNameWithRegion() { }

	public PartyInvite get_FirstPartyInvite() { }

	[CompilerGenerated]
	public PlayerSessionHandle get_FrontSessionHandle() { }

	public bool get_HasSentPendingCustomGameInvite() { }

	public bool get_InMatchmakingQueue() { }

	public bool get_IsLoggedIn() { }

	public bool get_IsLoggingIn() { }

	public bool get_IsMatchmakingGame() { }

	[CompilerGenerated]
	public Error get_LastLoginError() { }

	public GameMode get_LastPartyInviteRequestGameMode() { }

	public GameMode get_LastRecordedMatchmakingGameMode() { }

	public LobbyStatus get_LobbyStatus() { }

	public MatchmakingStatus get_MatchmakingStatus() { }

	public bool get_NameRestrictedRegion() { }

	public Party get_Party() { }

	public List<MatchmakingPartyMember> get_PartyMembers() { }

	public int get_PendingPartyInviteCount() { }

	public Region get_Region() { }

	public virtual string get_ServiceName() { }

	private bool get_ShouldDeleteProfileBeforeLogin() { }

	protected virtual bool get_ShouldProcessDelayedMessages() { }

	public DateTime get_TimeEnteredQueue() { }

	private int GetArmyCountFromAllianceList(IList<Alliance> alliances) { }

	protected virtual bool GetConfigFileLocation(out string outFilePath) { }

	public DateTime GetCurrentServerTime() { }

	public int GetDebugConnectedClientCount() { }

	public List<GameConnectionInfo> GetDebugGameInstanceList() { }

	public DateTime GetDebugServerEventTime() { }

	public void GetFilteredEnvironmentList() { }

	public ServiceHandle GetFrontHandle() { }

	public GameConnectionInfo GetGameConnectionInfoByName(string gameName) { }

	public void GetGameVersions() { }

	public string GetInputGameName() { }

	public List<EnvironmentConfig> GetInvalidEnvironmentList() { }

	public string GetMatchmakingQueueInfo() { }

	public List<MatchmakingQueueInfo> GetMatchmakingQueueInfoList() { }

	public PlayerHandleWithName GetPlayerHandle() { }

	public string GetPlayerName() { }

	public List<EnvironmentConfig> GetValidEnvironmentList() { }

	public virtual void HandleApplicationQuit() { }

	public void HandleRichPresenceJoinRequested() { }

	public void Init(IMenuDependenciesProvider menuDeps, IGameDependenciesProvider gameDeps, TelemetryDataProvider telemetryDataProvider) { }

	public void InitAsAI(PlayerGameHandle playerGameHandle, GameServerIntegration gameServer, IStaticGameDataProvider staticGameDataProvider, GlobalConfigDefinition globalConfigDef, ClientGlobalConfigDefinition clientGlobalConfig, IDeckSelector deckSelector) { }

	public void InvitePlayerTo1v1ChallengeGameRequest(IGameSettingController gameSettingController, PlayerHandle playerHandle, ServiceHandle frontHandle) { }

	public void InvitePlayerToDebug2VAIGameRequest(IGameSettingController gameSettingController, PlayerHandle playerHandle, ServiceHandle frontHandle, ArmyConfig[] armyConfigs) { }

	public void InvitePlayerToPartyRequest(InvitePlayerToPartyRequest invitePlayerToPartyRequest) { }

	public void InvitePlayerToPartyRequest(PlayerHandle playerHandle, ServiceHandle frontHandle, PartyType partyType, GameMode gameMode) { }

	public bool IsVersionAcceptable() { }

	public void JoinedGame(GameMode gameMode, GameConnectionInfo gameConnectionInfo, bool isSpectator, bool isCustomGame) { }

	public void JoinMatchmakingQueue(IGameSettingController gameSettingController, GameMode gameMode) { }

	public void JoinMatchmakingQueueAsParty(IGameSettingController gameSettingController, GameMode gameMode) { }

	public void JudgePayRequest(int payAmount) { }

	public void KickMemberFromLobby(LobbyMember kickedMember) { }

	public void LeaveLobby() { }

	public void LeaveMatchmakingQueue(bool updateLocalStateImmediately = true) { }

	public void LeftCustomLobby() { }

	public void LeftGame() { }

	protected virtual void LoadServiceConfigFromFile(string filePath) { }

	public void Login() { }

	public void MarkSurvey1CriteriaMet() { }

	public void MarkTutorial01Complete() { }

	public void MarkTutorial02Complete() { }

	protected virtual AsyncDuplexStreamingCall<FrontServerConsumer, FrontClientConsumer> NewGrpcConnection(FrontServiceClient client) { }

	protected virtual FrontServiceClient NewServiceClient(ChannelBase channel) { }

	protected virtual void OnConnectionEstablished() { }

	public void OnCosmeticsChanged(CosmeticChangedEvent eventState) { }

	private CrashMetadata OnCrashAddConnectionInfo() { }

	private CrashMetadata OnCrashAddUserInfo() { }

	private void OnDeckChanged() { }

	public void OnDeckContentChanged(DeckChangedEvent evt) { }

	private void OnFeatureFlagsUpdated(ValueTuple<UInt64, UInt64> _) { }

	private void OnGameRichPresenceJoinRequested(SteamGameRichPresenceJoinRequestedSignal presenceJoinRequestedSignal) { }

	protected virtual void OnMessageQueued_NetworkThread(FrontClientConsumer clientMessage) { }

	private void OnRegionChanged(Variable regionVariable) { }

	private void OnSteamInventoryUpdated(SteamInventoryUpdatedSignal _) { }

	public void PartyInviteReplyRequest(PlayerHandle hostPlayerHandle, bool accepted, PartyType partyType, GameMode gameMode) { }

	public bool PendingReconcileProgressionRequests() { }

	private void ProcessCancelInviteToPartyResponse(CancelInviteToPartyResponse _, Error errorCode) { }

	private void ProcessClearLastGameConnectionInfoResponse(ClearLastGameConnectionInfoResponse _) { }

	private void ProcessClientCheckVersion(ClientCheckVersionResponse message) { }

	private void ProcessCreateGameResponse(CreateGameResponse createGameResponse, Error error) { }

	private void ProcessCreateLobbyResponse(CreateLobbyResponse message, Error error) { }

	private void ProcessCustomGameCreatedNotification(CustomGameCreatedNotification customGameCreated, Error error) { }

	private void ProcessDebugInfoUpdate(DebugInfoUpdateNotification debugInfoUpdate) { }

	private void ProcessDelayedFreeUnitRotationChangedNotification(FreeUnitRotationChangedNotification message) { }

	protected virtual void ProcessDelayedMessage(FrontClientConsumer message) { }

	private void ProcessDisconnectNotification(DisconnectNotification _, Error errorCode) { }

	private void ProcessEnvironmentList(GetFilteredEnvironmentsResponse message) { }

	private void ProcessGameVersions(GetGameVersionsResponse message) { }

	protected virtual bool ProcessIncomingMessageQueue_RequirementsMet() { }

	private void ProcessInvitePlayerToPartyResponse(InvitePlayerToPartyResponse message, Error errorCode) { }

	private void ProcessJudgeLoginResponse(ValidateJudgeLoginResponse _, Error errorCode) { }

	public void ProcessJudgePayResponse(JudgePayResponse message, Error error) { }

	public void ProcessJudgeTimingNotification(JudgeTimingNotification message) { }

	private void ProcessLobbyClosedNotification(LobbyClosedNotification message) { }

	private void ProcessLobbyStateNotification(LobbyStateNotification message) { }

	private void ProcessLoginResponse(LoginResponse message, Error error) { }

	private void ProcessMatchmakingGameFound(MatchmakingGameFoundNotification matchmakingGameFound, Error error) { }

	private void ProcessMatchmakingQueueUpdate(MatchmakingQueueUpdate matchmakingQueueUpdate) { }

	protected virtual void ProcessMessage(FrontClientConsumer message) { }

	private void ProcessPartyDisbandedNotification(PartyDisbandedNotification _) { }

	private void ProcessPartyInviteReplyResponse(PartyInviteReplyResponse message) { }

	private void ProcessPartyInviteRequestNotification(PartyInviteRequestNotification message) { }

	private void ProcessPartyInviteUpdateNotification(PartyInviteUpdateNotification message) { }

	private void ProcessReconcileProgressionResponse(ReconcileProgressionResponse message, Error error) { }

	protected virtual void ProcessRequestStream() { }

	private void ProcessSaveDeckResponse(SaveDeckResponse message) { }

	private void ProcessSaveDecksResponse(SaveDecksResponse message) { }

	private void ProcessSaveProfileNotification(SaveProfileNotification message) { }

	private void ProcessServiceEventNotification(ServiceEventNotification message) { }

	public virtual void ProcessUpdate() { }

	private void ProcessUpdateLobbyStateResponse(UpdateLobbyStateResponse message, Error error) { }

	public void PromoteLobbyMemberToHost(LobbyMember newHost) { }

	public void ReconcileProgressionRequest() { }

	private void RemovePartyInvite(PlayerHandleWithName player) { }

	public void ReportPayNotification(int payAmount, ulong payOrderId) { }

	public void ReportSteamStorageErrors() { }

	public void SaveAllCosmetics() { }

	public void SaveCosmetic(CosmeticChangedEvent changedEvent) { }

	public void SaveCosmeticLoadout(CosmeticLoadout loadout) { }

	public void SaveDeckByIndex(Deck deck, uint index, StaticGameData staticGameData, AccountService accountService, Cosmetics cosmetics) { }

	public void SaveDecks(Deck selectedDeck, List<Deck> decks, StaticGameData staticGameData, AccountService accountService, Cosmetics cosmetics) { }

	public void SaveSelectedDeck(Deck deck, StaticGameData staticGameData, AccountService accountService, Cosmetics cosmetics) { }

	public void SendBIClientCosmeticsModifiedTelemetry(IntKey<CosmeticItem> newCosmeticId, IntKey<CosmeticItem> oldCosmeticId, Cosmetics cosmetics) { }

	public void SendBIClientDeckModifiedTelemetry(IntKey<UnitType> unitId, BIClientDeckModifiedActionType action, Deck deck) { }

	public void SendBIClientErrorEventTelemetry(BIClientErrorType errorType) { }

	public void SendBIClientFTUEEventTelemetry(FTUEEventType eventType) { }

	public void SendBIClientOptionToggleTelemetry(BIClientOptionType optionType, bool isEnabled) { }

	public void SendBIClientShopErrorEventTelemetry(BIClientShopErrorType errorType, IntKey<Entitlement> entitlementId, SteamDigitalCurrencyType currencyType) { }

	public void SendBIClientWalletBalanceTelemetry() { }

	public void SendBIClientWalletTelemetry(SteamDigitalCurrencyType currencyType, int prevCurrencyBalance, int currencyChange, WalletEventReason reason, IntKey<Entitlement>[] entitlements) { }

	public void SendBIClientWalletTelemetry(SteamDigitalCurrencyType currencyType, int prevCurrencyBalance, int currencyChange, WalletEventReason reason, RewardItemEntitlementList entitlements) { }

	public void SendBISampleClientTelemetry() { }

	public void SendDebugABPGBotDifficultyGroup(long abGroup) { }

	public void SendDebugABPGProgressionGroup(long abGroup) { }

	public void SendDebugABShowIntelBarAtStart(bool showIntelBar) { }

	public void SendDebugAddJudgeTiming(int durationSeconds) { }

	public void SendDebugClearFeatureFlags() { }

	public void SendDebugClearMatchmakingRating(GameMode gameMode) { }

	public void SendDebugClearProgression() { }

	public void SendDebugClearSurveyStatus() { }

	public void SendDebugCompleteAllQuests() { }

	public void SendDebugFakeSocialLinkRewards(SocialLinkTypeFlag socialLinkType, List<UInt32> socialLinkRewardIds) { }

	public void SendDebugForceABBattlePassXpMultiplier(double multiplier) { }

	public void SendDebugForceABLosingBotInPGProbability(double prob) { }

	public void SendDebugForceABLosingBotPostPGGroup(long group) { }

	public void SendDebugForceABPostGradLosingBotProb(double mult, double constant) { }

	public void SendDebugForceABQuestGroup(long abQuestGroup) { }

	public void SendDebugForceDailyLoginRewardGrant() { }

	public void SendDebugForceGrantQuests(int numberOfForcedQuests) { }

	public void SendDebugForceServerBasedDisconnect(Error error) { }

	public void SendDebugModifyStatSource(ProgressionSourceType sourceType, CriterionStat stat, ulong value, DebugModifyStatType action) { }

	public void SendDebugResetFulfilledTwitchDrops() { }

	public void SendDebugSetExternalRating(GameMode gameMode, int externalRating) { }

	public void SendDebugSetFeatureFlag(FeatureUnlockBit featureUnlock) { }

	public void SendDebugSetMatchmakingRating(GameMode gameMode, double mmr, double variance) { }

	public void SendDebugSetServerTimeTravel(long unixTimeSeconds) { }

	public void SentRichPresenceJoinRequestNotification(PlayerHandle playerHandle) { }

	[CompilerGenerated]
	private void set_ConnectionStatus(ConnectionStatus value) { }

	[CompilerGenerated]
	private void set_CrossSessionGameConnectionInfo(GameConnectionInfo value) { }

	[CompilerGenerated]
	private void set_CustomGameLobby(CustomGameLobby value) { }

	[CompilerGenerated]
	private void set_FrontSessionHandle(PlayerSessionHandle value) { }

	[CompilerGenerated]
	private void set_LastLoginError(Error value) { }

	public void SetInputGameName(string gameName) { }

	public void SetPlayerName(string playerName) { }

	public void SetSteamAliased(bool aliased) { }

	[AsyncStateMachine(typeof(<SteamLoginAsync>d__221))]
	private void SteamLoginAsync(Deck deck, StaticGameData staticGameData, Cosmetics cosmetics, ClientConfig clientConfig) { }

	public void SubscribeToOptionChanges() { }

	public void UpdateActiveLobbyStatus(Error error) { }

	public void UpdateConnectionStatus() { }

	private void UpdateInvitableSteamRichPresence() { }

	private void UpdateLobbyGameData(GameConfig lobbyGameConfig) { }

	public void UpdateLobbyMember(LobbyMember member, LobbyRole role, int slot, LobbyMember swapWithPlayer = null) { }

	public UpdateLobbyStateRequest UpdateLobbyRequest(LobbyStateUpdateAction action) { }

	public UpdateLobbyStateRequest UpdateLobbyRequest(List<LobbyStateUpdateAction> actions) { }

	public void UpdateMatchmakingStatus(Error errorCode = 0) { }

	public void UpdateSelectedDeck() { }

	public void UpdateSteamRichPresenceOnLeftGame() { }

	public void ValidateJudgeLogin() { }

}

