namespace Doozy.Runtime.Mody;

public abstract class ModyAction : MultiSignalsReceiver<SignalReceiver>
{
	[CompilerGenerated]
	private sealed class <ExecuteCooldown>d__78 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ModyAction <>4__this; //Field offset: 0x20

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
		public <ExecuteCooldown>d__78(int <>1__state) { }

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
	private sealed class <ExecuteRun>d__75 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ModyAction <>4__this; //Field offset: 0x20
		public Signal signal; //Field offset: 0x28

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
		public <ExecuteRun>d__75(int <>1__state) { }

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

	internal enum TriggeredActionState
	{
		Disabled = 0,
		Idle = 1,
		StartDelay = 2,
		OnStart = 3,
		Run = 4,
		OnFinish = 5,
		Cooldown = 6,
	}

	[SerializeField]
	private MonoBehaviour ActionBehaviourReference; //Field offset: 0x18
	[SerializeField]
	private string ActionName; //Field offset: 0x20
	[SerializeField]
	private ActionState ActionCurrentState; //Field offset: 0x28
	[SerializeField]
	private bool ActionEnabled; //Field offset: 0x2C
	[SerializeField]
	private float ActionStartDelay; //Field offset: 0x30
	[SerializeField]
	private float ActionDuration; //Field offset: 0x34
	[SerializeField]
	private float ActionCooldown; //Field offset: 0x38
	[SerializeField]
	private Timescale ActionTimescale; //Field offset: 0x3C
	[SerializeField]
	private bool ActionOnStartStopOtherActions; //Field offset: 0x40
	[SerializeField]
	private ModyEvent OnStartEvents; //Field offset: 0x48
	[SerializeField]
	private ModyEvent OnFinishEvents; //Field offset: 0x50
	private Coroutine m_RunCoroutine; //Field offset: 0x58
	private Coroutine m_CooldownCoroutine; //Field offset: 0x60
	[CompilerGenerated]
	private UnityAction<TriggeredActionState> <onStateChanged>k__BackingField; //Field offset: 0x68
	private bool m_BehaviourIsModule; //Field offset: 0x70
	private ModyModule m_Module; //Field offset: 0x78
	public bool HasValue; //Field offset: 0x80
	public Type ValueType; //Field offset: 0x88
	public bool IgnoreSignalValue; //Field offset: 0x90
	public bool ReactToAnySignal; //Field offset: 0x91

	public internal MonoBehaviour actionBehaviourReference
	{
		 get { } //Length: 5
		internal set { } //Length: 281
	}

	public string actionName
	{
		 get { } //Length: 5
	}

	public internal float cooldown
	{
		 get { } //Length: 17
		internal set { } //Length: 35
	}

	public private ActionState currentState
	{
		 get { } //Length: 4
		private set { } //Length: 43
	}

	public internal float duration
	{
		 get { } //Length: 17
		internal set { } //Length: 35
	}

	public bool enabled
	{
		 get { } //Length: 5
		 set { } //Length: 178
	}

	public bool inCooldown
	{
		 get { } //Length: 8
	}

	public bool inStartDelay
	{
		 get { } //Length: 8
	}

	public bool isActive
	{
		 get { } //Length: 23
	}

	public bool isIdle
	{
		 get { } //Length: 8
	}

	public bool isRunning
	{
		 get { } //Length: 8
	}

	public internal bool isTimescaleIndependent
	{
		 get { } //Length: 8
		internal set { } //Length: 28
	}

	public ModyEvent onFinishEvents
	{
		 get { } //Length: 5
	}

	public ModyEvent onStartEvents
	{
		 get { } //Length: 5
	}

	public internal bool onStartStopOtherActions
	{
		 get { } //Length: 5
		internal set { } //Length: 4
	}

	public UnityAction<TriggeredActionState> onStateChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public internal float startDelay
	{
		 get { } //Length: 17
		internal set { } //Length: 35
	}

	public float totalDuration
	{
		 get { } //Length: 26
	}

	protected ModyAction(MonoBehaviour behaviour, string actionName) { }

	[IteratorStateMachine(typeof(<ExecuteCooldown>d__78))]
	protected IEnumerator ExecuteCooldown() { }

	public void ExecuteMethod(RunAction method, bool ignoreCooldown = false, bool forced = false) { }

	[IteratorStateMachine(typeof(<ExecuteRun>d__75))]
	protected IEnumerator ExecuteRun(Signal signal) { }

	public void FinishRunning() { }

	public MonoBehaviour get_actionBehaviourReference() { }

	public string get_actionName() { }

	public float get_cooldown() { }

	public ActionState get_currentState() { }

	public float get_duration() { }

	public bool get_enabled() { }

	public bool get_inCooldown() { }

	public bool get_inStartDelay() { }

	public bool get_isActive() { }

	public bool get_isIdle() { }

	public bool get_isRunning() { }

	public bool get_isTimescaleIndependent() { }

	public ModyEvent get_onFinishEvents() { }

	public ModyEvent get_onStartEvents() { }

	public bool get_onStartStopOtherActions() { }

	[CompilerGenerated]
	public UnityAction<TriggeredActionState> get_onStateChanged() { }

	public float get_startDelay() { }

	public float get_totalDuration() { }

	public override void OnActivate() { }

	public override void OnDeactivate() { }

	protected virtual void OnSignal(Signal signal) { }

	protected abstract void Run(Signal signal) { }

	internal void set_actionBehaviourReference(MonoBehaviour value) { }

	internal void set_cooldown(float value) { }

	private void set_currentState(ActionState value) { }

	internal void set_duration(float value) { }

	public void set_enabled(bool value) { }

	internal void set_isTimescaleIndependent(bool value) { }

	internal void set_onStartStopOtherActions(bool value) { }

	[CompilerGenerated]
	public void set_onStateChanged(UnityAction<TriggeredActionState> value) { }

	internal void set_startDelay(float value) { }

	internal abstract bool SetValue(object objectValue, bool restrictValueType) { }

	public abstract bool SetValue(object objectValue) { }

	public void StartCooldown() { }

	public void StartRunning(bool ignoreCooldown) { }

	public void StartRunning(Signal signal, bool ignoreCooldown, bool forced = false) { }

	public void StartRunning(Signal signal) { }

	public void StartRunning() { }

	public void StopAllOtherActions() { }

	public void StopCooldown() { }

	public void StopRunning() { }

	private void UpdateSignalReceivers() { }

	public override void Validate() { }

}

