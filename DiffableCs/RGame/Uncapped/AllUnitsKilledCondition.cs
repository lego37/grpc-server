namespace Uncapped;

public class AllUnitsKilledCondition : Condition
{
	public int ArmyId; //Field offset: 0x18
	public IntKey<EntityLabel>[] Exclude; //Field offset: 0x20

	public AllUnitsKilledCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

