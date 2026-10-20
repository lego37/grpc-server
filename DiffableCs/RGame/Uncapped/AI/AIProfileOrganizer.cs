namespace Uncapped.AI;

public class AIProfileOrganizer : IRuleOrganizer
{
	[CompilerGenerated]
	private sealed class <Uncapped-AI-IRuleOrganizer-GetRules>d__1 : IEnumerable<IRuleId>, IEnumerable, IEnumerator<IRuleId>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IRuleId <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public AIProfileOrganizer <>4__this; //Field offset: 0x28
		private IRuleOrganizer[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38
		private IEnumerator<IRuleId> <>7__wrap3; //Field offset: 0x40

		private override IRuleId System.Collections.Generic.IEnumerator<Uncapped.AI.IRuleId>.Current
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
		public <Uncapped-AI-IRuleOrganizer-GetRules>d__1(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IRuleId> System.Collections.Generic.IEnumerable<Uncapped.AI.IRuleId>.GetEnumerator() { }

		[DebuggerHidden]
		private override IRuleId System.Collections.Generic.IEnumerator<Uncapped.AI.IRuleId>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public AIProfileObject Profile; //Field offset: 0x10

	public AIProfileOrganizer() { }

	[IteratorStateMachine(typeof(<Uncapped-AI-IRuleOrganizer-GetRules>d__1))]
	private override IEnumerable<IRuleId> Uncapped.AI.IRuleOrganizer.GetRules() { }

}

