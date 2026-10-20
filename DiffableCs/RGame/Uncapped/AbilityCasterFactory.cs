namespace Uncapped;

public sealed class AbilityCasterFactory
{
	private ConfirmationWidgetPool _confirmationWidgetPool; //Field offset: 0x10
	private UnitSelector _unitSelector; //Field offset: 0x18
	private Simulation _simulation; //Field offset: 0x20
	private UnitManager _unitManager; //Field offset: 0x28
	private AnnouncerManager _announcerManager; //Field offset: 0x30
	private IAudioManager _audioManager; //Field offset: 0x38
	private CadenceManager _cadenceManager; //Field offset: 0x40
	private SignalRouter _signalRouter; //Field offset: 0x48
	private IGameObjectPool _gameObjectPool; //Field offset: 0x50
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x58
	private CursorManager _cursorProvider; //Field offset: 0x60
	private SpraySystem _spraySystem; //Field offset: 0x68
	private IMaterialInstancePool _materialInstancePool; //Field offset: 0x70
	private MapSystem _mapSystem; //Field offset: 0x78
	private Dictionary<AbilityGroup, IAbilityCaster> _instantiatedCasters; //Field offset: 0x80

	public AbilityCasterFactory(IGameDependenciesProvider deps, ConfirmationWidgetPool confirmationPool, CursorManager cursorProvider) { }

	public IAbilityCaster GetAbilityCaster(AbilityGroup abilityGroup) { }

	private IAbilityCaster InstantiateCasterForAbility(AbilityGroup abilityGroup) { }

	private void Simulation_GameCreated(object sender, GameCreatedEventArgs _) { }

}

