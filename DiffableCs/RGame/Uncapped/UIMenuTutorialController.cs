namespace Uncapped;

public class UIMenuTutorialController
{
	[CompilerGenerated]
	private sealed class <DelayedCheckTutorialTrigger>d__9 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIMenuTutorialController <>4__this; //Field offset: 0x18
		public bool isInitialization; //Field offset: 0x20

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
		public <DelayedCheckTutorialTrigger>d__9(int <>1__state) { }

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
	private StateMachine _stateMachine; //Field offset: 0x10
	[SerializeField]
	private UIMenuTutorialTrigger[] _tutorials; //Field offset: 0x18
	private SignalRouter _signalRouter; //Field offset: 0x20
	private MenuObjectiveOwner _objectiveOwner; //Field offset: 0x28
	private bool _shouldDelayTrigger; //Field offset: 0x30
	private CoroutineHandle _delayedTriggerCheck; //Field offset: 0x34

	public UIMenuTutorialController() { }

	public void CheckTutorialTrigger(bool isInitialization) { }

	[IteratorStateMachine(typeof(<DelayedCheckTutorialTrigger>d__9))]
	private IEnumerator<Single> DelayedCheckTutorialTrigger(bool isInitialization) { }

	public void EndMission() { }

	private void HandleCinematicFinishedSignal(CinematicFinishedSignal signal) { }

	private void HandleCinematicStartedSignal(PlayCinematicSignal signal) { }

	private void HandleMainMenuPopupFlowState(MainMenuEntryPopupFlowStateSignal signal) { }

	public void Init(IGameDependenciesProvider gameDeps, IMenuDependenciesProvider menuDeps, GameObject root) { }

	public void Release() { }

	public void StartMission(string eventName) { }

}

