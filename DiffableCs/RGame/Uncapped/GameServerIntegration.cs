namespace Uncapped;

public class GameServerIntegration : ServiceIntegration<GameClientConsumer, GameServerConsumer, GameServiceClient>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass113_0
	{
		public GameServerIntegration <>4__this; //Field offset: 0x10
		public GameData gameData; //Field offset: 0x18

		public <>c__DisplayClass113_0() { }

		internal void <ProcessJoinedGame>b__0() { }

	}

	[CompilerGenerated]
	private struct <ConnectAsync>d__144 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public GameServerIntegration <>4__this; //Field offset: 0x28
		private Task<AuthTicket> <authTicket>5__2; //Field offset: 0x30
		private GameServiceClient <clientConnectionDuringTicket>5__3; //Field offset: 0x38
		private TaskAwaiter<AuthTicket> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const long IsJoiningTrueValue = 1; //Field offset: 0x0
	private const int NumberOfBytesInHeader = 2; //Field offset: 0x0
	public const float DefaultTimescale = 1; //Field offset: 0x0
	public const int DefaultSimTickRate = 20; //Field offset: 0x0
	private const long IsJoiningFalseValue = 0; //Field offset: 0x0
	private static readonly TimeSpan MaxTimeWithoutInput; //Field offset: 0x0
	private readonly String[] _configFileLocations; //Field offset: 0x88
	public Action OnConnectionLost; //Field offset: 0x90
	public Action StartJoiningGame; //Field offset: 0x98
	public Action<SimulationShutdownReason> GameStateCleanedUp; //Field offset: 0xA0
	public Action<EndOfGameResponse, Error> OnEndOfGameResponse; //Field offset: 0xA8
	public Action<GameData, GameConnectionInfo> SucceededToJoinGame; //Field offset: 0xB0
	public Action<Error> FailedToJoinGame; //Field offset: 0xB8
	[CompilerGenerated]
	private Error <LastGameError>k__BackingField; //Field offset: 0xC0
	private GameConnectionInfo _currentConnectionInfo; //Field offset: 0xC8
	private int _gameServerPortFromServerTOML; //Field offset: 0xD0
	private int _debugClientFrameMarker; //Field offset: 0xD4
	private bool _mapLoadInProgress; //Field offset: 0xD8
	private bool _gameActionDelayWarningEnabled; //Field offset: 0xD9
	private DateTime _lastGameActionReceived; //Field offset: 0xE0
	private bool _hasSuccessfullyJoinedGame; //Field offset: 0xE8
	[CompilerGenerated]
	private bool <IsGameActionReceiveDelayed>k__BackingField; //Field offset: 0xE9
	private int _currentSimTickRate; //Field offset: 0xEC
	private MovingAverageFloat _movingAverageRTTSeconds; //Field offset: 0xF0
	private float _currentTimeStepSeconds; //Field offset: 0xF8
	private float _timescale; //Field offset: 0xFC
	private bool _isLoggedIn; //Field offset: 0x100
	private Dictionary<Int32, DebugClientTrackingRTT> _pendingDebugTrackingRTT; //Field offset: 0x108
	private int _joinGameAttempts; //Field offset: 0x110
	private FrontServerIntegration _frontServerIntegration; //Field offset: 0x118
	private IDeckSelector _deckSelector; //Field offset: 0x120
	private Cosmetics _cosmetics; //Field offset: 0x128
	private TelemetryDataProvider _telemetryDataProvider; //Field offset: 0x130
	private SignalRouter _signalRouter; //Field offset: 0x138
	private Simulation _gameSimulation; //Field offset: 0x140
	private GlobalConfigDefinition _globalConfigDefinition; //Field offset: 0x148
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x150
	private AccountService _accountService; //Field offset: 0x158
	private CameraController _cameraController; //Field offset: 0x160
	private Replay _replay; //Field offset: 0x168
	private AIManager _aiManager; //Field offset: 0x170
	private uint _aiRequestSeqId; //Field offset: 0x178
	private Queue<ICommand> _queuedInputCommands; //Field offset: 0x180
	private Queue<InputAction> _queuedInputActionCommands; //Field offset: 0x188
	private CameraCommand _cameraCommand; //Field offset: 0x190
	private int _gameFrame; //Field offset: 0x198
	private GameInstanceState _gameState; //Field offset: 0x19C
	private bool _isSpectator; //Field offset: 0x1A0
	private int _spectatorCount; //Field offset: 0x1A4
	private PlayerGameHandle _playerGameHandle; //Field offset: 0x1A8
	private bool _developmentEnvironment; //Field offset: 0x1B0
	private List<String> _systemNames; //Field offset: 0x1B8
	private SimChecksums _checksums; //Field offset: 0x1C0
	private long _isJoining; //Field offset: 0x1C8
	private Byte[] _simulationScratchPadBytesWritten; //Field offset: 0x1D0
	private Byte[] _simulationScratchPadData; //Field offset: 0x1D8
	private Byte[] _unityScratchPadBytesWritten; //Field offset: 0x1E0
	private Byte[] _unityScratchPadData; //Field offset: 0x1E8
	private Queue<InputActions> _preGameActions; //Field offset: 0x1F0

	public GameConnectionInfo CurrentConnectionInfo
	{
		 get { } //Length: 8
	}

	public private bool IsGameActionReceiveDelayed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private Error LastGameError
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public virtual string ServiceName
	{
		 get { } //Length: 49
	}

	protected virtual bool ShouldProcessDelayedMessages
	{
		 get { } //Length: 3
	}

	public int UnconsumedActionCommands
	{
		 get { } //Length: 68
	}

	private static GameServerIntegration() { }

	public GameServerIntegration() { }

	private void AutoSaveReplay() { }

	public static bool CheckForDesync(InputActions message, List<String> systemNames) { }

	public void CleanupGameConnectionInfo() { }

	public void CleanupGameState(SimulationShutdownReason gameEndReason, bool stayInGame = false) { }

	protected virtual void CleanupServiceConnection() { }

	protected virtual void ClearServiceMessages() { }

	public void CommandDisconnectFromGame(CommandArg[] _) { }

	public void CommandEndGame(CommandArg[] _) { }

	public void CommandLeaveGame(CommandArg[] _) { }

	public void CommandReadyToPlay(CommandArg[] _) { }

	public void CommandSetGameActionDelayWarningEnabled(CommandArg[] args) { }

	[AsyncStateMachine(typeof(<ConnectAsync>d__144))]
	public void ConnectAsync() { }

	protected virtual bool ConnectionRequirementsMet() { }

	public void DebugChangeGameInstanceSpeed(int framesPerSecond, float gameSpeed) { }

	public void EndGame() { }

	public void EndOfGameRequest(GameCompletedEventArgs eventData) { }

	public void EnqueueInputAction(InputAction action) { }

	public void EnqueueInputCommand(ICommand command) { }

	public GameConnectionInfo get_CurrentConnectionInfo() { }

	[CompilerGenerated]
	public bool get_IsGameActionReceiveDelayed() { }

	[CompilerGenerated]
	public Error get_LastGameError() { }

	public virtual string get_ServiceName() { }

	protected virtual bool get_ShouldProcessDelayedMessages() { }

	public int get_UnconsumedActionCommands() { }

	public float GetAverageRTT() { }

	protected virtual bool GetConfigFileLocation(out string outFilePath) { }

	public int GetCurrentGameFrame() { }

	public GameInstanceState GetGameState() { }

	public PlayerGameHandle GetPlayerGameHandle() { }

	public string GetPlayerName() { }

	public float GetScaledSimTickRate() { }

	public float GetScaledSimTimeStepSeconds() { }

	public int GetServerPortFromServerTOML() { }

	public int GetSpectatorCount() { }

	public float GetTimeScale() { }

	public int GetUnscaledSimTickRate() { }

	public float GetUnscaledSimTimeStepSeconds() { }

	public void HandleApplicationQuit() { }

	public bool HasActiveGameConnectionInfo() { }

	public bool HasGameStarted() { }

	public bool InActiveGame() { }

	public void Init(FrontServerIntegration frontServer, AccountService accountService, SignalRouter signalRouter, Simulation simulation, Replay replay, GlobalConfigDefinition globalConfigDef, ClientGlobalConfigDefinition clientGlobalConfig, IDeckSelector deckSelector, ICrashReporter crashReporter, Cosmetics cosmetics, CameraController cameraController, AIManager aiManager, TelemetryDataProvider telemetryDataProvider, uint aiRequestSeqId = 0) { }

	public bool IsLocalPlayer(SimPlayer player) { }

	public bool IsMapLoadInProgress() { }

	public bool IsReplayActive() { }

	public bool IsReplayAvailable() { }

	public bool IsReplayInActiveFrames() { }

	public bool IsSpectating() { }

	public bool IsWatching() { }

	public void JoinGame(GameConnectionInfo gameInfo, bool spectator) { }

	public void LeaveGame() { }

	protected virtual void LoadServiceConfigFromFile(string filePath) { }

	protected virtual AsyncDuplexStreamingCall<GameServerConsumer, GameClientConsumer> NewGrpcConnection(GameServiceClient client) { }

	protected virtual GameServiceClient NewServiceClient(ChannelBase channel) { }

	protected virtual void OnConnectionEstablished() { }

	private CrashMetadata OnCrashAddGameInfo() { }

	private CrashMetadata OnCrashAddReplayToReport() { }

	private void OnEmoteUsed(EmoteSignal signal) { }

	protected virtual void OnMessageQueued_NetworkThread(GameClientConsumer clientMessage) { }

	private void OnPlayerIntelligenceBarUsed(UIIntelligenceBarVisibilitySignal signal) { }

	private void OnPlayerPingUsed(PlayerPingSignal signal) { }

	private void OnReadyToPlaySignalled(ReadyToPlaySignal _) { }

	private void OnSprayUsed(SpraySignal signal) { }

	private void ProcessAIAssignmentNotification(AIPlayerAssignmentNotification notification) { }

	private void ProcessConnectResponse(ConnectResponse _, Error error) { }

	protected virtual void ProcessDelayedMessage(GameClientConsumer message) { }

	private void ProcessDisconnectNotification(DisconnectNotification _, Error errorCode) { }

	private void ProcessEndOfGameResponse(EndOfGameResponse message, Error error) { }

	private void ProcessGameEnded(GameEnded _) { }

	private void ProcessGameStarted(GameStarted message) { }

	protected virtual bool ProcessIncomingMessageQueue_RequirementsMet() { }

	private void ProcessInputActions(InputActions message, bool isCatchingUp) { }

	private void ProcessJoinedGame(Error error, JoinedGame message) { }

	private void ProcessLeftGame(LeftGame _) { }

	protected virtual void ProcessMessage(GameClientConsumer message) { }

	protected virtual void ProcessRequestStream() { }

	public virtual void ProcessUpdate() { }

	public void ResetJoinGameAttempts() { }

	[CompilerGenerated]
	private void set_IsGameActionReceiveDelayed(bool value) { }

	[CompilerGenerated]
	private void set_LastGameError(Error value) { }

	public void SetMapLoadComplete() { }

	public void SetMapLoadInProgress() { }

	public void SetPlayerGameHandle(PlayerGameHandle playerGameHandle) { }

	public void SetSystemNames() { }

	private void SignalReadyToPlay() { }

	private void SimEvent_GameCompleted(object sender, GameCompletedEventArgs eventData) { }

	private void SimulationBigEndianParser(GZipStream stream) { }

	private InputActions SimulationGetInputActionsMessageFromZipStream(GZipStream stream) { }

	private void SimulationLittleEndianParser(GZipStream stream) { }

	public void TryRejoinGame() { }

	private void UnityBigEndianParser(GZipStream stream) { }

	private InputActions UnityGetInputActionsMessageFromZipStream(GZipStream stream) { }

	private void UnityLittleEndianParser(GZipStream stream) { }

	private void UpdateConnectionDelayStatus() { }

}

