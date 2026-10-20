namespace Uncapped;

public class ArmyColorCondition : Condition
{
	public IntKey<CosmeticItem> ArmyColor; //Field offset: 0x18

	public ArmyColorCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

