namespace Uncapped;

public class InStateCondition : Condition
{
	public EntityState IsState; //Field offset: 0x18

	public InStateCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

