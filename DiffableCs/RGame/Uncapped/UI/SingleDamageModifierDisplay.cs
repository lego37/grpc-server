namespace Uncapped.UI;

public class SingleDamageModifierDisplay : IDamageModifierDisplay
{
	[CompilerGenerated]
	private sealed class <Uncapped-UI-IDamageModifierDisplay-GetDamageModifierDisplays>d__2 : IEnumerable<SingleDamageModifierDisplay>, IEnumerable, IEnumerator<SingleDamageModifierDisplay>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private SingleDamageModifierDisplay <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public SingleDamageModifierDisplay <>4__this; //Field offset: 0x28

		private override SingleDamageModifierDisplay System.Collections.Generic.IEnumerator<Uncapped.UI.SingleDamageModifierDisplay>.Current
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
		public <Uncapped-UI-IDamageModifierDisplay-GetDamageModifierDisplays>d__2(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<SingleDamageModifierDisplay> System.Collections.Generic.IEnumerable<Uncapped.UI.SingleDamageModifierDisplay>.GetEnumerator() { }

		[DebuggerHidden]
		private override SingleDamageModifierDisplay System.Collections.Generic.IEnumerator<Uncapped.UI.SingleDamageModifierDisplay>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[SerializeReference]
	[Tooltip("Texts to be displayed for a particular row")]
	public IDamageModifierTextDisplay[] TextDisplays; //Field offset: 0x10
	public UnitTrait Traits; //Field offset: 0x18

	public SingleDamageModifierDisplay() { }

	[IteratorStateMachine(typeof(<Uncapped-UI-IDamageModifierDisplay-GetDamageModifierDisplays>d__2))]
	private override IEnumerable<SingleDamageModifierDisplay> Uncapped.UI.IDamageModifierDisplay.GetDamageModifierDisplays() { }

}

