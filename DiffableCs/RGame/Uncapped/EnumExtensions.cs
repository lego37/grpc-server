namespace Uncapped;

[Extension]
public static class EnumExtensions
{
	[CompilerGenerated]
	private sealed class <DeconstructFlags>d__1 : IEnumerable<TEnum>, IEnumerable, IEnumerator<TEnum>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TEnum <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private TEnum flags; //Field offset: 0x0
		public TEnum <>3__flags; //Field offset: 0x0
		private IEnumerator <>7__wrap1; //Field offset: 0x0

		private override TEnum System.Collections.Generic.IEnumerator<TEnum>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 161
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 160
		}

		[DebuggerHidden]
		public <DeconstructFlags>d__1`1(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TEnum> System.Collections.Generic.IEnumerable<TEnum>.GetEnumerator() { }

		[DebuggerHidden]
		private override TEnum System.Collections.Generic.IEnumerator<TEnum>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}


	[Extension]
	[IteratorStateMachine(typeof(<DeconstructFlags>d__1`1))]
	public static IEnumerable<TEnum> DeconstructFlags(TEnum flags) { }

	public static T[] GetExplicitlyDisplayedOrderedValues() { }

}

