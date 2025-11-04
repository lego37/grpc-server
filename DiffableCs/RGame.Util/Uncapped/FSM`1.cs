namespace Uncapped;

public class FSM
{
	[CompilerGenerated]
	private sealed class <UpdateCoroutine>d__14 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private float <>2__current; //Field offset: 0x0
		public FSM<T> <>4__this; //Field offset: 0x0

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <UpdateCoroutine>d__14(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private readonly T <Context>k__BackingField; //Field offset: 0x0
	private FSMState<T> _currentState; //Field offset: 0x0
	private bool _updateAfterTransition; //Field offset: 0x0
	private bool _autoUpdate; //Field offset: 0x0
	private CoroutineHandle _updateHandle; //Field offset: 0x0

	public T Context
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FSMState<T> CurrentState
	{
		 get { } //Length: 5
	}

	public bool IsRunning
	{
		 get { } //Length: 9
	}

	public FSM`1(T context, bool updateAfterTransition = true, bool autoUpdate = false) { }

	[CompilerGenerated]
	public T get_Context() { }

	public FSMState<T> get_CurrentState() { }

	public bool get_IsRunning() { }

	public void Start(FSMState<T> state) { }

	public void Stop() { }

	public virtual string ToString() { }

	public void TransitionTo(FSMState<T> newState) { }

	public override void Update() { }

	[IteratorStateMachine(typeof(<UpdateCoroutine>d__14))]
	private IEnumerator<Single> UpdateCoroutine() { }

}

