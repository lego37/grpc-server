namespace Uncapped.UI;

public class UIEmoteDisplay : UIObject, IInjectGameDependencies
{
	[SerializeField]
	private EmoteDisplayVM[] _selfAllianceEmotes; //Field offset: 0x38
	[SerializeField]
	private EmoteDisplayVM[] _enemyAllianceEmotes; //Field offset: 0x40
	private SignalRouter _signalRouter; //Field offset: 0x48
	private Simulation _simulation; //Field offset: 0x50
	private GameServerIntegration _gameServer; //Field offset: 0x58
	private PlayerInputHandler _playerInputHandler; //Field offset: 0x60

	public UIEmoteDisplay() { }

	private EmoteDisplayVM GetEmoteDisplay(uint armyId) { }

	public void Hide(uint armyId, bool instant) { }

	public virtual void Initialize() { }

	public virtual void Release() { }

	public void Show(SimPlayer player, CosmeticItem emoteCosmetic) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

}

