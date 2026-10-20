namespace Uncapped;

public class NotCondition : Condition
{
	[SerializeReference]
	public Condition[] Condition; //Field offset: 0x18

	public NotCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

