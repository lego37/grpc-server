namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class EnterOpponentObjective : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__13 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Flow flow; //Field offset: 0x20
		public EnterOpponentObjective <>4__this; //Field offset: 0x28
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
		public <Await>d__13(int <>1__state) { }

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

	public ValueInput OpponentObjectiveDef; //Field offset: 0xA0
	[DoNotSerialize]
	public ValueOutput Status; //Field offset: 0xA8
	[DoNotSerialize]
	public ValueOutput ShouldShowPointer; //Field offset: 0xB0
	[DoNotSerialize]
	public ValueOutput SpawnLocation; //Field offset: 0xB8
	[DoNotSerialize]
	public ValueOutput UnitsToProduce; //Field offset: 0xC0
	[DoNotSerialize]
	public ValueOutput ShouldAttackLocation; //Field offset: 0xC8
	[DoNotSerialize]
	public ValueOutput AttackLocation; //Field offset: 0xD0
	private ObjectiveStatus _result; //Field offset: 0xD8
	private bool _shouldShowPointer; //Field offset: 0xDC
	private MapMarkerDef _spawnLocation; //Field offset: 0xE0
	private UnitTypeProductionDef[] _unitsToProduce; //Field offset: 0xE8
	private bool _shouldAttackLocation; //Field offset: 0xF0
	private MapMarkerDef _attackLocation; //Field offset: 0xF8

	public EnterOpponentObjective() { }

	[IteratorStateMachine(typeof(<Await>d__13))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	private MapMarkerDef GetAttackLocation(Flow flow) { }

	private bool GetShouldAttackLocation(Flow flow) { }

	private bool GetShouldShowPointer(Flow flow) { }

	private MapMarkerDef GetSpawnLocation(Flow flow) { }

	private ObjectiveStatus GetStatus(Flow flow) { }

	private UnitTypeProductionDef[] GetUnitsToProduce(Flow flow) { }

}

