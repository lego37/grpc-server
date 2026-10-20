namespace UnityEngine.VFX;

internal class VisualEffectControlTrackController
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Event, Int32, <>f__AnonymousType0`2<Event, Int32>> <>9__23_1; //Field offset: 0x8
		public static Func<<>f__AnonymousType0`2<Event, Int32>, Double> <>9__23_2; //Field offset: 0x10
		public static Func<Event, Double> <>9__23_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal double <Init>b__23_0(Event o) { }

		internal <>f__AnonymousType0<Event, Int32> <Init>b__23_1(Event e, int i) { }

		internal double <Init>b__23_2(<>f__AnonymousType0<Event, Int32> o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public VFXEventAttribute vfxAttribute; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal bool <ComputeAttribute>b__0(EventAttribute x) { }

	}

	[CompilerGenerated]
	private sealed class <ComputeRuntimeEvent>d__20 : IEnumerable<Event>, IEnumerable, IEnumerator<Event>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Event <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x38
		private VisualEffectControlPlayableBehaviour behavior; //Field offset: 0x40
		public VisualEffectControlPlayableBehaviour <>3__behavior; //Field offset: 0x48
		private VisualEffect vfx; //Field offset: 0x50
		public VisualEffect <>3__vfx; //Field offset: 0x58
		private IEnumerator<VisualEffectPlayableSerializedEvent> <>7__wrap1; //Field offset: 0x60

		private override Event System.Collections.Generic.IEnumerator<UnityEngine.VFX.VisualEffectControlTrackController.Event>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 19
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 83
		}

		[DebuggerHidden]
		public <ComputeRuntimeEvent>d__20(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Event> System.Collections.Generic.IEnumerable<UnityEngine.VFX.VisualEffectControlTrackController.Event>.GetEnumerator() { }

		[DebuggerHidden]
		private override Event System.Collections.Generic.IEnumerator<UnityEngine.VFX.VisualEffectControlTrackController.Event>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private struct Chunk
	{
		public bool scrubbing; //Field offset: 0x0
		public bool reinitEnter; //Field offset: 0x1
		public bool reinitExit; //Field offset: 0x2
		public uint startSeed; //Field offset: 0x4
		public double begin; //Field offset: 0x8
		public double end; //Field offset: 0x10
		public uint prewarmCount; //Field offset: 0x18
		public float prewarmDeltaTime; //Field offset: 0x1C
		public double prewarmOffset; //Field offset: 0x20
		public int prewarmEvent; //Field offset: 0x28
		public Event[] events; //Field offset: 0x30
		public Clip[] clips; //Field offset: 0x38

	}

	private struct Clip
	{
		public int enter; //Field offset: 0x0
		public int exit; //Field offset: 0x4

	}

	private struct Event
	{
		internal enum ClipType
		{
			None = 0,
			Enter = 1,
			Exit = 2,
		}

		public int nameId; //Field offset: 0x0
		public VFXEventAttribute attribute; //Field offset: 0x8
		public double time; //Field offset: 0x10
		public int clipIndex; //Field offset: 0x18
		public ClipType clipType; //Field offset: 0x1C

	}

	private class VisualEffectControlPlayableBehaviourComparer : IComparer<VisualEffectControlPlayableBehaviour>
	{

		public VisualEffectControlPlayableBehaviourComparer() { }

		public override int Compare(VisualEffectControlPlayableBehaviour x, VisualEffectControlPlayableBehaviour y) { }

	}

	private const int kErrorIndex = -2147483648; //Field offset: 0x0
	private int m_LastChunk; //Field offset: 0x10
	private int m_LastEvent; //Field offset: 0x14
	private double m_LastPlayableTime; //Field offset: 0x18
	private List<Int32> m_EventListIndexCache; //Field offset: 0x20
	private VisualEffect m_Target; //Field offset: 0x28
	private bool m_BackupReseedOnPlay; //Field offset: 0x30
	private uint m_BackupStartSeed; //Field offset: 0x34
	private Chunk[] m_Chunks; //Field offset: 0x38

	public VisualEffectControlTrackController() { }

	private static VFXEventAttribute ComputeAttribute(VisualEffect vfx, EventAttributes attributes) { }

	[IteratorStateMachine(typeof(<ComputeRuntimeEvent>d__20))]
	private static IEnumerable<Event> ComputeRuntimeEvent(VisualEffectControlPlayableBehaviour behavior, VisualEffect vfx) { }

	private static void GetEventsIndex(Chunk chunk, double minTime, double maxTime, int lastIndex, List<Int32> eventListIndex) { }

	public void Init(Playable playable, VisualEffect vfx, VisualEffectControlTrack parentTrack) { }

	private bool IsTimeInChunk(double time, int index) { }

	private void OnEnterChunk(int currentChunk) { }

	private void OnLeaveChunk(int previousChunkIndex, bool leavingGoingBeforeClip) { }

	private void ProcessEvent(int eventIndex, Chunk currentChunk) { }

	private void ProcessNoScrubbingEvents(Chunk chunk, double oldTime, double newTime) { }

	public void Release() { }

	public void RestoreVFXState(bool restorePause = true, bool restoreSeedState = true) { }

	public void Update(double playableTime, float deltaTime) { }

}

