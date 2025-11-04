namespace Uncapped;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class ActivateAbility : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Flow flow; //Field offset: 0x20
		public ActivateAbility <>4__this; //Field offset: 0x28
		private IGameInstance <rgame>5__2; //Field offset: 0x30
		private IEnumerable<UInt32> <units>5__3; //Field offset: 0x38
		private AbilityGroup <abilityGroup>5__4; //Field offset: 0x40
		private int <count>5__5; //Field offset: 0x48
		private bool <waitAtleastOneSimFrame>5__6; //Field offset: 0x4C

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
		public <Await>d__4(int <>1__state) { }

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

	[DoNotSerialize]
	public ValueInput Ability; //Field offset: 0xA0
	[DoNotSerialize]
	public ValueInput Count; //Field offset: 0xA8
	[DoNotSerialize]
	public ValueInput Delay; //Field offset: 0xB0
	[DoNotSerialize]
	public ValueInput GameUnit; //Field offset: 0xB8

	public ActivateAbility() { }

	[IteratorStateMachine(typeof(<Await>d__4))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

}

