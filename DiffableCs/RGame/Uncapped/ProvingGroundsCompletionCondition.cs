namespace Uncapped;

public class ProvingGroundsCompletionCondition : Condition
{
	public bool Complete; //Field offset: 0x18

	public ProvingGroundsCompletionCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

