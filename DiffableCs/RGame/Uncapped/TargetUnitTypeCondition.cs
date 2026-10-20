namespace Uncapped;

public class TargetUnitTypeCondition : Condition
{
	public IntKey<UnitType> TargetType; //Field offset: 0x18

	public TargetUnitTypeCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

