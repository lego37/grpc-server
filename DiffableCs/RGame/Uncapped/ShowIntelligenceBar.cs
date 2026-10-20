namespace Uncapped;

public class ShowIntelligenceBar : Condition
{
	private UIIntelligenceBar _intelligenceBar; //Field offset: 0x18

	public ShowIntelligenceBar() { }

	public virtual bool Evaluate(EventContext context) { }

	public virtual bool FetchContextValue(IContextValue contextValue, EventContext context) { }

}

