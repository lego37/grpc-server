namespace Uncapped;

public class UIGameController : MonoBehaviour, IUIRoot, IInjectGameDependencies, IInjectMenuDependencies, ICreateHandler, IDestroyHandler
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public UIGameController <>4__this; //Field offset: 0x10
		public AssetReferenceT<TimelineAsset> inGameUITimeline; //Field offset: 0x18

		public <>c__DisplayClass30_0() { }

		internal void <OnShowInGameUI>b__0(AsyncOperationHandle<TimelineAsset> introTimelineOp) { }

	}

	private Simulation _simulation; //Field offset: 0x20
	private ServiceManager _serviceManager; //Field offset: 0x28
	private SignalRouter _signalRouter; //Field offset: 0x30
	private IUIObjectPool _uiPool; //Field offset: 0x38
	private IGameSettingController _gameSettingController; //Field offset: 0x40
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0x48
	private TutorialConfig _tutorialConfig; //Field offset: 0x50
	private AssetReference _activeLoadedIntroAnimation; //Field offset: 0x58
	[SerializeField]
	private ShowUIObject _showInGameContent; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private UIGameScreenInput <ScreenInput>k__BackingField; //Field offset: 0x68
	private UIInGameContent _inGameContent; //Field offset: 0x70
	private bool _isInGameContentVisible; //Field offset: 0x78
	private GameModeConfig _gameModeConfig; //Field offset: 0x80

	public bool IsInGameContentVisible
	{
		 get { } //Length: 5
	}

	public MinimapManager MinimapManager
	{
		 get { } //Length: 233
	}

	public private UIGameScreenInput ScreenInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private override Transform Uncapped.UI.IUIRoot.Root
	{
		private get { } //Length: 78
	}

	public UIGameController() { }

	public bool get_IsInGameContentVisible() { }

	public MinimapManager get_MinimapManager() { }

	[CompilerGenerated]
	public UIGameScreenInput get_ScreenInput() { }

	internal void HandleReset(ResetMode resetMode) { }

	private void OnHideInGameUI(HideInGameUISignal _) { }

	private void OnShowInGameUI(ShowInGameUISignal signal) { }

	public void ReleaseContent() { }

	[CompilerGenerated]
	private void set_ScreenInput(UIGameScreenInput value) { }

	public void SetContentVisibility(bool isVisible) { }

	private void SimEvent_GameCreated(object sender, GameCreatedEventArgs e) { }

	private void SimEvent_SimulationShutdown(object sender, SimulationShutdownEventArgs e) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IDestroyHandler.Destroy() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private override Transform Uncapped.UI.IUIRoot.get_Root() { }

}

