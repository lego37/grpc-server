namespace Doozy.Runtime.Reactor.Internal;

public abstract class Reaction
{
	public const int k_DefaultIntId = -1234; //Field offset: 0x0
	[ClearOnReload(True)]
	internal static readonly ReactionDictionary<Object> ReactionByObjectId; //Field offset: 0x0
	private const float MIN_DURATION = 0,001; //Field offset: 0x0
	[ClearOnReload(True)]
	internal static readonly ReactionDictionary<String> ReactionByStringId; //Field offset: 0x8
	[ClearOnReload(True)]
	internal static readonly ReactionDictionary<Int32> ReactionByIntId; //Field offset: 0x10
	[ClearOnReload(True)]
	internal static readonly ReactionDictionary<Object> ReactionByTargetObject; //Field offset: 0x18
	[CompilerGenerated]
	private ReactionState <state>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ReactionState <stateBeforePause>k__BackingField; //Field offset: 0x14
	[SerializeField]
	private ReactionSettings Settings; //Field offset: 0x18
	private float m_LastProgress; //Field offset: 0x20
	[CompilerGenerated]
	private PlayDirection <direction>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private Heartbeat <heartbeat>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private float <startDelay>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private double <elapsedStartDelay>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private float <duration>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private double <elapsedDuration>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private float <startDuration>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private float <targetDuration>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private bool <customStartDuration>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private int <loops>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private int <elapsedLoops>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private float <loopDelay>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private double <elapsedLoopDelay>k__BackingField; //Field offset: 0x68
	public ReactionCallback OnPlayCallback; //Field offset: 0x70
	public ReactionCallback OnStopCallback; //Field offset: 0x78
	public ReactionCallback OnFinishCallback; //Field offset: 0x80
	public ReactionLoopCallback OnLoopCallback; //Field offset: 0x88
	public ReactionCallback OnPauseCallback; //Field offset: 0x90
	public ReactionCallback OnResumeCallback; //Field offset: 0x98
	public ReactionCallback OnUpdateCallback; //Field offset: 0xA0
	[CompilerGenerated]
	private List<Single> <cycleDurations>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private int <numberOfCycles>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private int <previousCycleIndex>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private int <currentCycleIndex>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private bool <hasObjectId>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	private object <objectId>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private string <stringId>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private bool <hasStringId>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private int <intId>k__BackingField; //Field offset: 0xD4
	[CompilerGenerated]
	private bool <hasIntId>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private object <targetObject>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private bool <hasTargetObject>k__BackingField; //Field offset: 0xE8

	protected float currentCycleDuration
	{
		 get { } //Length: 161
	}

	protected float currentCycleEasedProgress
	{
		 get { } //Length: 46
	}

	protected float currentCycleElapsedDuration
	{
		 get { } //Length: 253
	}

	protected int currentCycleIndex
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	protected float currentCycleProgress
	{
		 get { } //Length: 490
	}

	protected bool customStartDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected List<Single> cycleDurations
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public internal PlayDirection direction
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal float duration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		internal set { } //Length: 6
	}

	public float easedProgress
	{
		 get { } //Length: 88
	}

	public double elapsedDuration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public private double elapsedLoopDelay
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private int elapsedLoops
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private double elapsedStartDelay
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public internal bool hasIntId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public internal bool hasObjectId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public internal bool hasStringId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public internal bool hasTargetObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public private Heartbeat heartbeat
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public bool inLoopDelay
	{
		 get { } //Length: 8
	}

	public bool inStartDelay
	{
		 get { } //Length: 8
	}

	public internal int intId
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	public bool isActive
	{
		 get { } //Length: 17
	}

	public bool isIdle
	{
		 get { } //Length: 8
	}

	public bool isPaused
	{
		 get { } //Length: 8
	}

	public bool isPlaying
	{
		 get { } //Length: 8
	}

	public bool isPooled
	{
		 get { } //Length: 8
	}

	public internal float loopDelay
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		internal set { } //Length: 6
	}

	public internal int loops
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	protected int numberOfCycles
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public internal object objectId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	protected int previousCycleIndex
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public float progress
	{
		 get { } //Length: 57
	}

	public internal ReactionSettings settings
	{
		 get { } //Length: 5
		internal set { } //Length: 82
	}

	public internal float startDelay
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		internal set { } //Length: 6
	}

	protected float startDuration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public internal ReactionState state
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		internal set { } //Length: 876
	}

	public internal ReactionState stateBeforePause
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal string stringId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	protected float targetDuration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public internal object targetObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 82
	}

	private static Reaction() { }

	protected Reaction() { }

	private void ClearIds() { }

	protected override void ComputeNormal() { }

	protected override void ComputePingPong() { }

	public void ComputePlayMode() { }

	protected override void ComputeShake() { }

	protected override void ComputeSpring() { }

	private void EnsureCycleDurationsListCapacity(int requiredCapacity) { }

	public override void Finish(bool silent = false, bool endAnimation = false, bool recycle = false) { }

	public static T Get() { }

	protected float get_currentCycleDuration() { }

	protected float get_currentCycleEasedProgress() { }

	protected float get_currentCycleElapsedDuration() { }

	[CompilerGenerated]
	protected int get_currentCycleIndex() { }

	protected float get_currentCycleProgress() { }

	[CompilerGenerated]
	protected bool get_customStartDuration() { }

	[CompilerGenerated]
	protected List<Single> get_cycleDurations() { }

	[CompilerGenerated]
	public PlayDirection get_direction() { }

	[CompilerGenerated]
	public float get_duration() { }

	public float get_easedProgress() { }

	[CompilerGenerated]
	public double get_elapsedDuration() { }

	[CompilerGenerated]
	public double get_elapsedLoopDelay() { }

	[CompilerGenerated]
	public int get_elapsedLoops() { }

	[CompilerGenerated]
	public double get_elapsedStartDelay() { }

	[CompilerGenerated]
	public bool get_hasIntId() { }

	[CompilerGenerated]
	public bool get_hasObjectId() { }

	[CompilerGenerated]
	public bool get_hasStringId() { }

	[CompilerGenerated]
	public bool get_hasTargetObject() { }

	[CompilerGenerated]
	public Heartbeat get_heartbeat() { }

	public bool get_inLoopDelay() { }

	public bool get_inStartDelay() { }

	[CompilerGenerated]
	public int get_intId() { }

	public bool get_isActive() { }

	public bool get_isIdle() { }

	public bool get_isPaused() { }

	public bool get_isPlaying() { }

	public bool get_isPooled() { }

	[CompilerGenerated]
	public float get_loopDelay() { }

	[CompilerGenerated]
	public int get_loops() { }

	[CompilerGenerated]
	protected int get_numberOfCycles() { }

	[CompilerGenerated]
	public object get_objectId() { }

	[CompilerGenerated]
	protected int get_previousCycleIndex() { }

	public float get_progress() { }

	public ReactionSettings get_settings() { }

	[CompilerGenerated]
	public float get_startDelay() { }

	[CompilerGenerated]
	protected float get_startDuration() { }

	[CompilerGenerated]
	public ReactionState get_state() { }

	[CompilerGenerated]
	public ReactionState get_stateBeforePause() { }

	[CompilerGenerated]
	public string get_stringId() { }

	[CompilerGenerated]
	protected float get_targetDuration() { }

	[CompilerGenerated]
	public object get_targetObject() { }

	private static float GetAdjustedProgress(float progress, PlayMode playMode) { }

	protected float GetDurationAtProgress(float targetProgress, float totalDuration) { }

	private bool InLoopDelay() { }

	private bool InStartDelay() { }

	private bool IsPaused() { }

	public void Pause(bool silent = false) { }

	public void Play(PlayDirection playDirection) { }

	public override void Play(bool inReverse = false) { }

	public override void PlayFromProgress(float fromProgress) { }

	public override void PlayFromToProgress(float fromProgress, float toProgress) { }

	public override void PlayToProgress(float toProgress) { }

	public void Recycle() { }

	public void RefreshSettings() { }

	public override void Reset() { }

	public void ResetCallbacks() { }

	private void ResetElapsedValues() { }

	public void Resume(bool silent = false) { }

	public void Reverse() { }

	public void Rewind() { }

	[CompilerGenerated]
	protected void set_currentCycleIndex(int value) { }

	[CompilerGenerated]
	protected void set_customStartDuration(bool value) { }

	[CompilerGenerated]
	protected void set_cycleDurations(List<Single> value) { }

	[CompilerGenerated]
	internal void set_direction(PlayDirection value) { }

	[CompilerGenerated]
	internal void set_duration(float value) { }

	[CompilerGenerated]
	protected void set_elapsedDuration(double value) { }

	[CompilerGenerated]
	private void set_elapsedLoopDelay(double value) { }

	[CompilerGenerated]
	private void set_elapsedLoops(int value) { }

	[CompilerGenerated]
	private void set_elapsedStartDelay(double value) { }

	[CompilerGenerated]
	internal void set_hasIntId(bool value) { }

	[CompilerGenerated]
	internal void set_hasObjectId(bool value) { }

	[CompilerGenerated]
	internal void set_hasStringId(bool value) { }

	[CompilerGenerated]
	internal void set_hasTargetObject(bool value) { }

	[CompilerGenerated]
	private void set_heartbeat(Heartbeat value) { }

	[CompilerGenerated]
	internal void set_intId(int value) { }

	[CompilerGenerated]
	internal void set_loopDelay(float value) { }

	[CompilerGenerated]
	internal void set_loops(int value) { }

	[CompilerGenerated]
	protected void set_numberOfCycles(int value) { }

	[CompilerGenerated]
	internal void set_objectId(object value) { }

	[CompilerGenerated]
	protected void set_previousCycleIndex(int value) { }

	internal void set_settings(ReactionSettings value) { }

	[CompilerGenerated]
	internal void set_startDelay(float value) { }

	[CompilerGenerated]
	protected void set_startDuration(float value) { }

	[CompilerGenerated]
	internal void set_state(ReactionState value) { }

	[CompilerGenerated]
	internal void set_stateBeforePause(ReactionState value) { }

	[CompilerGenerated]
	internal void set_stringId(string value) { }

	[CompilerGenerated]
	protected void set_targetDuration(float value) { }

	[CompilerGenerated]
	internal void set_targetObject(object value) { }

	public void SetHeartbeat(Heartbeat h) { }

	public override void SetProgressAt(float targetProgress) { }

	public void SetProgressAtOne() { }

	public void SetProgressAtZero() { }

	public override void Stop(bool silent = false, bool recycle = false) { }

	public static void StopAllReactionsByIntId(int id, bool silent = false) { }

	public static void StopAllReactionsByObjectId(object id, bool silent = false) { }

	public static void StopAllReactionsByStringId(string id, bool silent = false) { }

	public static void StopAllReactionsByTargetObject(object target, bool silent = false) { }

	public virtual string ToString() { }

	private void UpdateCurrentCycleIndex() { }

	public abstract void UpdateCurrentValue() { }

	internal void UpdateReaction() { }

}

