namespace Uncapped;

public class ServiceManager
{
	private FrontServerIntegration _frontServerIntegration; //Field offset: 0x10
	[CompilerGenerated]
	private readonly GameServerIntegration <GameServer>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly SeasonRuntime <CurrentSeason>k__BackingField; //Field offset: 0x20
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0x28
	private NewPlayerDailyRewardsRuntime _newPlayerDailyRewardsRuntime; //Field offset: 0x30
	[CompilerGenerated]
	private readonly SocialLinkRewardRuntime <SocialLinkRewardRuntime>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly AccountService <AccountService>k__BackingField; //Field offset: 0x40

	public AccountService AccountService
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SeasonRuntime CurrentSeason
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FrontServerIntegration FrontServer
	{
		 get { } //Length: 5
	}

	public GameServerIntegration GameServer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public NewPlayerDailyRewardsRuntime NewPlayerDailyRewardsRuntime
	{
		 get { } //Length: 5
	}

	public ProvingGroundsRuntime ProvingGrounds
	{
		 get { } //Length: 5
	}

	public SocialLinkRewardRuntime SocialLinkRewardRuntime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ServiceManager() { }

	[CompilerGenerated]
	public AccountService get_AccountService() { }

	[CompilerGenerated]
	public SeasonRuntime get_CurrentSeason() { }

	public FrontServerIntegration get_FrontServer() { }

	[CompilerGenerated]
	public GameServerIntegration get_GameServer() { }

	public NewPlayerDailyRewardsRuntime get_NewPlayerDailyRewardsRuntime() { }

	public ProvingGroundsRuntime get_ProvingGrounds() { }

	[CompilerGenerated]
	public SocialLinkRewardRuntime get_SocialLinkRewardRuntime() { }

	public void HandleApplicationQuit() { }

	public void Init(IMenuDependenciesProvider menuDeps, IGameDependenciesProvider gameDeps, TelemetryDataProvider telemetryDataProvider) { }

	public void InitAsAI(PlayerGameHandle frontplayerGameHandle, IStaticGameDataProvider staticGameDataProvider, Simulation simulation, GlobalConfigDefinition globalConfig, ClientGlobalConfigDefinition clientGlobalConfig, IDeckSelector deckSelector, Cosmetics cosmetics, uint connectSeqId = 0) { }

}

