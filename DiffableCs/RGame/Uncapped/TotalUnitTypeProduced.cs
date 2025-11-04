namespace Uncapped;

public class TotalUnitTypeProduced : Condition
{
	public IntKey<UnitType> UnitType; //Field offset: 0x18
	public LabelFilter Filter; //Field offset: 0x20
	public int RequiredCountNumber; //Field offset: 0x28

	public TotalUnitTypeProduced() { }

	protected bool AnyUnitType() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

