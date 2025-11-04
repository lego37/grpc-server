namespace Uncapped;

public class SupplyPercentageCondition : Condition
{
	public float EqualOrGreaterPercent; //Field offset: 0x18
	private StringVariable _resourcePercent; //Field offset: 0x20
	private StringVariable _resourceEqualOrGreaterPercent; //Field offset: 0x28

	public SupplyPercentageCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

	private bool TryCalculatePercent(EventContext context, out float percent) { }

}

