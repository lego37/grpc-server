namespace Uncapped.UI;

public class CustomGameLobbyManager : MonoBehaviour, IInjectMenuDependencies, ICreateHandler, IDestroyHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LobbyStateUpdateAction, Boolean> <>9__46_0; //Field offset: 0x8
		public static Func<LobbyStateUpdateAction, UpdateActionsOneofCase> <>9__49_0; //Field offset: 0x10
		public static Func<LobbyMember, Boolean> <>9__53_1; //Field offset: 0x18
		public static Func<LobbyMember, Boolean> <>9__53_0; //Field offset: 0x20
		public static Func<LobbyMember, Boolean> <>9__58_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <FindHost>b__58_0(LobbyMember member) { }

		internal bool <OnLobbyStateUpdated>b__46_0(LobbyStateUpdateAction updateAction) { }

		internal UpdateActionsOneofCase <OnUpdateLobbyStateResponse>b__49_0(LobbyStateUpdateAction action) { }

		internal bool <TryPredictLobbyStateAction>b__53_0(LobbyMember member) { }

		internal bool <TryPredictLobbyStateAction>b__53_1(LobbyMember member) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0
	{
		public PlayerHandleWithName playerHandle; //Field offset: 0x10

		public <>c__DisplayClass38_0() { }

		internal bool <HasPendingInvite>b__0(InvitePlayerToPartyRequest invite) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		public InvitePlayerToPartyResponse response; //Field offset: 0x10

		public <>c__DisplayClass40_0() { }

		internal bool <OnInvitePlayerToPartyResponse>b__0(InvitePlayerToPartyRequest invite) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass56_0
	{
		public PlayerHandleWithName playerHandle; //Field offset: 0x10

		public <>c__DisplayClass56_0() { }

		internal bool <FindMember>b__0(LobbyMember member) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass57_0
	{
		public LobbyRole role; //Field offset: 0x10
		public int roleSlot; //Field offset: 0x14

		public <>c__DisplayClass57_0() { }

		internal bool <FindMember>b__0(LobbyMember member) { }

	}

	[CompilerGenerated]
	private CustomGameLobby <PredictedCustomGameLobby>k__BackingField; //Field offset: 0x20
	public Action PredictedLobbyChanged; //Field offset: 0x28
	public Action<Boolean> InLobbyScreenChanged; //Field offset: 0x30
	public Action<LobbyCloseType> LobbyClosed; //Field offset: 0x38
	public Action LobbyCreationFailed; //Field offset: 0x40
	public Action InvitesChanged; //Field offset: 0x48
	private GameServerIntegration _gameServerIntegration; //Field offset: 0x50
	private FrontServerIntegration _frontServer; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60
	private IMenuFlowController _menuFlowController; //Field offset: 0x68
	private UpdateLobbyStateRequest _pendingLobbyUpdateRequest; //Field offset: 0x70
	private List<LobbyStateUpdateAction> _deferredLobbyUpdateActions; //Field offset: 0x78
	private List<InvitePlayerToPartyRequest> _pendingLobbyPlayerInvites; //Field offset: 0x80
	private CreateLobbyRequest _pendingCreateLobbyRequest; //Field offset: 0x88
	private CoroutineHandle _checkForGameJoined; //Field offset: 0x90

	public private CustomGameLobby PredictedCustomGameLobby
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public LobbyStatus PredictedLobbyStatus
	{
		 get { } //Length: 40
	}

	public CustomGameLobbyManager() { }

	[CompilerGenerated]
	private bool <GetLocalPlayer>b__25_0(LobbyMember member) { }

	public void ChangeGameMode(GameMode gameMode) { }

	private bool CheckPendingCreateLobbyRequest() { }

	public void ClearPendingInvites() { }

	private void CreateLobby() { }

	public void EnterLobbyScreen() { }

	public void ExitLobbyScreen() { }

	private LobbyMember FindHost() { }

	private LobbyMember FindMember(LobbyRole role, int roleSlot) { }

	private LobbyMember FindMember(PlayerHandleWithName playerHandle) { }

	[CompilerGenerated]
	public CustomGameLobby get_PredictedCustomGameLobby() { }

	public LobbyStatus get_PredictedLobbyStatus() { }

	public CustomGameConfig GetConfig(GameMode gameMode) { }

	public CustomGameConfig GetCurrentConfig() { }

	public LobbyMember GetLocalPlayer() { }

	public bool HasPendingInvite(PlayerHandleWithName playerHandle) { }

	private void Initialize() { }

	public void InviteToCustomGame(PlayerHandleWithName playerHandle, ServiceHandle frontHandle) { }

	public void KickPlayer(PlayerHandleWithName playerHandle) { }

	public void LeaveLobby(bool isLobbyClosed) { }

	public void MovePlayer(PlayerHandleWithName playerHandle, LobbyRole role, int slot, PlayerHandleWithName swapWithPlayer) { }

	private void OnConnectionStatusChanged(ConnectionStatusSignal signal) { }

	private void OnCustomGameCreated(Error error) { }

	private void OnInvitePlayerToPartyResponse(InvitePlayerToPartyResponse response, Error error) { }

	private void OnLobbyClosed(LobbyCloseType reason) { }

	private void OnLobbyCreated(Error error) { }

	private void OnLobbyStateUpdated() { }

	private void OnUpdateLobbyStateResponse(Error error) { }

	private void PredictEnterGameFailed() { }

	private void PredictTryingToEnterGame() { }

	public void PromotePlayer(PlayerHandleWithName playerHandle) { }

	public void ReadyToStartGame() { }

	private void Release() { }

	private void SendUpdateAction(LobbyStateUpdateAction updateAction) { }

	private void SendUpdateActions() { }

	[CompilerGenerated]
	private void set_PredictedCustomGameLobby(CustomGameLobby value) { }

	private bool TryPredictLobbyStateAction(LobbyStateUpdateAction action, bool isImmediate) { }

	public void TryStartGame() { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IDestroyHandler.Destroy() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private void ValidateActionsAndPredictNewState(List<LobbyStateUpdateAction> validPendingUpdateActions, List<LobbyStateUpdateAction> validDeferredUpdateActions) { }

	private void ValidateAggregateActionsAndPredictNewState(List<LobbyStateUpdateAction> aggregateActions) { }

}

