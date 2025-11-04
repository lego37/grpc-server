namespace Uncapped;

public class UnitTypeInDeckCondition : Condition
{
	public IntKey<UnitType> UnitType; //Field offset: 0x18
	private CommandPanel _commandPanel; //Field offset: 0x20

	public UnitTypeInDeckCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

