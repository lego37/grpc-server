namespace Uncapped;

public class ProvingGroundsBotMatchController
{
	private TailoredUXManager _tailoredUXManager; //Field offset: 0x10
	private SignalRouter _signalRouter; //Field offset: 0x18
	private GameServerIntegration _gameServer; //Field offset: 0x20
	private ProvingGroundsRuntime _provingGrounds; //Field offset: 0x28
	private FrontServerIntegration _frontServer; //Field offset: 0x30

	public ProvingGroundsBotMatchController() { }

	public void ClearProvingGroundsBotGameSetting() { }

	public void HandleApplicationQuit() { }

	public void Init(IMenuDependenciesProvider menuDeps) { }

	public bool IsFakePracticeVSAIGame() { }

	private void OnGameStateCleanedUp(SimulationShutdownReason reason) { }

	private void OnSucceededToJoinGame(GameData data, GameConnectionInfo connectionInfo) { }

	public void UpdateProvingGroundsBotGameSetting(string gameHandleName, bool flag) { }

	public void WriteProvingGroundsBotGameSetting() { }

}

