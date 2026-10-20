namespace Uncapped;

public class SupplyCondition : Condition
{
	public RangeCheckFloat SupplyPercent; //Field offset: 0x18

	public SupplyCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

