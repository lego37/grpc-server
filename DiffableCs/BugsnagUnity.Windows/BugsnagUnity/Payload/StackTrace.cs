namespace BugsnagUnity.Payload;

internal class StackTrace : IEnumerable<StackTraceLine>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__7 : IEnumerator<StackTraceLine>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private StackTraceLine <>2__current; //Field offset: 0x18
		public StackTrace <>4__this; //Field offset: 0x20
		private StackTraceLine[] <>7__wrap1; //Field offset: 0x28
		private int <>7__wrap2; //Field offset: 0x30

		private override StackTraceLine System.Collections.Generic.IEnumerator<BugsnagUnity.Payload.StackTraceLine>.Current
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
		public <GetEnumerator>d__7(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override StackTraceLine System.Collections.Generic.IEnumerator<BugsnagUnity.Payload.StackTraceLine>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private StackTraceLine[] <StackTraceLines>k__BackingField; //Field offset: 0x10

	public private StackTraceLine[] StackTraceLines
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	internal StackTrace(StackFrame[] stackFrames) { }

	internal StackTrace(string stackTrace) { }

	internal StackTrace(string stackTrace, StackTraceFormat format) { }

	[CompilerGenerated]
	public StackTraceLine[] get_StackTraceLines() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__7))]
	public override IEnumerator<StackTraceLine> GetEnumerator() { }

	[CompilerGenerated]
	private void set_StackTraceLines(StackTraceLine[] value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

