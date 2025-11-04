namespace Uncapped.ObjectiveFramework;

[TypeIcon(typeof(CustomEvent))]
[UnitCategory("RGame")]
public class SetAbilityButtonStateOverrides : WaitUnit
{
	[CompilerGenerated]
	private sealed class <Await>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Flow flow; //Field offset: 0x20
		public SetAbilityButtonStateOverrides <>4__this; //Field offset: 0x28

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
		public <Await>d__8(int <>1__state) { }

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
	private ValueInput <AbilityButtonAction>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private ValueInput <StateOverrides>k__BackingField; //Field offset: 0xA8

	public private ValueInput AbilityButtonAction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private ValueInput StateOverrides
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public SetAbilityButtonStateOverrides() { }

	[IteratorStateMachine(typeof(<Await>d__8))]
	protected virtual IEnumerator Await(Flow flow) { }

	protected virtual void Definition() { }

	[CompilerGenerated]
	public ValueInput get_AbilityButtonAction() { }

	[CompilerGenerated]
	public ValueInput get_StateOverrides() { }

	[CompilerGenerated]
	private void set_AbilityButtonAction(ValueInput value) { }

	[CompilerGenerated]
	private void set_StateOverrides(ValueInput value) { }

}

