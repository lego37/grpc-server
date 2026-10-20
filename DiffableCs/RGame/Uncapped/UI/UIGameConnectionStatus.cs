namespace Uncapped.UI;

public class UIGameConnectionStatus : UIObject, IInjectGameDependencies, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <ReconnectingSequence>d__21 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIGameConnectionStatus <>4__this; //Field offset: 0x18
		public float shortReconnectingTime; //Field offset: 0x20
		public float longReconnectingTime; //Field offset: 0x24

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
		public <ReconnectingSequence>d__21(int <>1__state) { }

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

	private SignalRouter _signalRouter; //Field offset: 0x38
	private ReconnectingClientConfig _reconnectClientConfig; //Field offset: 0x40
	private GameServerIntegration _gameServerIntegration; //Field offset: 0x48
	private IUIObjectPool _uiPool; //Field offset: 0x50
	private bool _isTrackingGameConnection; //Field offset: 0x58
	private UIObject _activeModal; //Field offset: 0x60
	private CoroutineHandle _reconnectingHandle; //Field offset: 0x68
	private int _forceRetryCount; //Field offset: 0x6C
	private bool _delayedGameConnection; //Field offset: 0x70
	[SerializeField]
	private ShowUIObject _shortReconnectingModal; //Field offset: 0x78
	[SerializeField]
	private ShowUIObject _longReconnectingModal; //Field offset: 0x80
	[SerializeField]
	private ShowUIObject _gameConnectionActionDelayedModal; //Field offset: 0x88
	[SerializeField]
	private ShowUIObject _connectionIdleModal; //Field offset: 0x90

	public UIGameConnectionStatus() { }

	private void HideExistingModal() { }

	public virtual void Initialize() { }

	public void OnForceRetryReconnect() { }

	private void OnGameConnectionActionReceiveDelayed(GameConnectionActionReceiveDelayed _) { }

	private void OnGameConnectionActionReceiveRestored(GameConnectionActionReceiveRestored _) { }

	private void OnGameConnectionLost(GameConnectionLost lost) { }

	private void OnGameConnectionRestablished(GameConnectionRestablished restablished) { }

	private void OnGameStateCleanedUp(SimulationShutdownReason _) { }

	private void OnModalReleased() { }

	public void OnQuitGame() { }

	private void OnStartJoiningGame() { }

	private void OnSucceededToJoinGame(GameData data, GameConnectionInfo connectionInfo) { }

	[IteratorStateMachine(typeof(<ReconnectingSequence>d__21))]
	private IEnumerator<Single> ReconnectingSequence(float shortReconnectingTime, float longReconnectingTime) { }

	public virtual void Release() { }

	private void ShowModal(ShowUIObject showUIObject) { }

	private void StartReconnectingFlow(float shortReconnectingTime, float longReconnectingTime) { }

	private void StopExistingReconnectingFlow() { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

