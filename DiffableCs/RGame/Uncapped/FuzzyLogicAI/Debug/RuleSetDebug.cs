namespace Uncapped.FuzzyLogicAI.Debug;

public class RuleSetDebug
{
	public string RuleName; //Field offset: 0x10
	public List<RuleInfoDebug> Rules; //Field offset: 0x18
	public List<OutputInfoDebug> OutputResults; //Field offset: 0x20
	public uint FilterId; //Field offset: 0x28

	public RuleSetDebug() { }

}

