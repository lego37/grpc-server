namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class EnterObjective : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__5 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Flow flow; //Field offset: 0x20
		public EnterObjective <>4__this; //Field offset: 0x28
		private ObjectiveOwner <objectiveOwner>5__2; //Field offset: 0x30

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
		public <Await>d__5(int <>1__state) { }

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

	public ValueInput ObjectiveDefinition; //Field offset: 0xA0
	[DoNotSerialize]
	public ValueOutput Status; //Field offset: 0xA8
	[DoNotSerialize]
	public ValueOutput ShouldShowPointer; //Field offset: 0xB0
	private ObjectiveStatus _result; //Field offset: 0xB8
	private bool _shouldShowPointer; //Field offset: 0xBC

	public EnterObjective() { }

	[IteratorStateMachine(typeof(<Await>d__5))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	private bool GetShouldShowPointer(Flow flow) { }

	private ObjectiveStatus GetStatus(Flow flow) { }

}

