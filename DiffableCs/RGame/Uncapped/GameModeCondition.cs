namespace Uncapped;

public class GameModeCondition : Condition
{
	public GameMode GameMode; //Field offset: 0x18

	public GameModeCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

