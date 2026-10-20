namespace BugsnagUnity.Payload;

internal class Errors : IEnumerable<Error>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public StackFrame[] alternativeStackTrace; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal Error <.ctor>b__0(Exception e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public string providedStackTrace; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal Error <.ctor>b__0(Exception e) { }

	}

	[CompilerGenerated]
	private sealed class <FlattenAndReverseExceptionTree>d__7 : IEnumerable<Exception>, IEnumerable, IEnumerator<Exception>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Exception <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private Exception ex; //Field offset: 0x28
		public Exception <>3__ex; //Field offset: 0x30
		private Exception[] <>7__wrap1; //Field offset: 0x38
		private int <>7__wrap2; //Field offset: 0x40
		private IEnumerator<Exception> <>7__wrap3; //Field offset: 0x48

		private override Exception System.Collections.Generic.IEnumerator<System.Exception>.Current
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
		public <FlattenAndReverseExceptionTree>d__7(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<Exception> System.Collections.Generic.IEnumerable<System.Exception>.GetEnumerator() { }

		[DebuggerHidden]
		private override Exception System.Collections.Generic.IEnumerator<System.Exception>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private readonly IEnumerable<Error> <UnwoundExceptions>k__BackingField; //Field offset: 0x10

	private IEnumerable<Error> UnwoundExceptions
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	internal Errors(Exception exception, StackFrame[] alternativeStackTrace) { }

	internal Errors(Exception exception, string providedStackTrace) { }

	[IteratorStateMachine(typeof(<FlattenAndReverseExceptionTree>d__7))]
	private static IEnumerable<Exception> FlattenAndReverseExceptionTree(Exception ex) { }

	[CompilerGenerated]
	private IEnumerable<Error> get_UnwoundExceptions() { }

	public override IEnumerator<Error> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

