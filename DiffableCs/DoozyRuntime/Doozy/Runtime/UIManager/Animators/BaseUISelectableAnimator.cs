namespace Doozy.Runtime.UIManager.Animators;

public abstract class BaseUISelectableAnimator : BaseTargetComponentAnimator<UISelectable>
{
	[CompilerGenerated]
	private sealed class <UpdateStateLater>d__11 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseUISelectableAnimator <>4__this; //Field offset: 0x20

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
		public <UpdateStateLater>d__11(int <>1__state) { }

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

	public bool IsOn; //Field offset: 0x48
	public CommandToggle ToggleCommand; //Field offset: 0x4C

	public bool controllerIsButton
	{
		 get { } //Length: 128
	}

	public bool controllerIsToggle
	{
		 get { } //Length: 129
	}

	protected BaseUISelectableAnimator() { }

	protected virtual void ConnectToController() { }

	protected virtual void DisconnectFromController() { }

	public bool get_controllerIsButton() { }

	public bool get_controllerIsToggle() { }

	public abstract bool IsStateEnabled(UISelectionState state) { }

	protected override void OnSelectionStateChanged(UISelectionState state) { }

	public abstract void Play(UISelectionState state) { }

	[IteratorStateMachine(typeof(<UpdateStateLater>d__11))]
	private IEnumerator UpdateStateLater() { }

}

