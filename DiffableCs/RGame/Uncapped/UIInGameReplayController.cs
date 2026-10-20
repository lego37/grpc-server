namespace Uncapped;

public class UIInGameReplayController : UIObject, IInjectGameDependencies, ICreateHandler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SimPlayer, UInt32> <>9__65_0; //Field offset: 0x8
		public static Func<SimPlayer, UInt32> <>9__65_1; //Field offset: 0x10
		public static Func<SimPlayer, SpectatedPlayerOption> <>9__65_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal uint <UpdateDropdown>b__65_0(SimPlayer player) { }

		internal uint <UpdateDropdown>b__65_1(SimPlayer player) { }

		internal SpectatedPlayerOption <UpdateDropdown>b__65_2(SimPlayer player) { }

	}

	[CompilerGenerated]
	private sealed class <ProcessLateUpdate>d__48 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UIInGameReplayController <>4__this; //Field offset: 0x18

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
		public <ProcessLateUpdate>d__48(int <>1__state) { }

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

	private enum LiveState
	{
		Invalid = 0,
		Live = 1,
		ConsideredLive = 2,
		Behind = 3,
	}

	private class SpectatedPlayerOption : IEquatable<SpectatedPlayerOption>
	{
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly uint <ArmyId>k__BackingField; //Field offset: 0x18

		public uint ArmyId
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		[CompilerGenerated]
		[Nullable(1)]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 175
		}

		public string Name
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public SpectatedPlayerOption(string Name, uint ArmyId) { }

		[CompilerGenerated]
		protected SpectatedPlayerOption(SpectatedPlayerOption original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public override SpectatedPlayerOption <Clone>$() { }

		[CompilerGenerated]
		public void Deconstruct(out string Name, out uint ArmyId) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(SpectatedPlayerOption other) { }

		[CompilerGenerated]
		public uint get_ArmyId() { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override Type get_EqualityContract() { }

		[CompilerGenerated]
		public string get_Name() { }

		[CompilerGenerated]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(SpectatedPlayerOption left, SpectatedPlayerOption right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(SpectatedPlayerOption left, SpectatedPlayerOption right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected override bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public void set_ArmyId(uint value) { }

		[CompilerGenerated]
		public void set_Name(string value) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual string ToString() { }

	}

	[SerializeField]
	private Single[] _playbackSpeeds; //Field offset: 0x38
	[Range(0, 5)]
	[SerializeField]
	private float _liveLagThreshold; //Field offset: 0x40
	[Range(0, 5)]
	[SerializeField]
	private float _liveLagUITolerance; //Field offset: 0x44
	[SerializeField]
	[Tooltip("Container for all playback buttons (e.g. play/pause/speedup/slowdown buttons)")]
	private GameObject _playbackButtonContainer; //Field offset: 0x48
	[SerializeField]
	private UIButton _startOverButton; //Field offset: 0x50
	[SerializeField]
	private UIButton _playButton; //Field offset: 0x58
	[SerializeField]
	private UIButton _pauseButton; //Field offset: 0x60
	[SerializeField]
	private UIButton _decreaseSpeedButton; //Field offset: 0x68
	[SerializeField]
	private UIButton _increaseSpeedButton; //Field offset: 0x70
	[SerializeField]
	private TMP_Text _playbackSpeedText; //Field offset: 0x78
	[SerializeField]
	private UIToggle _lockCameraToggle; //Field offset: 0x80
	[SerializeField]
	private Image _bufferedFramesFill; //Field offset: 0x88
	[SerializeField]
	private Image _currentFrameFill; //Field offset: 0x90
	[SerializeField]
	private UIButton _minimizeButton; //Field offset: 0x98
	[SerializeField]
	private GameObject _minimizeTooltip; //Field offset: 0xA0
	[SerializeField]
	private UIButton _maximizeButton; //Field offset: 0xA8
	[SerializeField]
	private GameObject _maximizeTooltip; //Field offset: 0xB0
	[SerializeField]
	private GameObject _spectatedPlayerContainer; //Field offset: 0xB8
	[SerializeField]
	private GameObject _spectatingHeaderText; //Field offset: 0xC0
	[SerializeField]
	private TMP_Text _spectatedPlayerName; //Field offset: 0xC8
	[SerializeField]
	private GameObject _liveButtonContainer; //Field offset: 0xD0
	[SerializeField]
	private UIButton _liveButton; //Field offset: 0xD8
	[SerializeField]
	private TMP_Text _liveButtonText; //Field offset: 0xE0
	[SerializeField]
	private LocalizedString _goLiveText; //Field offset: 0xE8
	[SerializeField]
	private LocalizedString _seekingLiveText; //Field offset: 0xF0
	[SerializeField]
	private LocalizedString _currentlyLiveText; //Field offset: 0xF8
	[SerializeField]
	private LocalizedString _currentlyPausedText; //Field offset: 0x100
	[SerializeField]
	private GameObject _showFoWContainer; //Field offset: 0x108
	[SerializeField]
	private UIToggle _showFoWToggle; //Field offset: 0x110
	[SerializeField]
	private GameObject _playerDropdownContainer; //Field offset: 0x118
	[SerializeField]
	private TMP_Dropdown _playerDropdown; //Field offset: 0x120
	[SerializeField]
	private LocalizedString _spectateAllText; //Field offset: 0x128
	private float _replayDisplaySpeed; //Field offset: 0x130
	private SpectatedPlayerOption _spectateAllPlayerOption; //Field offset: 0x138
	private List<SpectatedPlayerOption> _playerOptions; //Field offset: 0x140
	private bool _rebuildPlayerDropdown; //Field offset: 0x148
	private CoroutineHandle _updateCoroutine; //Field offset: 0x14C
	private Replay _replay; //Field offset: 0x150
	private Simulation _simulation; //Field offset: 0x158
	private LiveState _cachedLiveState; //Field offset: 0x160
	private bool _isMinimized; //Field offset: 0x164

	public bool IsMinimized
	{
		 get { } //Length: 8
		 set { } //Length: 775
	}

	public UIInGameReplayController() { }

	private void ChangePlaybackSpeed(float playbackSpeed) { }

	private LiveState EvaluateLiveState() { }

	public bool get_IsMinimized() { }

	private int GetPlaybackSpeedIndex(float playbackSpeed) { }

	public virtual void Initialize() { }

	private void OnDecreasePlaybackSpeedClicked() { }

	private void OnFoWToggle() { }

	private void OnGoLiveClicked() { }

	private void OnIncreasePlaybackSpeedClicked() { }

	private void OnMaximized() { }

	private void OnMinimized() { }

	private void OnPauseClicked() { }

	private void OnPlayClicked() { }

	private void OnPlayerJoined(SimPlayer simPlayer) { }

	private void OnPlayerPerspectiveChanged(int index) { }

	private void OnStartOverClicked() { }

	private void OnToggleLockCamera() { }

	[IteratorStateMachine(typeof(<ProcessLateUpdate>d__48))]
	private IEnumerator<Single> ProcessLateUpdate() { }

	public virtual void Release() { }

	public void set_IsMinimized(bool value) { }

	private override void Uncapped.IInjectGameDependencies.Inject(IGameDependenciesProvider dependencies) { }

	private override void Uncapped.Lifecycle.ICreateHandler.Create() { }

	private void UpdateDropdown() { }

	private void UpdateLiveButtonText() { }

}

