namespace Febucci.UI.Actions;

[CreateAssetMenu(fileName = "Speed Action", menuName = "Text Animator/Actions/Speed", order = 1)]
[TagInfo("speed")]
public sealed class SpeedAction : ActionScriptableBase
{
	[CompilerGenerated]
	private sealed class <DoAction>d__1 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SpeedAction <>4__this; //Field offset: 0x20
		public ActionMarker action; //Field offset: 0x28
		public TypingInfo typingInfo; //Field offset: 0x30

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
		public <DoAction>d__1(int <>1__state) { }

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

	[Tooltip("Speed used in case the action does not have the first parameter")]
	public float defaultSpeed; //Field offset: 0x20

	public SpeedAction() { }

	[IteratorStateMachine(typeof(<DoAction>d__1))]
	public virtual IEnumerator DoAction(ActionMarker action, TypewriterCore typewriter, TypingInfo typingInfo) { }

}

