namespace Uncapped;

public class CommandPanelStateCondition : Condition
{
	public bool InBuildMenu; //Field offset: 0x18
	private CommandPanel _commandPanel; //Field offset: 0x20

	public CommandPanelStateCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

