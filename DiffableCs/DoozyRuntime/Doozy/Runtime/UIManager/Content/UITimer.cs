namespace Doozy.Runtime.UIManager.Content;

[AddComponentMenu("UI/DateTime/UI Timer")]
public class UITimer : DateTimeComponent
{
	[CompilerGenerated]
	private sealed class <TimeUpdateCoroutine>d__38 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UITimer <>4__this; //Field offset: 0x20
		private int <loopCount>5__2; //Field offset: 0x28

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
		public <TimeUpdateCoroutine>d__38(int <>1__state) { }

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

	public ModyEvent OnLoop; //Field offset: 0x100
	public FloatEvent OnProgressChanged; //Field offset: 0x108
	[SerializeField]
	private Progressor TargetProgressor; //Field offset: 0x110
	public bool InstantProgressorUpdate; //Field offset: 0x118
	[SerializeField]
	private int Loops; //Field offset: 0x11C
	[SerializeField]
	private float LoopDelay; //Field offset: 0x120
	[CompilerGenerated]
	private bool <inLoopDelay>k__BackingField; //Field offset: 0x124
	[CompilerGenerated]
	private DateTime <loopDelayEndTime>k__BackingField; //Field offset: 0x128

	public bool inLoopDelay
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public float loopDelay
	{
		 get { } //Length: 9
		 set { } //Length: 18
	}

	public DateTime loopDelayEndTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int loops
	{
		 get { } //Length: 7
		 set { } //Length: 19
	}

	public UnityEvent onLoopEvent
	{
		 get { } //Length: 30
	}

	public float progress
	{
		 get { } //Length: 539
	}

	public Progressor targetProgressor
	{
		 get { } //Length: 8
		 set { } //Length: 82
	}

	public UITimer() { }

	protected virtual void Awake() { }

	public virtual void CancelTimer() { }

	public virtual void FinishTimer() { }

	[CompilerGenerated]
	public bool get_inLoopDelay() { }

	public float get_loopDelay() { }

	[CompilerGenerated]
	public DateTime get_loopDelayEndTime() { }

	public int get_loops() { }

	public UnityEvent get_onLoopEvent() { }

	public float get_progress() { }

	public Progressor get_targetProgressor() { }

	public virtual void PauseTimer() { }

	public virtual void ResetTimer() { }

	public virtual void ResumeTimer() { }

	[CompilerGenerated]
	protected void set_inLoopDelay(bool value) { }

	public void set_loopDelay(float value) { }

	[CompilerGenerated]
	protected void set_loopDelayEndTime(DateTime value) { }

	public void set_loops(int value) { }

	public void set_targetProgressor(Progressor value) { }

	public virtual void StartTimer() { }

	public virtual void StopTimer() { }

	[IteratorStateMachine(typeof(<TimeUpdateCoroutine>d__38))]
	protected virtual IEnumerator TimeUpdateCoroutine() { }

	protected virtual void UpdateCurrentTime() { }

	public virtual void UpdateLabels() { }

	private void UpdateProgress(float newProgress) { }

}

