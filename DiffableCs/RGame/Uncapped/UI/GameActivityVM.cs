namespace Uncapped.UI;

public class GameActivityVM : ViewModel<MatchmakingStateModel>, IInjectMenuDependencies, IInjectGameDependencies
{
	private FrontServerIntegration _frontServer; //Field offset: 0x58
	private GameServerIntegration _gameServer; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68
	private Simulation _simulation; //Field offset: 0x70
	[SerializeField]
	private UnityEvent _enteringMatchmakingQueue; //Field offset: 0x78
	[SerializeField]
	private UnityEvent _leaveMatchmakingQueue; //Field offset: 0x80
	private bool _isInMatchMakingQueue; //Field offset: 0x88
	private bool _isInActiveGame; //Field offset: 0x89
	private bool _hasSentPendingCustomGameInvite; //Field offset: 0x8A
	private bool _isPlayerInParty; //Field offset: 0x8B
	private PartyType _partyType; //Field offset: 0x8C

	public bool CanViewCustomGameLobby
	{
		 get { } //Length: 29
	}

	public bool HasSentPendingCustomGameInvite
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public bool IsInActiveGame
	{
		 get { } //Length: 8
		 set { } //Length: 248
	}

	public bool IsInMatchMakingQueue
	{
		 get { } //Length: 8
		 set { } //Length: 337
	}

	public bool IsInMatchMakingQueueOrActiveGame
	{
		 get { } //Length: 19
	}

	public bool IsInQueueOrActiveGameOrParty
	{
		 get { } //Length: 29
	}

	public bool IsPlayerInParty
	{
		 get { } //Length: 8
		 set { } //Length: 211
	}

	public PartyType PartyType
	{
		 get { } //Length: 7
		 set { } //Length: 209
	}

	public GameActivityVM() { }

	public bool get_CanViewCustomGameLobby() { }

	public bool get_HasSentPendingCustomGameInvite() { }

	public bool get_IsInActiveGame() { }

	public bool get_IsInMatchMakingQueue() { }

	public bool get_IsInMatchMakingQueueOrActiveGame() { }

	public bool get_IsInQueueOrActiveGameOrParty() { }

	public bool get_IsPlayerInParty() { }

	public PartyType get_PartyType() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_HasSentPendingCustomGameInvite(bool value) { }

	public void set_IsInActiveGame(bool value) { }

	public void set_IsInMatchMakingQueue(bool value) { }

	public void set_IsPlayerInParty(bool value) { }

	public void set_PartyType(PartyType value) { }

	private void Simulation_GameCreatedEvent(object sender, GameCreatedEventArgs _) { }

	private void Simulation_SimulationShutdownEvent(object sender, SimulationShutdownEventArgs _) { }

}

