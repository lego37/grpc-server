namespace Uncapped;

public class UIPlayerDeck : MonoBehaviour, IInjectGameDependencies, IInitializeHandler, IReleaseHandler
{
	[SerializeField]
	private TMP_Text _playerName; //Field offset: 0x20
	[SerializeField]
	private Image _playerColor; //Field offset: 0x28
	[SerializeField]
	private UIPlayerFunds _playerFunds; //Field offset: 0x30
	[SerializeField]
	private UIPlayerDeckUnit[] _units; //Field offset: 0x38
	private Simulation _simulation; //Field offset: 0x40
	private UnitManager _unitManager; //Field offset: 0x48
	private ArmyColorsManager _armyColorsManager; //Field offset: 0x50
	private GameServerIntegration _gameServerIntegration; //Field offset: 0x58
	private SignalRouter _signalRouter; //Field offset: 0x60
	private MatchDataManager _matchDataManager; //Field offset: 0x68
	[CompilerGenerated]
	private SimPlayer <Player>k__BackingField; //Field offset: 0x70

	public private SimPlayer Player
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public UIPlayerDeck() { }

	public UIPlayerDeckUnit FindUnitInPlayerDeck(IntKey<UnitType> unit) { }

	[CompilerGenerated]
	public SimPlayer get_Player() { }

	private void OnPointerEndHoverPlayerDeckUnit(PointerEndHoverPlayerDeckUnitSignal _) { }

	public void ResetPlayer() { }

	public void ResetPlayerDeckState() { }

	[CompilerGenerated]
	private void set_Player(SimPlayer value) { }

	private void Simulation_FrameUpdated(object sender, FrameUpdatedEventArgs args) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

	public void UpdatePlayer(SimPlayer player) { }

	private void UpdatePlayerFunds(IReadOnlySimFrameComponentBuffers frame) { }

	private void UpdatePlayerNameColor(PerspectiveArmyColors armyColors) { }

	public void UpdateUnitCounterHighlight(EntityConfig sourceUnit) { }

}

