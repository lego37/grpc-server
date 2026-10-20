namespace Uncapped;

public class ConcedeFlowUIController : MonoBehaviour, IInjectGameDependencies, ICreateHandler, IInitializeHandler, IReleaseHandler
{
	private enum SimConcedeState
	{
		Inactive = 0,
		Normal = 1,
		WaitingForTeammate = 2,
		Cooldown = 3,
		ConfirmTeammateRequest = 4,
	}

	[SerializeField]
	private UIConcedePopup _simConcedePopup; //Field offset: 0x20
	[SerializeField]
	private float _concedePopupFadeOutTime; //Field offset: 0x28
	[SerializeField]
	private UIButton _concedeButton; //Field offset: 0x30
	[SerializeField]
	private UIButton _leaveReplayButton; //Field offset: 0x38
	[SerializeField]
	private UIButton _leaveSpectateButton; //Field offset: 0x40
	[SerializeField]
	private UIButton _quitButton; //Field offset: 0x48
	[SerializeField]
	private UIButton _restartFTUEButton; //Field offset: 0x50
	[SerializeField]
	private UIView _showOptionsConcedeButton; //Field offset: 0x58
	[SerializeField]
	private UIView _optionsConcedeView; //Field offset: 0x60
	[SerializeField]
	private ShowUIObjectComponent _showOptionsComponent; //Field offset: 0x68
	[SerializeField]
	private ShowUIObjectComponent _showQuitComponent; //Field offset: 0x70
	private Simulation _simulation; //Field offset: 0x78
	private GameServerIntegration _gameServerIntegration; //Field offset: 0x80
	private SignalRouter _signalRouter; //Field offset: 0x88
	private SimConcedeState _simState; //Field offset: 0x90
	private bool _localPendingRequest; //Field offset: 0x94
	private bool _canShowOptionsConcedeButton; //Field offset: 0x95
	private SignalReceiver _signalReceiver; //Field offset: 0x98
	private SignalStream _rightClickReleaseStream; //Field offset: 0xA0
	private float _concedeDeniedTime; //Field offset: 0xA8
	private bool _shouldHideConcedePopup; //Field offset: 0xAC

	public bool IsOptionsOrQuitPopupShown
	{
		 get { } //Length: 63
	}

	private bool IsSimState
	{
		private get { } //Length: 24
	}

	public ConcedeFlowUIController() { }

	public void ConfirmConcede() { }

	public void DenyConcede() { }

	public bool get_IsOptionsOrQuitPopupShown() { }

	private bool get_IsSimState() { }

	private SimConcedeState GetCurrentSimState(FrameUpdatedEventArgs args) { }

	public void HideConfirmationModal() { }

	private void OnClickReleaseSignal(Signal signal) { }

	private void OnGameConnectionLost(GameConnectionLost lost) { }

	private void OnInGameSelectorShown(UIHideInGameSelectorSignal _) { }

	private void OnLocalArmyChanged(LocalArmyChangedSignal signal) { }

	public void OnQuitFTUE(QuitFTUESignal data) { }

	public void ReplayEndGame() { }

	public void ShowConfirmationModal() { }

	private void ShowInactiveState() { }

	private void ShowNormalState() { }

	private void ShowSimConcedeState() { }

	private void Simulation_FrameUpdated(object sender, FrameUpdatedEventArgs args) { }

	private void Simulation_GameCompleted(object sender, GameCompletedEventArgs e) { }

	public void SpectateLeaveGame() { }

	public void TryHideOptionsConcedeView() { }

	private void TryShowOptionConcedeButton(object sender, FrameUpdatedEventArgs args) { }

	public void TryShowOptionsConcedeView() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

	private override void Uncapped.Lifecycle.IReleaseHandler.Release() { }

}

