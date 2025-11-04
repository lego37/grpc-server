namespace Uncapped;

public class TotalOfUnitTypeInPlay : Condition
{
	public uint ArmyId; //Field offset: 0x18
	public IntKey<UnitType> UnitType; //Field offset: 0x1C
	public LabelFilter Filter; //Field offset: 0x20
	public int RequiredCountNumber; //Field offset: 0x28

	public TotalOfUnitTypeInPlay() { }

	protected bool AnyUnitType() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

