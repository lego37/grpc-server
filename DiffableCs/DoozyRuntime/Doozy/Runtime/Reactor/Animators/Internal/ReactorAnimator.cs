namespace Doozy.Runtime.Reactor.Animators.Internal;

public abstract class ReactorAnimator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public ReactorAnimator <>4__this; //Field offset: 0x10
		public AnimatorBehaviour behaviour; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal void <RunBehaviour>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <ExecuteAfterAnimatorInitialized>d__21 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ReactorAnimator <>4__this; //Field offset: 0x20
		public UnityAction callback; //Field offset: 0x28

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
		public <ExecuteAfterAnimatorInitialized>d__21(int <>1__state) { }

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
	private sealed class <InitializeLater>d__17 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ReactorAnimator <>4__this; //Field offset: 0x20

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
		public <InitializeLater>d__17(int <>1__state) { }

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

	public string AnimatorName; //Field offset: 0x20
	public AnimatorBehaviour OnStartBehaviour; //Field offset: 0x28
	public AnimatorBehaviour OnEnableBehaviour; //Field offset: 0x2C
	[CompilerGenerated]
	private Coroutine <initializeLater>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <animatorInitialized>k__BackingField; //Field offset: 0x38

	public bool animatorInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected Coroutine initializeLater
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	protected ReactorAnimator() { }

	[CompilerGenerated]
	private bool <ExecuteAfterAnimatorInitialized>b__21_0() { }

	protected override void Awake() { }

	protected void DelayExecution(UnityAction callback) { }

	[IteratorStateMachine(typeof(<ExecuteAfterAnimatorInitialized>d__21))]
	protected IEnumerator ExecuteAfterAnimatorInitialized(UnityAction callback) { }

	public abstract void Finish() { }

	[CompilerGenerated]
	public bool get_animatorInitialized() { }

	[CompilerGenerated]
	protected Coroutine get_initializeLater() { }

	public abstract float GetDuration() { }

	public abstract float GetStartDelay() { }

	public abstract float GetTotalDuration() { }

	public override void Initialize() { }

	public override void InitializeAnimator() { }

	[IteratorStateMachine(typeof(<InitializeLater>d__17))]
	protected IEnumerator InitializeLater() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public abstract void Pause() { }

	public abstract void Play(bool inReverse = false) { }

	public abstract void Play(PlayDirection playDirection) { }

	public abstract void PlayFromProgress(float fromProgress) { }

	public abstract void PlayFromToProgress(float fromProgress, float toProgress) { }

	public abstract void PlayToProgress(float toProgress) { }

	protected abstract void Recycle() { }

	public abstract void ResetToStartValues(bool forced = false) { }

	public abstract void Resume() { }

	public abstract void Reverse() { }

	public abstract void Rewind() { }

	protected void RunBehaviour(AnimatorBehaviour behaviour) { }

	[CompilerGenerated]
	public void set_animatorInitialized(bool value) { }

	[CompilerGenerated]
	protected void set_initializeLater(Coroutine value) { }

	public abstract List<Heartbeat> SetHeartbeat() { }

	public abstract void SetProgressAt(float targetProgress) { }

	public abstract void SetProgressAtOne() { }

	public abstract void SetProgressAtZero() { }

	public abstract void SetTarget(object target) { }

	protected override void Start() { }

	public abstract void Stop() { }

	public abstract void UpdateSettings() { }

	public abstract void UpdateValues() { }

}

