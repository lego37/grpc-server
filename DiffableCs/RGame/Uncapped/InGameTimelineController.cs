namespace Uncapped;

public class InGameTimelineController : MonoBehaviour, IInjectGameDependencies, IInitializeHandler, IDestroyHandler, ITimelineContextProvider
{
	[CompilerGenerated]
	private sealed class <GameTimelineUpdate>d__14 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public InGameTimelineController <>4__this; //Field offset: 0x18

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
		public <GameTimelineUpdate>d__14(int <>1__state) { }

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
	private PlayableDirector _inGamePlayableDirector; //Field offset: 0x20
	private SignalRouter _signalRouter; //Field offset: 0x28
	private Simulation _simulation; //Field offset: 0x30
	private ServiceManager _serviceManager; //Field offset: 0x38
	private IAudioManager _audioManager; //Field offset: 0x40
	private CoroutineHandle _gameTimelineUpdateHandle; //Field offset: 0x48
	private IPresentationTime _presentationTime; //Field offset: 0x50
	private float _lastSimPresentedFrameTime; //Field offset: 0x58

	private override IAudioManager Uncapped.ITimelineContextProvider.AudioManager
	{
		private get { } //Length: 5
	}

	public InGameTimelineController() { }

	[IteratorStateMachine(typeof(<GameTimelineUpdate>d__14))]
	private IEnumerator<Single> GameTimelineUpdate() { }

	private void OnShowInGameUI(ShowInGameUISignal _) { }

	private void Simulation_FrameUpdated(object sender, FrameUpdatedEventArgs args) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override IAudioManager Uncapped.ITimelineContextProvider.get_AudioManager() { }

	private override void Uncapped.Lifecycle.IDestroyHandler.Destroy() { }

	private override void Uncapped.Lifecycle.IInitializeHandler.Initialize() { }

}

