namespace Doozy.Runtime.UIManager.Content.Internal;

public abstract class DateTimeComponent : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <TimeUpdateCoroutine>d__124 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DateTimeComponent <>4__this; //Field offset: 0x20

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
		public <TimeUpdateCoroutine>d__124(int <>1__state) { }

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

	protected const float k_MinimumUpdateInterval = 0,001; //Field offset: 0x0
	public Timescale TimescaleMode; //Field offset: 0x20
	[SerializeField]
	[Space(5)]
	protected float UpdateInterval; //Field offset: 0x24
	public TimerBehaviour OnStartBehaviour; //Field offset: 0x28
	public TimerBehaviour OnEnableBehaviour; //Field offset: 0x2C
	public TimerBehaviour OnDisableBehaviour; //Field offset: 0x30
	public TimerBehaviour OnDestroyBehaviour; //Field offset: 0x34
	[SerializeField]
	private List<FormattedLabel> Labels; //Field offset: 0x38
	public ModyEvent OnStart; //Field offset: 0x40
	public ModyEvent OnStop; //Field offset: 0x48
	public ModyEvent OnFinish; //Field offset: 0x50
	public ModyEvent OnCancel; //Field offset: 0x58
	public ModyEvent OnPause; //Field offset: 0x60
	public ModyEvent OnResume; //Field offset: 0x68
	public ModyEvent OnReset; //Field offset: 0x70
	public ModyEvent OnUpdate; //Field offset: 0x78
	[SerializeField]
	protected int Years; //Field offset: 0x80
	[SerializeField]
	protected int Months; //Field offset: 0x84
	[SerializeField]
	protected int Days; //Field offset: 0x88
	[SerializeField]
	protected int Hours; //Field offset: 0x8C
	[SerializeField]
	protected int Minutes; //Field offset: 0x90
	[SerializeField]
	protected int Seconds; //Field offset: 0x94
	[SerializeField]
	protected int Milliseconds; //Field offset: 0x98
	[CompilerGenerated]
	private DateTime <startTime>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private DateTime <currentTime>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private DateTime <endTime>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private TimeSpan <elapsedTime>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private TimeSpan <remainingTime>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private bool <isRunning>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private bool <isPaused>k__BackingField; //Field offset: 0xC9
	[CompilerGenerated]
	private double <lastTime>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private double <lastUnscaledTime>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private float <previousUpdateInterval>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private WaitForSecondsRealtime <waitRealtime>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private WaitForSeconds <wait>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private Coroutine <updateCoroutine>k__BackingField; //Field offset: 0xF8

	public DateTime currentTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int days
	{
		 get { } //Length: 7
	}

	public TimeSpan elapsedTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DateTime endTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool hasCallbacks
	{
		 get { } //Length: 316
	}

	public int hours
	{
		 get { } //Length: 7
	}

	protected bool isFinished
	{
		 get { } //Length: 133
	}

	public private bool isPaused
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public bool isRunning
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public List<FormattedLabel> labels
	{
		 get { } //Length: 191
	}

	protected double lastDeltaTime
	{
		 get { } //Length: 83
	}

	protected double lastTime
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	protected double lastUnscaledDeltaTime
	{
		 get { } //Length: 83
	}

	protected double lastUnscaledTime
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public int milliseconds
	{
		 get { } //Length: 7
	}

	public int minutes
	{
		 get { } //Length: 7
	}

	public int months
	{
		 get { } //Length: 7
	}

	public UnityEvent onCancelEvent
	{
		 get { } //Length: 27
	}

	public UnityEvent onFinishEvent
	{
		 get { } //Length: 27
	}

	public UnityEvent onPauseEvent
	{
		 get { } //Length: 27
	}

	public UnityEvent onResetEvent
	{
		 get { } //Length: 27
	}

	public UnityEvent onResumeEvent
	{
		 get { } //Length: 27
	}

	public UnityEvent onStartEvent
	{
		 get { } //Length: 27
	}

	public UnityEvent onStopEvent
	{
		 get { } //Length: 27
	}

	public UnityEvent onUpdateEvent
	{
		 get { } //Length: 27
	}

	protected float previousUpdateInterval
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public TimeSpan remainingTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int seconds
	{
		 get { } //Length: 7
	}

	public DateTime startTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected Coroutine updateCoroutine
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public float updateInterval
	{
		 get { } //Length: 6
		 set { } //Length: 336
	}

	protected WaitForSeconds wait
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	protected WaitForSecondsRealtime waitRealtime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public int years
	{
		 get { } //Length: 7
	}

	protected DateTimeComponent() { }

	protected override void Awake() { }

	public override void CancelTimer() { }

	public override void FinishTimer() { }

	[CompilerGenerated]
	public DateTime get_currentTime() { }

	public int get_days() { }

	[CompilerGenerated]
	public TimeSpan get_elapsedTime() { }

	[CompilerGenerated]
	public DateTime get_endTime() { }

	public bool get_hasCallbacks() { }

	public int get_hours() { }

	protected bool get_isFinished() { }

	[CompilerGenerated]
	public bool get_isPaused() { }

	[CompilerGenerated]
	public bool get_isRunning() { }

	public List<FormattedLabel> get_labels() { }

	protected double get_lastDeltaTime() { }

	[CompilerGenerated]
	protected double get_lastTime() { }

	protected double get_lastUnscaledDeltaTime() { }

	[CompilerGenerated]
	protected double get_lastUnscaledTime() { }

	public int get_milliseconds() { }

	public int get_minutes() { }

	public int get_months() { }

	public UnityEvent get_onCancelEvent() { }

	public UnityEvent get_onFinishEvent() { }

	public UnityEvent get_onPauseEvent() { }

	public UnityEvent get_onResetEvent() { }

	public UnityEvent get_onResumeEvent() { }

	public UnityEvent get_onStartEvent() { }

	public UnityEvent get_onStopEvent() { }

	public UnityEvent get_onUpdateEvent() { }

	[CompilerGenerated]
	protected float get_previousUpdateInterval() { }

	[CompilerGenerated]
	public TimeSpan get_remainingTime() { }

	public int get_seconds() { }

	[CompilerGenerated]
	public DateTime get_startTime() { }

	[CompilerGenerated]
	protected Coroutine get_updateCoroutine() { }

	public float get_updateInterval() { }

	[CompilerGenerated]
	protected WaitForSeconds get_wait() { }

	[CompilerGenerated]
	protected WaitForSecondsRealtime get_waitRealtime() { }

	public int get_years() { }

	protected override void OnApplicationPause(bool pauseStatus) { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void PauseTimer() { }

	public override void ResetTimer() { }

	public override void ResumeTimer() { }

	protected override void RunBehaviour(TimerBehaviour behaviour) { }

	[CompilerGenerated]
	protected void set_currentTime(DateTime value) { }

	[CompilerGenerated]
	protected void set_elapsedTime(TimeSpan value) { }

	[CompilerGenerated]
	protected void set_endTime(DateTime value) { }

	[CompilerGenerated]
	private void set_isPaused(bool value) { }

	[CompilerGenerated]
	protected void set_isRunning(bool value) { }

	[CompilerGenerated]
	protected void set_lastTime(double value) { }

	[CompilerGenerated]
	protected void set_lastUnscaledTime(double value) { }

	[CompilerGenerated]
	protected void set_previousUpdateInterval(float value) { }

	[CompilerGenerated]
	protected void set_remainingTime(TimeSpan value) { }

	[CompilerGenerated]
	protected void set_startTime(DateTime value) { }

	[CompilerGenerated]
	protected void set_updateCoroutine(Coroutine value) { }

	public void set_updateInterval(float value) { }

	[CompilerGenerated]
	protected void set_wait(WaitForSeconds value) { }

	[CompilerGenerated]
	protected void set_waitRealtime(WaitForSecondsRealtime value) { }

	protected override void SetEndTime() { }

	protected override void SetStartTime() { }

	protected void Start() { }

	public override void StartTimer() { }

	protected void StartUpdateCoroutine() { }

	public override void StopTimer() { }

	protected void StopUpdateCoroutine() { }

	[IteratorStateMachine(typeof(<TimeUpdateCoroutine>d__124))]
	protected override IEnumerator TimeUpdateCoroutine() { }

	protected override void UpdateCurrentTime() { }

	public override void UpdateLabels() { }

	protected void UpdateLastTime() { }

}

