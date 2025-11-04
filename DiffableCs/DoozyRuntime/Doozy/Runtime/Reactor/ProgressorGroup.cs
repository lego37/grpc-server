namespace Doozy.Runtime.Reactor;

[AddComponentMenu("Reactor/Progressor Group")]
public class ProgressorGroup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ProgressTarget, Boolean> <>9__42_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <ValidateTargets>b__42_0(ProgressTarget t) { }

	}

	[CompilerGenerated]
	private sealed class <UpdateCoroutine>d__41 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ProgressorGroup <>4__this; //Field offset: 0x20
		private WaitForSecondsRealtime <wait>5__2; //Field offset: 0x28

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
		public <UpdateCoroutine>d__41(int <>1__state) { }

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

	private const float TOLERANCE = 0,001; //Field offset: 0x0
	[SerializeField]
	protected float Progress; //Field offset: 0x20
	[SerializeField]
	private List<Progressor> Progressors; //Field offset: 0x28
	[SerializeField]
	private List<ProgressTarget> ProgressTargets; //Field offset: 0x30
	[SerializeField]
	protected FloatEvent OnProgressChanged; //Field offset: 0x38
	[SerializeField]
	protected FloatEvent OnProgressIncremented; //Field offset: 0x40
	[SerializeField]
	protected FloatEvent OnProgressDecremented; //Field offset: 0x48
	[SerializeField]
	protected UnityEvent OnProgressReachedOne; //Field offset: 0x50
	[SerializeField]
	protected UnityEvent OnProgressReachedZero; //Field offset: 0x58
	[CompilerGenerated]
	private Coroutine <updateCoroutine>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private bool <initialized>k__BackingField; //Field offset: 0x68

	public bool initialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public FloatEvent onProgressChanged
	{
		 get { } //Length: 5
	}

	public FloatEvent onProgressDecremented
	{
		 get { } //Length: 5
	}

	public FloatEvent onProgressIncremented
	{
		 get { } //Length: 5
	}

	public UnityEvent onProgressReachedOne
	{
		 get { } //Length: 5
	}

	public UnityEvent onProgressReachedZero
	{
		 get { } //Length: 5
	}

	public private float progress
	{
		 get { } //Length: 6
		private set { } //Length: 119
	}

	public List<Progressor> progressors
	{
		 get { } //Length: 26
	}

	public List<ProgressTarget> progressTargets
	{
		 get { } //Length: 26
	}

	private Coroutine updateCoroutine
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public ProgressorGroup() { }

	[CompilerGenerated]
	private void <UpdateProgress>b__35_0(ProgressTarget t) { }

	private void Awake() { }

	[CompilerGenerated]
	public bool get_initialized() { }

	public FloatEvent get_onProgressChanged() { }

	public FloatEvent get_onProgressDecremented() { }

	public FloatEvent get_onProgressIncremented() { }

	public UnityEvent get_onProgressReachedOne() { }

	public UnityEvent get_onProgressReachedZero() { }

	public float get_progress() { }

	public List<Progressor> get_progressors() { }

	public List<ProgressTarget> get_progressTargets() { }

	[CompilerGenerated]
	private Coroutine get_updateCoroutine() { }

	public void Initialize() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	public void set_initialized(bool value) { }

	private void set_progress(float value) { }

	[CompilerGenerated]
	private void set_updateCoroutine(Coroutine value) { }

	private void StartUpdate() { }

	private void StopUpdate() { }

	[IteratorStateMachine(typeof(<UpdateCoroutine>d__41))]
	private IEnumerator UpdateCoroutine() { }

	public void UpdateProgress() { }

	private void ValidateTargets() { }

}

