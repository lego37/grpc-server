namespace Uncapped;

public class WaitTimeCondition : Condition
{
	public float Seconds; //Field offset: 0x18

	public WaitTimeCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

