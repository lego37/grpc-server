namespace Uncapped.UI;

public interface IMenuDependenciesProvider
{

	public AnnouncerManager AnnouncerManager
	{
		 get { } //Length: 0
	}

	public bool ApplicationQuitting
	{
		 get { } //Length: 0
	}

	public AudioListenerControllable AudioListenerControllable
	{
		 get { } //Length: 0
	}

	public IAudioManager AudioManager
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

	public CustomGameLobbyManager CustomGameLobbyManager
	{
		 get { } //Length: 0
	}

	public IDeckSelector DeckSelector
	{
		 get { } //Length: 0
	}

	public FeatureToggles FeatureToggles
	{
		 get { } //Length: 0
	}

	public IGameSettingController GameSettingController
	{
		 get { } //Length: 0
	}

	public InputBindManager InputBindManager
	{
		 get { } //Length: 0
	}

	public LocalDeckStorage LocalDeckStorage
	{
		 get { } //Length: 0
	}

	public IMainStateProvider MainStateProvider
	{
		 get { } //Length: 0
	}

	public MapManager MapManager
	{
		 get { } //Length: 0
	}

	public IMenuFlowController MenuFlowController
	{
		 get { } //Length: 0
	}

	public IMenuSceneManager MenuSceneManager
	{
		 get { } //Length: 0
	}

	public MockDataProvider MockDataProvider
	{
		 get { } //Length: 0
	}

	public NavigationStack NavigationStack
	{
		 get { } //Length: 0
	}

	public PlayerInputHandler PlayerInputHandler
	{
		 get { } //Length: 0
	}

	public ScreenManager ScreenManager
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

	public IStaticGameDataProvider StaticGameDataProvider
	{
		 get { } //Length: 0
	}

	public ISteamManager SteamManager
	{
		 get { } //Length: 0
	}

	public TailoredUXManager TailoredUXManager
	{
		 get { } //Length: 0
	}

	public TutorialConfig TutorialConfig
	{
		 get { } //Length: 0
	}

	public Camera UICamera
	{
		 get { } //Length: 0
	}

	public IUIObjectPool UIObjectPool
	{
		 get { } //Length: 0
	}

	public UnitAttackModifierDisplayCache UnitAttackModifierDisplayCache
	{
		 get { } //Length: 0
	}

	public UnitPoolManager UnitPool
	{
		 get { } //Length: 0
	}

	public AnnouncerManager get_AnnouncerManager() { }

	public bool get_ApplicationQuitting() { }

	public AudioListenerControllable get_AudioListenerControllable() { }

	public IAudioManager get_AudioManager() { }

	public IUIRoot get_CanvasUIRoot() { }

	public ClientGlobalConfigDefinition get_ClientGlobalConfig() { }

	public Cosmetics get_Cosmetics() { }

	public CustomGameLobbyManager get_CustomGameLobbyManager() { }

	public IDeckSelector get_DeckSelector() { }

	public FeatureToggles get_FeatureToggles() { }

	public IGameSettingController get_GameSettingController() { }

	public InputBindManager get_InputBindManager() { }

	public LocalDeckStorage get_LocalDeckStorage() { }

	public IMainStateProvider get_MainStateProvider() { }

	public MapManager get_MapManager() { }

	public IMenuFlowController get_MenuFlowController() { }

	public IMenuSceneManager get_MenuSceneManager() { }

	public MockDataProvider get_MockDataProvider() { }

	public NavigationStack get_NavigationStack() { }

	public PlayerInputHandler get_PlayerInputHandler() { }

	public ScreenManager get_ScreenManager() { }

	public ServiceManager get_ServiceManager() { }

	public SignalRouter get_SignalRouter() { }

	public IStaticGameDataProvider get_StaticGameDataProvider() { }

	public ISteamManager get_SteamManager() { }

	public TailoredUXManager get_TailoredUXManager() { }

	public TutorialConfig get_TutorialConfig() { }

	public Camera get_UICamera() { }

	public IUIObjectPool get_UIObjectPool() { }

	public UnitAttackModifierDisplayCache get_UnitAttackModifierDisplayCache() { }

	public UnitPoolManager get_UnitPool() { }

	public IUIRoot GetCanvasRoot(CanvasType layer) { }

}

