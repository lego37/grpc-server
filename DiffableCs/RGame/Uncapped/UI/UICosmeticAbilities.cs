namespace Uncapped.UI;

public class UICosmeticAbilities : UIObject, IInjectGameDependencies, ICreateHandler
{
	[CompilerGenerated]
	private sealed class <ProcessLateUpdate>d__24 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UICosmeticAbilities <>4__this; //Field offset: 0x18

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
		public <ProcessLateUpdate>d__24(int <>1__state) { }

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
	private UIContainer _showCosmeticsButton; //Field offset: 0x38
	[SerializeField]
	private UIContainer _cosmeticsSelector; //Field offset: 0x40
	[SerializeField]
	private UIPerformEmoteButton[] _performEmoteButtons; //Field offset: 0x48
	private CadenceManager _cadenceManager; //Field offset: 0x50
	private GameServerIntegration _gameServer; //Field offset: 0x58
	private Simulation _simulation; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68
	private EmoteSystem _emoteSystem; //Field offset: 0x70
	private CoroutineHandle _updateHandle; //Field offset: 0x78
	private bool _isLocalArmyDirty; //Field offset: 0x7C
	private SignalReceiver _signalReceiver; //Field offset: 0x80
	private SignalStream _rightClickReleaseStream; //Field offset: 0x88

	private bool IsSelectorVisible
	{
		private get { } //Length: 43
	}

	public UICosmeticAbilities() { }

	private bool get_IsSelectorVisible() { }

	public virtual void Initialize() { }

	public override void Inject(IGameDependenciesProvider dependencies) { }

	private void OnClickReleaseSignal(Signal signal) { }

	private void OnGameCompleted(object sender, GameCompletedEventArgs e) { }

	private void OnInGameSelectorShown(UIHideInGameSelectorSignal _) { }

	private void OnLocalArmyChanged(LocalArmyChangedSignal signal) { }

	[IteratorStateMachine(typeof(<ProcessLateUpdate>d__24))]
	private IEnumerator<Single> ProcessLateUpdate() { }

	public virtual void Release() { }

	public void StartPerformSpray() { }

	public void TryHideEmoteSprayView() { }

	public void TryToggleEmoteSpraySelector() { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private void UpdateEmoteButtonInteractability() { }

	private void UpdateEmoteCosmetics() { }

}

