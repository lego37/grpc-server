namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class WaitForAnyScreenTransition : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__1 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Flow flow; //Field offset: 0x20
		public WaitForAnyScreenTransition <>4__this; //Field offset: 0x28
		private MenuObjectiveOwner <objectiveOwner>5__2; //Field offset: 0x30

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
		public <Await>d__1(int <>1__state) { }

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

	private bool _navigationComplete; //Field offset: 0xA0

	public WaitForAnyScreenTransition() { }

	[IteratorStateMachine(typeof(<Await>d__1))]
	protected virtual IEnumerator Await(Flow flow) { }

	private void HandleNavigationBackSignal(UIBackSignal _) { }

	private void HandleNavigationCompleteSignal(UIFlowGraphNavigationCompleteSignal signal) { }

}

