namespace Uncapped.FuzzyLogicAI.Debug;

public class FuzzyRuleFilter : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public RuleSetDebug ruleSet; //Field offset: 0x0

		public <>c__DisplayClass7_0() { }

		internal bool <Contains>b__0(T x) { }

		internal bool <Contains>b__1(OutputType x) { }

		internal bool <Contains>b__2(FuzzySetId x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_1
	{
		public OutputType x; //Field offset: 0x0

		public <>c__DisplayClass7_1() { }

		internal bool <Contains>b__3(OutputInfoDebug o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_2
	{
		public FuzzySetId x; //Field offset: 0x0

		public <>c__DisplayClass7_2() { }

		internal bool <Contains>b__4(RuleInfoDebug o) { }

	}

	[SerializeField]
	private List<T> _rules; //Field offset: 0x0
	[SerializeField]
	private List<OutputType> _outputFilters; //Field offset: 0x0
	[SerializeField]
	private List<FuzzySetId> _setIdFilters; //Field offset: 0x0
	private HashSet<UInt32> _cache; //Field offset: 0x0

	public FuzzyRuleFilter`2() { }

	public bool Contains(RuleSetDebug ruleSet) { }

	private IEnumerable GetFuzzySetIdEnumValues() { }

	private IEnumerable GetOutputTypeEnumValues() { }

	private void OnValueChange() { }

}

