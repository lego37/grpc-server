namespace Uncapped;

public class TutorialCompleteCondition : Condition
{
	public bool Tutorial1Completed; //Field offset: 0x18
	public bool Tutorial2Completed; //Field offset: 0x19

	public TutorialCompleteCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

