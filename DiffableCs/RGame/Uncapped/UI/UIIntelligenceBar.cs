namespace Uncapped.UI;

public class UIIntelligenceBar : UIObject, IPlayerInputSubscriber, IInjectGameDependencies
{
	[CompilerGenerated]
	private sealed class <UpdateProcess>d__43 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIIntelligenceBar <>4__this; //Field offset: 0x18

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
		public <UpdateProcess>d__43(int <>1__state) { }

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

	internal class AllianceDecks
	{
		public UIPlayerDeck[] PlayerDecks; //Field offset: 0x10

		public AllianceDecks() { }

	}

	private enum InputDisplayBehaviour
	{
		HoldToDisplay = 0,
		PressToToggleVisibility = 1,
	}

	[SerializeField]
	private GameObject _decksContainer; //Field offset: 0x38
	[SerializeField]
	private AllianceDecks[] _allianceDecks; //Field offset: 0x40
	[SerializeField]
	private InputDisplayBehaviour _inputBehaviour; //Field offset: 0x48
	private Simulation _simulation; //Field offset: 0x50
	private GameServerIntegration _gameServerIntegration; //Field offset: 0x58
	private PlayerInputHandler _playerInputHandler; //Field offset: 0x60
	private SignalRouter _signalRouter; //Field offset: 0x68
	private UnitCounterClientConfig _unitCountersConfig; //Field offset: 0x70
	private ABetterChoiceExperiments _abExperiments; //Field offset: 0x78
	private MatchDataManager _matchDataManager; //Field offset: 0x80
	private bool _showDecks; //Field offset: 0x88
	private bool _isSimDataDirty; //Field offset: 0x89
	private CoroutineHandle _update; //Field offset: 0x8C
	[CompilerGenerated]
	private bool <IsMouseHover>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private IntKey<UnitType> <MouseHoverUnit>k__BackingField; //Field offset: 0x94
	[CompilerGenerated]
	private uint <MouseHoverArmy>k__BackingField; //Field offset: 0x98

	public private bool IsMouseHover
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public bool IsShowingDecks
	{
		 get { } //Length: 8
	}

	public private uint MouseHoverArmy
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private IntKey<UnitType> MouseHoverUnit
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public UIIntelligenceBar() { }

	public UIPlayerDeckUnit FindUnitInPlayerDeck(uint armyId, IntKey<UnitType> unit) { }

	[CompilerGenerated]
	public bool get_IsMouseHover() { }

	public bool get_IsShowingDecks() { }

	[CompilerGenerated]
	public uint get_MouseHoverArmy() { }

	[CompilerGenerated]
	public IntKey<UnitType> get_MouseHoverUnit() { }

	public virtual void Initialize() { }

	private void OnCountdownFinished(CountdownFinishedSignal _) { }

	private void OnEndHoverPlayerDeckUnit(PointerEndHoverPlayerDeckUnitSignal _) { }

	private void OnShowDeckUICanceled(CallbackContext context) { }

	private void OnShowDeckUIPeformed(CallbackContext context) { }

	private void OnStartHoverPlayerDeckUnit(PointerStartHoverPlayerDeckUnitSignal signal) { }

	private void ProcessUpdate() { }

	public virtual void Release() { }

	public void ResetState() { }

	[CompilerGenerated]
	private void set_IsMouseHover(bool value) { }

	[CompilerGenerated]
	private void set_MouseHoverArmy(uint value) { }

	[CompilerGenerated]
	private void set_MouseHoverUnit(IntKey<UnitType> value) { }

	private void ShowPlayerDeck(SimPlayer player) { }

	private void Simulation_FrameUpdated(object sender, FrameUpdatedEventArgs e) { }

	private void Simulation_GameCompleted(object sender, GameCompletedEventArgs e) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.IPlayerInputSubscriber.SubscribeInputActions(PlayerInputHandler playerInputHandler) { }

	private override void Uncapped.IPlayerInputSubscriber.UnsubscribeInputActions(PlayerInputHandler playerInputHandler) { }

	[IteratorStateMachine(typeof(<UpdateProcess>d__43))]
	private IEnumerator<Single> UpdateProcess() { }

}

