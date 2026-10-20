namespace Uncapped.UI;

public class UIInGameContent : UIObject, IInjectGameDependencies, IInjectMenuDependencies, ICreateHandler, ITimelineContextProvider
{
	[CompilerGenerated]
	private sealed class <GameIntroCompleted>d__48 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIInGameContent <>4__this; //Field offset: 0x18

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
		public <GameIntroCompleted>d__48(int <>1__state) { }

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
	private sealed class <GameIntroUIAnimationSequence>d__47 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIInGameContent <>4__this; //Field offset: 0x18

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
		public <GameIntroUIAnimationSequence>d__47(int <>1__state) { }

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
	private CommandPanel _commandPanel; //Field offset: 0x38
	[SerializeField]
	private MinimapManager _minimapManager; //Field offset: 0x40
	[SerializeField]
	private ControlGroupPanel _controlGroupPanel; //Field offset: 0x48
	[SerializeField]
	private UIPlayerFunds _funds; //Field offset: 0x50
	[SerializeField]
	private UICompass _compass; //Field offset: 0x58
	[SerializeField]
	private UIObserverContent _observerContent; //Field offset: 0x60
	[SerializeField]
	private PlayableDirector _introPlayableDirector; //Field offset: 0x68
	[SerializeField]
	private UIAnimator[] _outroUIAnimators; //Field offset: 0x70
	[SerializeField]
	private ShowUIObject<UIIntelligenceBar> _playerIntelligenceBar; //Field offset: 0x78
	[SerializeField]
	private ShowUIObject<UIIntelligenceBar> _watcherIntelligenceBar; //Field offset: 0x80
	private UIIntelligenceBar _intelligenceBar; //Field offset: 0x88
	[SerializeField]
	private ShowUIObject<UIInGameReplayController> _replayUI; //Field offset: 0x90
	private UIInGameReplayController _replayController; //Field offset: 0x98
	private Simulation _simulation; //Field offset: 0xA0
	private ServiceManager _serviceManager; //Field offset: 0xA8
	private AlertManager _alertManager; //Field offset: 0xB0
	private IUIRoot _gameUIRoot; //Field offset: 0xB8
	private CameraController _cameraController; //Field offset: 0xC0
	private Camera _uiCamera; //Field offset: 0xC8
	private IUIObjectPool _uiPool; //Field offset: 0xD0
	private SignalRouter _signalRouter; //Field offset: 0xD8
	private IPresentationTime _presentationTime; //Field offset: 0xE0
	private CoroutineHandle _gameIntroUIAnimationHandle; //Field offset: 0xE8
	private CoroutineHandle _gameIntroCompleteHandle; //Field offset: 0xEC
	private float _lastSimPresentedFrameTime; //Field offset: 0xF0
	private IGameDependenciesProvider _gameDepsProvider; //Field offset: 0xF8
	private MatchDataManager _matchDataManager; //Field offset: 0x100
	private GameServerIntegration _gameServer; //Field offset: 0x108
	private bool _canSendGameIntroCompleteSignal; //Field offset: 0x110

	public override IAudioManager AudioManager
	{
		 get { } //Length: 81
	}

	public CommandPanel CommandPanel
	{
		 get { } //Length: 5
	}

	public ControlGroupPanel ControlGroupPanel
	{
		 get { } //Length: 5
	}

	public MinimapManager MinimapManager
	{
		 get { } //Length: 5
	}

	public UIInGameContent() { }

	[IteratorStateMachine(typeof(<GameIntroCompleted>d__48))]
	private IEnumerator<Single> GameIntroCompleted() { }

	[IteratorStateMachine(typeof(<GameIntroUIAnimationSequence>d__47))]
	private IEnumerator<Single> GameIntroUIAnimationSequence() { }

	public override IAudioManager get_AudioManager() { }

	public CommandPanel get_CommandPanel() { }

	public ControlGroupPanel get_ControlGroupPanel() { }

	public MinimapManager get_MinimapManager() { }

	private float GetCurrentIntroTime() { }

	internal void HandleReset(ResetMode resetMode) { }

	public virtual void Initialize() { }

	public void OnAdditionalLoadingComplete() { }

	private void OnCountdownFinished(CountdownFinishedSignal signal) { }

	private void OnOffscrenCombat(Vector3 worldPosition) { }

	public void PlayGameIntroUIAnimation(TimelineAsset introTimeline) { }

	public virtual void Release() { }

	public void ShouldWaitForAdditionalLoading(bool val) { }

	private void Simulation_FrameUpdated(object sender, FrameUpdatedEventArgs args) { }

	private void Simulation_GameCompleted(object sender, GameCompletedEventArgs args) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

