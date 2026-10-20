namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class WaitForArmyWin : Unit
{
	[CompilerGenerated]
	private sealed class <Await>d__15 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Flow flow; //Field offset: 0x20
		public WaitForArmyWin <>4__this; //Field offset: 0x28
		private ObjectiveOwner <objectiveOwner>5__2; //Field offset: 0x30
		private ObjectiveDefinition <army0Condition>5__3; //Field offset: 0x38
		private ObjectiveDefinition <army1Condition>5__4; //Field offset: 0x40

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
		public <Await>d__15(int <>1__state) { }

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

	public ValueInput Army0WinCondition; //Field offset: 0x90
	public ValueInput Army1WinCondition; //Field offset: 0x98
	public ValueInput DefaultWinner; //Field offset: 0xA0
	[CompilerGenerated]
	private ControlInput <Enter>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private ControlOutput <Army0>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private ControlOutput <Army1>k__BackingField; //Field offset: 0xB8

	[DoNotSerialize]
	public private ControlOutput Army0
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[DoNotSerialize]
	public private ControlOutput Army1
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[DoNotSerialize]
	[PortLabelHidden]
	public private ControlInput Enter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public WaitForArmyWin() { }

	[IteratorStateMachine(typeof(<Await>d__15))]
	protected IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ControlOutput get_Army0() { }

	[CompilerGenerated]
	public ControlOutput get_Army1() { }

	[CompilerGenerated]
	public ControlInput get_Enter() { }

	[CompilerGenerated]
	private void set_Army0(ControlOutput value) { }

	[CompilerGenerated]
	private void set_Army1(ControlOutput value) { }

	[CompilerGenerated]
	private void set_Enter(ControlInput value) { }

}

