namespace Uncapped.AI;

public interface IRuleSet : IRuleId
{

	public CrispOutput<TCrispOutType>[] CrispOutputs
	{
		 get { } //Length: 0
	}

	public string DebugName
	{
		 get { } //Length: 0
	}

	public bool Enabled
	{
		 get { } //Length: 0
	}

	public string FileName
	{
		 get { } //Length: 0
	}

	public RuleEntry<TRuleInput>[] Rules
	{
		 get { } //Length: 0
	}

	public CrispOutput<TCrispOutType>[] get_CrispOutputs() { }

	public string get_DebugName() { }

	public bool get_Enabled() { }

	public string get_FileName() { }

	public RuleEntry<TRuleInput>[] get_Rules() { }

}

