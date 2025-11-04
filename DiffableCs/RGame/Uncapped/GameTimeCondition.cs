namespace Uncapped;

public class GameTimeCondition : Condition
{
	public RangeCheckInt TimeRange; //Field offset: 0x18

	public GameTimeCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

