namespace Uncapped;

public class ResourceBuildingExhausted : Condition
{
	public bool Exhausted; //Field offset: 0x18

	public ResourceBuildingExhausted() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

