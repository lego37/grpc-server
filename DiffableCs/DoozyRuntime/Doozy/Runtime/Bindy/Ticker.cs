namespace Doozy.Runtime.Bindy;

public class Ticker
{
	[CompilerGenerated]
	private sealed class <FrameBasedTicker>d__40 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Ticker <>4__this; //Field offset: 0x20
		private int <frameCount>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <FrameBasedTicker>d__40(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <RealTimeTicker>d__39 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Ticker <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <RealTimeTicker>d__39(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <TimeBasedTicker>d__41 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Ticker <>4__this; //Field offset: 0x20
		private float <time>5__2; //Field offset: 0x28

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <TimeBasedTicker>d__41(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	internal enum FrameIntervals
	{
		EveryFrame = 0,
		EveryTwoFrames = 1,
		EveryThreeFrames = 2,
		EveryFourFrames = 3,
		EveryFiveFrames = 4,
		Custom = 5,
	}

	internal enum Mode
	{
		RealTime = 0,
		FrameBased = 1,
		TimeBased = 2,
	}

	internal enum TimeIntervals
	{
		OncePerSecond = 0,
		TwicePerSecond = 1,
		FiveTimesPerSecond = 2,
		TenTimesPerSecond = 3,
		TwentyTimesPerSecond = 4,
		ThirtyTimesPerSecond = 5,
		SixtyTimesPerSecond = 6,
		Custom = 7,
	}

	[SerializeField]
	private Mode TickerMode; //Field offset: 0x10
	[SerializeField]
	private FrameIntervals FrameInterval; //Field offset: 0x14
	[SerializeField]
	private TimeIntervals TimeInterval; //Field offset: 0x18
	[SerializeField]
	private int MaxTicksPerSecond; //Field offset: 0x1C
	[SerializeField]
	private int Frames; //Field offset: 0x20
	[SerializeField]
	private float Seconds; //Field offset: 0x24
	[CompilerGenerated]
	private readonly ITickable <tickable>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <isRunning>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Coroutine <tickerCoroutine>k__BackingField; //Field offset: 0x38

	public FrameIntervals frameInterval
	{
		 get { } //Length: 4
		 set { } //Length: 100
	}

	public int frames
	{
		 get { } //Length: 4
	}

	public private bool isRunning
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public int maxTicksPerSecond
	{
		 get { } //Length: 4
	}

	public float seconds
	{
		 get { } //Length: 6
	}

	public ITickable tickable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private Coroutine tickerCoroutine
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public Mode tickerMode
	{
		 get { } //Length: 112
		 set { } //Length: 22
	}

	public TimeIntervals timeInterval
	{
		 get { } //Length: 4
		 set { } //Length: 140
	}

	public Ticker(ITickable tickable) { }

	[IteratorStateMachine(typeof(<FrameBasedTicker>d__40))]
	private IEnumerator FrameBasedTicker() { }

	public FrameIntervals get_frameInterval() { }

	public int get_frames() { }

	[CompilerGenerated]
	public bool get_isRunning() { }

	public int get_maxTicksPerSecond() { }

	public float get_seconds() { }

	[CompilerGenerated]
	public ITickable get_tickable() { }

	[CompilerGenerated]
	private Coroutine get_tickerCoroutine() { }

	public Mode get_tickerMode() { }

	public TimeIntervals get_timeInterval() { }

	public static int GetFrameInterval(FrameIntervals value, int currentValue) { }

	private IEnumerator GetIEnumerator() { }

	public static float GetTimeInterval(TimeIntervals value, float currentValue) { }

	[IteratorStateMachine(typeof(<RealTimeTicker>d__39))]
	private IEnumerator RealTimeTicker() { }

	public void set_frameInterval(FrameIntervals value) { }

	[CompilerGenerated]
	private void set_isRunning(bool value) { }

	[CompilerGenerated]
	private void set_tickerCoroutine(Coroutine value) { }

	public void set_tickerMode(Mode value) { }

	public void set_timeInterval(TimeIntervals value) { }

	public void StartTicking() { }

	public void StopTicking() { }

	public void Tick() { }

	[IteratorStateMachine(typeof(<TimeBasedTicker>d__41))]
	private IEnumerator TimeBasedTicker() { }

}

