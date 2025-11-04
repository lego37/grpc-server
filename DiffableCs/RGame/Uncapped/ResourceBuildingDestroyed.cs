namespace Uncapped;

public class ResourceBuildingDestroyed : Condition
{
	public bool Destroyed; //Field offset: 0x18

	public ResourceBuildingDestroyed() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

