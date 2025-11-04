namespace Uncapped;

public class ExitStateCondition : Condition
{
	public EntityState ExitState; //Field offset: 0x18

	public ExitStateCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

