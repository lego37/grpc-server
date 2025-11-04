namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class WaitForUnitSpawn : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__3 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Flow flow; //Field offset: 0x20
		public WaitForUnitSpawn <>4__this; //Field offset: 0x28
		private UnitDefinition <unitType>5__2; //Field offset: 0x30
		private int <count>5__3; //Field offset: 0x38
		private LabelFilter <filter>5__4; //Field offset: 0x40
		private uint <armyId>5__5; //Field offset: 0x48
		private ConditionStatsTrackingSystem <stats>5__6; //Field offset: 0x50
		private bool <result>5__7; //Field offset: 0x58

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
		public <Await>d__3(int <>1__state) { }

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

	public ValueInput UnitDefinition; //Field offset: 0xA0
	public ValueInput UnitCount; //Field offset: 0xA8
	public ValueInput ArmyId; //Field offset: 0xB0

	public WaitForUnitSpawn() { }

	[IteratorStateMachine(typeof(<Await>d__3))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

}

