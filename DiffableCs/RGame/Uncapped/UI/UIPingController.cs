namespace Uncapped.UI;

public class UIPingController : UIObject, IInjectGameDependencies, ICreateHandler
{
	[CompilerGenerated]
	private sealed class <ProcessUpdate>d__24 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIPingController <>4__this; //Field offset: 0x18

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
		public <ProcessUpdate>d__24(int <>1__state) { }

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

	[SerializeField]
	private UIContainer _showPingsButtonContainer; //Field offset: 0x38
	[SerializeField]
	private UIContainer _pingSelector; //Field offset: 0x40
	private GameServerIntegration _gameServer; //Field offset: 0x48
	private Simulation _simulation; //Field offset: 0x50
	private SignalRouter _signalRouter; //Field offset: 0x58
	private CoroutineHandle _updateHandle; //Field offset: 0x60
	private List<PingButtonVM> _allPingButtons; //Field offset: 0x68
	private List<PingButtonVM> _nonSelectorPingButtons; //Field offset: 0x70
	private bool _isShown; //Field offset: 0x78
	private SignalReceiver _signalReceiver; //Field offset: 0x80
	private SignalStream _rightClickReleaseStream; //Field offset: 0x88

	private bool IsSelectorVisible
	{
		private get { } //Length: 43
	}

	public UIPingController() { }

	private void DisableInteractability() { }

	private bool get_IsSelectorVisible() { }

	private void Hide(bool isInstant) { }

	public virtual void Initialize() { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	private void OnClickReleaseSignal(Signal signal) { }

	private void OnFrameUpdated(object sender, FrameUpdatedEventArgs e) { }

	private void OnGameCompleted(object sender, GameCompletedEventArgs e) { }

	private void OnInGameSelectorShown(UIHideInGameSelectorSignal _) { }

	private void OnLocalArmyChanged(LocalArmyChangedSignal _) { }

	private void OnPingStartInput(PingStartInputSignal signal) { }

	[IteratorStateMachine(typeof(<ProcessUpdate>d__24))]
	private IEnumerator<Single> ProcessUpdate() { }

	public virtual void Release() { }

	private void Show() { }

	public void TryHidePingSelector() { }

	public void TryTogglePingSelector() { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private void UpdateDisplay() { }

	private void UpdateInteractability() { }

	private void UpdateVisibility() { }

}

