namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class ObjectiveUpdateNode : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__7 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ObjectiveUpdateNode <>4__this; //Field offset: 0x20
		public Flow flow; //Field offset: 0x28
		private bool <complete>5__2; //Field offset: 0x30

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
		public <Await>d__7(int <>1__state) { }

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
	private ValueOutput <Status>k__BackingField; //Field offset: 0xA0
	private ObjectiveOwner _objectiveOwner; //Field offset: 0xA8
	private ObjectiveStatus _result; //Field offset: 0xB0

	[DoNotSerialize]
	public private ValueOutput Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public ObjectiveUpdateNode() { }

	[IteratorStateMachine(typeof(<Await>d__7))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueOutput get_Status() { }

	private ObjectiveStatus GetStatus(Flow flow) { }

	[CompilerGenerated]
	private void set_Status(ValueOutput value) { }

}

