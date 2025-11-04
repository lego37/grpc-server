namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class WaitForAnyRecommendedDeckSelected : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Flow flow; //Field offset: 0x20
		public WaitForAnyRecommendedDeckSelected <>4__this; //Field offset: 0x28
		private MenuObjectiveOwner <objectiveOwner>5__2; //Field offset: 0x30
		private float <maximumWaitTime>5__3; //Field offset: 0x38
		private float <timeElapsed>5__4; //Field offset: 0x3C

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
		public <Await>d__10(int <>1__state) { }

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

	[CompilerGenerated]
	private ValueInput <MaximumWaitTime>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ValueOutput <AnyDeckSelected>k__BackingField; //Field offset: 0xA8
	private bool _anyDeckSelected; //Field offset: 0xB0
	private bool _navigationComplete; //Field offset: 0xB1

	public private ValueOutput AnyDeckSelected
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput MaximumWaitTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public WaitForAnyRecommendedDeckSelected() { }

	[IteratorStateMachine(typeof(<Await>d__10))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueOutput get_AnyDeckSelected() { }

	[CompilerGenerated]
	public ValueInput get_MaximumWaitTime() { }

	private bool GetAnyDeckSelected(Flow flow) { }

	private void HandleNavigationCompleteSignal(UIFlowGraphNavigationCompleteSignal signal) { }

	private void HandleRecommendedDeckSelectedSignal(AnyRecommendedDeckSelectedSignal _) { }

	[CompilerGenerated]
	private void set_AnyDeckSelected(ValueOutput value) { }

	[CompilerGenerated]
	private void set_MaximumWaitTime(ValueInput value) { }

}

