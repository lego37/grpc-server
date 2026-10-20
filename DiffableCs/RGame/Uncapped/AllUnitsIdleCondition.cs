namespace Uncapped;

public class AllUnitsIdleCondition : Condition
{
	public int ArmyId; //Field offset: 0x18
	public IntKey<EntityLabel>[] Exclude; //Field offset: 0x20
	private LabelFilter _unitFilter; //Field offset: 0x28

	public AllUnitsIdleCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

