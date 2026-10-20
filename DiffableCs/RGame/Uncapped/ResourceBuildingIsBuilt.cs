namespace Uncapped;

public class ResourceBuildingIsBuilt : Condition
{
	public bool IsBuilt; //Field offset: 0x18

	public ResourceBuildingIsBuilt() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

