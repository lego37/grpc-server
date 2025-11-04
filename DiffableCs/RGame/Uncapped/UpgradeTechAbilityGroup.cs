namespace Uncapped;

[CreateAssetMenu(fileName = "UpgradeTechAbilityGroup", menuName = "Scriptable Objects/Abilities/Ability Group/Upgrade Tech Ability Group", order = -1)]
public class UpgradeTechAbilityGroup : AbilityGroup
{
	[CompilerGenerated]
	private sealed class <GetAllAbilityGroups>d__1 : IEnumerable<AbilityGroup>, IEnumerable, IEnumerator<AbilityGroup>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private AbilityGroup <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public UpgradeTechAbilityGroup <>4__this; //Field offset: 0x28
		private AbilityGroup[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38

		private override AbilityGroup System.Collections.Generic.IEnumerator<Uncapped.AbilityGroup>.Current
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
		public <GetAllAbilityGroups>d__1(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<AbilityGroup> System.Collections.Generic.IEnumerable<Uncapped.AbilityGroup>.GetEnumerator() { }

		[DebuggerHidden]
		private override AbilityGroup System.Collections.Generic.IEnumerator<Uncapped.AbilityGroup>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public AbilityGroup[] TechTiers; //Field offset: 0x70

	public UpgradeTechAbilityGroup() { }

	public virtual AbilityGroup GetActiveAbilityGroup(TEnumerable unitSelection, Simulation simulation) { }

	[IteratorStateMachine(typeof(<GetAllAbilityGroups>d__1))]
	public virtual IEnumerable<AbilityGroup> GetAllAbilityGroups() { }

}

