namespace BugsnagUnity;

public class MainThreadDispatchBehaviour : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public MainThreadDispatchBehaviour <>4__this; //Field offset: 0x10
		public IEnumerator action; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <Enqueue>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <ActionWrapper>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Action a; //Field offset: 0x20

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
		public <ActionWrapper>d__6(int <>1__state) { }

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
	private sealed class <DelayAction>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public Action action; //Field offset: 0x28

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
		public <DelayAction>d__8(int <>1__state) { }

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

	private static MainThreadDispatchBehaviour _instance; //Field offset: 0x0
	private static readonly Queue<Action> _executionQueue; //Field offset: 0x8

	private static MainThreadDispatchBehaviour() { }

	public MainThreadDispatchBehaviour() { }

	[IteratorStateMachine(typeof(<ActionWrapper>d__6))]
	private IEnumerator ActionWrapper(Action a) { }

	private void Awake() { }

	[IteratorStateMachine(typeof(<DelayAction>d__8))]
	private IEnumerator DelayAction(Action action, float delay) { }

	public void Enqueue(IEnumerator action) { }

	public void Enqueue(Action action) { }

	public void EnqueueWithDelayCoroutine(Action action, float delay) { }

	public static MainThreadDispatchBehaviour Instance() { }

	public void Update() { }

}

