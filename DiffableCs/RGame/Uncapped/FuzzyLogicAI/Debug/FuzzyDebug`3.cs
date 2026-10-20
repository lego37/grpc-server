namespace Uncapped.FuzzyLogicAI.Debug;

public class FuzzyDebug
{
	private List<VariableWithName> _inputLookup; //Field offset: 0x0
	private List<VariableWithName> _outputLookup; //Field offset: 0x0
	private List<RuleSetDebug> _rulesSetsLookup; //Field offset: 0x0
	private RuleNameCollection<TIN> _inputFilter; //Field offset: 0x0
	private RuleNameCollection<TOUT> _outputFilter; //Field offset: 0x0
	private FuzzyRuleFilter<TRule, TOUT> _ruleFilter; //Field offset: 0x0

	private List<VariableWithName> Inputs
	{
		private get { } //Length: 298
	}

	private List<VariableWithName> Output
	{
		private get { } //Length: 298
	}

	private List<RuleSetDebug> RulesSets
	{
		private get { } //Length: 301
	}

	public FuzzyDebug`3(RuleNameCollection<TIN> filter, RuleNameCollection<TOUT> outputFilter, FuzzyRuleFilter<TRule, TOUT> ruleFilter) { }

	[CompilerGenerated]
	private bool <get_Inputs>b__1_0(VariableWithName x) { }

	[CompilerGenerated]
	private bool <get_Output>b__3_0(VariableWithName x) { }

	[CompilerGenerated]
	private bool <get_RulesSets>b__5_0(RuleSetDebug x) { }

	public void AddInput(string varName, float value) { }

	public void AddOutput(string varName, float value) { }

	public void AddRule(RuleSetDebug rule) { }

	private List<VariableWithName> get_Inputs() { }

	private List<VariableWithName> get_Output() { }

	private List<RuleSetDebug> get_RulesSets() { }

	public VariableWithName GetInput(int index) { }

}

