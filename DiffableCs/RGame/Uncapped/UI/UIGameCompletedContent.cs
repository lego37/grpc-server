namespace Uncapped.UI;

public class UIGameCompletedContent : UIObject, IInjectGameDependencies
{
	[CompilerGenerated]
	private sealed class <Coroutine_DisplayPopup>d__18 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIGameCompletedContent <>4__this; //Field offset: 0x18
		public bool isWinner; //Field offset: 0x20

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
		public <Coroutine_DisplayPopup>d__18(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class <Coroutine_EndSimulation>d__21 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public float waitTime; //Field offset: 0x18
		public UIGameCompletedContent <>4__this; //Field offset: 0x20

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
		public <Coroutine_EndSimulation>d__21(int <>1__state) { }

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

	[Header("Victory/Defeat Popup")]
	[SerializeField]
	[Tooltip("Controls how many seconds should we wait before starting to fade in the end-game popup after a team wins/loses")]
	private float _endGamePopupDelayDuration; //Field offset: 0x38
	[SerializeField]
	[Tooltip("Controls how many seconds we wait before ending the game for real (i.e. disposing of the popup)")]
	private float _endGamePopupDisplayTime; //Field offset: 0x3C
	[SerializeField]
	private AssetReference _gameCompleteWinUIView; //Field offset: 0x40
	[SerializeField]
	private AssetReference _gameCompleteLossUIView; //Field offset: 0x48
	[Header("Game Demo Controls")]
	[SerializeField]
	private Button _endGameContinueButton; //Field offset: 0x50
	private CoroutineHandle _fadeOutPopupCoroutine; //Field offset: 0x58
	private CoroutineHandle _endGameCoroutine; //Field offset: 0x5C
	private AsyncOperationHandle<GameObject> _uiViewObject; //Field offset: 0x60
	private Simulation _simulation; //Field offset: 0x80
	private ServiceManager _serviceManager; //Field offset: 0x88
	private bool _endGameResponseReceived; //Field offset: 0x90
	private SimulationShutdownReason _shutdownReason; //Field offset: 0x94
	private SignalRouter _signalRouter; //Field offset: 0x98
	private MatchDataManager _matchData; //Field offset: 0xA0

	public UIGameCompletedContent() { }

	[IteratorStateMachine(typeof(<Coroutine_DisplayPopup>d__18))]
	public IEnumerator<Single> Coroutine_DisplayPopup(bool isWinner) { }

	[IteratorStateMachine(typeof(<Coroutine_EndSimulation>d__21))]
	public IEnumerator<Single> Coroutine_EndSimulation(float waitTime) { }

	private void EndSimulation() { }

	private void HandleEndOfGameResponse(EndOfGameResponse _, Error error) { }

	public virtual void Initialize() { }

	public virtual void Release() { }

	private void SimEvent_GameCompleted(object sender, GameCompletedEventArgs eventData) { }

	private void UIViewObject_Completed(AsyncOperationHandle<GameObject> obj) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

}

