namespace Uncapped;

[CreateAssetMenu(fileName = "AIFuzzyTuning", menuName = "Scriptable Objects/AIFuzzyTuning", order = 1)]
public class AIFuzzyTuning : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <GetAllRules>d__9 : IEnumerable<IRuleId>, IEnumerable, IEnumerator<IRuleId>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IRuleId <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public AIFuzzyTuning <>4__this; //Field offset: 0x28
		private IEnumerator<IRuleSet`2<UnitGroupInput, UnitMutuallyExclusiveOutput>> <>7__wrap1; //Field offset: 0x30
		private IEnumerator<IRuleSet`2<HQFuzzyInput, HQDecisionOutputs>> <>7__wrap2; //Field offset: 0x38
		private IEnumerator<IRuleSet`2<UnitGroupInput, UnitGroupAbilityOutput>> <>7__wrap3; //Field offset: 0x40
		private IRuleOrganizer[] <>7__wrap4; //Field offset: 0x48
		private int <>7__wrap5; //Field offset: 0x50
		private IEnumerator<IRuleId> <>7__wrap6; //Field offset: 0x58

		private override IRuleId System.Collections.Generic.IEnumerator<Uncapped.AI.IRuleId>.Current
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
		public <GetAllRules>d__9(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private void <>m__Finally4() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IRuleId> System.Collections.Generic.IEnumerable<Uncapped.AI.IRuleId>.GetEnumerator() { }

		[DebuggerHidden]
		private override IRuleId System.Collections.Generic.IEnumerator<Uncapped.AI.IRuleId>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetHQRules>d__11 : IEnumerable<IRuleSet`2<HQFuzzyInput, HQDecisionOutputs>>, IEnumerable, IEnumerator<IRuleSet`2<HQFuzzyInput, HQDecisionOutputs>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IRuleSet<HQFuzzyInput, HQDecisionOutputs> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public AIFuzzyTuning <>4__this; //Field offset: 0x28
		private IRuleOrganizer[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38
		private IEnumerator<IRuleId> <>7__wrap3; //Field offset: 0x40

		private override IRuleSet<HQFuzzyInput, HQDecisionOutputs> System.Collections.Generic.IEnumerator<Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.HQFuzzyInput,Uncapped.Flatbuffers.HQDecisionOutputs>>.Current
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
		public <GetHQRules>d__11(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IRuleSet`2<HQFuzzyInput, HQDecisionOutputs>> System.Collections.Generic.IEnumerable<Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.HQFuzzyInput,Uncapped.Flatbuffers.HQDecisionOutputs>>.GetEnumerator() { }

		[DebuggerHidden]
		private override IRuleSet<HQFuzzyInput, HQDecisionOutputs> System.Collections.Generic.IEnumerator<Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.HQFuzzyInput,Uncapped.Flatbuffers.HQDecisionOutputs>>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetTacticalGroupRules>d__13 : IEnumerable<IRuleSet`2<TacticalGroupInput, TacticalGroupOutput>>, IEnumerable, IEnumerator<IRuleSet`2<TacticalGroupInput, TacticalGroupOutput>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IRuleSet<TacticalGroupInput, TacticalGroupOutput> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public AIFuzzyTuning <>4__this; //Field offset: 0x28
		private IRuleOrganizer[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38
		private IEnumerator<IRuleId> <>7__wrap3; //Field offset: 0x40

		private override IRuleSet<TacticalGroupInput, TacticalGroupOutput> System.Collections.Generic.IEnumerator<Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.TacticalGroupInput,Uncapped.Flatbuffers.TacticalGroupOutput>>.Current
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
		public <GetTacticalGroupRules>d__13(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IRuleSet`2<TacticalGroupInput, TacticalGroupOutput>> System.Collections.Generic.IEnumerable<Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.TacticalGroupInput,Uncapped.Flatbuffers.TacticalGroupOutput>>.GetEnumerator() { }

		[DebuggerHidden]
		private override IRuleSet<TacticalGroupInput, TacticalGroupOutput> System.Collections.Generic.IEnumerator<Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.TacticalGroupInput,Uncapped.Flatbuffers.TacticalGroupOutput>>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetUnitGroupAbilityRules>d__12 : IEnumerable<IRuleSet`2<UnitGroupInput, UnitGroupAbilityOutput>>, IEnumerable, IEnumerator<IRuleSet`2<UnitGroupInput, UnitGroupAbilityOutput>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IRuleSet<UnitGroupInput, UnitGroupAbilityOutput> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public AIFuzzyTuning <>4__this; //Field offset: 0x28
		private IRuleOrganizer[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38
		private IEnumerator<IRuleId> <>7__wrap3; //Field offset: 0x40

		private override IRuleSet<UnitGroupInput, UnitGroupAbilityOutput> System.Collections.Generic.IEnumerator<Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitGroupAbilityOutput>>.Current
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
		public <GetUnitGroupAbilityRules>d__12(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IRuleSet`2<UnitGroupInput, UnitGroupAbilityOutput>> System.Collections.Generic.IEnumerable<Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitGroupAbilityOutput>>.GetEnumerator() { }

		[DebuggerHidden]
		private override IRuleSet<UnitGroupInput, UnitGroupAbilityOutput> System.Collections.Generic.IEnumerator<Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitGroupAbilityOutput>>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetUnitRules>d__10 : IEnumerable<IRuleSet`2<UnitGroupInput, UnitMutuallyExclusiveOutput>>, IEnumerable, IEnumerator<IRuleSet`2<UnitGroupInput, UnitMutuallyExclusiveOutput>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private IRuleSet<UnitGroupInput, UnitMutuallyExclusiveOutput> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public AIFuzzyTuning <>4__this; //Field offset: 0x28
		private IRuleOrganizer[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38
		private IEnumerator<IRuleId> <>7__wrap3; //Field offset: 0x40

		private override IRuleSet<UnitGroupInput, UnitMutuallyExclusiveOutput> System.Collections.Generic.IEnumerator<Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitMutuallyExclusiveOutput>>.Current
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
		public <GetUnitRules>d__10(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<IRuleSet`2<UnitGroupInput, UnitMutuallyExclusiveOutput>> System.Collections.Generic.IEnumerable<Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitMutuallyExclusiveOutput>>.GetEnumerator() { }

		[DebuggerHidden]
		private override IRuleSet<UnitGroupInput, UnitMutuallyExclusiveOutput> System.Collections.Generic.IEnumerator<Uncapped.AI.IRuleSet<Uncapped.Flatbuffers.UnitGroupInput,Uncapped.Flatbuffers.UnitMutuallyExclusiveOutput>>.get_Current() { }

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
	public IRuleOrganizer[] Rules; //Field offset: 0x18
	public FuzzySetTuning FuzzySetTuning; //Field offset: 0x20
	public FuzzySetTuning FuzzySetTuningOverride; //Field offset: 0x28
	public CrispValues CrispValueTuning; //Field offset: 0x30
	public CrispValues CrispValueTuningOverride; //Field offset: 0x38
	public IntKey<UnitType>[] AllowedUnits; //Field offset: 0x40
	private Dictionary<UInt32, IRuleId> _cachedLookup; //Field offset: 0x48

	public AIFuzzyTuning() { }

	[IteratorStateMachine(typeof(<GetAllRules>d__9))]
	public IEnumerable<IRuleId> GetAllRules() { }

	[IteratorStateMachine(typeof(<GetHQRules>d__11))]
	public IEnumerable<IRuleSet`2<HQFuzzyInput, HQDecisionOutputs>> GetHQRules() { }

	[IteratorStateMachine(typeof(<GetTacticalGroupRules>d__13))]
	public IEnumerable<IRuleSet`2<TacticalGroupInput, TacticalGroupOutput>> GetTacticalGroupRules() { }

	[IteratorStateMachine(typeof(<GetUnitGroupAbilityRules>d__12))]
	public IEnumerable<IRuleSet`2<UnitGroupInput, UnitGroupAbilityOutput>> GetUnitGroupAbilityRules() { }

	[IteratorStateMachine(typeof(<GetUnitRules>d__10))]
	public IEnumerable<IRuleSet`2<UnitGroupInput, UnitMutuallyExclusiveOutput>> GetUnitRules() { }

	public IRuleId LookUpRuleById(uint id) { }

	public void UpdateToDll(uint armyId) { }

}

