namespace Uncapped;

public class ObjectiveCondition : Condition
{
	public ObjectiveDefinition Objective; //Field offset: 0x18

	public ObjectiveCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

