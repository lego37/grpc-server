namespace Febucci.UI.Actions;

[CreateAssetMenu(fileName = "WaitFor Action", menuName = "Text Animator/Actions/Wait For", order = 1)]
[TagInfo("waitfor")]
public sealed class WaitForAction : ActionScriptableBase
{
	[CompilerGenerated]
	private sealed class <DoAction>d__1 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WaitForAction <>4__this; //Field offset: 0x20
		public ActionMarker action; //Field offset: 0x28
		public TypewriterCore typewriter; //Field offset: 0x30
		private float <targetTime>5__2; //Field offset: 0x38
		private float <t>5__3; //Field offset: 0x3C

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

	[Tooltip("Time used in case the action does not have the first parameter")]
	public float defaultTime; //Field offset: 0x20

	public WaitForAction() { }

	[IteratorStateMachine(typeof(<DoAction>d__1))]
	public virtual IEnumerator DoAction(ActionMarker action, TypewriterCore typewriter, TypingInfo typingInfo) { }

}

