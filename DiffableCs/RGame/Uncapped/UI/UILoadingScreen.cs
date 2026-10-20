namespace Uncapped.UI;

public class UILoadingScreen : ViewModel<LoadingScreenModel>, IInjectMenuDependencies
{
	internal enum GameMode
	{
		Game_Debug = 0,
		Game_1v1 = 1,
		Game_2v2 = 2,
		Game_FTUE = 3,
		Game_1vAI = 4,
		Game_2vAI = 5,
		Spectate = 6,
		Game_1v1Custom = 7,
		Game_2v2Custom = 8,
		Cinematic = 9,
		TryDeck = 10,
	}

	internal enum WaitReason
	{
		None = 0,
		WaitingForOtherPlayers = 1,
		WaitingForSimToCatchUp = 2,
	}

	private GameMode _gameMode; //Field offset: 0x58
	private bool _isInProvingGrounds; //Field offset: 0x5C
	private string _localizedTip; //Field offset: 0x60
	private WaitReason _waitingReason; //Field offset: 0x68
	private FrontServerIntegration _frontServer; //Field offset: 0x70
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0x78
	private LoadingTooltips _loadingTooltips; //Field offset: 0x80
	private AccountService _accountService; //Field offset: 0x88
	private bool _shouldPickNewTip; //Field offset: 0x90
	private int _currentTipIndex; //Field offset: 0x94

	public GameMode CurrentGameMode
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public bool IsInProvingGrounds
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public string LocalizedTip
	{
		 get { } //Length: 5
		 set { } //Length: 145
	}

	public WaitReason WaitingReason
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public UILoadingScreen() { }

	public void CycleTip(bool cycleForward) { }

	public GameMode get_CurrentGameMode() { }

	public bool get_IsInProvingGrounds() { }

	public string get_LocalizedTip() { }

	public WaitReason get_WaitingReason() { }

	private void HideLocalizedTip() { }

	public static GameMode InferGameModeFromCustomGameMode(GameMode customGameMode) { }

	public static GameMode InferGameModeFromGameData(GameData gameData, bool isSpectator) { }

	public static GameMode InferGameModeFromMatchmakingGameMode(GameMode matchmakingGameMode) { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public void set_CurrentGameMode(GameMode value) { }

	public void set_IsInProvingGrounds(bool value) { }

	public void set_LocalizedTip(string value) { }

	public void set_WaitingReason(WaitReason value) { }

	private void ShowLocalizedTip(LoadingTooltip tooltip) { }

}

