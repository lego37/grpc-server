namespace Doozy.Runtime.Reactor;

[AddComponentMenu("Reactor/Reactor Controller")]
public class ReactorController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ReactorAnimator, Boolean> <>9__19_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Initialize>b__19_0(ReactorAnimator c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public ReactorController <>4__this; //Field offset: 0x10
		public AnimatorBehaviour behaviour; //Field offset: 0x18

		public <>c__DisplayClass20_0() { }

		internal void <RunBehaviour>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <ExecuteAfterControllerInitialized>d__22 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ReactorController <>4__this; //Field offset: 0x20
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
		public <ExecuteAfterControllerInitialized>d__22(int <>1__state) { }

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

	internal enum Mode
	{
		Manual = 0,
		Automatic = 1,
	}

	public string ControllerName; //Field offset: 0x20
	public AnimatorBehaviour OnStartBehaviour; //Field offset: 0x28
	public AnimatorBehaviour OnEnableBehaviour; //Field offset: 0x2C
	public bool OverrideAnimatorsBehaviors; //Field offset: 0x30
	public Mode ControllerMode; //Field offset: 0x34
	[SerializeField]
	private List<ReactorAnimator> Animators; //Field offset: 0x38
	[CompilerGenerated]
	private bool <initialized>k__BackingField; //Field offset: 0x40

	public private List<ReactorAnimator> animators
	{
		 get { } //Length: 191
		private set { } //Length: 82
	}

	public bool hasAnimators
	{
		 get { } //Length: 75
	}

	public private bool initialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public ReactorController() { }

	[CompilerGenerated]
	private bool <ExecuteAfterControllerInitialized>b__22_0() { }

	protected override void Awake() { }

	protected void DelayExecution(UnityAction callback) { }

	[IteratorStateMachine(typeof(<ExecuteAfterControllerInitialized>d__22))]
	protected IEnumerator ExecuteAfterControllerInitialized(UnityAction callback) { }

	public void Finish() { }

	public List<ReactorAnimator> get_animators() { }

	public bool get_hasAnimators() { }

	[CompilerGenerated]
	public bool get_initialized() { }

	public float GetDuration() { }

	public float GetStartDelay() { }

	public float GetTotalDuration() { }

	protected override void Initialize() { }

	public void InitializeAnimators() { }

	protected override void OnEnable() { }

	public void Pause() { }

	public void Play(PlayDirection playDirection) { }

	public void Play(bool inReverse = false) { }

	public void PlayFromProgress(float fromProgress) { }

	public void PlayFromToProgress(float fromProgress, float toProgress) { }

	public void PlayToProgress(float toProgress) { }

	public void ResetToStartValues(bool forced = false) { }

	public void Resume() { }

	public void Reverse() { }

	public void Rewind() { }

	protected override void RunBehaviour(AnimatorBehaviour behaviour) { }

	private void set_animators(List<ReactorAnimator> value) { }

	[CompilerGenerated]
	private void set_initialized(bool value) { }

	public void SetProgressAt(float targetProgress) { }

	public void SetProgressAtOne() { }

	public void SetProgressAtZero() { }

	protected override void Start() { }

	public void Stop() { }

	public void UpdateSettings() { }

	public void UpdateValues() { }

}

