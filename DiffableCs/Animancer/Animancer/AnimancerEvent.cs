namespace Animancer;

public struct AnimancerEvent : IEquatable<AnimancerEvent>
{
	[DefaultMember("Item")]
	internal class Sequence : IEnumerable<AnimancerEvent>, IEnumerable, ICopyable<Sequence>
	{
		internal class Serializable : ICopyable<Serializable>
		{
			[SerializeField]
			private Single[] _NormalizedTimes; //Field offset: 0x10
			[SerializeField]
			private UltEvent[] _Callbacks; //Field offset: 0x18
			[SerializeField]
			private String[] _Names; //Field offset: 0x20
			private Sequence _Events; //Field offset: 0x28

			public UltEvent[] Callbacks
			{
				 get { } //Length: 5
			}

			public Sequence Events
			{
				 get { } //Length: 524
				 set { } //Length: 82
			}

			internal Sequence InitializedEvents
			{
				internal get { } //Length: 5
			}

			public String[] Names
			{
				 get { } //Length: 5
			}

			public Single[] NormalizedTimes
			{
				 get { } //Length: 5
			}

			public Serializable() { }

			public override void CopyFrom(Serializable copyFrom) { }

			public UltEvent[] get_Callbacks() { }

			public Sequence get_Events() { }

			internal Sequence get_InitializedEvents() { }

			public String[] get_Names() { }

			public Single[] get_NormalizedTimes() { }

			public Sequence GetEventsOptional() { }

			public static Action GetInvoker(UltEvent callback) { }

			public float GetNormalizedEndTime(float speed = 1) { }

			public static bool HasPersistentCalls(UltEvent callback) { }

			public static Sequence op_Implicit(Serializable serializable) { }

			public void set_Events(Sequence value) { }

			public void SetNormalizedEndTime(float normalizedTime) { }

		}

		internal const string IndexOutOfRangeError = "index must be within the range of 0 <= index < Count"; //Field offset: 0x0
		public const int DefaultCapacity = 8; //Field offset: 0x0
		private AnimancerEvent[] _Events; //Field offset: 0x10
		[CompilerGenerated]
		private int <Count>k__BackingField; //Field offset: 0x18
		private int _Version; //Field offset: 0x1C
		private AnimancerEvent _EndEvent; //Field offset: 0x20
		private String[] _Names; //Field offset: 0x30

		public int Capacity
		{
			 get { } //Length: 26
			 set { } //Length: 288
		}

		public private int Count
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public AnimancerEvent EndEvent
		{
			 get { } //Length: 11
			 set { } //Length: 82
		}

		public bool IsEmpty
		{
			 get { } //Length: 44
		}

		public AnimancerEvent Item
		{
			 get { } //Length: 56
		}

		public AnimancerEvent Item
		{
			 get { } //Length: 91
		}

		public String[] Names
		{
			 get { } //Length: 5
		}

		public float NormalizedEndTime
		{
			 get { } //Length: 6
			 set { } //Length: 6
		}

		public Action OnEnd
		{
			 get { } //Length: 5
			 set { } //Length: 82
		}

		public private int Version
		{
			 get { } //Length: 4
			private set { } //Length: 4
		}

		public Sequence() { }

		public Sequence(Sequence copyFrom) { }

		public Sequence(int capacity) { }

		public int Add(AnimancerEvent animancerEvent) { }

		public int Add(float normalizedTime, Action callback) { }

		public int Add(int indexHint, AnimancerEvent animancerEvent) { }

		public int Add(int indexHint, float normalizedTime, Action callback) { }

		public void AddAllEvents(AnimationClip animation) { }

		public void AddCallback(string name, Action callback) { }

		public void AddCallback(int index, Action callback) { }

		public void AddRange(IEnumerable<AnimancerEvent> enumerable) { }

		[Conditional("UNITY_ASSERTIONS")]
		private static void AssertCallbackUniqueness(Action oldCallback, Action newCallback, string target) { }

		[Conditional("UNITY_ASSERTIONS")]
		private void AssertEventUniqueness(int index, AnimancerEvent newEvent) { }

		[Conditional("UNITY_ASSERTIONS")]
		public void AssertNormalizedTimes(AnimancerState state, bool isLooping) { }

		[Conditional("UNITY_ASSERTIONS")]
		public void AssertNormalizedTimes(AnimancerState state) { }

		public void Clear() { }

		public bool ContentsAreEqual(Sequence other) { }

		public override void CopyFrom(Sequence copyFrom) { }

		public void CopyTo(AnimancerEvent[] array, int index) { }

		public string DeepToString(bool multiLine = true) { }

		public int get_Capacity() { }

		[CompilerGenerated]
		public int get_Count() { }

		public AnimancerEvent get_EndEvent() { }

		public bool get_IsEmpty() { }

		public AnimancerEvent get_Item(int index) { }

		public AnimancerEvent get_Item(string name) { }

		public String[] get_Names() { }

		public float get_NormalizedEndTime() { }

		public Action get_OnEnd() { }

		public int get_Version() { }

		public static float GetDefaultNormalizedEndTime(float speed) { }

		public static float GetDefaultNormalizedStartTime(float speed) { }

		public FastEnumerator<AnimancerEvent> GetEnumerator() { }

		public string GetName(int index) { }

		public int IndexOf(string name, int startIndex = 0) { }

		public int IndexOf(AnimancerEvent animancerEvent) { }

		public int IndexOf(int indexHint, AnimancerEvent animancerEvent) { }

		public int IndexOfRequired(string name, int startIndex = 0) { }

		public int IndexOfRequired(AnimancerEvent animancerEvent) { }

		public int IndexOfRequired(int indexHint, AnimancerEvent animancerEvent) { }

		private int Insert(float normalizedTime) { }

		private void Insert(int index) { }

		private int Insert(int indexHint, float normalizedTime) { }

		[Conditional("UNITY_ASSERTIONS")]
		public void OnSequenceModified() { }

		public bool Remove(AnimancerEvent animancerEvent) { }

		public bool Remove(string name) { }

		public void Remove(int index) { }

		public void RemoveCallback(int index, Action callback) { }

		public void RemoveCallback(string name, Action callback) { }

		public void set_Capacity(int value) { }

		[CompilerGenerated]
		private void set_Count(int value) { }

		public void set_EndEvent(AnimancerEvent value) { }

		public void set_NormalizedEndTime(float value) { }

		public void set_OnEnd(Action value) { }

		private void set_Version(int value) { }

		public void SetCallback(string name, Action callback) { }

		public void SetCallback(int index, Action callback) { }

		public void SetName(int index, string name) { }

		public int SetNormalizedTime(AnimancerEvent animancerEvent, float normalizedTime) { }

		public int SetNormalizedTime(string name, float normalizedTime) { }

		public int SetNormalizedTime(int index, float normalizedTime) { }

		[Conditional("UNITY_ASSERTIONS")]
		public void SetShouldNotModifyReason(string reason) { }

		private override IEnumerator<AnimancerEvent> System.Collections.Generic.IEnumerable<Animancer.AnimancerEvent>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	public const float AlmostOne = 0,99999994; //Field offset: 0x0
	public static readonly Action DummyCallback; //Field offset: 0x0
	private static AnimancerState _CurrentState; //Field offset: 0x8
	private static AnimancerEvent _CurrentEvent; //Field offset: 0x10
	public float normalizedTime; //Field offset: 0x0
	public Action callback; //Field offset: 0x8

	[IsReadOnly]
	public static AnimancerEvent CurrentEvent
	{
		 get { } //Length: 84
	}

	public static AnimancerState CurrentState
	{
		 get { } //Length: 84
	}

	private static AnimancerEvent() { }

	public AnimancerEvent(float normalizedTime, Action callback) { }

	public void AppendDetails(StringBuilder text) { }

	private static void Dummy() { }

	public override bool Equals(AnimancerEvent other) { }

	public virtual bool Equals(object obj) { }

	public static AnimancerEvent get_CurrentEvent() { }

	public static AnimancerState get_CurrentState() { }

	public static float GetFadeOutDuration(float minDuration) { }

	public static float GetFadeOutDuration(AnimancerState state, float minDuration) { }

	public static float GetFadeOutDuration() { }

	public virtual int GetHashCode() { }

	public void Invoke(AnimancerState state) { }

	public static bool IsNullOrDummy(Action callback) { }

	public static bool op_Equality(AnimancerEvent a, AnimancerEvent b) { }

	public static bool op_Inequality(AnimancerEvent a, AnimancerEvent b) { }

	public virtual string ToString() { }

}

