namespace Uncapped.UI;

public class UILoginFlowController : UIObject, IInjectMenuDependencies, ICreateHandler
{
	[CompilerGenerated]
	private sealed class <DisconnectSequence>d__27 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UILoginFlowController <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <DisconnectSequence>d__27(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private AccountService _accountService; //Field offset: 0x38
	private FrontServerIntegration _frontServer; //Field offset: 0x40
	private GameServerIntegration _gameServer; //Field offset: 0x48
	private SignalRouter _signalRouter; //Field offset: 0x50
	private ReconnectingClientConfig _reconnectClientConfig; //Field offset: 0x58
	private IUIObjectPool _uiPool; //Field offset: 0x60
	private bool _isTrackingGameConnection; //Field offset: 0x68
	private UIObject _activeModal; //Field offset: 0x70
	private ShowUIObject _activeShowUIObject; //Field offset: 0x78
	private bool _hasConnected; //Field offset: 0x80
	private CoroutineHandle _disconnectSequenceHandle; //Field offset: 0x84
	[SerializeField]
	private ShowUIObject _connectingModal; //Field offset: 0x88
	[SerializeField]
	private ShowUIObject _reconnectingModal; //Field offset: 0x90
	[SerializeField]
	private ShowUIObject _disconnectedModal; //Field offset: 0x98
	[SerializeField]
	private ShowUIObject _connectionIdleModal; //Field offset: 0xA0
	[SerializeField]
	private ShowUIObject _servicesUnavailableModal; //Field offset: 0xA8
	[SerializeField]
	private ShowUIObject _underMaintenanceModal; //Field offset: 0xB0

	public UILoginFlowController() { }

	public virtual void Destroy() { }

	[IteratorStateMachine(typeof(<DisconnectSequence>d__27))]
	private IEnumerator<Single> DisconnectSequence() { }

	private void HideExistingModal() { }

	private void HideReconnectUI() { }

	public virtual void Initialize() { }

	private void OnConnectionStatusChanged(ConnectionStatusSignal signal) { }

	private void OnGameStateCleanedUp(SimulationShutdownReason _) { }

	private void OnModalReleased() { }

	public void OnQuitApplication() { }

	private void OnStartJoiningGame() { }

	public virtual void Release() { }

	public void RetryLogin() { }

	private void ShowModal(ShowUIObject showUIObject) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	private void UpdateView(ConnectionStatus status) { }

}

