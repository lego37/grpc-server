namespace MEC;

public struct CoroutineHandle : IEquatable<CoroutineHandle>
{
	[CompilerGenerated]
	private sealed class <_OnDestroy>d__32 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public CoroutineHandle watched; //Field offset: 0x18
		public Action action; //Field offset: 0x20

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
		public <_OnDestroy>d__32(int <>1__state) { }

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
	private sealed class <_OnDestroy>d__33 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public CoroutineHandle watched; //Field offset: 0x18
		public IEnumerator<Single> action; //Field offset: 0x20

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
		public <_OnDestroy>d__33(int <>1__state) { }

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

	private const byte ReservedSpace = 15; //Field offset: 0x0
	private static readonly Int32[] NextIndex; //Field offset: 0x0
	private readonly int _id; //Field offset: 0x0

	public bool IsAliveAndPaused
	{
		 get { } //Length: 79
		 set { } //Length: 129
	}

	public bool IsRunning
	{
		 get { } //Length: 79
		 set { } //Length: 96
	}

	public bool IsValid
	{
		 get { } //Length: 75
	}

	public byte Key
	{
		 get { } //Length: 6
	}

	public Nullable<Int32> Layer
	{
		 get { } //Length: 79
		 set { } //Length: 176
	}

	public Segment Segment
	{
		 get { } //Length: 472
		 set { } //Length: 93
	}

	public string Tag
	{
		 get { } //Length: 79
		 set { } //Length: 98
	}

	[IteratorStateMachine(typeof(<_OnDestroy>d__32))]
	private static IEnumerator<Single> _OnDestroy(CoroutineHandle watched, Action action) { }

	[IteratorStateMachine(typeof(<_OnDestroy>d__33))]
	private static IEnumerator<Single> _OnDestroy(CoroutineHandle watched, IEnumerator<Single> action) { }

	private static CoroutineHandle() { }

	public CoroutineHandle(byte ind) { }

	public CoroutineHandle(CoroutineHandle other) { }

	public override bool Equals(CoroutineHandle other) { }

	public virtual bool Equals(object other) { }

	public bool get_IsAliveAndPaused() { }

	public bool get_IsRunning() { }

	public bool get_IsValid() { }

	public byte get_Key() { }

	public Nullable<Int32> get_Layer() { }

	public Segment get_Segment() { }

	public string get_Tag() { }

	public virtual int GetHashCode() { }

	public CoroutineHandle OnDestroy(Action action, Segment segment = 0) { }

	public CoroutineHandle OnDestroy(IEnumerator<Single> action, Segment segment = 0) { }

	public static bool op_Equality(CoroutineHandle a, CoroutineHandle b) { }

	public static bool op_Inequality(CoroutineHandle a, CoroutineHandle b) { }

	public void set_IsAliveAndPaused(bool value) { }

	public void set_IsRunning(bool value) { }

	public void set_Layer(Nullable<Int32> value) { }

	public void set_Segment(Segment value) { }

	public void set_Tag(string value) { }

	public virtual string ToString() { }

}

