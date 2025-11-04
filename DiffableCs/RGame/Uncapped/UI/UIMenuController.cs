namespace Uncapped.UI;

public class UIMenuController : MonoBehaviour, IUIRoot, IInjectMenuDependencies, IInjectGameDependencies, ICreateHandler
{
	private NavigationStack _navigationStack; //Field offset: 0x20
	private IUIObjectPool _pool; //Field offset: 0x28
	private IMenuSceneManager _menuSceneManager; //Field offset: 0x30
	private IMenuFlowController _menuFlowGraph; //Field offset: 0x38
	private FeatureToggles _featureToggles; //Field offset: 0x40
	private FrontServerIntegration _frontServerIntegration; //Field offset: 0x48
	private SignalRouter _signalRouter; //Field offset: 0x50
	[SerializeField]
	private ShowUIObject _showMainMenu; //Field offset: 0x58
	[SerializeField]
	private ShowUIObject<KoreanComplianceDialogVM> _showComplianceDialog; //Field offset: 0x60
	[SerializeField]
	private UIMenuTutorialController _tutorialController; //Field offset: 0x68
	private UIObject _mainMenu; //Field offset: 0x70
	private KoreanComplianceDialogVM _complianceDialog; //Field offset: 0x78
	private IMenuDependenciesProvider _menuDependencies; //Field offset: 0x80
	private IGameDependenciesProvider _gameDependencies; //Field offset: 0x88

	private override Transform Uncapped.UI.IUIRoot.Root
	{
		private get { } //Length: 78
	}

	public UIMenuController() { }

	private void HandleNavigationCompleteSignal(UIFlowGraphNavigationCompleteSignal signal) { }

	public void Initialize() { }

	private void On3dUIEnabledChanged(ValueChangedArgs<Boolean> args) { }

	private void OnCockpitLoaded() { }

	private void OnJudgeLogin(JudgeLoginData judgeData) { }

	private void OnMatchmakingStatusChanged(MatchmakingStatusSignal signal) { }

	public void Release() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private override Transform Uncapped.UI.IUIRoot.get_Root() { }

	private void UpdateVisibility(bool showMenuUI) { }

}

