namespace Uncapped;

public abstract class Condition : IEvaluateContextConditional, IEvaluateContext
{
	public LogicOperator LogicOperator; //Field offset: 0x10

	private override LogicOperator Uncapped.IEvaluateContextConditional.LogicOperator
	{
		private get { } //Length: 112
	}

	protected Condition() { }

	public abstract bool Evaluate(EventContext context) { }

	public abstract bool FetchContextValue(IContextValue contextValue, EventContext context) { }

	private override LogicOperator Uncapped.IEvaluateContextConditional.get_LogicOperator() { }

}

