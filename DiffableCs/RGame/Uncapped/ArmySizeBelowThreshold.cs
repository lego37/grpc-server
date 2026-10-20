namespace Uncapped;

public class ArmySizeBelowThreshold : Condition
{
	public int ArmyId; //Field offset: 0x18
	public int Size; //Field offset: 0x1C
	public IntKey<EntityLabel>[] Exclude; //Field offset: 0x20

	public ArmySizeBelowThreshold() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

