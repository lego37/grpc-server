namespace Uncapped;

public class Replay
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<FileInfo, DateTime> <>9__80_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal DateTime <AutoSaveReplay>b__80_0(FileInfo x) { }

	}

	private sealed class PlayReplayState : FSMState<Replay>
	{

		public PlayReplayState() { }

		public virtual void TransitionIn() { }

		public virtual FSMStatus Update() { }

	}

	private sealed class ReadyReplayState : FSMState<Replay>
	{
		[CompilerGenerated]
		private FSMState<Replay> <InitialState>k__BackingField; //Field offset: 0x20

		public FSMState<Replay> InitialState
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public ReadyReplayState() { }

		[CompilerGenerated]
		public FSMState<Replay> get_InitialState() { }

		[CompilerGenerated]
		public void set_InitialState(FSMState<Replay> value) { }

		public virtual FSMStatus Update() { }

	}

	private sealed class SeekingLiveReplayState : FSMState<Replay>
	{
		private bool _isFakingPlaybackSpeed; //Field offset: 0x20

		public SeekingLiveReplayState() { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	private sealed class SeekReplayState : FSMState<Replay>
	{
		[CompilerGenerated]
		private bool <PauseAfterSeek>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private int <SeekTo>k__BackingField; //Field offset: 0x24

		public bool PauseAfterSeek
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public int SeekTo
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public SeekReplayState() { }

		[CompilerGenerated]
		public bool get_PauseAfterSeek() { }

		[CompilerGenerated]
		public int get_SeekTo() { }

		[CompilerGenerated]
		public void set_PauseAfterSeek(bool value) { }

		[CompilerGenerated]
		public void set_SeekTo(int value) { }

		public virtual FSMStatus Update() { }

	}

	public const string ReplayFolder = "AutoSaveReplays"; //Field offset: 0x0
	public const int MaxAutoSaveReplays = 100; //Field offset: 0x0
	private bool _autoSave; //Field offset: 0x10
	private Simulation _simulation; //Field offset: 0x18
	private SignalRouter _signalRouter; //Field offset: 0x20
	private ServiceManager _serviceManager; //Field offset: 0x28
	private MapManager _mapManager; //Field offset: 0x30
	private SpectatorPlaybackSettings _spectatorPlaybackSettings; //Field offset: 0x38
	private GameData _gameData; //Field offset: 0x40
	private PlayerHandleWithName _playerHandle; //Field offset: 0x48
	private float _timeProcessedCurrentFrame; //Field offset: 0x50
	private List<InputActions> _replayInputActions; //Field offset: 0x58
	private bool _hasPrerecordedInputActions; //Field offset: 0x60
	private uint _initialSpectatorArmyId; //Field offset: 0x64
	private bool _isCustomGame; //Field offset: 0x68
	private bool _replayLockStepMode; //Field offset: 0x69
	[CompilerGenerated]
	private int <LastFrame>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	private int <RecordedSimTickRate>k__BackingField; //Field offset: 0x70
	private float _playbackSpeed; //Field offset: 0x74
	private FSM<Replay> _replayRunner; //Field offset: 0x78
	private PlayReplayState _playState; //Field offset: 0x80
	private SeekingLiveReplayState _seekingLiveState; //Field offset: 0x88
	private ReadyReplayState _readyingState; //Field offset: 0x90
	private SeekReplayState _seekingState; //Field offset: 0x98

	public bool AllowSpectateAll
	{
		 get { } //Length: 167
	}

	public int CurrentFrame
	{
		 get { } //Length: 29
	}

	public int FrameCount
	{
		 get { } //Length: 65
	}

	public bool IsAvailable
	{
		 get { } //Length: 9
	}

	public bool IsInActiveFrames
	{
		 get { } //Length: 51
	}

	public bool IsPaused
	{
		 get { } //Length: 70
	}

	public bool IsReadying
	{
		 get { } //Length: 76
	}

	public bool IsSeeking
	{
		 get { } //Length: 76
	}

	public bool IsSeekingLive
	{
		 get { } //Length: 76
	}

	public bool IsSpectating
	{
		 get { } //Length: 39
	}

	public private int LastFrame
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public float PlaybackSpeed
	{
		 get { } //Length: 6
		 set { } //Length: 103
	}

	public private int RecordedSimTickRate
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public float ScaledPlaybackTimeStepSeconds
	{
		 get { } //Length: 47
	}

	public float UnscaledPlaybackTimeStepSeconds
	{
		 get { } //Length: 21
	}

	public Replay() { }

	[CompilerGenerated]
	private void <CreateReplayGame>b__62_0() { }

	[CompilerGenerated]
	private void <CreateReplayGame>b__62_1() { }

	[CompilerGenerated]
	private void <CreateSpectatorGame>b__63_0() { }

	[CompilerGenerated]
	private void <CreateSpectatorGame>b__63_1() { }

	[CompilerGenerated]
	private void <Init>b__58_0(object _, SimulationShutdownEventArgs _) { }

	public void AddReplayInputActions(InputActions inputActions) { }

	public bool AutoSaveReplay(string replayName) { }

	public void BeginSpectate() { }

	private void ChangeState(FSMState<Replay> state) { }

	private void CreateReplayGame() { }

	private void CreateSpectatorGame() { }

	public CrashMetadata GenerateCrashMetadata() { }

	public bool get_AllowSpectateAll() { }

	public int get_CurrentFrame() { }

	public int get_FrameCount() { }

	public bool get_IsAvailable() { }

	public bool get_IsInActiveFrames() { }

	public bool get_IsPaused() { }

	public bool get_IsReadying() { }

	public bool get_IsSeeking() { }

	public bool get_IsSeekingLive() { }

	public bool get_IsSpectating() { }

	[CompilerGenerated]
	public int get_LastFrame() { }

	public float get_PlaybackSpeed() { }

	[CompilerGenerated]
	public int get_RecordedSimTickRate() { }

	public float get_ScaledPlaybackTimeStepSeconds() { }

	public float get_UnscaledPlaybackTimeStepSeconds() { }

	public void GoLive() { }

	public void Init(IGameDependenciesProvider deps) { }

	public void Load(GameData gameData, ProfileData profileCache, PlayerHandle playerHandle, bool shouldAutoSave, IList<InputActions> replayInputs) { }

	public void LoadFromStream(Stream stream) { }

	public bool LoadReplayFromFile(string path) { }

	private void LockStepAdvanceFrame() { }

	private void OnSimulationShutdown() { }

	public void Pause() { }

	public void Play() { }

	public void Play(float playbackSpeed) { }

	private void Reset() { }

	public bool SaveReplayFile(string path) { }

	public void Seek(int frame) { }

	[CompilerGenerated]
	private void set_LastFrame(int value) { }

	public void set_PlaybackSpeed(float value) { }

	[CompilerGenerated]
	private void set_RecordedSimTickRate(int value) { }

	public void StepBackward() { }

	public void StepForward() { }

	private bool StepTo(int targetFrame) { }

	public void UpdateReplayRunner() { }

	public void WriteToStream(Stream stream) { }

}

