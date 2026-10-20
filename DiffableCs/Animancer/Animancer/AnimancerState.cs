namespace Animancer;

public abstract class AnimancerState : AnimancerNode, IAnimationClipCollection, ICopyable<AnimancerState>
{
	internal class DelayedPause : Key, IUpdatable, IListItem
	{
		[CompilerGenerated]
		private AnimancerPlayable <Root>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private AnimancerState <State>k__BackingField; //Field offset: 0x20

		public AnimancerPlayable Root
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public AnimancerState State
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 82
		}

		public DelayedPause() { }

		[CompilerGenerated]
		public AnimancerPlayable get_Root() { }

		[CompilerGenerated]
		public AnimancerState get_State() { }

		public static void Register(AnimancerState state) { }

		[CompilerGenerated]
		public void set_Root(AnimancerPlayable value) { }

		[CompilerGenerated]
		public void set_State(AnimancerState value) { }

		public override void Update() { }

	}

	internal class EventDispatcher : Key, IUpdatable, IListItem
	{
		private const int RecalculateEventIndex = -2147483648; //Field offset: 0x0
		private const string SequenceVersionException = "AnimancerState.Events sequence was modified while iterating through it. Events in a sequence must not modify that sequence."; //Field offset: 0x0
		private AnimancerState _State; //Field offset: 0x18
		private Sequence _Events; //Field offset: 0x20
		private bool _GotEventsFromPool; //Field offset: 0x28
		private bool _IsLooping; //Field offset: 0x29
		private float _PreviousTime; //Field offset: 0x2C
		private int _NextEventIndex; //Field offset: 0x30
		private int _SequenceVersion; //Field offset: 0x34
		private bool _WasPlayingForwards; //Field offset: 0x38

		internal Sequence Events
		{
			internal get { } //Length: 88
			internal set { } //Length: 444
		}

		public bool HasEvents
		{
			 get { } //Length: 9
		}

		public EventDispatcher() { }

		internal static void Acquire(AnimancerState state) { }

		private override void Animancer.IUpdatable.Update() { }

		private void CheckGeneralEvents(float currentTime) { }

		internal Sequence get_Events() { }

		public bool get_HasEvents() { }

		private static int GetLoopDelta(float previousTime, float nextTime, float eventTime) { }

		private bool InvokeAllEvents(int count, int playDirectionInt) { }

		private bool NextEvent(int playDirectionInt) { }

		private bool NextEventLooped(int playDirectionInt) { }

		internal void OnTimeChanged() { }

		private void Release() { }

		internal void set_Events(Sequence value) { }

		public virtual string ToString() { }

		internal static void TryClear(EventDispatcher events) { }

		private void UpdateZeroLength() { }

		[Conditional("UNITY_ASSERTIONS")]
		private void ValidateAfterEndEvent(Action callback) { }

		[Conditional("UNITY_ASSERTIONS")]
		private void ValidateBeforeEndEvent() { }

		private void ValidateNextEventIndex(ref float currentTime, out float playDirectionFloat, out int playDirectionInt) { }

	}

	[CompilerGenerated]
	private static bool <AutomaticallyClearEvents>k__BackingField; //Field offset: 0x0
	private AnimancerNode _Parent; //Field offset: 0x48
	internal object _Key; //Field offset: 0x50
	private bool _IsPlaying; //Field offset: 0x58
	private bool _IsPlayingDirty; //Field offset: 0x59
	private double _Time; //Field offset: 0x60
	private bool _MustSetTime; //Field offset: 0x68
	private ulong _TimeFrameID; //Field offset: 0x70
	private EventDispatcher _EventDispatcher; //Field offset: 0x78

	public static bool AutomaticallyClearEvents
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		 set { } //Length: 88
	}

	public override Vector3 AverageVelocity
	{
		 get { } //Length: 12
	}

	public override AnimationClip Clip
	{
		 get { } //Length: 3
		 set { } //Length: 127
	}

	public float Duration
	{
		 get { } //Length: 357
		 set { } //Length: 309
	}

	public Sequence Events
	{
		 get { } //Length: 109
		 set { } //Length: 91
	}

	public bool HasEvents
	{
		 get { } //Length: 19
	}

	public bool IsActive
	{
		 get { } //Length: 24
	}

	public override bool IsLooping
	{
		 get { } //Length: 3
	}

	public bool IsPlaying
	{
		 get { } //Length: 5
		 set { } //Length: 71
	}

	public bool IsStopped
	{
		 get { } //Length: 27
	}

	public object Key
	{
		 get { } //Length: 5
		 set { } //Length: 436
	}

	public virtual AnimancerLayer Layer
	{
		 get { } //Length: 32
	}

	public int LayerIndex
	{
		 get { } //Length: 55
		 set { } //Length: 119
	}

	public abstract float Length
	{
		 get { } //Length: 0
	}

	public override object MainObject
	{
		 get { } //Length: 3
		 set { } //Length: 127
	}

	public float NormalizedEndTime
	{
		 get { } //Length: 190
		 set { } //Length: 44
	}

	public float NormalizedTime
	{
		 get { } //Length: 20
		 set { } //Length: 75
	}

	public double NormalizedTimeD
	{
		 get { } //Length: 112
		 set { } //Length: 68
	}

	public virtual IPlayableWrapper Parent
	{
		 get { } //Length: 5
	}

	public override double RawTime
	{
		 get { } //Length: 67
		 set { } //Length: 105
	}

	public float RemainingDuration
	{
		 get { } //Length: 186
		 set { } //Length: 208
	}

	public float Time
	{
		 get { } //Length: 98
		 set { } //Length: 12
	}

	public double TimeD
	{
		 get { } //Length: 96
		 set { } //Length: 295
	}

	private static AnimancerState() { }

	protected AnimancerState() { }

	private override void Animancer.ICopyable<Animancer.AnimancerState>.CopyFrom(AnimancerState copyFrom) { }

	protected virtual void AppendDetails(StringBuilder text, string separator) { }

	private static void AppendPath(StringBuilder path, AnimancerNode parent) { }

	private void AppendPortAndType(StringBuilder path) { }

	protected void CancelSetTime() { }

	protected void ChangeMainObject(ref T currentObject, T newObject) { }

	public AnimancerState Clone() { }

	public abstract AnimancerState Clone(AnimancerPlayable root) { }

	public virtual void CreatePlayable() { }

	public override void Destroy() { }

	public override void GatherAnimationClips(ICollection<AnimationClip> clips) { }

	[CompilerGenerated]
	public static bool get_AutomaticallyClearEvents() { }

	public override Vector3 get_AverageVelocity() { }

	public override AnimationClip get_Clip() { }

	public float get_Duration() { }

	public Sequence get_Events() { }

	public bool get_HasEvents() { }

	public bool get_IsActive() { }

	public override bool get_IsLooping() { }

	public bool get_IsPlaying() { }

	public bool get_IsStopped() { }

	public object get_Key() { }

	public virtual AnimancerLayer get_Layer() { }

	public int get_LayerIndex() { }

	public abstract float get_Length() { }

	public override object get_MainObject() { }

	public float get_NormalizedEndTime() { }

	public float get_NormalizedTime() { }

	public double get_NormalizedTimeD() { }

	public virtual IPlayableWrapper get_Parent() { }

	public override double get_RawTime() { }

	public float get_RemainingDuration() { }

	public float get_Time() { }

	public double get_TimeD() { }

	public string GetPath() { }

	public virtual bool IsPlayingAndNotEnding() { }

	public void MoveTime(float time, bool normalized) { }

	public override void MoveTime(double time, bool normalized) { }

	protected override void OnSetIsPlaying() { }

	protected private virtual void OnStartFade() { }

	public void Play() { }

	[CompilerGenerated]
	public static void set_AutomaticallyClearEvents(bool value) { }

	public override void set_Clip(AnimationClip value) { }

	public void set_Duration(float value) { }

	public void set_Events(Sequence value) { }

	public void set_IsPlaying(bool value) { }

	public void set_Key(object value) { }

	public void set_LayerIndex(int value) { }

	public override void set_MainObject(object value) { }

	public void set_NormalizedEndTime(float value) { }

	public void set_NormalizedTime(float value) { }

	public void set_NormalizedTimeD(double value) { }

	public override void set_RawTime(double value) { }

	public void set_RemainingDuration(float value) { }

	public void set_Time(float value) { }

	public void set_TimeD(double value) { }

	protected void SetNewCloneRoot(AnimancerPlayable root) { }

	public void SetParent(AnimancerNode parent, int index) { }

	internal void SetParentInternal(AnimancerNode parent, int index = -1) { }

	public void SetRoot(AnimancerPlayable root) { }

	public virtual void Stop() { }

	public virtual string ToString() { }

	protected private virtual void Update(out bool needsMoreUpdates) { }

}

