namespace Uncapped;

public class ProvingGroundsProgressionCondition : Condition
{
	internal enum ProgressComparison
	{
		Before = 0,
		Equals = 1,
		After = 2,
	}

	public ProgressComparison State; //Field offset: 0x18
	public ulong Wins; //Field offset: 0x20

	public ProvingGroundsProgressionCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

