namespace UltEvents;

[AddComponentMenu("UltEvents/Delayed Ult Event Holder")]
[HelpURL("https://kybernetik.com.au/ultevents/api/UltEvents/DelayedUltEventHolder")]
public class DelayedUltEventHolder : UltEventHolder
{
	[CompilerGenerated]
	private sealed class <DelayedInvoke>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DelayedUltEventHolder <>4__this; //Field offset: 0x20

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
		public <DelayedInvoke>d__6(int <>1__state) { }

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

	[SerializeField]
	private float _Delay; //Field offset: 0x28
	private WaitForSeconds _Wait; //Field offset: 0x30

	public float Delay
	{
		 get { } //Length: 6
		 set { } //Length: 84
	}

	public DelayedUltEventHolder() { }

	[CompilerGenerated]
	[DebuggerHidden]
	private void <>n__0() { }

	[IteratorStateMachine(typeof(<DelayedInvoke>d__6))]
	private IEnumerator DelayedInvoke() { }

	public float get_Delay() { }

	public virtual void Invoke() { }

	public void set_Delay(float value) { }

}

