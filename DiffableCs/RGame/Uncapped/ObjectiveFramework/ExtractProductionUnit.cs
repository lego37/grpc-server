namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class ExtractProductionUnit : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__5 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Flow flow; //Field offset: 0x20
		public ExtractProductionUnit <>4__this; //Field offset: 0x28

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

	public ValueInput UnitToProduce; //Field offset: 0xA0
	[DoNotSerialize]
	public ValueOutput UnitDefinition; //Field offset: 0xA8
	[DoNotSerialize]
	public ValueOutput UnitCount; //Field offset: 0xB0
	private UnitDefinition _unitDefinition; //Field offset: 0xB8
	private uint _unitCount; //Field offset: 0xC0

	public ExtractProductionUnit() { }

	[IteratorStateMachine(typeof(<Await>d__5))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	private uint GetUnitCount(Flow flow) { }

	private UnitDefinition GetUnitDefinition(Flow flow) { }

}

