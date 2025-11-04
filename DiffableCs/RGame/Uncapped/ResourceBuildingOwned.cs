namespace Uncapped;

public class ResourceBuildingOwned : Condition
{
	public RangeCheckInt BuildingsOwned; //Field offset: 0x18

	public ResourceBuildingOwned() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

