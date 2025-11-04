namespace Uncapped;

public class GroupCondition : Condition
{
	[SerializeReference]
	public Condition[] Conditions; //Field offset: 0x18

	public GroupCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

