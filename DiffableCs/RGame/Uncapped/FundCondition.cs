namespace Uncapped;

public class FundCondition : Condition
{
	public RangeCheckInt PrimeFund; //Field offset: 0x18
	public RangeCheckInt SecondaryFund; //Field offset: 0x20

	public FundCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

