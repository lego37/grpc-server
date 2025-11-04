namespace Uncapped;

public interface IGameDependenciesProvider
{

	public AIManager AIManager
	{
		 get { } //Length: 0
	}

	public AnnouncerManager AnnouncerManager
	{
		 get { } //Length: 0
	}

	public bool ApplicationQuitting
	{
		 get { } //Length: 0
	}

	public ArmyColorsManager ArmyColorsManager
	{
		 get { } //Length: 0
	}

	public AudioListenerControllable AudioListener
	{
		 get { } //Length: 0
	}

	public IAudioManager AudioManager
	{
		 get { } //Length: 0
	}

	public AudioSourceManager AudioSourceManager
	{
		 get { } //Length: 0
	}

	public CadenceManager CadenceManager
	{
		 get { } //Length: 0
	}

	public CameraController CameraController
	{
		 get { } //Length: 0
	}

	public ICameraServiceProvider CameraServiceProvider
	{
		 get { } //Length: 0
	}

	public IUIRoot CanvasUIRoot
	{
		 get { } //Length: 0
	}

	public ClientGlobalConfigDefinition ClientGlobalConfig
	{
		 get { } //Length: 0
	}

	public Cosmetics Cosmetics
	{
		 get { } //Length: 0
	}

	public ICrashReporter CrashReporter
	{
		 get { } //Length: 0
	}

	public IDirectionalSectorQuery DirectionalSectorQuery
	{
		 get { } //Length: 0
	}

	public EmoteSystem EmoteSystem
	{
		 get { } //Length: 0
	}

	public EventHandleManager EventHandleManager
	{
		 get { } //Length: 0
	}

	public FogOfWarManager FogOfWarManager
	{
		 get { } //Length: 0
	}

	public IGameObjectPool GameObjectPool
	{
		 get { } //Length: 0
	}

	public IUIRoot GameUIRoot
	{
		 get { } //Length: 0
	}

	public GlobalConfigDefinition GlobalConfig
	{
		 get { } //Length: 0
	}

	public Dictionary<Int32, Object> GlobalSharedCache
	{
		 get { } //Length: 0
	}

	public KillStreakSystem KillStreakSystem
	{
		 get { } //Length: 0
	}

	public MapManager MapManager
	{
		 get { } //Length: 0
	}

	public MapSystem MapSystem
	{
		 get { } //Length: 0
	}

	public MatchDataManager MatchDataManager
	{
		 get { } //Length: 0
	}

	public IMaterialInstancePool MaterialInstancePool
	{
		 get { } //Length: 0
	}

	public MinimapManager MinimapManager
	{
		 get { } //Length: 0
	}

	public MinimapElementPool MinimapPool
	{
		 get { } //Length: 0
	}

	public MusicManager MusicManager
	{
		 get { } //Length: 0
	}

	public PlayerInputHandler PlayerInputHandler
	{
		 get { } //Length: 0
	}

	public IUIPointerChecker PointerChecker
	{
		 get { } //Length: 0
	}

	public PresentationComponentBuffers PresentationComponentBuffers
	{
		 get { } //Length: 0
	}

	public IPresentationTime PresentationTime
	{
		 get { } //Length: 0
	}

	public RangePreviewPool RangePreviewPool
	{
		 get { } //Length: 0
	}

	public Replay Replay
	{
		 get { } //Length: 0
	}

	public IRepresentativeQuery RepresentativeQuery
	{
		 get { } //Length: 0
	}

	public IScheduler Scheduler
	{
		 get { } //Length: 0
	}

	public ServiceManager ServiceManager
	{
		 get { } //Length: 0
	}

	public SignalRouter SignalRouter
	{
		 get { } //Length: 0
	}

	public Simulation Simulation
	{
		 get { } //Length: 0
	}

	public SpraySystem SpraySystem
	{
		 get { } //Length: 0
	}

	public ISystemAccessor SystemAccessor
	{
		 get { } //Length: 0
	}

	public TechSystem TechSystem
	{
		 get { } //Length: 0
	}

	public UnitManager UnitManager
	{
		 get { } //Length: 0
	}

	public UnitSelector UnitSelector
	{
		 get { } //Length: 0
	}

	public VisualEffectManager VisualEffectManager
	{
		 get { } //Length: 0
	}

	public IVisualEffectPool VisualEffectPool
	{
		 get { } //Length: 0
	}

	public AIManager get_AIManager() { }

	public AnnouncerManager get_AnnouncerManager() { }

	public bool get_ApplicationQuitting() { }

	public ArmyColorsManager get_ArmyColorsManager() { }

	public AudioListenerControllable get_AudioListener() { }

	public IAudioManager get_AudioManager() { }

	public AudioSourceManager get_AudioSourceManager() { }

	public CadenceManager get_CadenceManager() { }

	public CameraController get_CameraController() { }

	public ICameraServiceProvider get_CameraServiceProvider() { }

	public IUIRoot get_CanvasUIRoot() { }

	public ClientGlobalConfigDefinition get_ClientGlobalConfig() { }

	public Cosmetics get_Cosmetics() { }

	public ICrashReporter get_CrashReporter() { }

	public IDirectionalSectorQuery get_DirectionalSectorQuery() { }

	public EmoteSystem get_EmoteSystem() { }

	public EventHandleManager get_EventHandleManager() { }

	public FogOfWarManager get_FogOfWarManager() { }

	public IGameObjectPool get_GameObjectPool() { }

	public IUIRoot get_GameUIRoot() { }

	public GlobalConfigDefinition get_GlobalConfig() { }

	public Dictionary<Int32, Object> get_GlobalSharedCache() { }

	public KillStreakSystem get_KillStreakSystem() { }

	public MapManager get_MapManager() { }

	public MapSystem get_MapSystem() { }

	public MatchDataManager get_MatchDataManager() { }

	public IMaterialInstancePool get_MaterialInstancePool() { }

	public MinimapManager get_MinimapManager() { }

	public MinimapElementPool get_MinimapPool() { }

	public MusicManager get_MusicManager() { }

	public PlayerInputHandler get_PlayerInputHandler() { }

	public IUIPointerChecker get_PointerChecker() { }

	public PresentationComponentBuffers get_PresentationComponentBuffers() { }

	public IPresentationTime get_PresentationTime() { }

	public RangePreviewPool get_RangePreviewPool() { }

	public Replay get_Replay() { }

	public IRepresentativeQuery get_RepresentativeQuery() { }

	public IScheduler get_Scheduler() { }

	public ServiceManager get_ServiceManager() { }

	public SignalRouter get_SignalRouter() { }

	public Simulation get_Simulation() { }

	public SpraySystem get_SpraySystem() { }

	public ISystemAccessor get_SystemAccessor() { }

	public TechSystem get_TechSystem() { }

	public UnitManager get_UnitManager() { }

	public UnitSelector get_UnitSelector() { }

	public VisualEffectManager get_VisualEffectManager() { }

	public IVisualEffectPool get_VisualEffectPool() { }

}

