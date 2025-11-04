namespace Doozy.Runtime.UIManager.Animators;

[RequireComponent(typeof(RectTransform))]
public abstract class BaseTargetComponentAnimator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <ConnectLater>d__28 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private object <>2__current; //Field offset: 0x0
		public BaseTargetComponentAnimator<T> <>4__this; //Field offset: 0x0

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
		public <ConnectLater>d__28(int <>1__state) { }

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

	protected RectTransform m_RectTransform; //Field offset: 0x0
	[SerializeField]
	private T Controller; //Field offset: 0x0
	[CompilerGenerated]
	private bool <isConnected>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Coroutine <connectLater>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <animatorInitialized>k__BackingField; //Field offset: 0x0

	public bool animatorInitialized
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected Coroutine connectLater
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public T controller
	{
		 get { } //Length: 5
	}

	public bool hasController
	{
		 get { } //Length: 202
	}

	public bool isConnected
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RectTransform rectTransform
	{
		 get { } //Length: 340
	}

	protected BaseTargetComponentAnimator`1() { }

	protected override void Awake() { }

	protected override void Connect() { }

	[IteratorStateMachine(typeof(<ConnectLater>d__28))]
	protected IEnumerator ConnectLater() { }

	protected abstract void ConnectToController() { }

	protected override void Disconnect() { }

	protected abstract void DisconnectFromController() { }

	[CompilerGenerated]
	public bool get_animatorInitialized() { }

	[CompilerGenerated]
	protected Coroutine get_connectLater() { }

	public T get_controller() { }

	public bool get_hasController() { }

	[CompilerGenerated]
	public bool get_isConnected() { }

	public RectTransform get_rectTransform() { }

	public override void InitializeAnimator() { }

	protected override void OnDestroy() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public abstract void ResetToStartValues(bool forced = false) { }

	[CompilerGenerated]
	public void set_animatorInitialized(bool value) { }

	[CompilerGenerated]
	protected void set_connectLater(Coroutine value) { }

	[CompilerGenerated]
	protected void set_isConnected(bool value) { }

	public override void SetController(T newTarget) { }

	public abstract List<Heartbeat> SetHeartbeat() { }

	public abstract void StopAllReactions() { }

	public abstract void UpdateSettings() { }

}

