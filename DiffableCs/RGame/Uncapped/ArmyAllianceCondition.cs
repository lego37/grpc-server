namespace Uncapped;

public class ArmyAllianceCondition : Condition
{
	public ArmyFilterType ArmyFilter; //Field offset: 0x18

	public ArmyAllianceCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

