namespace Uncapped;

public class MainMenuTutorialCompletedCondition : Condition
{
	public MainMenuTutorialFlags Tutorial; //Field offset: 0x18
	public bool State; //Field offset: 0x1C

	public MainMenuTutorialCompletedCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

