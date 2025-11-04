namespace Uncapped;

public class AnyTechUpCondition : Condition
{
	public uint ArmyId; //Field offset: 0x18
	public bool MustBeComplete; //Field offset: 0x1C

	public AnyTechUpCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

