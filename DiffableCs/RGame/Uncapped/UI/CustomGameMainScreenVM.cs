namespace Uncapped.UI;

public class CustomGameMainScreenVM : ViewModel<CustomGameLobbyManager>, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LobbyMember, Boolean> <>9__66_0; //Field offset: 0x8
		public static Func<LobbyMember, Boolean> <>9__66_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <RefreshViewModel>b__66_0(LobbyMember member) { }

		internal bool <RefreshViewModel>b__66_1(LobbyMember member) { }

	}

	private GameMode _gameMode; //Field offset: 0x58
	private GameMode[] _validGameModes; //Field offset: 0x60
	private int _changeGameModeExcessPlayers; //Field offset: 0x68
	private bool _isLocalPlayerHost; //Field offset: 0x6C
	private LobbyStatus _lobbyStatus; //Field offset: 0x70
	private int _spectatorCapacity; //Field offset: 0x74
	private int _spectatorCount; //Field offset: 0x78
	private int _playerCapacity; //Field offset: 0x7C
	private int _playerCount; //Field offset: 0x80
	[SerializeField]
	[Tooltip("Allow binding to state based on local player - like if the player is host")]
	private LobbyMemberVM _localPlayerVM; //Field offset: 0x88
	[SerializeField]
	private Transform[] _allianceMembersRoots; //Field offset: 0x90
	[SerializeField]
	private Transform _spectatorMembersRoot; //Field offset: 0x98
	[SerializeField]
	private IntKey<UIPrefabType> _playerMemberPrefab; //Field offset: 0xA0
	[SerializeField]
	private IntKey<UIPrefabType> _spectatorMemberPrefab; //Field offset: 0xA4
	[SerializeField]
	private DragAndDropVM _dragAndDrop; //Field offset: 0xA8
	private List<LobbyMemberVM> _playerMembers; //Field offset: 0xB0
	private List<LobbyMemberVM> _spectatorMembers; //Field offset: 0xB8
	private UncappedSteamFriends _steamFriends; //Field offset: 0xC0
	private FrontServerIntegration _frontServer; //Field offset: 0xC8
	private CustomGameLobbyManager _customGameLobbyManager; //Field offset: 0xD0
	private IMenuFlowController _menuFlowController; //Field offset: 0xD8
	private IGameSettingController _gameSettingsController; //Field offset: 0xE0
	private IUIObjectPool _pool; //Field offset: 0xE8
	private SignalRouter _signalRouter; //Field offset: 0xF0

	public bool CanChangeGameMode
	{
		 get { } //Length: 17
	}

	public bool CanInvitePlayer
	{
		 get { } //Length: 8
	}

	public bool CanStartGame
	{
		 get { } //Length: 19
	}

	public private int ChangeGameModeExcessPlayers
	{
		 get { } //Length: 4
		private set { } //Length: 206
	}

	public private GameMode GameMode
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public bool HasEnoughPlayersToStart
	{
		 get { } //Length: 13
	}

	public private bool IsLocalPlayerHost
	{
		 get { } //Length: 5
		private set { } //Length: 245
	}

	public private LobbyStatus LobbyStatus
	{
		 get { } //Length: 4
		private set { } //Length: 206
	}

	public private int PlayerCapacity
	{
		 get { } //Length: 4
		private set { } //Length: 243
	}

	public private int PlayerCount
	{
		 get { } //Length: 7
		private set { } //Length: 246
	}

	public private int SpectatorCapacity
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private int SpectatorCount
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public private GameMode[] ValidGameModes
	{
		 get { } //Length: 5
		private set { } //Length: 425
	}

	public CustomGameMainScreenVM() { }

	private void ClearMembers() { }

	public bool get_CanChangeGameMode() { }

	public bool get_CanInvitePlayer() { }

	public bool get_CanStartGame() { }

	public int get_ChangeGameModeExcessPlayers() { }

	public GameMode get_GameMode() { }

	public bool get_HasEnoughPlayersToStart() { }

	public bool get_IsLocalPlayerHost() { }

	public LobbyStatus get_LobbyStatus() { }

	public int get_PlayerCapacity() { }

	public int get_PlayerCount() { }

	public int get_SpectatorCapacity() { }

	public int get_SpectatorCount() { }

	public GameMode[] get_ValidGameModes() { }

	public void GoBack() { }

	public virtual void Initialize() { }

	public void LeaveGame() { }

	private void OnConnectionStatusChanged(ConnectionStatusSignal signal) { }

	private void OnDragAndDropCompleted(DragPreviewVM dragPreview, DropTargetVM dropTarget) { }

	public void OnGameModeChanged(int gameModeIntValue) { }

	private void OnLobbyClosed(LobbyCloseType _) { }

	private void OnLobbyCreationFailed() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void set_ChangeGameModeExcessPlayers(int value) { }

	private void set_GameMode(GameMode value) { }

	private void set_IsLocalPlayerHost(bool value) { }

	private void set_LobbyStatus(LobbyStatus value) { }

	private void set_PlayerCapacity(int value) { }

	private void set_PlayerCount(int value) { }

	private void set_SpectatorCapacity(int value) { }

	private void set_SpectatorCount(int value) { }

	private void set_ValidGameModes(GameMode[] value) { }

	public void StartGame() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private void UpdateDragAndDrop() { }

}

