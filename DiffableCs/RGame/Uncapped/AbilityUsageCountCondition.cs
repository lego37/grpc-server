namespace Uncapped;

public class AbilityUsageCountCondition : Condition
{
	public uint ArmyId; //Field offset: 0x18
	public IntKey<Ability> Ability; //Field offset: 0x1C
	public uint Count; //Field offset: 0x20

	public AbilityUsageCountCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

