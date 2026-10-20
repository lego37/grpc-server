namespace Uncapped;

public class OverlayCanvasController : MonoBehaviour, IInjectGameDependencies, IInjectMenuDependencies, ICreateHandler, IDestroyHandler
{
	private IUIObjectPool _uiPool; //Field offset: 0x20
	private SignalRouter _signalRouter; //Field offset: 0x28
	private Simulation _simulation; //Field offset: 0x30
	private UILoadingScreen _loadingScreen; //Field offset: 0x38

	public OverlayCanvasController() { }

	private void CleanupLoadingScreen() { }

	private void CycleLoadingScreenTip(CycleLoadingScreenTipSignal signal) { }

	private void HideLoadingScreen(HideLoadingScreenSignal signal) { }

	private void PromptWaitForMatchStart(ReadyToPlaySignal signal) { }

	private void ShowLoadingScreen(ShowLoadingScreenSignal signal) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.Lifecycle.IDestroyHandler.Destroy() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

