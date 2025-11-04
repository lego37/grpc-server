namespace Uncapped;

public class TargetLabelCondition : Condition
{
	public LabelFilter LabelFilter; //Field offset: 0x18
	public PresentationLabelFilter PresentationLabelFilter; //Field offset: 0x20

	public TargetLabelCondition() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

