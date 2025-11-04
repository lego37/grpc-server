namespace Uncapped.UI;

public class KoreanComplianceDialogVM : ViewModel<JudgeLoginData>, IInjectMenuDependencies
{
	private FrontServerIntegration _frontServer; //Field offset: 0x58
	private IUIObjectPool _uiPool; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68
	private PlayerInputHandler _inputHandler; //Field offset: 0x70
	private bool _hasTextFieldFocus; //Field offset: 0x78
	public CanvasWebViewPrefab CanvasWebViewPrefab; //Field offset: 0x80

	public KoreanComplianceDialogVM() { }

	protected void CloseWebView(int _) { }

	public virtual void Initialize() { }

	private void OnCanvasInitialized(object _, EventArgs _2) { }

	private void OnCloseRequested(object sender, EventArgs eventArgs) { }

	public void OnConfirm() { }

	private void OnConnectionStatusChanged(ConnectionStatusSignal signal) { }

	private void OnFocusedInputFieldChanged(object sender, FocusedInputFieldChangedEventArgs e) { }

	private void OnMessageEmitted(object sender, EventArgs<String> eventArgs) { }

	private void ProcessAISInstructions() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

