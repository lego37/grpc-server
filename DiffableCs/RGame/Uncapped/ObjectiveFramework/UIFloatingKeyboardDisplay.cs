namespace Uncapped.ObjectiveFramework;

public class UIFloatingKeyboardDisplay : UIObject, ICreateHandler
{
	private class ShowFloatingKeyboardState : FSMState<UIFloatingKeyboardDisplay>
	{

		public ShowFloatingKeyboardState() { }

		private void HighlightMatchingKey(InputActionReference inputKeyAction) { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	private class WaitForInputState : FSMState<UIFloatingKeyboardDisplay>
	{
		[CompilerGenerated]
		private sealed class <PreDisplayCountdown>d__4 : IEnumerator<Single>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x10
			private float <>2__current; //Field offset: 0x14
			public WaitForInputState <>4__this; //Field offset: 0x18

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
			public <PreDisplayCountdown>d__4(int <>1__state) { }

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

		private CoroutineHandle _countdownHandle; //Field offset: 0x20

		public WaitForInputState() { }

		[IteratorStateMachine(typeof(<PreDisplayCountdown>d__4))]
		private IEnumerator<Single> PreDisplayCountdown() { }

		public virtual void TransitionIn() { }

		public virtual void TransitionOut() { }

		public virtual FSMStatus Update() { }

	}

	private FSM<UIFloatingKeyboardDisplay> _fsm; //Field offset: 0x38
	private WaitForInputState _waitForInputState; //Field offset: 0x40
	private ShowFloatingKeyboardState _showFloatingKeyboardState; //Field offset: 0x48
	private InputActionReference _inputKeyAction; //Field offset: 0x50
	private FloatingKeyboardKeyVM[] _displayKeyVMs; //Field offset: 0x58
	[SerializeField]
	private float _countdownTime; //Field offset: 0x60

	public UIFloatingKeyboardDisplay() { }

	public override void Create() { }

	public void StartFSM(InputActionReference targetKey) { }

	public void StopFSM() { }

}

