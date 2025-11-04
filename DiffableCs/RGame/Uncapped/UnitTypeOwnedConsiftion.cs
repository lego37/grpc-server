namespace Uncapped;

public class UnitTypeOwnedConsiftion : Condition
{
	public IntKey<UnitType> UnitType; //Field offset: 0x18

	public UnitTypeOwnedConsiftion() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

