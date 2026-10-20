namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class CleanUpHistory : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__12 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Flow flow; //Field offset: 0x20
		public CleanUpHistory <>4__this; //Field offset: 0x28
		private bool <cleanUptask>5__2; //Field offset: 0x30
		private bool <cleanUpStats>5__3; //Field offset: 0x31
		private ObjectiveOwner <objectiveOwner>5__4; //Field offset: 0x38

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
		public <Await>d__12(int <>1__state) { }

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
	private ValueInput <CleanUpTask>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ValueInput <CleanUpStats>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ValueInput <Seconds>k__BackingField; //Field offset: 0xB0

	public private ValueInput CleanUpStats
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput CleanUpTask
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[DoNotSerialize]
	[PortLabel("Delay")]
	public private ValueInput Seconds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public CleanUpHistory() { }

	[IteratorStateMachine(typeof(<Await>d__12))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueInput get_CleanUpStats() { }

	[CompilerGenerated]
	public ValueInput get_CleanUpTask() { }

	[CompilerGenerated]
	public ValueInput get_Seconds() { }

	[CompilerGenerated]
	private void set_CleanUpStats(ValueInput value) { }

	[CompilerGenerated]
	private void set_CleanUpTask(ValueInput value) { }

	[CompilerGenerated]
	private void set_Seconds(ValueInput value) { }

}

